using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompassWpf.Data;
using CompassWpf.Models;
using Microsoft.EntityFrameworkCore;

namespace CompassWpf.Services
{
    public interface ITaskService
    {
        Task<List<LSW_Checklist>> GetTasksForSupervisorAsync(string supervisorEmail);
        Task<List<LSW_TaskTemplates>> GetAllTaskTemplatesAsync();
        Task<List<LSW_TaskTemplates>> GetLoadableTasksAsync();
        Task<LSW_Checklist> CompleteTaskAsync(int checklistId, string comments);
        Task<LSW_Checklist> MarkTaskIncompleteAsync(int checklistId, string reason, string comments);
        Task AssignTaskToSupervisorAsync(int taskId, string supervisorEmail, string assignedByEmail);
        Task LoadDailyTasksAsync(DateTime date);
        Task<(bool success, int tasksLoaded, string message)> LoadDailyTasksForSupervisorAsync(string supervisorEmail, DateTime date);
        Task<LSW_TaskTemplates> AddTaskTemplateAsync(LSW_TaskTemplates taskTemplate);
        Task<LSW_TaskTemplates> UpdateTaskTemplateAsync(LSW_TaskTemplates taskTemplate);
        Task DeleteTaskTemplateAsync(int taskId);
        Task AssignCustomTaskToSupervisorAsync(LSW_TaskTemplates taskTemplate, string supervisorEmail);
    }

    public class TaskService : ITaskService
    {
        private readonly IDbContextFactory<CompassDbContext> _contextFactory;

        public TaskService(IDbContextFactory<CompassDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<LSW_Checklist>> GetTasksForSupervisorAsync(string supervisorEmail)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var supervisor = await ctx.Supervisors
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Title == supervisorEmail);

            if (supervisor == null) return new List<LSW_Checklist>();

            // Select only the columns the task-list UI needs; skip expensive navigation loads.
            // All display fields (TaskName, Category, etc.) are denormalised onto LSW_Checklist.
            return await ctx.Checklists
                .AsNoTracking()
                .Where(c => c.LSW_SupervisorID == supervisor.LSW_SupervisorID)
                .OrderBy(c => c.LSW_Date)
                .ToListAsync();
        }

