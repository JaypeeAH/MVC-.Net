// Task Checklist JavaScript

// Track current incomplete task
let currentIncompleteTaskId = null;

// Category Filtering
document.querySelectorAll('.category-tab').forEach(button => {
    button.addEventListener('click', function() {
        // Update active tab
        document.querySelectorAll('.category-tab').forEach(b => b.classList.remove('active'));
        this.classList.add('active');
        
        const category = this.dataset.category;
        filterTasksByCategory(category);
    });
});

function filterTasksByCategory(category) {
    const tasks = document.querySelectorAll('.task-card-datacard');
    
    tasks.forEach(task => {
        if (category === 'all' || task.dataset.category === category) {
            task.style.display = 'grid';
            // Animate in
            task.style.animation = 'fadeIn 300ms ease-out';
        } else {
            task.style.display = 'none';
        }
    });
}

// Add fadeIn animation
const style = document.createElement('style');
style.textContent = `
    @keyframes fadeIn {
        from {
            opacity: 0;
            transform: translateY(10px);
        }
        to {
            opacity: 1;
            transform: translateY(0);
        }
    }
`;
document.head.appendChild(style);

// Toggle Task Completion
async function toggleTaskCompletion(taskId, checkboxElement) {
    const taskCard = checkboxElement.closest('.task-card-datacard');
    const isCurrentlyCompleted = checkboxElement.classList.contains('checked');
    
    try {
        const response = await fetch('/api/tasks/toggle-completion', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                taskId: taskId,
                isCompleted: !isCurrentlyCompleted
            })
        });
        
        if (response.ok) {
            // Toggle visual state
            checkboxElement.classList.toggle('checked');
            taskCard.classList.toggle('completed');
            
            // Update checkbox icon
            if (!isCurrentlyCompleted) {
                checkboxElement.innerHTML = '<i class="fas fa-check"></i>';
            } else {
                checkboxElement.innerHTML = '';
            }
            
            // Update progress
            updateProgress();
            
            // Show completion animation
            if (!isCurrentlyCompleted) {
                showCompletionAnimation(taskCard);
            }
        } else {
            alert('Failed to update task. Please try again.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('An error occurred. Please try again.');
    }
}

function showCompletionAnimation(taskCard) {
    const checkmark = taskCard.querySelector('.completed-checkmark');
    if (checkmark) {
        checkmark.style.animation = 'none';
        setTimeout(() => {
            checkmark.style.animation = 'check-pop 400ms cubic-bezier(0.4, 0, 0.2, 1)';
        }, 10);
    }
}

function updateProgress() {
    const totalTasks = document.querySelectorAll('.task-card-datacard').length;
    const completedTasks = document.querySelectorAll('.task-card-datacard.completed').length;
    const percentage = totalTasks > 0 ? (completedTasks / totalTasks * 100) : 0;
    
    // Update progress bar (using correct class from Index.cshtml)
    const progressFill = document.querySelector('.progress-fill');
    if (progressFill) {
        progressFill.style.width = percentage + '%';
    }
    
    // Update progress value text
    const progressValue = document.querySelector('.progress-value');
    if (progressValue) {
        progressValue.textContent = Math.round(percentage) + '%';
    }
    
    // Update stat cards
    const statCards = document.querySelectorAll('.stat-card .stat-value');
    if (statCards.length >= 2) {
        statCards[0].textContent = completedTasks;
        statCards[1].textContent = totalTasks;
    }
    
    // Update category stats
    updateCategoryStats();
}

function updateCategoryStats() {
    // Update category section stats
    document.querySelectorAll('.category-section').forEach(section => {
        const category = section.dataset.category;
        const categoryTasks = section.querySelectorAll('.task-card-datacard');
        const completedTasks = section.querySelectorAll('.task-card-datacard.completed');
        
        const total = categoryTasks.length;
        const completed = completedTasks.length;
        const percentage = total > 0 ? (completed / total * 100) : 0;
        
        // Update category stats text
        const statsText = section.querySelector('.category-stats');
        if (statsText) {
            statsText.textContent = `${completed} / ${total} completed (${Math.round(percentage)}%)`;
        }
        
        // Update category progress ring
        const ringProgress = section.querySelector('.ring-progress');
        if (ringProgress) {
            const circumference = 2 * Math.PI * 40; // radius is 40
            const dashArray = `${(percentage / 100) * circumference} ${circumference}`;
            ringProgress.setAttribute('stroke-dasharray', dashArray);
        }
        
        // Update ring text
        const ringText = section.querySelector('.ring-text');
        if (ringText) {
            ringText.textContent = Math.round(percentage) + '%';
        }
    });
}

// Load Task Modal
document.getElementById('loadTaskBtn')?.addEventListener('click', () => {
    openModal('loadTaskModal');
});

document.getElementById('loadFirstTask')?.addEventListener('click', () => {
    openModal('loadTaskModal');
});

// Task template selection
document.getElementById('taskTemplateSelect')?.addEventListener('change', function() {
    const templateId = this.value;
    if (templateId) {
        loadTemplateDetails(templateId);
    } else {
        document.getElementById('templateDetails').style.display = 'none';
    }
});

