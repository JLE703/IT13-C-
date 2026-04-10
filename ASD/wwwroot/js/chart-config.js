// Professional Chart Configuration
const chartDefaults = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
        legend: {
            display: true,
            position: 'bottom',
            labels: {
                color: '#b0b8d4',
                font: {
                    size: 12,
                    weight: '500',
                    family: "-apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif"
                },
                padding: 15,
                usePointStyle: true,
                pointStyle: 'circle'
            }
        },
        tooltip: {
            backgroundColor: 'rgba(15, 20, 25, 0.9)',
            titleColor: '#ffffff',
            bodyColor: '#b0b8d4',
            borderColor: 'rgba(139, 92, 246, 0.3)',
            borderWidth: 1,
            padding: 12,
            displayColors: true,
            callbacks: {
                labelColor: function(context) {
                    return {
                        borderColor: context.dataset.borderColor || '#8b5cf6',
                        backgroundColor: context.dataset.backgroundColor || 'rgba(139, 92, 246, 0.2)'
                    };
                }
            }
        }
    },
    scales: {
        x: {
            grid: {
                color: 'rgba(255, 255, 255, 0.05)',
                drawBorder: false
            },
            ticks: {
                color: '#8a92a8',
                font: {
                    size: 11,
                    family: "-apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif"
                }
            }
        },
        y: {
            grid: {
                color: 'rgba(255, 255, 255, 0.05)',
                drawBorder: false
            },
            ticks: {
                color: '#8a92a8',
                font: {
                    size: 11,
                    family: "-apple-system, BlinkMacSystemFont, 'Segoe UI', 'Roboto', sans-serif"
                }
            }
        }
    }
};

// Line Chart Configuration
const lineChartConfig = {
    ...chartDefaults,
    type: 'line',
    options: {
        ...chartDefaults.options,
        tension: 0.4,
        fill: true,
        interaction: {
            intersect: false,
            mode: 'index'
        }
    }
};

// Bar Chart Configuration
const barChartConfig = {
    ...chartDefaults,
    type: 'bar',
    options: {
        ...chartDefaults.options,
        barPercentage: 0.7,
        categoryPercentage: 0.8
    }
};

// Pie Chart Configuration
const pieChartConfig = {
    ...chartDefaults,
    type: 'doughnut',
    options: {
        ...chartDefaults.options,
        cutout: '65%'
    }
};

// Professional Colors
const chartColors = {
    purple: '#8b5cf6',
    blue: '#3b82f6',
    cyan: '#06b6d4',
    green: '#10b981',
    yellow: '#fbbf24',
    red: '#ef4444',
    pink: '#ec4899',
    indigo: '#6366f1'
};

// Gradient helper
function createGradient(ctx, color1, color2) {
    const gradient = ctx.createLinearGradient(0, 0, 0, 400);
    gradient.addColorStop(0, color1 + '40');
    gradient.addColorStop(1, color2 + '05');
    return gradient;
}

// Export for use in Blazor
window.chartConfig = {
    defaults: chartDefaults,
    lineChart: lineChartConfig,
    barChart: barChartConfig,
    pieChart: pieChartConfig,
    colors: chartColors,
    createGradient: createGradient
};
