using System;

namespace ASD.Services
{
    /// <summary>
    /// Service to synchronize data between pages
    /// </summary>
    public class SyncService
    {
        private DateTime _lastEmployeeUpdate = DateTime.MinValue;
        private DateTime _lastDepartmentUpdate = DateTime.MinValue;

        /// <summary>
        /// Event raised when employees are updated
        /// </summary>
        public event EventHandler? OnEmployeesUpdated;

        /// <summary>
        /// Event raised when departments are updated
        /// </summary>
        public event EventHandler? OnDepartmentsUpdated;

        /// <summary>
        /// Notify that employees have been updated
        /// </summary>
        public void NotifyEmployeesUpdated()
        {
            _lastEmployeeUpdate = DateTime.Now;
            Console.WriteLine("[SYNC_SERVICE] Employees updated - notifying subscribers");
            OnEmployeesUpdated?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Notify that departments have been updated
        /// </summary>
        public void NotifyDepartmentsUpdated()
        {
            _lastDepartmentUpdate = DateTime.Now;
            Console.WriteLine("[SYNC_SERVICE] Departments updated - notifying subscribers");
            OnDepartmentsUpdated?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Check if employees have been updated since last check
        /// </summary>
        public bool HaveEmployeesBeenUpdated(DateTime lastCheckTime)
        {
            return _lastEmployeeUpdate > lastCheckTime;
        }

        /// <summary>
        /// Check if departments have been updated since last check
        /// </summary>
        public bool HaveDepartmentsBeenUpdated(DateTime lastCheckTime)
        {
            return _lastDepartmentUpdate > lastCheckTime;
        }

        /// <summary>
        /// Get last employee update time
        /// </summary>
        public DateTime GetLastEmployeeUpdateTime()
        {
            return _lastEmployeeUpdate;
        }

        /// <summary>
        /// Get last department update time
        /// </summary>
        public DateTime GetLastDepartmentUpdateTime()
        {
            return _lastDepartmentUpdate;
        }
    }
}
