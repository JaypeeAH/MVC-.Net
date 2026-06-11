// Gantt Chart Implementation
class SimpleGanttChart {
    constructor(containerId, data, view = 'monthly') {
this.container = document.getElementById(containerId);
    
        // ? CHECK if container exists BEFORE using it
        if (!this.container) {
    console.error(`? Gantt chart container '${containerId}' not found in DOM!`);
            throw new Error(`Container element with ID '${containerId}' not found. Cannot render gantt chart.`);
        }
        
        console.log(`? Container '${containerId}' found successfully`);
      this.data = data;
        this.view = view;
        this.render();
    }

    render() {
   // ? DOUBLE-CHECK container before using
        if (!this.container) {
 console.error('? Cannot render: container is null');
      return;
        }
 
        if (!this.data || this.data.length === 0) {
 this.container.innerHTML = '<div class="text-center py-5 text-muted">No projects to display</div>';
 return;
        }

     const { startDate, endDate, timeUnits } = this.calculateTimeline();
 
     let html = '<div class="gantt-chart-container" style="overflow-x: auto;">';
      html += '<table class="table table-bordered gantt-table">';
  
    // Header with month row for daily and weekly views
      html += '<thead>';
  
        // Add month header row for daily and weekly views
        if (this.view === 'daily' || this.view === 'weekly') {
            html += '<tr>';
    html += '<th style="min-width: 200px; position: sticky; left: 0; background: white; z-index: 2; border-bottom: 2px solid #dee2e6;"></th>';
            
       let currentMonth = null;
 let monthColspan = 0;
            const monthGroups = [];
   
     timeUnits.forEach((unit, index) => {
                const unitMonth = new Date(unit.start).toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
    
     if (unitMonth !== currentMonth) {
       if (currentMonth !== null) {
               monthGroups.push({ month: currentMonth, colspan: monthColspan });
       }
          currentMonth = unitMonth;
      monthColspan = 1;
     } else {
      monthColspan++;
     }
            
  // Handle last month group
       if (index === timeUnits.length - 1) {
                monthGroups.push({ month: currentMonth, colspan: monthColspan });
          }
   });
            
            // Render month headers
     monthGroups.forEach(group => {
     html += `<th colspan="${group.colspan}" style="text-align: center; background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%); font-weight: 700; color: #495057; border-bottom: 2px solid #dee2e6; padding: 12px 8px;">${group.month}</th>`;
            });
    
            html += '</tr>';
        }
        
      // Day/Week/Month header row
 html += '<tr>';
   html += '<th style="min-width: 200px; position: sticky; left: 0; background: white; z-index: 2;">Project</th>';
   timeUnits.forEach(unit => {
     const headerStyle = this.view === 'daily' || this.view === 'weekly' 
     ? 'background: #f8f9fa; font-weight: 600; color: #6c757d; padding: 8px 4px;'
      : '';
            html += `<th style="min-width: ${this.view === 'daily' ? '60px' : '80px'}; text-align: center; ${headerStyle}">${unit.label}</th>`;
      });
     html += '</tr>';
     html += '</thead>';
     
        // Body
  html += '<tbody>';
   this.data.forEach(project => {
 html += '<tr>';
      html += `<td style="position: sticky; left: 0; background: white; z-index: 1;">
       <div class="fw-bold">${project.name}</div>
        <div class="small text-muted">${project.status}</div>
      </td>`;
       
 // Calculate project bar position
 const projectStart = new Date(project.startDate);
          const projectEnd = new Date(project.endDate);

    timeUnits.forEach((unit, index) => {
 const unitStart = unit.start;
 const unitEnd = unit.end;
   
      // Check if project overlaps with this time unit
   const overlaps = projectStart <= unitEnd && projectEnd >= unitStart;
   
                if (overlaps && index === this.findStartColumn(projectStart, timeUnits)) {
      // Calculate colspan
         const colspan = this.calculateColspan(projectStart, projectEnd, timeUnits, index);
   const colorClass = project.status === 'On Track' ? 'success' : 
            project.status === 'At Risk' ? 'warning' : 'danger';
   
     html += `<td colspan="${colspan}" style="padding: 0;">
         <div class="gantt-bar bg-${colorClass}" style="height: 30px; margin: 5px 2px; border-radius: 4px; position: relative;">
<span style="position: absolute; left: 5px; top: 50%; transform: translateY(-50%); color: white; font-size: 0.75rem; font-weight: 600;">
    ${this.calculateDuration(projectStart, projectEnd)} days
        </span>
    </div>
      </td>`;
     
  // Skip the columns that are covered by colspan
      for (let i = 1; i < colspan; i++) {
  timeUnits[index + i].skip = true;
  }
      } else if (!unit.skip && !overlaps) {
  html += '<td></td>';
           }
  
         unit.skip = false; // Reset for next row
   });
     
html += '</tr>';
  });
      html += '</tbody>';
        html += '</table>';
        html += '</div>';
    
     this.container.innerHTML = html;
    }

