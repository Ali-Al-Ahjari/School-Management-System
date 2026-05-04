using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using نظام_ادارة_مدرسة.Data;

namespace نظام_ادارة_مدرسة.Services
{
    public enum NotificationLevel
    {
        Info = 1,
        Warning = 2,
        Critical = 3
    }

    public sealed record AppNotification(
        string Key,
        string Title,
        string Message,
        string Module,
        NotificationLevel Level,
        DateTime ReferenceDate,
        bool IsRead);

    public sealed class NotificationService
    {
        private readonly SchoolRepository _repository;
        private readonly object _cacheSyncRoot = new();
        private IReadOnlyList<AppNotification>? _cachedNotifications;
        private DateTime _cachedDate = DateTime.MinValue;
        private DateTime _cachedAtUtc = DateTime.MinValue;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(20);

        public NotificationService(SchoolRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<AppNotification> GetNotifications(DateTime? referenceDate = null)
        {
            DateTime today = (referenceDate ?? DateTime.Today).Date;
            if (TryGetCachedNotifications(today, out IReadOnlyList<AppNotification> cachedNotifications))
            {
                return cachedNotifications;
            }

            List<AppNotification> notifications = new();
            IReadOnlySet<string> readKeys = _repository.GetReadNotificationKeys();

            IReadOnlyList<TuitionInstallment> installments = _repository.GetTuitionInstallments();
            IReadOnlyList<Invoice> invoices = _repository.GetInvoices();
            IReadOnlyList<Employee> employees = _repository.GetEmployees();
            IReadOnlyList<EmployeeAttendance> todayAttendance = _repository.GetEmployeeAttendanceByDate(today);
            IReadOnlyList<EmployeeLeave> leaves = _repository.GetEmployeeLeaves();

            List<TuitionInstallment> overdueInstallments = installments
                .Where(x => x.RemainingAmount > 0m && x.DueDate.Date < today)
                .ToList();
            if (overdueInstallments.Count > 0)
            {
                decimal overdueAmount = overdueInstallments.Sum(x => x.RemainingAmount);
                DateTime oldestDueDate = overdueInstallments.Min(x => x.DueDate.Date);
                int daysLate = (today - oldestDueDate).Days;
                string key = BuildKey(
                    "overdue-installments",
                    overdueInstallments.Count.ToString(CultureInfo.InvariantCulture),
                    overdueAmount.ToString("0.##", CultureInfo.InvariantCulture),
                    oldestDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                notifications.Add(new AppNotification(
                    key,
                    "أقساط متأخرة",
                    $"يوجد {overdueInstallments.Count} قسط متأخر بإجمالي {FormatMoney(overdueAmount)}. أقدم تأخير منذ {daysLate} يوم.",
                    "الإدارة المالية",
                    NotificationLevel.Critical,
                    oldestDueDate,
                    readKeys.Contains(key)));
            }

            DateTime dueSoonEnd = today.AddDays(7);
            List<TuitionInstallment> dueSoonInstallments = installments
                .Where(x => x.RemainingAmount > 0m && x.DueDate.Date >= today && x.DueDate.Date <= dueSoonEnd)
                .ToList();
            if (dueSoonInstallments.Count > 0)
            {
                decimal dueSoonAmount = dueSoonInstallments.Sum(x => x.RemainingAmount);
                DateTime nearestDueDate = dueSoonInstallments.Min(x => x.DueDate.Date);
                int daysUntilDue = (nearestDueDate - today).Days;
                string key = BuildKey(
                    "due-soon-installments",
                    dueSoonInstallments.Count.ToString(CultureInfo.InvariantCulture),
                    dueSoonAmount.ToString("0.##", CultureInfo.InvariantCulture),
                    nearestDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                notifications.Add(new AppNotification(
                    key,
                    "أقساط مستحقة قريبًا",
                    $"يوجد {dueSoonInstallments.Count} قسط مستحق خلال 7 أيام بإجمالي {FormatMoney(dueSoonAmount)}. أقرب استحقاق بعد {daysUntilDue} يوم.",
                    "الإدارة المالية",
                    NotificationLevel.Warning,
                    nearestDueDate,
                    readKeys.Contains(key)));
            }

            DateTime unpaidThreshold = today.AddDays(-14);
            List<Invoice> staleUnpaidInvoices = invoices
                .Where(x => !string.Equals(x.Status, "مدفوع", StringComparison.Ordinal) && x.InvoiceDate.Date <= unpaidThreshold)
                .ToList();
            if (staleUnpaidInvoices.Count > 0)
            {
                decimal staleAmount = staleUnpaidInvoices.Sum(x => x.Amount);
                DateTime oldestInvoiceDate = staleUnpaidInvoices.Min(x => x.InvoiceDate.Date);
                string key = BuildKey(
                    "stale-unpaid-invoices",
                    staleUnpaidInvoices.Count.ToString(CultureInfo.InvariantCulture),
                    staleAmount.ToString("0.##", CultureInfo.InvariantCulture),
                    oldestInvoiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                notifications.Add(new AppNotification(
                    key,
                    "فواتير غير مدفوعة",
                    $"يوجد {staleUnpaidInvoices.Count} فاتورة غير مدفوعة منذ أكثر من 14 يومًا، بقيمة إجمالية {FormatMoney(staleAmount)}.",
                    "الإدارة المالية",
                    NotificationLevel.Warning,
                    oldestInvoiceDate,
                    readKeys.Contains(key)));
            }

            HashSet<int> recordedEmployeeIds = todayAttendance
                .Select(x => x.EmployeeId)
                .ToHashSet();
            int missingAttendanceCount = employees.Count(x =>
                !string.Equals(x.Status, "منقطع", StringComparison.Ordinal) && !recordedEmployeeIds.Contains(x.Id));
            if (missingAttendanceCount > 0)
            {
                string key = BuildKey(
                    "missing-employee-attendance",
                    today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    missingAttendanceCount.ToString(CultureInfo.InvariantCulture));

                notifications.Add(new AppNotification(
                    key,
                    "نقص في تسجيل حضور الموظفين",
                    $"لم يتم تسجيل حضور اليوم لـ {missingAttendanceCount} موظف.",
                    "الموارد البشرية",
                    NotificationLevel.Warning,
                    today,
                    readKeys.Contains(key)));
            }

            List<EmployeeLeave> pendingLeaves = leaves
                .Where(x => string.Equals(x.ApprovalStatus, "قيد المراجعة", StringComparison.Ordinal))
                .ToList();
            if (pendingLeaves.Count > 0)
            {
                DateTime oldestLeaveRequest = pendingLeaves.Min(x => x.CreatedAt.Date);
                string key = BuildKey(
                    "pending-leave-requests",
                    pendingLeaves.Count.ToString(CultureInfo.InvariantCulture),
                    oldestLeaveRequest.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                notifications.Add(new AppNotification(
                    key,
                    "طلبات إجازة بانتظار الاعتماد",
                    $"يوجد {pendingLeaves.Count} طلب إجازة قيد المراجعة.",
                    "الموارد البشرية",
                    NotificationLevel.Info,
                    oldestLeaveRequest,
                    readKeys.Contains(key)));
            }

            IReadOnlyList<AppNotification> orderedNotifications = notifications
                .OrderByDescending(x => (int)x.Level)
                .ThenBy(x => x.ReferenceDate)
                .ToList();
            SetCachedNotifications(today, orderedNotifications);
            return orderedNotifications;
        }

        public void MarkAllAsRead(DateTime? referenceDate = null)
        {
            IReadOnlyList<AppNotification> notifications = GetNotifications(referenceDate);
            _repository.MarkNotificationsAsRead(notifications.Select(x => x.Key));
            InvalidateCache();
        }

        public void MarkAsRead(IEnumerable<string> notificationKeys)
        {
            _repository.MarkNotificationsAsRead(notificationKeys);
            InvalidateCache();
        }

        public int GetUnreadCount(DateTime? referenceDate = null)
        {
            return GetNotifications(referenceDate).Count(x => !x.IsRead);
        }

        public int GetActiveCount(DateTime? referenceDate = null)
        {
            return GetUnreadCount(referenceDate);
        }

        private static string FormatMoney(decimal amount)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:N0} ريال", amount);
        }

        private static string BuildKey(params string[] parts)
        {
            return string.Join("|", parts.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));
        }

        private bool TryGetCachedNotifications(DateTime date, out IReadOnlyList<AppNotification> notifications)
        {
            lock (_cacheSyncRoot)
            {
                if (_cachedNotifications is not null
                    && _cachedDate == date
                    && DateTime.UtcNow - _cachedAtUtc <= CacheDuration)
                {
                    notifications = _cachedNotifications;
                    return true;
                }
            }

            notifications = Array.Empty<AppNotification>();
            return false;
        }

        private void SetCachedNotifications(DateTime date, IReadOnlyList<AppNotification> notifications)
        {
            lock (_cacheSyncRoot)
            {
                _cachedDate = date;
                _cachedNotifications = notifications;
                _cachedAtUtc = DateTime.UtcNow;
            }
        }

        private void InvalidateCache()
        {
            lock (_cacheSyncRoot)
            {
                _cachedNotifications = null;
                _cachedDate = DateTime.MinValue;
                _cachedAtUtc = DateTime.MinValue;
            }
        }
    }
}


/*
 * ==========================================================
 * ملخص شرح الملف:
 * خدمة إدارة التنبيهات (NotificationService). تقوم بقراءة وكتابة وحساب الإشعارات المتأخرة وغير المقروءة لتنبيه المستخدم.
 * ==========================================================
 */

