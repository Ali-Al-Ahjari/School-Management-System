using System;

namespace نظام_ادارة_مدرسة.Data
{
    public sealed record Student(
        int Id,
        string RegistrationNumber,
        string FullName,
        string Level,
        string ClassName,
        string Guardian,
        string Phone,
        string AdmissionStatus,
        DateTime EnrollmentDate,
        string Notes,
        DateTime CreatedAt);

    public sealed record Employee(
        int Id,
        string EmployeeNumber,
        string FullName,
        string JobTitle,
        DateTime JoinDate,
        string Status,
        decimal BaseSalary,
        DateTime CreatedAt);

    public sealed record Invoice(
        int Id,
        string InvoiceNumber,
        int? StudentId,
        string StudentName,
        decimal Amount,
        DateTime InvoiceDate,
        string Status,
        DateTime CreatedAt);

    public sealed record TuitionInstallment(
        int Id,
        string InstallmentNumber,
        int? StudentId,
        string StudentName,
        decimal AmountDue,
        decimal AmountPaid,
        DateTime DueDate,
        DateTime? LastPaymentDate,
        DateTime CreatedAt)
    {
        public decimal RemainingAmount => Math.Max(AmountDue - AmountPaid, 0m);

        public string Status =>
            RemainingAmount <= 0m
                ? "مسدد"
                : AmountPaid > 0m
                    ? "مدفوع جزئيًا"
                    : "غير مسدد";
    }

    public sealed record Voucher(
        int Id,
        string VoucherNumber,
        string VoucherType,
        int? RelatedInstallmentId,
        string PartyName,
        string Description,
        decimal Amount,
        DateTime VoucherDate,
        DateTime CreatedAt);

    public sealed record PayrollEntry(
        int Id,
        string PayrollNumber,
        int? EmployeeId,
        string EmployeeNumber,
        string EmployeeName,
        string JobTitle,
        DateTime PayrollMonth,
        decimal BasicSalary,
        decimal Allowances,
        decimal Deductions,
        decimal NetSalary,
        DateTime CalculatedOn,
        DateTime CreatedAt);

    public sealed record StudentLookupItem(int Id, string DisplayName);

    public sealed record NewStudentInput(
        string FullName,
        string Level,
        string ClassName,
        string Guardian,
        string Phone,
        string? AdmissionStatus = null,
        DateTime? EnrollmentDate = null,
        string? Notes = null);

    public sealed record UpdateStudentInput(
        int StudentId,
        string FullName,
        string Level,
        string ClassName,
        string Guardian,
        string Phone,
        string? AdmissionStatus = null,
        DateTime EnrollmentDate = default,
        string? Notes = null);

    public sealed record StudentDocument(
        int Id,
        int StudentId,
        string DocumentTitle,
        string FilePath,
        DateTime AddedAt);

    public sealed record NewStudentDocumentInput(
        int StudentId,
        string DocumentTitle,
        string FilePath);

    public sealed record StudentAttendance(
        int Id,
        int StudentId,
        DateTime AttendanceDate,
        bool IsPresent,
        DateTime RecordedAt);

    public sealed record EmployeeAttendance(
        int Id,
        int EmployeeId,
        string EmployeeNumber,
        string EmployeeName,
        string JobTitle,
        DateTime AttendanceDate,
        string Status,
        string Notes,
        DateTime RecordedAt);

    public sealed record EmployeeLeave(
        int Id,
        int EmployeeId,
        string EmployeeNumber,
        string EmployeeName,
        string LeaveType,
        DateTime StartDate,
        DateTime EndDate,
        string ApprovalStatus,
        string Notes,
        DateTime CreatedAt);

    public sealed record NewEmployeeInput(
        string FullName,
        string JobTitle,
        DateTime JoinDate,
        string Status,
        decimal BaseSalary = 5500m);

    public sealed record NewEmployeeAttendanceInput(
        int EmployeeId,
        DateTime AttendanceDate,
        string Status,
        string? Notes = null);

    public sealed record NewEmployeeLeaveInput(
        int EmployeeId,
        string LeaveType,
        DateTime StartDate,
        DateTime EndDate,
        string ApprovalStatus,
        string? Notes = null);

    public sealed record NewInvoiceInput(
        int? StudentId,
        string StudentName,
        decimal Amount,
        DateTime InvoiceDate,
        string Status);

    public sealed record NewTuitionInstallmentInput(
        int? StudentId,
        string StudentName,
        decimal AmountDue,
        DateTime DueDate);

    public sealed record CollectInstallmentPaymentInput(
        int InstallmentId,
        decimal PaymentAmount,
        DateTime PaymentDate);

    public sealed record NewVoucherInput(
        string VoucherType,
        string PartyName,
        string Description,
        decimal Amount,
        DateTime VoucherDate,
        int? RelatedInstallmentId);

    // Authentication and Users
    public sealed record User(
        int Id,
        string Username,
        string PasswordHash,
        string FullName,
        string Role,
        DateTime CreatedAt);

    public sealed record NewUserInput(
        string Username,
        string Password,
        string FullName,
        string Role);
}

/*
 * ==========================================================
 * ملخص شرح الملف التفصيلي (Entities.cs):
 * ----------------------------------------------------------
 * 1. الهدف: تمثيل هياكل البيانات (Data Models/Entities) التي يتم تبادلها بين واجهات المستخدم وقاعدة البيانات.
 * 2. المكونات الأساسية:
 *    - كيانات قواعد البيانات: Student, Employee, Invoice, TuitionInstallment...
 *      تُستخدم هذه السجلات لاسترجاع البيانات وتمثيلها في البرنامج بشكل كائن ملموس.
 *    - كيانات الإدخال (Inputs): مثل NewStudentInput, UpdateStudentInput...
 *      تُستخدم كقوالب لتجميع البيانات من الشاشات قبل إرسالها إلى الـ Repositories.
 * 3. الميزة التقنية:
 *    - استخدام "record" في لغة C# بدلاً من "class" لتوفير كائنات ثابتة (Immutable) ومقارنة تلقائية للبيانات ولتحسين استهلاك الذاكرة.
 * ==========================================================
 */