    calculateTimeline() {
        let minDate = new Date();
    let maxDate = new Date();
   
this.data.forEach(project => {
    const start = new Date(project.startDate);
        const end = new Date(project.endDate);
  if (start < minDate) minDate = start;
if (end > maxDate) maxDate = end;
        });
   
        // Add some padding
      minDate.setDate(minDate.getDate() - 7);
   maxDate.setDate(maxDate.getDate() + 7);
        
        const timeUnits = [];
        
        if (this.view === 'daily') {
       let current = new Date(minDate);
            while (current <= maxDate) {
  const next = new Date(current);
        next.setDate(next.getDate() + 1);
        timeUnits.push({
  label: current.getDate(),
         start: new Date(current),
        end: next
           });
       current = next;
  }
   } else if (this.view === 'weekly') {
   let current = new Date(minDate);
         current.setDate(current.getDate() - current.getDay()); // Start of week
            
    while (current <= maxDate) {
                const next = new Date(current);
         next.setDate(next.getDate() + 7);
           const weekNum = this.getWeekNumber(current);
                timeUnits.push({
           label: `W${weekNum}`,
         start: new Date(current),
         end: next
       });
       current = next;
}
 } else { // monthly
  let current = new Date(minDate);
       current.setDate(1); // Start of month
  
    while (current <= maxDate) {
     const next = new Date(current);
  next.setMonth(next.getMonth() + 1);
           timeUnits.push({
             label: current.toLocaleDateString('en-US', { month: 'short', year: '2-digit' }),
           start: new Date(current),
              end: next
  });
            current = next;
            }
      }
        
 return { startDate: minDate, endDate: maxDate, timeUnits };
    }

    findStartColumn(projectStart, timeUnits) {
        for (let i = 0; i < timeUnits.length; i++) {
if (projectStart >= timeUnits[i].start && projectStart < timeUnits[i].end) {
      return i;
         }
        }
        return 0;
    }

    calculateColspan(projectStart, projectEnd, timeUnits, startIndex) {
    let colspan = 0;
        for (let i = startIndex; i < timeUnits.length; i++) {
            if (projectEnd >= timeUnits[i].start) {
        colspan++;
     } else {
     break;
      }
        }
        return Math.max(1, colspan);
    }

    calculateDuration(start, end) {
        const diffTime = Math.abs(end - start);
   const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
        return diffDays;
    }

    getWeekNumber(date) {
     const d = new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()));
        const dayNum = d.getUTCDay() || 7;
        d.setUTCDate(d.getUTCDate() + 4 - dayNum);
        const yearStart = new Date(Date.UTC(d.getUTCFullYear(), 0, 1));
      return Math.ceil((((d - yearStart) / 86400000) + 1) / 7);
    }

    updateView(newView) {
        // ? CHECK container before updating
        if (!this.container) {
            console.error('? Cannot update view: container is null');
        return;
     }
  this.view = newView;
        this.render();
    }
}

// Initialize gantt chart - with flexible container ID detection
function initializeGanttChart(projects, viewType = 'monthly') {
    const ganttData = projects.map(p => ({
        name: p.name,
        startDate: p.startDate,
        endDate: p.endDate,
        status: p.status
    }));
    
    // Try to find the container - could be 'ganttContainer' or 'projectGanttChart'
    let containerId = 'ganttContainer';
    if (!document.getElementById(containerId)) {
        containerId = 'projectGanttChart';
    }
    
    console.log(`?? Initializing gantt chart with container: ${containerId}`);
    return new SimpleGanttChart(containerId, ganttData, viewType);
}

// Export for use in Razor views
window.SimpleGanttChart = SimpleGanttChart;
window.initializeGanttChart = initializeGanttChart;
