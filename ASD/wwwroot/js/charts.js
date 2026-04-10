// Chart.js initialization functions
console.log('[CHARTS] Charts.js loaded');

let attendanceChartInstance = null;
let departmentChartInstance = null;
let statusChartInstance = null;
let dailyLogsChartInstance = null;

function initAttendanceChart(labels, presentData, lateData, absentData) {
    try {
        console.log('[CHARTS] initAttendanceChart called', { labels, presentData, lateData, absentData });
        const ctx = document.getElementById('attendanceChart');
        if (!ctx) {
            console.error('[CHARTS] attendanceChart canvas not found');
            return;
        }

        if (attendanceChartInstance) {
            attendanceChartInstance.destroy();
        }

        attendanceChartInstance = new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Present',
                        data: presentData,
                        borderColor: '#10b981',
                        backgroundColor: 'rgba(16, 185, 129, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4,
                        pointRadius: 6,
                        pointHoverRadius: 8,
                        pointBackgroundColor: '#10b981',
                        pointBorderColor: '#fff',
                        pointBorderWidth: 2
                    },
                    {
                        label: 'Late',
                        data: lateData,
                        borderColor: '#f59e0b',
                        backgroundColor: 'rgba(245, 158, 11, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4,
                        pointRadius: 6,
                        pointHoverRadius: 8,
                        pointBackgroundColor: '#f59e0b',
                        pointBorderColor: '#fff',
                        pointBorderWidth: 2
                    },
                    {
                        label: 'Absent',
                        data: absentData,
                        borderColor: '#ef4444',
                        backgroundColor: 'rgba(239, 68, 68, 0.1)',
                        borderWidth: 3,
                        fill: true,
                        tension: 0.4,
                        pointRadius: 6,
                        pointHoverRadius: 8,
                        pointBackgroundColor: '#ef4444',
                        pointBorderColor: '#fff',
                        pointBorderWidth: 2
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: {
                    mode: 'index',
                    intersect: false
                },
                plugins: {
                    legend: {
                        display: true,
                        position: 'top',
                        labels: {
                            usePointStyle: true,
                            padding: 20,
                            font: {
                                size: 13,
                                weight: 'bold'
                            },
                            color: '#ffffff'
                        }
                    },
                    tooltip: {
                        backgroundColor: 'rgba(0, 0, 0, 0.8)',
                        titleColor: '#ffffff',
                        bodyColor: '#ffffff',
                        borderColor: '#10b981',
                        borderWidth: 1,
                        padding: 12,
                        displayColors: true,
                        callbacks: {
                            label: function(context) {
                                let label = context.dataset.label || '';
                                if (label) {
                                    label += ': ';
                                }
                                label += context.parsed.y + ' employees';
                                return label;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: {
                            display: false
                        },
                        ticks: { 
                            display: true,
                            color: '#a0a9c9',
                            font: { size: 11 },
                            stepSize: 5,
                            precision: 0,
                            callback: function(value) {
                                return Math.floor(value);
                            }
                        },
                        grid: { 
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        }
                    },
                    x: {
                        title: {
                            display: false
                        },
                        ticks: { 
                            display: false
                        },
                        grid: { 
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        }
                    }
                }
            }
        });
        console.log('[CHARTS] Attendance chart initialized successfully');
    } catch (error) {
        console.error('[CHARTS] Error initializing attendance chart:', error);
    }
}

function initDepartmentChart(labels, data) {
    const ctx = document.getElementById('departmentChart');
    if (!ctx) return;

    if (departmentChartInstance) {
        departmentChartInstance.destroy();
    }

    const colors = ['#007bff', '#28a745', '#ffc107', '#dc3545', '#17a2b8'];

    departmentChartInstance = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [
                {
                    data: data,
                    backgroundColor: colors,
                    borderColor: '#fff',
                    borderWidth: 3
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: true,
                    position: 'bottom',
                    labels: {
                        usePointStyle: true,
                        padding: 20,
                        font: {
                            size: 12
                        }
                    }
                }
            }
        }
    });
}

