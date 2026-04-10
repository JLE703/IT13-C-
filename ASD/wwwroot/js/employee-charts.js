// Employee Dashboard Charts Initialization
window.initializeEmployeeCharts = function(dayLabels, presentData, lateData, presentDays, lateDays, absentDays) {
    console.log('[CHARTS] Initializing employee charts');
    console.log('[CHARTS] Day Labels:', dayLabels);
    console.log('[CHARTS] Present Data:', presentData);
    console.log('[CHARTS] Late Data:', lateData);
    console.log('[CHARTS] Monthly Stats - Present:', presentDays, 'Late:', lateDays, 'Absent:', absentDays);
    
    // Check if Chart library is available
    if (typeof Chart === 'undefined') {
        console.error('[CHARTS] Chart.js library not loaded');
        return;
    }
    
    // Initialize Attendance Trend Chart
    try {
        const canvas1 = document.getElementById('attendanceTrendChart');
        if (canvas1) {
            console.log('[CHARTS] Initializing Attendance Trend Chart');
            const ctx1 = canvas1.getContext('2d');
            
            // Destroy existing chart if it exists
            if (window.attendanceTrendChartInstance) {
                window.attendanceTrendChartInstance.destroy();
            }
            
            window.attendanceTrendChartInstance = new Chart(ctx1, {
                type: 'line',
                data: {
                    labels: dayLabels,
                    datasets: [{
                        label: 'Present',
                        data: presentData,
                        borderColor: '#10b981',
                        backgroundColor: 'rgba(16, 185, 129, 0.1)',
                        borderWidth: 3,
                        tension: 0.4,
                        fill: true,
                        pointRadius: 6,
                        pointHoverRadius: 8,
                        pointBackgroundColor: '#10b981',
                        pointBorderColor: '#ffffff',
                        pointBorderWidth: 2
                    }, {
                        label: 'Late',
                        data: lateData,
                        borderColor: '#f59e0b',
                        backgroundColor: 'rgba(245, 158, 11, 0.1)',
                        borderWidth: 3,
                        tension: 0.4,
                        fill: true,
                        pointRadius: 6,
                        pointHoverRadius: 8,
                        pointBackgroundColor: '#f59e0b',
                        pointBorderColor: '#ffffff',
                        pointBorderWidth: 2
                    }]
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
                            labels: { 
                                color: '#ffffff',
                                font: { size: 13, weight: 'bold' },
                                padding: 20,
                                usePointStyle: true
                            },
                            position: 'top'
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
                                display: true,
                                text: 'Number of Employees',
                                color: '#ffffff',
                                font: { size: 13, weight: 'bold' }
                            },
                            ticks: { 
                                color: '#a0a9c9',
                                font: { size: 12 },
                                stepSize: 1,
                                display: false
                            },
                            grid: { 
                                color: 'rgba(255, 255, 255, 0.1)',
                                drawBorder: true,
                                borderColor: 'rgba(255, 255, 255, 0.2)'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Days of Week',
                                color: '#ffffff',
                                font: { size: 13, weight: 'bold' }
                            },
                            ticks: { 
                                color: '#a0a9c9',
                                font: { size: 12 }
                            },
                            grid: { 
                                color: 'rgba(255, 255, 255, 0.1)',
                                drawBorder: true,
                                borderColor: 'rgba(255, 255, 255, 0.2)'
                            }
                        }
                    }
                }
            });
            console.log('[CHARTS] Attendance Trend Chart initialized successfully');
        } else {
            console.error('[CHARTS] Canvas element not found: attendanceTrendChart');
        }
    } catch (e) {
        console.error('[CHARTS] Error initializing Attendance Trend Chart:', e);
    }
    
    // Initialize Monthly Statistics Chart
    try {
        const canvas2 = document.getElementById('monthlyStatsChart');
        if (canvas2) {
            console.log('[CHARTS] Initializing Monthly Stats Chart');
            console.log('[CHARTS] Monthly data - Present:', presentDays, 'Late:', lateDays, 'Absent:', absentDays);
            
            const ctx2 = canvas2.getContext('2d');
            
            // Destroy existing chart if it exists
            if (window.monthlyStatsChartInstance) {
                window.monthlyStatsChartInstance.destroy();
            }
            
            // Ensure we have valid data (at least some non-zero values)
            const hasData = presentDays > 0 || lateDays > 0 || absentDays > 0;
            const chartData = hasData 
                ? [presentDays, lateDays, absentDays]
                : [1, 0, 0]; // Show at least one segment if no data
            
            window.monthlyStatsChartInstance = new Chart(ctx2, {
                type: 'doughnut',
                data: {
                    labels: ['Present', 'Late', 'Absent'],
                    datasets: [{
                        data: chartData,
                        backgroundColor: [
                            '#10b981',
                            '#f59e0b',
                            '#ef4444'
                        ],
                        borderColor: '#252d3d',
                        borderWidth: 2
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: {
                            labels: { color: '#ffffff' },
                            position: 'bottom'
                        },
                        tooltip: {
                            callbacks: {
                                label: function(context) {
                                    const label = context.label || '';
                                    const value = context.parsed || 0;
                                    return label + ': ' + value;
                                }
                            }
                        }
                    }
                }
            });
            console.log('[CHARTS] Monthly Stats Chart initialized successfully with data:', chartData);
        } else {
            console.error('[CHARTS] Canvas element not found: monthlyStatsChart');
        }
    } catch (e) {
        console.error('[CHARTS] Error initializing Monthly Stats Chart:', e);
    }
};