        public async Task<List<LSW_TaskTemplates>> GetAllTaskTemplatesAsync()
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            return await ctx.TaskTemplates
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<LSW_TaskTemplates>> GetLoadableTasksAsync()
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            return await ctx.TaskTemplates
                .AsNoTracking()
                .Where(t => t.LSW_TaskType.ToLower() == "loadable")
                .ToListAsync();
        }

        public async Task<LSW_Checklist> CompleteTaskAsync(int checklistId, string comments)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var task = await ctx.Checklists.FindAsync(checklistId);
            if (task == null) throw new Exception("Task not found");

            ctx.Entry(task).State = EntityState.Modified;
            task.LSW_IsCompleted = "Yes";
            task.LSW_CompletedAt = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(comments))
                task.LSW_Comments = comments;
            task.LSW_IncReason = null;

            await ctx.SaveChangesAsync();
            return task;
        }

        public async Task<LSW_Checklist> MarkTaskIncompleteAsync(int checklistId, string reason, string comments)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var task = await ctx.Checklists.FindAsync(checklistId);
            if (task == null) throw new Exception("Task not found");

            ctx.Entry(task).State = EntityState.Modified;
            task.LSW_IsCompleted = "No";
            task.LSW_IncReason = reason;

            if (!string.IsNullOrWhiteSpace(comments))
            {
                var existingComments = string.IsNullOrWhiteSpace(task.LSW_Comments) ? "" : task.LSW_Comments + "\n";
                task.LSW_Comments = existingComments + $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {comments}";
            }

            task.LSW_CompletedAt = null;
            await ctx.SaveChangesAsync();
            return task;
        }

        public async Task AssignTaskToSupervisorAsync(int taskId, string supervisorEmail, string assignedByEmail)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var supervisor = await ctx.Supervisors.FirstOrDefaultAsync(s => s.Title == supervisorEmail);
            var taskTemplate = await ctx.TaskTemplates.FindAsync(taskId);

            if (supervisor == null || taskTemplate == null)
                throw new Exception("Supervisor or Task not found");

            var checklist = new LSW_Checklist
            {
                LSW_TaskID = taskId,
                LSW_SupervisorID = supervisor.LSW_SupervisorID,
                TaskName = taskTemplate.TaskName,
                TaskDescription = taskTemplate.LSW_Description,
                AssignedTo = supervisorEmail,
                LSW_Date = DateTime.Now,
                LSW_IsCompleted = "Pending",
                LSW_TaskType = taskTemplate.LSW_TaskType,
                LSW_Category = taskTemplate.LSW_Category,
                LSW_Comments = $"Assigned by {assignedByEmail}"
            };

            ctx.Checklists.Add(checklist);
            await ctx.SaveChangesAsync();
        }

        public async Task LoadDailyTasksAsync(DateTime date)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var dailyTasks = await ctx.TaskTemplates
                .Where(t => t.LSW_TaskType.ToLower() == "daily")
                .ToListAsync();

            var activeSupervisors = await ctx.Supervisors
                .Where(s => s.LSW_IsActive == "Yes" || s.LSW_IsActive == "Active")
                .ToListAsync();

            foreach (var supervisor in activeSupervisors)
            {
                foreach (var task in dailyTasks)
                {
                    var existingTask = await ctx.Checklists
                        .FirstOrDefaultAsync(c =>
                            c.LSW_SupervisorID == supervisor.LSW_SupervisorID &&
                            c.LSW_TaskID == task.LSW_TaskID &&
                            c.LSW_Date.HasValue &&
                            c.LSW_Date.Value.Date == date.Date);

                    if (existingTask == null)
                    {
                        ctx.Checklists.Add(new LSW_Checklist
                        {
                            LSW_TaskID = task.LSW_TaskID,
                            LSW_SupervisorID = supervisor.LSW_SupervisorID,
                            TaskName = task.TaskName,
                            TaskDescription = task.LSW_Description,
                            AssignedTo = supervisor.Title,
                            LSW_Date = date,
                            LSW_IsCompleted = "Pending",
                            LSW_TaskType = task.LSW_TaskType,
                            LSW_Category = task.LSW_Category
                        });
                    }
                }
            }
            await ctx.SaveChangesAsync();
        }

        public async Task<(bool success, int tasksLoaded, string message)> LoadDailyTasksForSupervisorAsync(string supervisorEmail, DateTime date)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var supervisor = await ctx.Supervisors
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Title == supervisorEmail);

            if (supervisor == null) return (false, 0, "Supervisor not found");

            var dailyTasks = await ctx.TaskTemplates
                .AsNoTracking()
                .Where(t => t.LSW_TaskType.ToLower() == "daily")
                .ToListAsync();

            if (!dailyTasks.Any()) return (false, 0, "No daily tasks configured");

            var existingTasksCount = await ctx.Checklists
                .AsNoTracking()
                .CountAsync(c =>
                    c.LSW_SupervisorID == supervisor.LSW_SupervisorID &&
                    c.LSW_Date.HasValue &&
                    c.LSW_Date.Value.Date == date.Date &&
                    c.LSW_TaskType == "Daily");

            if (existingTasksCount >= dailyTasks.Count)
                return (false, 0, "Daily tasks already loaded!");

            int tasksAdded = 0;
            foreach (var task in dailyTasks)
            {
                var taskExists = await ctx.Checklists
                    .AsNoTracking()
                    .AnyAsync(c =>
                        c.LSW_SupervisorID == supervisor.LSW_SupervisorID &&
                        c.LSW_TaskID == task.LSW_TaskID &&
                        c.LSW_Date.HasValue &&
                        c.LSW_Date.Value.Date == date.Date);

                if (!taskExists)
                {
                    ctx.Checklists.Add(new LSW_Checklist
                    {
                        LSW_TaskID = task.LSW_TaskID,
                        LSW_SupervisorID = supervisor.LSW_SupervisorID,
                        TaskName = task.TaskName,
                        TaskDescription = task.LSW_Description,
                        AssignedTo = supervisor.Title,
                        LSW_Date = date,
                        LSW_IsCompleted = "Pending",
                        LSW_TaskType = task.LSW_TaskType,
                        LSW_Category = task.LSW_Category
                    });
                    tasksAdded++;
                }
            }

            if (tasksAdded > 0)
            {
                await ctx.SaveChangesAsync();
                return (true, tasksAdded, $"Successfully loaded {tasksAdded} daily task(s)!");
            }

            return (false, 0, "All daily tasks have already been loaded for today.");
        }

        public async Task<LSW_TaskTemplates> AddTaskTemplateAsync(LSW_TaskTemplates taskTemplate)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            ctx.TaskTemplates.Add(taskTemplate);
            await ctx.SaveChangesAsync();
            return taskTemplate;
        }

        public async Task<LSW_TaskTemplates> UpdateTaskTemplateAsync(LSW_TaskTemplates taskTemplate)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            ctx.TaskTemplates.Update(taskTemplate);
            await ctx.SaveChangesAsync();
            return taskTemplate;
        }

        public async Task DeleteTaskTemplateAsync(int taskId)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var task = await ctx.TaskTemplates.FindAsync(taskId);
            if (task != null)
            {
                ctx.TaskTemplates.Remove(task);
                await ctx.SaveChangesAsync();
            }
        }

        public async Task AssignCustomTaskToSupervisorAsync(LSW_TaskTemplates taskTemplate, string supervisorEmail)
        {
            await using var ctx = await _contextFactory.CreateDbContextAsync();
            var supervisor = await ctx.Supervisors.FirstOrDefaultAsync(s => s.Title == supervisorEmail);
            if (supervisor == null) throw new Exception("Supervisor not found");

            ctx.Checklists.Add(new LSW_Checklist
            {
                LSW_TaskID = 0,
                LSW_SupervisorID = supervisor.LSW_SupervisorID,
                TaskName = taskTemplate.TaskName,
                TaskDescription = taskTemplate.LSW_Description,
                AssignedTo = supervisorEmail,
                LSW_Date = DateTime.Today,
                LSW_IsCompleted = "Pending",
                LSW_TaskType = "Custom",
                LSW_Category = taskTemplate.LSW_Category,
                LSW_Priority = "Medium",
                LSW_Comments = "Custom task created by user"
            });
            await ctx.SaveChangesAsync();
        }
    }
}