function initDepartmentColumnChart(labels, presentData, lateData) {
    const ctx = document.getElementById('departmentChart');
    if (!ctx) {
        console.error('[CHART] Department chart canvas not found');
        return;
    }

    console.log('[CHART] Initializing department chart with data:', { labels, presentData, lateData });

    if (departmentChartInstance) {
        departmentChartInstance.destroy();
    }

    // Ensure data is valid
    if (!labels || !presentData || !lateData) {
        console.error('[CHART] Missing chart data', { labels, presentData, lateData });
        return;
    }

    // Calculate totals and percentages for each department
    const totals = presentData.map((p, i) => p + lateData[i]);
    const presentPercentages = presentData.map((p, i) => totals[i] > 0 ? ((p / totals[i]) * 100).toFixed(1) : 0);
    const latePercentages = lateData.map((l, i) => totals[i] > 0 ? ((l / totals[i]) * 100).toFixed(1) : 0);

    departmentChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [
                {
                    label: 'Present',
                    data: presentData,
                    backgroundColor: '#6ee7b7',
                    borderColor: '#6ee7b7',
                    borderWidth: 2,
                    borderRadius: 6,
                    barThickness: 'flex',
                    maxBarThickness: 40
                },
                {
                    label: 'Late',
                    data: lateData,
                    backgroundColor: '#fca5a5',
                    borderColor: '#fca5a5',
                    borderWidth: 2,
                    borderRadius: 6,
                    barThickness: 'flex',
                    maxBarThickness: 40
                }
            ]
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: true,
                    position: 'top',
                    labels: {
                        padding: 15,
                        font: {
                            size: 13,
                            weight: 600
                        },
                        color: '#ffffff',
                        usePointStyle: true,
                        pointStyle: 'rect'
                    }
                },
                tooltip: {
                    enabled: true,
                    backgroundColor: 'rgba(0, 0, 0, 0.8)',
                    titleColor: '#ffffff',
                    bodyColor: '#ffffff',
                    borderColor: 'rgba(255, 255, 255, 0.2)',
                    borderWidth: 1,
                    padding: 12,
                    displayColors: true,
                    callbacks: {
                        afterLabel: function(context) {
                            const datasetIndex = context.datasetIndex;
                            const dataIndex = context.dataIndex;
                            const total = presentData[dataIndex] + lateData[dataIndex];
                            const value = context.parsed.x;
                            const percentage = total > 0 ? ((value / total) * 100).toFixed(1) : 0;
                            return `Percentage: ${percentage}%`;
                        },
                        footer: function(context) {
                            if (context.length > 0) {
                                const dataIndex = context[0].dataIndex;
                                const total = presentData[dataIndex] + lateData[dataIndex];
                                return `Total: ${total}`;
                            }
                        }
                    }
                }
            },
            scales: {
                x: {
                    stacked: false,
                    grid: {
                        color: 'rgba(255, 255, 255, 0.1)',
                        drawBorder: false
                    },
                    ticks: {
                        display: true,
                        color: '#a0a9c9',
                        font: { size: 11 },
                        stepSize: 5,
                        precision: 0,
                        callback: function(value) {
                            return Math.floor(value);
                        }
                    },
                    title: {
                        display: false
                    }
                },
                y: {
                    stacked: false,
                    grid: {
                        display: false,
                        drawBorder: false
                    },
                    ticks: {
                        color: '#ffffff',
                        font: {
                            size: 12,
                            weight: 600
                        }
                    },
                    title: {
                        display: true,
                        text: 'Departments',
                        color: '#ffffff',
                        font: {
                            size: 12,
                            weight: 600
                        }
                    }
                }
            }
        }
    });
}

function initStatusChart(labels, data) {
    try {
        console.log('[CHARTS] initStatusChart called', { labels, data });
        const ctx = document.getElementById('statusChart');
        if (!ctx) {
            console.error('[CHARTS] statusChart canvas not found');
            return;
        }

        if (statusChartInstance) {
            statusChartInstance.destroy();
        }

        const colors = ['#28a745', '#ffc107', '#dc3545', '#17a2b8'];

        statusChartInstance = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Count',
                        data: data,
                        backgroundColor: colors,
                        borderColor: colors,
                        borderWidth: 1,
                        borderRadius: 5
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                indexAxis: 'y',
                plugins: {
                    legend: {
                        display: false
                    }
                },
                scales: {
                    x: {
                        beginAtZero: true,
                        grid: {
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        },
                        ticks: {
                            display: true,
                            color: '#a0a9c9',
                            font: { size: 11 },
                            stepSize: 5
                        }
                    },
                    y: {
                        grid: {
                            display: false,
                            drawBorder: false
                        },
                        ticks: {
                            display: true,
                            color: '#a0a9c9',
                            font: { size: 11 }
                        }
                    }
                }
            }
        });
        console.log('[CHARTS] Status chart initialized successfully');
    } catch (error) {
        console.error('[CHARTS] Error initializing status chart:', error);
    }
}

