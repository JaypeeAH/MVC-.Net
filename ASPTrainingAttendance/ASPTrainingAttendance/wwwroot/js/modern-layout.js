// Modern Layout JavaScript
document.addEventListener('DOMContentLoaded', function() {
    console.log('Modern Layout JS Loaded');
    
    // Initialize Bootstrap tooltips
    initializeTooltips();

    // Initialize dropdown menus
    initializeDropdowns();

    // Sidebar toggle for collapse/expand
    initializeSidebarToggle();

    // Auto-dismiss alerts
    initializeAlerts();

    // Active nav item based on current URL
    setActiveNavItem();
});

// Initialize sidebar toggle
function initializeSidebarToggle() {
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebar = document.querySelector('.modern-sidebar');
    const mainContent = document.querySelector('.modern-main');
    
    if (!sidebarToggle) {
        console.error('Sidebar toggle button not found');
        return;
    }
    
    if (!sidebar) {
     console.error('Sidebar not found');
        return;
    }
    
    if (!mainContent) {
     console.error('Main content not found');
    return;
    }
    
    console.log('Sidebar toggle initialized');
    
    sidebarToggle.addEventListener('click', function(e) {
        e.preventDefault();
        console.log('Sidebar toggle clicked');
        
      // For mobile - slide in/out
      if (window.innerWidth <= 768) {
   sidebar.classList.toggle('active');
          console.log('Mobile: Toggled active class');
        } else {
 // For desktop - collapse/expand
        sidebar.classList.toggle('collapsed');
   mainContent.classList.toggle('expanded');
            
    // Save state to localStorage
      const isCollapsed = sidebar.classList.contains('collapsed');
     localStorage.setItem('sidebarCollapsed', isCollapsed);
   console.log('Desktop: Collapsed =', isCollapsed);
        }
    });

    // Restore sidebar state from localStorage on page load
    const savedState = localStorage.getItem('sidebarCollapsed');
    if (savedState === 'true' && window.innerWidth > 768) {
        sidebar.classList.add('collapsed');
     mainContent.classList.add('expanded');
        console.log('Restored collapsed state from localStorage');
    }

    // Handle window resize
    window.addEventListener('resize', function() {
        if (window.innerWidth > 768) {
    // Restore saved state for desktop
            const savedState = localStorage.getItem('sidebarCollapsed');
            if (savedState === 'true') {
     sidebar.classList.add('collapsed');
    mainContent.classList.add('expanded');
            } else {
    sidebar.classList.remove('collapsed');
    mainContent.classList.remove('expanded');
       }
   sidebar.classList.remove('active');
        } else {
        // Mobile - remove desktop collapse classes
            sidebar.classList.remove('collapsed');
mainContent.classList.remove('expanded');
        }
    });
}

// Initialize dropdown menus
function initializeDropdowns() {
    const dropdownTriggers = document.querySelectorAll('.nav-item-dropdown');
    const sidebar = document.querySelector('.modern-sidebar');
    
    console.log('Found', dropdownTriggers.length, 'dropdown triggers');
    
    if (!sidebar) {
     console.error('Sidebar not found for dropdowns');
    return;
    }
    
    dropdownTriggers.forEach((trigger, index) => {
        const dropdownId = trigger.getAttribute('data-dropdown');
        console.log('Processing dropdown trigger', index, 'with ID:', dropdownId);
        
if (!dropdownId) {
            console.error('Dropdown trigger missing data-dropdown attribute');
            return;
        }
 
        const dropdown = document.getElementById(dropdownId + '-dropdown');
        
   if (!dropdown) {
       console.error('Dropdown not found for ID:', dropdownId + '-dropdown');
    return;
        }
      
  console.log('Dropdown found:', dropdownId);
  
        // Click handler for dropdown toggle
        trigger.addEventListener('click', function(e) {
e.preventDefault();
    e.stopPropagation();
    
         console.log('Dropdown clicked:', dropdownId);
            
            // For non-collapsed sidebar, toggle dropdown
   if (!sidebar.classList.contains('collapsed')) {
      const isOpen = dropdown.classList.contains('show');
                
       // Close all other dropdowns
          document.querySelectorAll('.nav-dropdown').forEach(d => {
   d.classList.remove('show');
   });
    document.querySelectorAll('.nav-item-dropdown').forEach(t => {
             t.classList.remove('open');
          });
                
        // Toggle current dropdown
        if (!isOpen) {
  dropdown.classList.add('show');
        trigger.classList.add('open');
          console.log('Opened dropdown:', dropdownId);
            } else {
         console.log('Closed dropdown:', dropdownId);
}
            }
        });
    });

  // For collapsed sidebar, show dropdown on hover
    const navItemGroups = document.querySelectorAll('.nav-item-group');
    
    navItemGroups.forEach(group => {
        const trigger = group.querySelector('.nav-item-dropdown');
   const dropdown = group.querySelector('.nav-dropdown');
     
        if (trigger && dropdown) {
            group.addEventListener('mouseenter', function() {
           if (sidebar.classList.contains('collapsed')) {
         dropdown.classList.add('show');
        }
      });
         
         group.addEventListener('mouseleave', function() {
    if (sidebar.classList.contains('collapsed')) {
          dropdown.classList.remove('show');
                }
    });
        }
    });
}

// Initialize Bootstrap tooltips
function initializeTooltips() {
    if (typeof bootstrap !== 'undefined') {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl, {
        trigger: 'hover',
     delay: { show: 300, hide: 100 }
            });
    });
        console.log('Initialized', tooltipTriggerList.length, 'tooltips');
    } else {
      console.warn('Bootstrap is not loaded, tooltips will not work');
    }
}

// Initialize alerts
function initializeAlerts() {
    const alerts = document.querySelectorAll('.modern-alert');
    alerts.forEach(alert => {
        setTimeout(() => {
  alert.style.animation = 'slideUp 0.3s ease';
            setTimeout(() => {
 alert.remove();
   }, 300);
   }, 5000);
    });
}

// Set active navigation item
function setActiveNavItem() {
    const currentPath = window.location.pathname.toLowerCase();
    const navItems = document.querySelectorAll('.nav-item, .nav-dropdown-item');
    
    console.log('Setting active nav item for path:', currentPath);
    
    navItems.forEach(item => {
   const href = item.getAttribute('href');
   if (href) {
  const itemPath = href.toLowerCase();
  // Remove active class first
          item.classList.remove('active');
         
      // Check if current path matches the link
if (currentPath.includes('/maintenance/departments') && itemPath.includes('/maintenance/departments')) {
          item.classList.add('active');
   
  // Open parent dropdown if it's a dropdown item
          if (item.classList.contains('nav-dropdown-item')) {
           const dropdown = item.closest('.nav-dropdown');
          const trigger = item.closest('.nav-item-group')?.querySelector('.nav-item-dropdown');
         if (dropdown && trigger) {
           dropdown.classList.add('show');
     trigger.classList.add('open');
  console.log('Opened parent dropdown for active item');
          }
       }
   } else if (currentPath.includes('/users') && itemPath.includes('/users')) {
           item.classList.add('active');
        } else if (currentPath.includes('/attendance') && itemPath.includes('/attendance')) {
                item.classList.add('active');
    } else if ((currentPath === '/' || currentPath.includes('/home')) && itemPath.includes('/home')) {
                item.classList.add('active');
}
  }
    });
}

// Animation for slide up
const style = document.createElement('style');
style.textContent = `
    @keyframes slideUp {
        from {
   opacity: 1;
     transform: translateY(0);
     }
        to {
            opacity: 0;
   transform: translateY(-10px);
        }
    }
`;
document.head.appendChild(style);
