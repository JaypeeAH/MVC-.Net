// Navigation toggle functionality
document.addEventListener('DOMContentLoaded', function() {
    const navToggle = document.getElementById('nav-toggle');
    const sideNav = document.getElementById('side-nav');
    const appContainer = document.querySelector('.app-container');

    if (navToggle) {
        navToggle.addEventListener('click', function() {
            if (window.innerWidth <= 768) {
                sideNav.classList.toggle('open');
            } else {
                appContainer.classList.toggle('nav-collapsed');
            }
        });
    }

    // Close mobile nav when clicking outside
    document.addEventListener('click', function(event) {
        if (window.innerWidth <= 768) {
            if (!sideNav.contains(event.target) && !navToggle.contains(event.target)) {
                sideNav.classList.remove('open');
            }
        }
    });

    // Handle window resize
    window.addEventListener('resize', function() {
        if (window.innerWidth > 768) {
            sideNav.classList.remove('open');
            appContainer.classList.remove('nav-collapsed');
        }
    });

    // Initialize functionality
    initializeViewToggle();
    initializeModal();
});

// View Toggle Functionality
function initializeViewToggle() {
    const gridViewBtn = document.getElementById('grid-view-btn');
    const listViewBtn = document.getElementById('list-view-btn');
    const gridView = document.getElementById('grid-view');
    const listView = document.getElementById('list-view');

    if (gridViewBtn && listViewBtn && gridView && listView) {
        // Load saved view preference
        const savedView = localStorage.getItem('viewMode') || 'grid';
        switchView(savedView);

        gridViewBtn.addEventListener('click', () => switchView('grid'));
        listViewBtn.addEventListener('click', () => switchView('list'));
    }

    function switchView(viewMode) {
        if (viewMode === 'grid') {
            gridView.style.display = 'grid';
            listView.style.display = 'none';
            gridViewBtn.classList.add('active');
            listViewBtn.classList.remove('active');
        } else {
            gridView.style.display = 'none';
            listView.style.display = 'block';
            listViewBtn.classList.add('active');
            gridViewBtn.classList.remove('active');
        }
        
        localStorage.setItem('viewMode', viewMode);
    }
}

// Modal functionality
function initializeModal() {
    const modal = document.getElementById('raid-modal');
    const newRaidBtn = document.getElementById('new-raid-btn');
    const closeModalBtn = document.getElementById('close-modal-btn');
    const cancelBtn = document.getElementById('cancel-btn');
    const form = document.getElementById('raid-form');
    const raidTypeSelect = document.getElementById('raid-type');

    // Open modal
    if (newRaidBtn) {
        newRaidBtn.addEventListener('click', openRaidModal);
    }

    // Close modal events
    if (closeModalBtn) {
        closeModalBtn.addEventListener('click', closeRaidModal);
    }
    
    if (cancelBtn) {
        cancelBtn.addEventListener('click', closeRaidModal);
    }

    // Close modal on escape key
    document.addEventListener('keydown', function(event) {
        if (event.key === 'Escape' && modal && modal.hidden === false) {
            closeRaidModal();
        }
    });

    // Handle RAID type selection
    if (raidTypeSelect) {
        raidTypeSelect.addEventListener('change', function(event) {
            handleRaidTypeChange(event.target.value);
        });
    }

    // Handle form submission
    if (form) {
        form.addEventListener('submit', handleFormSubmit);
    }

    // Set default date
    const dateField = document.getElementById('date-raised');
    if (dateField) {
        dateField.value = new Date().toISOString().split('T')[0];
    }
}

// Open modal function
function openRaidModal() {
    const modal = document.getElementById('raid-modal');
    if (modal) {
        resetForm();
        modal.hidden = false;
        
        // Focus on first field
        setTimeout(() => {
            const firstField = document.getElementById('raid-type');
            if (firstField) {
                firstField.focus();
            }
        }, 100);
    }
}

// Close modal function
function closeRaidModal() {
    const modal = document.getElementById('raid-modal');
    if (modal) {
        modal.hidden = true;
        resetForm();
    }
}

// Reset form
function resetForm() {
    const form = document.getElementById('raid-form');
    if (form) {
        form.reset();
    }
    
    // Hide all type-specific sections
    const typeSpecificSections = document.querySelectorAll('.type-specific-section');
    typeSpecificSections.forEach(section => {
        section.style.display = 'none';
    });

    // Reset date to today
    const dateField = document.getElementById('date-raised');
    if (dateField) {
        dateField.value = new Date().toISOString().split('T')[0];
    }

    // Clear any error states
    clearFormErrors();
}

// Handle RAID type change
function handleRaidTypeChange(selectedType) {
    const typeSpecificSections = document.querySelectorAll('.type-specific-section');
    
    // Hide all sections first
    typeSpecificSections.forEach(section => {
        section.style.display = 'none';
    });

    // Show the relevant section with animation
    if (selectedType) {
        const targetSection = document.getElementById(`${selectedType.toLowerCase()}-fields`);
        if (targetSection) {
            targetSection.style.display = 'block';
            
            // Update required fields based on type
            updateRequiredFields(selectedType);
        }
    }
}

