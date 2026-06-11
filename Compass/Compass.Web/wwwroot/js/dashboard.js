// Dashboard JavaScript

// Initialize Chart
document.addEventListener('DOMContentLoaded', function() {
    initializeTrendsChart();
    animateMetrics();
});

function initializeTrendsChart() {
    const ctx = document.getElementById('trendsChart');
    if (!ctx) return;

    // Sample data - Replace with actual API call
    const last7Days = [];
    for (let i = 6; i >= 0; i--) {
        const date = new Date();
        date.setDate(date.getDate() - i);
        last7Days.push(date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' }));
    }

    // TODO: Fetch actual data from API
    const sampleData = [85, 78, 92, 88, 95, 82, 90];

    new Chart(ctx, {
        type: 'line',
        data: {
            labels: last7Days,
            datasets: [{
                label: 'Completion Rate (%)',
                data: sampleData,
                borderColor: getComputedStyle(document.documentElement).getPropertyValue('--cardinal-red').trim(),
                backgroundColor: 'rgba(234, 32, 53, 0.1)',
                borderWidth: 3,
                fill: true,
                tension: 0.4,
                pointRadius: 5,
                pointHoverRadius: 7,
                pointBackgroundColor: '#ffffff',
                pointBorderColor: getComputedStyle(document.documentElement).getPropertyValue('--cardinal-red').trim(),
                pointBorderWidth: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: true,
            plugins: {
                legend: {
                    display: false
                },
                tooltip: {
                    backgroundColor: '#ffffff',
                    titleColor: '#404041',
                    bodyColor: '#404041',
                    borderColor: '#ea2035',
                    borderWidth: 1,
                    padding: 12,
                    displayColors: false,
                    callbacks: {
                        label: function(context) {
                            return 'Completion: ' + context.parsed.y + '%';
                        }
                    }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    max: 100,
                    ticks: {
                        callback: function(value) {
                            return value + '%';
                        }
                    },
                    grid: {
                        color: '#e6e6ef',
                        drawBorder: false
                    }
                },
                x: {
                    grid: {
                        display: false
                    }
                }
            },
            interaction: {
                intersect: false,
                mode: 'index'
            }
        }
    });
}

function animateMetrics() {
    const metricValues = document.querySelectorAll('.metric-value');
    
    metricValues.forEach(element => {
        const target = parseFloat(element.textContent.replace(/[^0-9.]/g, ''));
        const isPercentage = element.textContent.includes('%');
        const duration = 1000;
        const steps = 60;
        const increment = target / steps;
        let current = 0;
        
        const timer = setInterval(() => {
            current += increment;
            if (current >= target) {
                current = target;
                clearInterval(timer);
            }
            
            if (isPercentage) {
                element.textContent = current.toFixed(1) + '%';
            } else {
                element.textContent = Math.round(current);
            }
        }, duration / steps);
    });
}

// Auto-refresh dashboard every 30 seconds
let autoRefreshInterval = setInterval(() => {
    location.reload();
}, 30000);

// Clear interval when user leaves page
window.addEventListener('beforeunload', () => {
    clearInterval(autoRefreshInterval);
});

// Fetch and display real trend data
async function loadTrendData() {
    try {
        const response = await fetch('/api/analytics/trends?days=7');
        if (response.ok) {
            const data = await response.json();
            updateTrendsChart(data);
        }
    } catch (error) {
        console.error('Error loading trend data:', error);
    }
}

function updateTrendsChart(data) {
    // Update chart with real data
    // Implementation depends on your API response structure
}
