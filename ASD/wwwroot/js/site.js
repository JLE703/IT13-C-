// Mobile device detection
function isMobileDevice() {
    return (typeof window.orientation !== "undefined") || (navigator.userAgent.indexOf('IEMobile') !== -1);
}

// Initialize tooltips
function initializeTooltips() {
    const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });
}

// Initialize popovers
function initializePopovers() {
    const popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });
}

// Toggle sidebar on mobile
function toggleSidebar() {
    const sidebar = document.querySelector('.sidebar');
    const main = document.querySelector('.main');
    
    if (sidebar && main) {
        sidebar.classList.toggle('show');
        main.classList.toggle('toggled');
        
        // Store sidebar state in localStorage
        const isOpen = sidebar.classList.contains('show');
        localStorage.setItem('sidebarOpen', isOpen);
    }
}

// Close sidebar when clicking outside on mobile
function setupClickOutsideSidebar() {
    document.addEventListener('click', function(event) {
        const sidebar = document.querySelector('.sidebar');
        const sidebarToggle = document.querySelector('[data-sidebar-toggle]');
        
        if (window.innerWidth <= 991.98 && 
            !sidebar.contains(event.target) && 
            !event.target.matches('[data-sidebar-toggle]') && 
            !event.target.closest('[data-sidebar-toggle]')) {
            sidebar.classList.remove('show');
            document.querySelector('.main').classList.remove('toggled');
            localStorage.setItem('sidebarOpen', false);
        }
    });
}

// Initialize sidebar state from localStorage
function initializeSidebarState() {
    const sidebar = document.querySelector('.sidebar');
    const main = document.querySelector('.main');
    
    if (sidebar && main) {
        const isOpen = localStorage.getItem('sidebarOpen') !== 'false';
        
        if (isOpen) {
            sidebar.classList.add('show');
            main.classList.add('toggled');
        } else {
            sidebar.classList.remove('show');
            main.classList.remove('toggled');
        }
    }
}

// Handle active navigation items
function setActiveNavItems() {
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.nav-link');
    
    navLinks.forEach(link => {
        const href = link.getAttribute('href');
        if (href && currentPath.startsWith(href) && href !== '/') {
            link.classList.add('active');
            // Expand parent group if exists
            const parentGroup = link.closest('.nav-group-items');
            if (parentGroup) {
                parentGroup.style.display = 'block';
                const groupHeader = parentGroup.previousElementSibling;
                if (groupHeader) {
                    const icon = groupHeader.querySelector('.fa-chevron-up, .fa-chevron-down');
                    if (icon) {
                        icon.classList.remove('fa-chevron-down');
                        icon.classList.add('fa-chevron-up');
                    }
                }
            }
        } else if (href === currentPath || (href === '/' && currentPath === '')) {
            link.classList.add('active');
        } else {
            link.classList.remove('active');
        }
    });
}

// Initialize all components when DOM is loaded
document.addEventListener('DOMContentLoaded', function() {
    initializeTooltips();
    initializePopovers();
    setupClickOutsideSidebar();
    initializeSidebarState();
    setActiveNavItems();
    
    // Expose functions to Blazor
    window.isMobileDevice = isMobileDevice;
    
    // Update active nav items when navigating
    window.addEventListener('popstate', setActiveNavItems);
});

// Download file function for CSV export
function downloadFile(bytes, fileName, mimeType) {
    const blob = new Blob([new Uint8Array(bytes)], { type: mimeType });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
    console.log(`[DOWNLOAD] File downloaded: ${fileName}`);
}

// Print report function
function printReport() {
    console.log('[PRINT] Starting print report...');
    
    // Hide the sidebar and layout elements
    const sidebar = document.querySelector('.sidebar');
    const navBar = document.querySelector('nav');
    const mainLayout = document.querySelector('.main-layout');
    
    if (sidebar) sidebar.style.display = 'none';
    if (navBar) navBar.style.display = 'none';
    
    // Wait a moment for DOM to update
    setTimeout(() => {
        window.print();
        
        // Restore visibility after print dialog closes
        setTimeout(() => {
            if (sidebar) sidebar.style.display = '';
            if (navBar) navBar.style.display = '';
            console.log('[PRINT] Print dialog closed, restored layout');
        }, 500);
    }, 100);
}

// Export functions for Blazor
window.sidebarInterop = {
    toggleSidebar: toggleSidebar,
    isMobileDevice: isMobileDevice
};

// Export to PDF function
function exportToPDF(htmlContent, fileName) {
    console.log(`[EXPORT_PDF] Starting PDF export: ${fileName}`);
    
    // Create a new window for printing
    const printWindow = window.open('', '', 'height=600,width=800');
    printWindow.document.write(htmlContent);
    printWindow.document.close();
    
    // Wait for content to load, then print to PDF
    printWindow.onload = function() {
        printWindow.print();
        console.log(`[EXPORT_PDF] Print dialog opened for: ${fileName}`);
        
        // Close the print window after a delay
        setTimeout(() => {
            printWindow.close();
            console.log(`[EXPORT_PDF] Print window closed`);
        }, 1000);
    };
}

// Export download and print functions for Blazor
window.downloadFile = downloadFile;
window.printReport = printReport;
window.exportToPDF = exportToPDF;