// Update required fields based on RAID type
function updateRequiredFields(raidType) {
    // Clear all type-specific required attributes first
    const optionalFields = ['probability', 'impact', 'mitigation-plan', 'validation-method', 'resolution', 'expected-delivery-date'];
    optionalFields.forEach(fieldId => {
        const field = document.getElementById(fieldId);
        if (field) {
            field.removeAttribute('required');
        }
    });

    // Set required fields based on type
    switch (raidType.toLowerCase()) {
        case 'risk':
            // All risk fields are optional
            break;
        case 'assumption':
            // All assumption fields are optional
            break;
        case 'issue':
            const priorityField = document.getElementById('priority');
            if (priorityField) {
                priorityField.setAttribute('required', '');
            }
            break;
        case 'dependency':
            const dependentPartyField = document.getElementById('dependent-party');
            if (dependentPartyField) {
                dependentPartyField.setAttribute('required', '');
            }
            break;
    }
}

// Handle form submission
async function handleFormSubmit(event) {
    event.preventDefault();
    
    const form = event.target;
    const submitBtn = document.getElementById('submit-btn');
    
    // Validate form
    if (!validateForm(form)) {
        return;
    }

    // Set loading state
    setButtonLoading(submitBtn, true);

    try {
        // Collect form data
        const formData = collectFormData(form);
        
        // Submit via fetch API
        const response = await fetch('/Index?handler=SubmitRaidItem', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify(formData)
        });

        const result = await response.json();

        if (result.success) {
            showSuccessMessage(result.message);
            closeRaidModal();
            
            // Refresh the page to show the new item
            setTimeout(() => {
                window.location.reload();
            }, 1000);
        } else {
            showErrorMessage(result.message);
        }
    } catch (error) {
        console.error('Form submission error:', error);
        showErrorMessage('An error occurred while submitting the form. Please try again.');
    } finally {
        setButtonLoading(submitBtn, false);
    }
}

// Collect form data
function collectFormData(form) {
    const formData = new FormData(form);
    const data = {};
    
    for (let [key, value] of formData.entries()) {
        data[key] = value;
    }

    // Convert date string to proper format
    if (data.DateRaised) {
        data.DateRaised = new Date(data.DateRaised).toISOString();
    }

    if (data.ExpectedDeliveryDate) {
        data.ExpectedDeliveryDate = new Date(data.ExpectedDeliveryDate).toISOString();
    }

    return data;
}

// Form validation
function validateForm(form) {
    const requiredFields = form.querySelectorAll('[required]');
    let isValid = true;
    
    clearFormErrors();

    requiredFields.forEach(field => {
        if (!field.value || field.value.trim() === '') {
            showFieldError(field, 'This field is required');
            isValid = false;
        }
    });

    // Additional validation
    const title = document.getElementById('title');
    if (title && title.value && title.value.length > 200) {
        showFieldError(title, 'Title must be 200 characters or less');
        isValid = false;
    }

    if (!isValid) {
        showErrorMessage('Please correct the errors below and try again.');
    }

    return isValid;
}

// Show field error
function showFieldError(field, message) {
    field.classList.add('error');
    
    // Add error message if not already present
    let errorDiv = field.parentNode.querySelector('.field-error');
    if (!errorDiv) {
        errorDiv = document.createElement('div');
        errorDiv.className = 'field-error';
        errorDiv.style.color = '#d13438';
        errorDiv.style.fontSize = '12px';
        errorDiv.style.marginTop = '4px';
        field.parentNode.appendChild(errorDiv);
    }
    errorDiv.textContent = message;
}

// Clear form errors
function clearFormErrors() {
    const errorFields = document.querySelectorAll('.error');
    errorFields.forEach(field => {
        field.classList.remove('error');
    });

    const errorMessages = document.querySelectorAll('.field-error');
    errorMessages.forEach(msg => {
        msg.remove();
    });

    // Clear general error message
    const generalError = document.querySelector('.error-message');
    if (generalError) {
        generalError.remove();
    }
}

// Add loading states to buttons
function setButtonLoading(button, isLoading) {
    if (isLoading) {
        button.setAttribute('disabled', '');
        button.innerHTML = '<fluent-progress-ring size="16"></fluent-progress-ring> Submitting...';
    } else {
        button.removeAttribute('disabled');
        button.innerHTML = `
            <svg slot="start" width="16" height="16" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd"/>
            </svg>
            Submit RAID Item
        `;
    }
}

// Show success message
function showSuccessMessage(message) {
    const mainContent = document.querySelector('.main-content');
    if (mainContent) {
        const successDiv = document.createElement('div');
        successDiv.className = 'success-message';
        successDiv.textContent = message;
        mainContent.insertBefore(successDiv, mainContent.firstChild);

        // Auto-remove after 5 seconds
        setTimeout(() => {
            successDiv.remove();
        }, 5000);
    }
}

// Show error message
function showErrorMessage(message) {
    const mainContent = document.querySelector('.main-content');
    if (mainContent) {
        // Remove existing error message
        const existingError = mainContent.querySelector('.error-message');
        if (existingError) {
            existingError.remove();
        }

        const errorDiv = document.createElement('div');
        errorDiv.className = 'error-message';
        errorDiv.textContent = message;
        mainContent.insertBefore(errorDiv, mainContent.firstChild);

        // Auto-remove after 5 seconds
        setTimeout(() => {
            errorDiv.remove();
        }, 5000);
    }
}

// Legacy function for backwards compatibility
function toggleTypeFields(selectedType) {
    handleRaidTypeChange(selectedType);
}

// Global functions for easy access
window.openRaidModal = openRaidModal;
window.closeRaidModal = closeRaidModal;
window.toggleTypeFields = toggleTypeFields;