function initDepartmentBarChart(labels, presentData, lateData) {
    try {
        console.log('[CHARTS] initDepartmentBarChart called', { labels, presentData, lateData });
        const ctx = document.getElementById('departmentBarChart');
        if (!ctx) {
            console.error('[CHARTS] departmentBarChart canvas not found');
            return;
        }

        if (departmentChartInstance) {
            departmentChartInstance.destroy();
        }

        // Ensure data is valid
        if (!labels || !presentData || !lateData) {
            console.error('[CHARTS] Missing chart data', { labels, presentData, lateData });
            return;
        }

        departmentChartInstance = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Present',
                        data: presentData,
                        backgroundColor: '#6ee7b7',
                        borderColor: '#10b981',
                        borderWidth: 2,
                        borderRadius: 6,
                        barThickness: 'flex',
                        maxBarThickness: 50
                    },
                    {
                        label: 'Late',
                        data: lateData,
                        backgroundColor: '#fca5a5',
                        borderColor: '#ef4444',
                        borderWidth: 2,
                        borderRadius: 6,
                        barThickness: 'flex',
                        maxBarThickness: 50
                    }
                ]
            },
            options: {
                indexAxis: 'x',
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: true,
                        position: 'top',
                        labels: {
                            padding: 15,
                            font: {
                                size: 13,
                                weight: 600
                            },
                            color: '#ffffff',
                            usePointStyle: true,
                            pointStyle: 'rect'
                        }
                    },
                    tooltip: {
                        enabled: true,
                        backgroundColor: 'rgba(0, 0, 0, 0.8)',
                        titleColor: '#ffffff',
                        bodyColor: '#ffffff',
                        borderColor: 'rgba(255, 255, 255, 0.2)',
                        borderWidth: 1,
                        padding: 12,
                        displayColors: true,
                        callbacks: {
                            label: function(context) {
                                let label = context.dataset.label || '';
                                if (label) {
                                    label += ': ';
                                }
                                label += context.parsed.y + ' employees';
                                return label;
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        stacked: false,
                        grid: {
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        },
                        ticks: {
                            color: '#a0a9c9',
                            font: {
                                size: 11,
                                weight: 600
                            },
                            stepSize: 5,
                            precision: 0,
                            callback: function(value) {
                                return Math.floor(value);
                            }
                        },
                        title: {
                            display: false
                        }
                    },
                    x: {
                        stacked: false,
                        grid: {
                            display: false,
                            drawBorder: false
                        },
                        ticks: {
                            color: '#ffffff',
                            font: {
                                size: 12,
                                weight: 600
                            }
                        },
                        title: {
                            display: false
                        }
                    }
                }
            }
        });
        console.log('[CHARTS] Department bar chart initialized successfully');
    } catch (error) {
        console.error('[CHARTS] Error initializing department bar chart:', error);
    }
}

function initDailyLogsChart(totalRecords, presentCount, lateCount, absentCount) {
    try {
        console.log('[CHARTS] initDailyLogsChart called', { totalRecords, presentCount, lateCount, absentCount });
        const ctx = document.getElementById('dailyLogsChart');
        if (!ctx) {
            console.error('[CHARTS] dailyLogsChart canvas not found');
            return;
        }

        if (dailyLogsChartInstance) {
            dailyLogsChartInstance.destroy();
        }

        dailyLogsChartInstance = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Present', 'Late', 'Absent'],
                datasets: [
                    {
                        label: 'Record Count',
                        data: [presentCount, lateCount, absentCount],
                        backgroundColor: ['#6ee7b7', '#fcd34d', '#fca5a5'],
                        borderColor: ['#10b981', '#f59e0b', '#ef4444'],
                        borderWidth: 2,
                        borderRadius: 8
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: true,
                        labels: {
                            color: '#a0a9c9',
                            font: { size: 12 }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        title: {
                            display: false
                        },
                        ticks: { 
                            display: true,
                            color: '#a0a9c9',
                            font: { size: 12 }
                        },
                        grid: { 
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        }
                    },
                    x: {
                        title: {
                            display: false
                        },
                        ticks: { 
                            display: true,
                            color: '#a0a9c9',
                            font: { size: 12 }
                        },
                        grid: { 
                            color: 'rgba(255, 255, 255, 0.1)',
                            drawBorder: false
                        }
                    }
                }
            }
        });
        console.log('[CHARTS] Daily logs chart initialized successfully');
    } catch (error) {
        console.error('[CHARTS] Error initializing daily logs chart:', error);
    }
}
