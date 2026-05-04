using System;

namespace نظام_ادارة_مدرسة.Data
{
    // =================================================================================
    // القسم الأول: كيانات قاعدة البيانات الأساسية (Database Entities)
    // هذه الكيانات تمثل شكل البيانات تماماً كما يتم استرجاعها من جداول قاعدة البيانات.
    // =================================================================================

    /// <summary>
    /// سجل يمثل البيانات الشاملة للطالب المقيد في المدرسة.
    /// </summary>
    /// <param name="Id">المعرف الأساسي للطالب في قاعدة البيانات (Primary Key)</param>
    /// <param name="RegistrationNumber">رقم القيد أو التسجيل الأكاديمي</param>
    /// <param name="FullName">الاسم الكامل للطالب</param>
    /// <param name="Level">المرحلة الدراسية (مثال: أساسي، ثانوي)</param>
    /// <param name="ClassName">اسم الصف الذي يدرس فيه الطالب</param>
    /// <param name="Guardian">اسم ولي الأمر</param>
    /// <param name="Phone">رقم هاتف التواصل</param>
    /// <param name="AdmissionStatus">حالة القبول (مثال: مقيد، مفصول، منسحب)</param>
    /// <param name="EnrollmentDate">تاريخ الانضمام للمدرسة</param>
    /// <param name="Notes">أي ملاحظات إضافية حول الطالب</param>
    /// <param name="CreatedAt">تاريخ ووقت تسجيل الطالب في النظام</param>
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

    /// <summary>
    /// سجل يمثل بيانات الموظف أو المعلم في المدرسة.
    /// </summary>
    /// <param name="EmployeeNumber">الرقم الوظيفي الفريد</param>
    /// <param name="JobTitle">المسمى الوظيفي (مثال: معلم، مدير، إداري)</param>
    /// <param name="JoinDate">تاريخ المباشرة أو التعيين</param>
    /// <param name="Status">حالة الموظف (على رأس العمل، مجاز، مستقيل)</param>
    /// <param name="BaseSalary">الراتب الأساسي المتفق عليه</param>
    public sealed record Employee(
        int Id,
        string EmployeeNumber,
        string FullName,
        string JobTitle,
        DateTime JoinDate,
        string Status,
        decimal BaseSalary,
        DateTime CreatedAt);

    /// <summary>
    /// سجل يمثل فاتورة مالية عامة مرتبطة بطالب.
    /// </summary>
    public sealed record Invoice(
        int Id,
        string InvoiceNumber,
        int? StudentId,
        string StudentName,
        decimal Amount,
        DateTime InvoiceDate,
        string Status,
        DateTime CreatedAt);

    /// <summary>
    /// سجل يمثل القسط الدراسي المطلوب من الطالب.
    /// يحتوي على خصائص محسوبة (Computed Properties) لمعرفة المتبقي وحالة السداد.
    /// </summary>
    /// <param name="AmountDue">إجمالي المبلغ المطلوب للقسط</param>
    /// <param name="AmountPaid">إجمالي المبلغ الذي تم سداده حتى الآن</param>
    /// <param name="DueDate">تاريخ استحقاق القسط (متى يجب سداده)</param>
    /// <param name="LastPaymentDate">تاريخ آخر دفعة تمت على هذا القسط</param>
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
        /// <summary>
        /// خاصية محسوبة: تُرجع المبلغ المتبقي (المطلوب ناقص المدفوع). 
        /// تستخدم Math.Max لضمان أن المبلغ المتبقي لا يكون بالسالب.
        /// </summary>
        public decimal RemainingAmount => Math.Max(AmountDue - AmountPaid, 0m);

