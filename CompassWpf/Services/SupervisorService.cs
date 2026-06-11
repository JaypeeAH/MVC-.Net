using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CompassWpf.Data;
using CompassWpf.Models;
using Microsoft.EntityFrameworkCore;

namespace CompassWpf.Services
{
    public interface ISupervisorService
    {
        Task<LSW_Supervisor?> GetSupervisorByEmailAsync(string email);
        Task<List<LSW_Supervisor>> GetAllSupervisorsAsync();
        Task<List<LSW_Supervisor>> GetSupervisorsByManagerAsync(string managerEmail);
        Task<LSW_Supervisor> AddSupervisorAsync(LSW_Supervisor supervisor);
        Task<LSW_Supervisor> UpdateSupervisorAsync(LSW_Supervisor supervisor);
        Task DeleteSupervisorAsync(int supervisorId);
        Task<bool> IsManagerAsync(string email);
        Task<bool> IsAdminAsync(string email);
    }

    public class SupervisorService : ISupervisorService
    {
        private readonly IDbContextFactory<CompassDbContext> _contextFactory;

        public SupervisorService(IDbContextFactory<CompassDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<LSW_Supervisor?> GetSupervisorByEmailAsync(string email)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[SupervisorService] Looking up supervisor by email: {email}");
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                var supervisor = await ctx.Supervisors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Title == email);
                System.Diagnostics.Debug.WriteLine($"[SupervisorService] Lookup result: {(supervisor != null ? $"Found - {supervisor.LSW_SupervisorName}" : "Not found")}");
                return supervisor;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] SupervisorService.GetSupervisorByEmailAsync: {ex.Message}");
                throw new Exception($"Failed to retrieve supervisor by email '{email}': {ex.Message}", ex);
            }
        }

        public async Task<List<LSW_Supervisor>> GetAllSupervisorsAsync()
        {
            try
            {
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                var supervisors = await ctx.Supervisors.AsNoTracking().ToListAsync();
                System.Diagnostics.Debug.WriteLine($"[SupervisorService] Found {supervisors.Count} supervisors");
                return supervisors;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve supervisors: {ex.Message}", ex);
            }
        }

        public async Task<List<LSW_Supervisor>> GetSupervisorsByManagerAsync(string managerEmail)
        {
            try
            {
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                return await ctx.Supervisors
                    .AsNoTracking()
                    .Where(s => s.LSW_ManagerEmail == managerEmail)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve supervisors by manager: {ex.Message}", ex);
            }
        }

        public async Task<LSW_Supervisor> AddSupervisorAsync(LSW_Supervisor supervisor)
        {
            try
            {
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                ctx.Supervisors.Add(supervisor);
                await ctx.SaveChangesAsync();
                return supervisor;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add supervisor: {ex.Message}", ex);
            }
        }

        public async Task<LSW_Supervisor> UpdateSupervisorAsync(LSW_Supervisor supervisor)
        {
            try
            {
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                ctx.Supervisors.Update(supervisor);
                await ctx.SaveChangesAsync();
                return supervisor;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update supervisor: {ex.Message}", ex);
            }
        }

        public async Task DeleteSupervisorAsync(int supervisorId)
        {
            try
            {
                await using var ctx = await _contextFactory.CreateDbContextAsync();
                var supervisor = await ctx.Supervisors.FindAsync(supervisorId);
                if (supervisor != null)
                {
                    ctx.Supervisors.Remove(supervisor);
                    await ctx.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete supervisor: {ex.Message}", ex);
            }
        }

        public async Task<bool> IsManagerAsync(string email)
        {
            var supervisor = await GetSupervisorByEmailAsync(email);
            return supervisor != null &&
                   !string.IsNullOrEmpty(supervisor.LSW_Role) &&
                   supervisor.LSW_Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<bool> IsAdminAsync(string email)
        {
            var supervisor = await GetSupervisorByEmailAsync(email);
            return supervisor != null &&
                   !string.IsNullOrEmpty(supervisor.LSW_Role) &&
                   supervisor.LSW_Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }
    }
}