async function loadTemplateDetails(templateId) {
    try {
        const response = await fetch(`/api/tasks/template/${templateId}`);
        if (response.ok) {
            const template = await response.json();
            
            document.getElementById('templateDescription').textContent = template.lswDescription || 'No description available';
            document.getElementById('templateCategory').textContent = template.lswCategory || 'Uncategorized';
            document.getElementById('templateDetails').style.display = 'block';
        }
    } catch (error) {
        console.error('Error loading template:', error);
    }
}

async function loadSelectedTask() {
    const templateId = document.getElementById('taskTemplateSelect').value;
    
    if (!templateId) {
        alert('Please select a task template');
        return;
    }
    
    try {
        const response = await fetch('/api/tasks/load-task', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                templateId: parseInt(templateId),
                supervisorId: 1 // TODO: Get from auth
            })
        });
        
        if (response.ok) {
            // Reload page to show new task
            window.location.reload();
        } else {
            alert('Failed to load task. Please try again.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('An error occurred. Please try again.');
    }
}

// View Task Details
async function viewTaskDetails(taskId) {
    try {
        const response = await fetch(`/api/tasks/${taskId}`);
        if (response.ok) {
            const task = await response.json();
            displayTaskDetails(task);
            openModal('taskDetailsModal');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('Failed to load task details.');
    }
}

function displayTaskDetails(task) {
    const content = document.getElementById('taskDetailsContent');
    content.innerHTML = `
        <div class="task-details">
            <h4>${task.taskName}</h4>
            <p class="text-muted">${task.taskDescription || 'No description'}</p>
            
            <div class="detail-row mt-2">
                <strong>Category:</strong>
                <span class="badge badge-primary">${task.lswCategory || 'Uncategorized'}</span>
            </div>
            
            <div class="detail-row mt-2">
                <strong>Status:</strong>
                <span>${task.lswIsCompleted === 'Yes' ? '? Completed' : '? Incomplete'}</span>
            </div>
            
            ${task.lswCompletedAt ? `
                <div class="detail-row mt-2">
                    <strong>Completed At:</strong>
                    <span>${new Date(task.lswCompletedAt).toLocaleString()}</span>
                </div>
            ` : ''}
            
            ${task.lswComments ? `
                <div class="detail-row mt-2">
                    <strong>Comments:</strong>
                    <p>${task.lswComments}</p>
                </div>
            ` : ''}
        </div>
    `;
}

// Modal Functions
function openModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'flex';
        // Don't set overflow on body to prevent scroll lock
    }
}

function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'none';
        // Restore body overflow
        document.body.style.overflow = '';
        
        // Reset form if it's the load task modal
        if (modalId === 'loadTaskModal') {
            document.getElementById('taskTemplateSelect').value = '';
            document.getElementById('templateDetails').style.display = 'none';
        }
        
        // Reset custom task form if present
        if (modalId === 'customTaskModal') {
            document.getElementById('customTaskName').value = '';
            document.getElementById('customTaskDescription').value = '';
            document.getElementById('customTaskCategory').value = '';
        }
    }
}

// Close modal on backdrop click
document.querySelectorAll('.modal-backdrop').forEach(backdrop => {
    backdrop.addEventListener('click', function(e) {
        if (e.target === this) {
            closeModal(this.id);
        }
    });
});

// Close modal on Escape key
document.addEventListener('keydown', function(e) {
    if (e.key === 'Escape') {
        document.querySelectorAll('.modal-backdrop').forEach(modal => {
            if (modal.style.display === 'flex') {
                closeModal(modal.id);
            }
        });
    }
});

// Open Incomplete Modal
function openIncompleteModal(taskId, taskName) {
    currentIncompleteTaskId = taskId;
    document.getElementById('incompleteTaskName').textContent = taskName;
    document.getElementById('incompleteReasonSelect').value = '';
    document.getElementById('incompleteComments').value = '';
    openModal('incompleteModal');
}

// Submit Incomplete Task
async function submitIncompleteTask() {
    const reason = document.getElementById('incompleteReasonSelect').value;
    const comments = document.getElementById('incompleteComments').value;
    
    if (!reason) {
        alert('Please select a reason for not completing the task.');
        return;
    }
    
    if (!comments.trim()) {
        alert('Please provide additional comments.');
        return;
    }
    
    try {
        const response = await fetch('/api/tasks/mark-incomplete', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                taskId: currentIncompleteTaskId,
                reason: reason,
                comments: comments
            })
        });
        
        if (response.ok) {
            // Close modal
            closeModal('incompleteModal');
            
            // Reload page to show updated task
            window.location.reload();
        } else {
            alert('Failed to mark task as incomplete. Please try again.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('An error occurred. Please try again.');
    }
}

// Create Custom Task
async function createCustomTask() {
    const taskName = document.getElementById('customTaskName').value.trim();
    const description = document.getElementById('customTaskDescription').value.trim();
    const category = document.getElementById('customTaskCategory').value;
    
    if (!taskName) {
        alert('Please enter a task name.');
        return;
    }
    
    try {
        const response = await fetch('/api/tasks/create-custom', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                supervisorId: 1, // TODO: Get from auth
                taskName: taskName,
                description: description || null,
                category: category || 'Custom',
                priority: 'Normal'
            })
        });
        
        if (response.ok) {
            // Close modal and reload page
            closeModal('customTaskModal');
            window.location.reload();
        } else {
            alert('Failed to create custom task. Please try again.');
        }
    } catch (error) {
        console.error('Error:', error);
        alert('An error occurred. Please try again.');
    }
}