        /// <summary>
        /// خاصية محسوبة: تحدد حالة القسط آلياً بناءً على المبالغ.
        /// (مسدد بالكامل، مدفوع جزئياً، أو غير مسدد).
        /// </summary>
        public string Status =>
            RemainingAmount <= 0m
                ? "مسدد"
                : AmountPaid > 0m
                    ? "مدفوع جزئيًا"
                    : "غير مسدد";
    }

    /// <summary>
    /// سجل يمثل السندات المالية (سند قبض أو سند صرف).
    /// </summary>
    /// <param name="VoucherType">نوع السند (قبض، صرف)</param>
    /// <param name="RelatedInstallmentId">رقم القسط المرتبط بهذا السند (إن وجد)</param>
    /// <param name="PartyName">اسم الجهة أو الشخص المستفيد/الدافع</param>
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

    /// <summary>
    /// سجل يمثل قيد مسير الرواتب الشهري للموظف (تفاصيل الراتب لشهر معين).
    /// </summary>
    public sealed record PayrollEntry(
        int Id,
        string PayrollNumber,
        int? EmployeeId,
        string EmployeeNumber,
        string EmployeeName,
        string JobTitle,
        DateTime PayrollMonth,
        decimal BasicSalary,
        decimal Allowances, // البدلات والمكافآت
        decimal Deductions, // الخصميات والغياب
        decimal NetSalary,  // صافي الراتب بعد الحساب
        DateTime CalculatedOn,
        DateTime CreatedAt);

    /// <summary>
    /// كائن خفيف يُستخدم لتعبئة القوائم المنسدلة (ComboBox) بأسماء الطلاب ومعرفاتهم فقط لتوفير الذاكرة.
    /// </summary>
    public sealed record StudentLookupItem(int Id, string DisplayName);

    // =================================================================================
    // القسم الثاني: كيانات الإدخال (Input DTOs - Data Transfer Objects)
    // هذه الكيانات تُستخدم كـ "حاويات" لجمع البيانات من واجهة المستخدم (WPF) 
    // وإرسالها إلى الـ Repository لعمليات الإضافة (Insert) والتعديل (Update).
    // لا تحتوي على Id لأن قاعدة البيانات هي من يقوم بتوليده عند الإضافة.
    // =================================================================================

    /// <summary>
    /// قالب بيانات يُستخدم عند إضافة طالب جديد للنظام.
    /// </summary>
    public sealed record NewStudentInput(
        string FullName,
        string Level,
        string ClassName,
        string Guardian,
        string Phone,
        string? AdmissionStatus = null, // قيم افتراضية يمكن تجاهلها عند الإنشاء
        DateTime? EnrollmentDate = null,
        string? Notes = null);

    /// <summary>
    /// قالب بيانات يُستخدم عند تعديل بيانات طالب موجود مسبقاً.
    /// يختلف عن السابق بأنه يطلب رقم الطالب (StudentId).
    /// </summary>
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

    /// <summary>
    /// يمثل مستند أو مرفق خاص بالطالب (مثل صورة الهوية أو شهادة سابقة).
    /// </summary>
    /// <param name="FilePath">مسار الملف على القرص الصلب</param>
    public sealed record StudentDocument(
        int Id,
        int StudentId,
        string DocumentTitle,
        string FilePath,
        DateTime AddedAt);

    /// <summary> قالب لإضافة مستند جديد لطالب. </summary>
    public sealed record NewStudentDocumentInput(
        int StudentId,
        string DocumentTitle,
        string FilePath);

    /// <summary>
    /// سجل يمثل حضور أو غياب الطالب في يوم معين.
    /// </summary>
    public sealed record StudentAttendance(
        int Id,
        int StudentId,
        DateTime AttendanceDate,
        bool IsPresent, // true = حاضر, false = غائب
        DateTime RecordedAt);

    /// <summary>
    /// سجل يمثل حضور أو غياب الموظف.
    /// </summary>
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

    /// <summary>
    /// سجل يمثل إجازة موظف (طلب إجازة).
    /// </summary>
    public sealed record EmployeeLeave(
        int Id,
        int EmployeeId,
        string EmployeeNumber,
        string EmployeeName,
        string LeaveType, // نوع الإجازة: مرضية، اعتيادية، إلخ
        DateTime StartDate,
        DateTime EndDate,
        string ApprovalStatus, // حالة الطلب: معلق، مقبول، مرفوض
        string Notes,
        DateTime CreatedAt);

    // --- قوالب إضافة البيانات للموظفين والمالية ---

    /// <summary> قالب لإضافة موظف جديد. (الراتب الافتراضي 5500 إن لم يتم تحديده). </summary>
    public sealed record NewEmployeeInput(
        string FullName,
        string JobTitle,
        DateTime JoinDate,
        string Status,
        decimal BaseSalary = 5500m);

    /// <summary> قالب لتسجيل حضور/غياب الموظف. </summary>
    public sealed record NewEmployeeAttendanceInput(
        int EmployeeId,
        DateTime AttendanceDate,
        string Status,
        string? Notes = null);

    /// <summary> قالب لتقديم طلب إجازة لموظف. </summary>
    public sealed record NewEmployeeLeaveInput(
        int EmployeeId,
        string LeaveType,
        DateTime StartDate,
        DateTime EndDate,
        string ApprovalStatus,
        string? Notes = null);

    /// <summary> قالب لإنشاء فاتورة جديدة. </summary>
    public sealed record NewInvoiceInput(
        int? StudentId,
        string StudentName,
        decimal Amount,
        DateTime InvoiceDate,
        string Status);

    /// <summary> قالب لإنشاء قسط دراسي جديد على الطالب. </summary>
    public sealed record NewTuitionInstallmentInput(
        int? StudentId,
        string StudentName,
        decimal AmountDue,
        DateTime DueDate);

    /// <summary> قالب يُستخدم عند استلام دفعة مالية من قسط معين. </summary>
    public sealed record CollectInstallmentPaymentInput(
        int InstallmentId, // رقم القسط المراد السداد منه
        decimal PaymentAmount, // المبلغ المدفوع حالياً
        DateTime PaymentDate);

    /// <summary> قالب لإنشاء سند مالي جديد. </summary>
    public sealed record NewVoucherInput(
        string VoucherType,
        string PartyName,
        string Description,
        decimal Amount,
        DateTime VoucherDate,
        int? RelatedInstallmentId); // يُربط السند برقم قسط إذا كان سند سداد رسوم
}

/*
 * ==========================================================
 * ملخص للمناقشة (لماذا تم استخدام هذه الطريقة؟):
 * ----------------------------------------------------------
 * 1. لماذا "record" وليس "class"؟ 
 * - الـ records في سي شارب توفر (Immutability) أي أن البيانات بمجرد إنشائها لا تتغير عن طريق الخطأ، مما يجعل البرنامج أكثر استقراراً وأماناً من التلاعب.
 * - تقوم تلقائياً بعمل مقارنة للقيمة (Value Equality) بدلاً من مقارنة المرجع (Reference Equality)، مما يسهل مقارنة الكائنات.
 * - الكود يكون أنظف وأقصر بكثير (لا حاجة لكتابة الخصائص بـ get و set).
 *
 * 2. لماذا فصلنا سجلات قاعدة البيانات (Entities) عن سجلات الإدخال (Inputs/DTOs)؟
 * - لمنع ثغرات الـ Over-posting (حيث لا يمكن للمستخدم تمرير Id أو CreatedAt وهمي من الشاشة).
 * - لتسهيل التعديل مستقبلاً؛ إذا تغيرت شاشة الإدخال، نعدل الـ Input Record فقط دون التأثير على كيان قاعدة البيانات الأساسي.
 * ==========================================================
 */