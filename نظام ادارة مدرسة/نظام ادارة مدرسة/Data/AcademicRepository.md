using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using نظام_ادارة_مدرسة.Academic;

namespace نظام_ادارة_مدرسة.Data
{
    /// <summary>
    /// كلاس المستودع الأكاديمي (Repository).
    /// هو حلقة الوصل بين واجهات النظام الأكاديمية وقاعدة بيانات SQLite.
    /// (مغلق بـ sealed لمنع أي كلاس آخر من الوراثة منه).
    /// </summary>
    public sealed class AcademicRepository
    {
        // متغير خاص لحفظ مسار/نص الاتصال بقاعدة البيانات
        private readonly string _connectionString;

        /// <summary>
        /// المُشيد (Constructor): يتم استدعاؤه عند إنشاء كائن من هذا الكلاس.
        /// </summary>
        /// <param name="connectionString">نص الاتصال بقاعدة بيانات SQLite</param>
        public AcademicRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// يجلب قائمة بجميع الطلاب مع أسماء صفوفهم.
        /// </summary>
        /// <returns>قائمة للقراءة فقط تحتوي على بيانات الطلاب</returns>
        public IReadOnlyList<StudentProfile> GetStudents()
        {
            List<StudentProfile> students = new();

            // فتح اتصال وقراءة البيانات من جدول الطلاب وترتيبها أبجدياً
            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT full_name, class_name
                FROM students
                ORDER BY full_name;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                students.Add(new StudentProfile
                {
                    // الحقل الأول (0) هو الاسم، والثاني (1) هو الصف
                    StudentName = reader.GetString(0),
                    ClassName = reader.GetString(1)
                });
            }

            return students;
        }

        /// <summary>
        /// يبحث عن طالب محدد بالاسم في قاعدة البيانات.
        /// </summary>
        /// <param name="studentName">الاسم الكامل للطالب للبحث عنه</param>
        /// <returns>بيانات الطالب إذا وُجد، أو null إذا لم يكن موجوداً</returns>
        public StudentProfile? FindStudent(string studentName)
        {
            // تنظيف النص والتأكد أنه غير فارغ
            string normalizedName = NormalizeRequired(studentName, "اسم الطالب");

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            // استخدمنا LIMIT 1 لتسريع البحث بمجرد إيجاد أول نتيجة مطابقة
            command.CommandText =
                """
                SELECT full_name, class_name
                FROM students
                WHERE full_name = $name
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$name", normalizedName);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null; // الطالب غير موجود
            }

            return new StudentProfile
            {
                StudentName = reader.GetString(0),
                ClassName = reader.GetString(1)
            };
        }

        /// <summary>
        /// يجلب أسماء جميع الصفوف الدراسية الموجودة في النظام بدون تكرار.
        /// </summary>
        public IReadOnlyList<string> GetClassNames()
        {
            List<string> classNames = new();

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            // هنا نجمع (UNION ALL) أسماء الصفوف من 3 جداول مختلفة لضمان عدم نسيان أي صف مسجل
            // ثم نستخرج الأسماء غير المكررة (DISTINCT)
            command.CommandText =
                """
                SELECT DISTINCT class_name
                FROM (
                    SELECT class_name FROM students
                    UNION ALL
                    SELECT class_name FROM academic_exam_setups
                    UNION ALL
                    SELECT class_name FROM academic_grade_records
                )
                WHERE class_name IS NOT NULL AND trim(class_name) <> ''
                ORDER BY class_name;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                classNames.Add(reader.GetString(0));
            }

            return classNames;
        }

        /// <summary>
        /// يجلب المواد الدراسية المرتبطة بصف دراسي معين فقط بدون تكرار.
        /// </summary>
        /// <param name="className">اسم الصف (مثال: الصف الأول)</param>
        public IReadOnlyList<string> GetSubjectsForClass(string className)
        {
            string normalizedClass = NormalizeRequired(className, "اسم الصف");
            List<string> subjects = new();

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            // نبحث في جداول إعدادات الاختبارات والدرجات عن المواد الخاصة بهذا الصف فقط
            command.CommandText =
                """
                SELECT DISTINCT subject_name
                FROM (
                    SELECT subject_name FROM academic_exam_setups WHERE class_name = $className
                    UNION ALL
                    SELECT subject_name FROM academic_grade_records WHERE class_name = $className
                )
                WHERE subject_name IS NOT NULL AND trim(subject_name) <> ''
                ORDER BY subject_name;
                """;
            command.Parameters.AddWithValue("$className", normalizedClass);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                subjects.Add(reader.GetString(0));
            }

            return subjects;
        }

        /// <summary>
        /// يجلب جميع إعدادات الاختبارات (المادة، الصف، نوع الاختبار، الدرجة العظمى، التاريخ).
        /// </summary>
        public IReadOnlyList<ExamSetup> GetExamSetups()
        {
            List<ExamSetup> setups = new();

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT class_name, subject_name, exam_type, max_score, exam_date
                FROM academic_exam_setups
                ORDER BY class_name, subject_name, exam_type;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                setups.Add(new ExamSetup
                {
                    ClassName = reader.GetString(0),
                    SubjectName = reader.GetString(1),
                    // نستخدم دوال مساعدة لتحويل النص إلى Enum وتاريخ وأرقام عشرية
                    ExamType = ParseExamType(reader.GetString(2)),
                    MaxScore = ReadDecimal(reader, 3),
                    ExamDate = ParseDate(reader.GetString(4)).Date
                });
            }

            return setups;
        }

        /// <summary>
        /// يجلب جميع سجلات الدرجات لكل الطلاب.
        /// </summary>
        public IReadOnlyList<GradeRecord> GetGradeRecords()
        {
            List<GradeRecord> records = new();

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            // نقوم بربط (INNER JOIN) جدول الدرجات بجدول الطلاب لجلب اسم الطالب الكامل
            command.CommandText =
                """
                SELECT s.full_name, r.class_name, r.subject_name,
                       r.coursework_score, r.midterm_score, r.final_score,
                       r.coursework_max_score, r.midterm_max_score, r.final_max_score
                FROM academic_grade_records r
                INNER JOIN students s ON s.id = r.student_id
                ORDER BY s.full_name, r.subject_name;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                records.Add(new GradeRecord
                {
                    StudentName = reader.GetString(0),
                    ClassName = reader.GetString(1),
                    SubjectName = reader.GetString(2),
                    CourseworkScore = ReadDecimal(reader, 3),
                    MidtermScore = ReadDecimal(reader, 4),
                    FinalScore = ReadDecimal(reader, 5),
                    CourseworkMaxScore = ReadDecimal(reader, 6),
                    MidtermMaxScore = ReadDecimal(reader, 7),
                    FinalMaxScore = ReadDecimal(reader, 8)
                });
            }

            return records;
        }

        /// <summary>
        /// يجلب سجل درجات محدد لطالب معين في مادة معينة.
        /// </summary>
        public GradeRecord? GetGradeRecord(string studentName, string className, string subjectName)
        {
            string normalizedStudent = NormalizeRequired(studentName, "اسم الطالب");
            string normalizedClass = NormalizeRequired(className, "اسم الصف");
            string normalizedSubject = NormalizeRequired(subjectName, "اسم المادة");

            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT s.full_name, r.class_name, r.subject_name,
                       r.coursework_score, r.midterm_score, r.final_score,
                       r.coursework_max_score, r.midterm_max_score, r.final_max_score
                FROM academic_grade_records r
                INNER JOIN students s ON s.id = r.student_id
                WHERE s.full_name = $studentName
                  AND r.class_name = $className
                  AND r.subject_name = $subjectName
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$studentName", normalizedStudent);
            command.Parameters.AddWithValue("$className", normalizedClass);
            command.Parameters.AddWithValue("$subjectName", normalizedSubject);

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new GradeRecord
            {
                StudentName = reader.GetString(0),
                ClassName = reader.GetString(1),
                SubjectName = reader.GetString(2),
                CourseworkScore = ReadDecimal(reader, 3),
                MidtermScore = ReadDecimal(reader, 4),
                FinalScore = ReadDecimal(reader, 5),
                CourseworkMaxScore = ReadDecimal(reader, 6),
                MidtermMaxScore = ReadDecimal(reader, 7),
                FinalMaxScore = ReadDecimal(reader, 8)
            };
        }

        /// <summary>
        /// يجلب الدرجة العظمى لاختبار معين (مثال: الدرجة العظمى لاختبار النصفي في مادة العلوم).
        /// </summary>
        public decimal GetMaxScore(string className, string subjectName, ExamType examType)
        {
            string normalizedClass = NormalizeRequired(className, "اسم الصف");
            string normalizedSubject = NormalizeRequired(subjectName, "اسم المادة");

            using SqliteConnection connection = OpenConnection();
            return GetMaxScoreByConnection(connection, normalizedClass, normalizedSubject, examType);
        }

        /// <summary>
        /// يقوم بإدخال أو تحديث إعدادات اختبار معين (الدرجة العظمى وتاريخ الاختبار).
        /// </summary>
        public void UpsertExamSetup(string className, string subjectName, ExamType examType, decimal maxScore, DateTime examDate)
        {
            string normalizedClass = NormalizeRequired(className, "اسم الصف");
            string normalizedSubject = NormalizeRequired(subjectName, "اسم المادة");
            decimal normalizedMaxScore = ValidatePositive(maxScore, "الدرجة العظمى"); // يمنع إدخال درجة صفر أو سالب

            using SqliteConnection connection = OpenConnection();
            
            // تحقق منطقي: التأكد أننا لا نقوم بتخفيض الدرجة العظمى لأقل من درجة حصل عليها أحد الطلاب بالفعل
            EnsureScoresStillValid(connection, normalizedClass, normalizedSubject, examType, normalizedMaxScore);

            using SqliteCommand command = connection.CreateCommand();
            // استخدام ON CONFLICT يعني: إذا كان الإعداد موجوداً قم بتحديثه، وإلا قم بإضافته (Insert or Update)
            command.CommandText =
                """
                INSERT INTO academic_exam_setups (class_name, subject_name, exam_type, max_score, exam_date)
                VALUES ($className, $subjectName, $examType, $maxScore, $examDate)
                ON CONFLICT(class_name, subject_name, exam_type)
                DO UPDATE SET
                    max_score = excluded.max_score,
                    exam_date = excluded.exam_date;
                """;
            command.Parameters.AddWithValue("$className", normalizedClass);
            command.Parameters.AddWithValue("$subjectName", normalizedSubject);
            command.Parameters.AddWithValue("$examType", examType.ToString());
            command.Parameters.AddWithValue("$maxScore", normalizedMaxScore);
            command.Parameters.AddWithValue("$examDate", examDate.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();

            // تزامن الدرجة العظمى الجديدة في سجلات درجات الطلاب الحالية
            SyncGradeMaxScores(connection, normalizedClass, normalizedSubject, examType, normalizedMaxScore);
        }

        /// <summary>
        /// دالة رصد الدرجات الأساسية. تقوم بحفظ درجات الطالب في الثلاثة اختبارات لمادة معينة.
        /// </summary>
        public void SaveGrade(string studentName, string className, string subjectName, decimal courseworkScore, decimal midtermScore, decimal finalScore)
        {
            string normalizedStudent = NormalizeRequired(studentName, "اسم الطالب");
            string normalizedClass = NormalizeRequired(className, "اسم الصف");
            string normalizedSubject = NormalizeRequired(subjectName, "اسم المادة");

            using SqliteConnection connection = OpenConnection();

            // 1. إيجاد معرف الطالب (ID) من جدول الطلاب
            int studentId;
            using (SqliteCommand studentQuery = connection.CreateCommand())
            {
                studentQuery.CommandText = "SELECT id FROM students WHERE full_name = $studentName LIMIT 1;";
                studentQuery.Parameters.AddWithValue("$studentName", normalizedStudent);
                object? studentIdValue = studentQuery.ExecuteScalar();
                
                if (studentIdValue is null)
                {
                    throw new ArgumentException("الطالب غير موجود في قاعدة البيانات.");
                }
                studentId = Convert.ToInt32(studentIdValue, CultureInfo.InvariantCulture);
            }

            // 2. جلب الدرجة العظمى الحالية من الإعدادات للتحقق منها
            decimal courseworkMax = GetMaxScoreByConnection(connection, normalizedClass, normalizedSubject, ExamType.Coursework);
            decimal midtermMax = GetMaxScoreByConnection(connection, normalizedClass, normalizedSubject, ExamType.Midterm);
            decimal finalMax = GetMaxScoreByConnection(connection, normalizedClass, normalizedSubject, ExamType.Final);

            // 3. التحقق من أن درجات الطالب لا تتجاوز الدرجة العظمى ولا تقل عن الصفر
            ValidateScore(courseworkScore, courseworkMax, "أعمال السنة");
            ValidateScore(midtermScore, midtermMax, "الاختبار النصفي");
            ValidateScore(finalScore, finalMax, "الاختبار النهائي");

            // 4. إدخال أو تحديث درجات الطالب في جدول الدرجات
            using SqliteCommand upsert = connection.CreateCommand();
            upsert.CommandText =
                """
                INSERT INTO academic_grade_records (
                    student_id, class_name, subject_name,
                    coursework_score, midterm_score, final_score,
                    coursework_max_score, midterm_max_score, final_max_score, updated_at)
                VALUES (
                    $studentId, $className, $subjectName,
                    $courseworkScore, $midtermScore, $finalScore,
                    $courseworkMax, $midtermMax, $finalMax, $updatedAt)
                ON CONFLICT(student_id, class_name, subject_name)
                DO UPDATE SET
                    coursework_score = excluded.coursework_score,
                    midterm_score = excluded.midterm_score,
                    final_score = excluded.final_score,
                    coursework_max_score = excluded.coursework_max_score,
                    midterm_max_score = excluded.midterm_max_score,
                    final_max_score = excluded.final_max_score,
                    updated_at = excluded.updated_at;
                """;
            upsert.Parameters.AddWithValue("$studentId", studentId);
            upsert.Parameters.AddWithValue("$className", normalizedClass);
            upsert.Parameters.AddWithValue("$subjectName", normalizedSubject);
            upsert.Parameters.AddWithValue("$courseworkScore", courseworkScore);
            upsert.Parameters.AddWithValue("$midtermScore", midtermScore);
            upsert.Parameters.AddWithValue("$finalScore", finalScore);
            upsert.Parameters.AddWithValue("$courseworkMax", courseworkMax);
            upsert.Parameters.AddWithValue("$midtermMax", midtermMax);
            upsert.Parameters.AddWithValue("$finalMax", finalMax);
            upsert.Parameters.AddWithValue("$updatedAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            upsert.ExecuteNonQuery();
        }

        /// <summary>
        /// تقوم بتجميع وطباعة الشهادة الأكاديمية (كشف الدرجات) للطالب في كل المواد.
        /// </summary>
        public ReportCardData GetReportCard(string studentName)
        {
            string normalizedStudent = NormalizeRequired(studentName, "اسم الطالب");
            StudentProfile? student = FindStudent(normalizedStudent);
            
            // استدعاء دالة خاصة لجلب كل درجات الطالب
            IReadOnlyList<GradeRecord> records = GetGradeRecordsByStudent(normalizedStudent);

            // تعبئة كائن الشهادة وإرجاعه
            return new ReportCardData
            {
                StudentName = normalizedStudent,
                ClassName = student?.ClassName ?? (records.Count > 0 ? records[0].ClassName : string.Empty),
                IssueDate = DateTime.Today,
                SubjectGrades = records
            };
        }

        // ==============================================================================
        // الدوال المساعدة (Private Helpers) - لا يتم الوصول إليها من خارج الكلاس
        // ==============================================================================

        /// <summary>
        /// دالة خاصة تجلب جميع سجلات الدرجات لطالب محدد.
        /// </summary>
        private IReadOnlyList<GradeRecord> GetGradeRecordsByStudent(string studentName)
        {
            List<GradeRecord> records = new();
            using SqliteConnection connection = OpenConnection();
            using SqliteCommand command = connection.CreateCommand();
            
            command.CommandText =
                """
                SELECT s.full_name, r.class_name, r.subject_name,
                       r.coursework_score, r.midterm_score, r.final_score,
                       r.coursework_max_score, r.midterm_max_score, r.final_max_score
                FROM academic_grade_records r
                INNER JOIN students s ON s.id = r.student_id
                WHERE s.full_name = $studentName
                ORDER BY r.subject_name;
                """;
            command.Parameters.AddWithValue("$studentName", studentName);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                records.Add(new GradeRecord
                {
                    StudentName = reader.GetString(0),
                    ClassName = reader.GetString(1),
                    SubjectName = reader.GetString(2),
                    CourseworkScore = ReadDecimal(reader, 3),
                    MidtermScore = ReadDecimal(reader, 4),
                    FinalScore = ReadDecimal(reader, 5),
                    CourseworkMaxScore = ReadDecimal(reader, 6),
                    MidtermMaxScore = ReadDecimal(reader, 7),
                    FinalMaxScore = ReadDecimal(reader, 8)
                });
            }
            return records;
        }

        /// <summary>
        /// دالة حماية: تمنع مدير النظام من تقليل الدرجة العظمى لاختبار إذا كان هناك طالب قد حصل بالفعل على درجة أعلى منها.
        /// </summary>
        private static void EnsureScoresStillValid(SqliteConnection connection, string className, string subjectName, ExamType examType, decimal maxScore)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT s.full_name, r.coursework_score, r.midterm_score, r.final_score
                FROM academic_grade_records r
                INNER JOIN students s ON s.id = r.student_id
                WHERE r.class_name = $className
                  AND r.subject_name = $subjectName;
                """;
            command.Parameters.AddWithValue("$className", className);
            command.Parameters.AddWithValue("$subjectName", subjectName);

            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                // نحدد أي عمود درجة يجب أن نتحقق منه بناءً على نوع الاختبار
                decimal currentScore = examType switch
                {
                    ExamType.Coursework => ReadDecimal(reader, 1),
                    ExamType.Midterm => ReadDecimal(reader, 2),
                    ExamType.Final => ReadDecimal(reader, 3),
                    _ => 0m
                };

                if (currentScore > maxScore)
                {
                    throw new ArgumentException($"لا يمكن تقليل الدرجة العظمى لأن درجة الطالب {reader.GetString(0)} في {examType.ToArabicLabel()} هي {currentScore:0.##}.");
                }
            }
        }

        /// <summary>
        /// تقوم بتحديث حقل الدرجة العظمى في كل سجلات درجات الطلاب متى ما تم تغييرها من الإعدادات.
        /// </summary>
        private static void SyncGradeMaxScores(SqliteConnection connection, string className, string subjectName, ExamType examType, decimal maxScore)
        {
            string columnName = examType switch
            {
                ExamType.Coursework => "coursework_max_score",
                ExamType.Midterm => "midterm_max_score",
                ExamType.Final => "final_max_score",
                _ => throw new ArgumentOutOfRangeException(nameof(examType))
            };

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                $"""
                UPDATE academic_grade_records
                SET {columnName} = $maxScore,
                    updated_at = $updatedAt
                WHERE class_name = $className
                  AND subject_name = $subjectName;
                """;
            command.Parameters.AddWithValue("$maxScore", maxScore);
            command.Parameters.AddWithValue("$updatedAt", DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
            command.Parameters.AddWithValue("$className", className);
            command.Parameters.AddWithValue("$subjectName", subjectName);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// يجلب الدرجة العظمى باستخدام اتصال مفتوح مسبقاً، وإذا لم يجد إعدادات يُرجع قيماً افتراضية.
        /// </summary>
        private static decimal GetMaxScoreByConnection(SqliteConnection connection, string className, string subjectName, ExamType examType)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText =
                """
                SELECT max_score
                FROM academic_exam_setups
                WHERE class_name = $className
                  AND subject_name = $subjectName
                  AND exam_type = $examType
                LIMIT 1;
                """;
            command.Parameters.AddWithValue("$className", className);
            command.Parameters.AddWithValue("$subjectName", subjectName);
            command.Parameters.AddWithValue("$examType", examType.ToString());

            object? value = command.ExecuteScalar();
            if (value is not null && decimal.TryParse(value.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed))
            {
                return parsed;
            }

            // القيم الافتراضية في حال لم يتم إعداد الدرجات العظمى مسبقاً
            return examType switch
            {
                ExamType.Coursework => 40m,
                ExamType.Midterm => 20m,
                ExamType.Final => 40m,
                _ => 100m
            };
        }

        // --- دوال مساعدة صغرى للتحويل (Parsing) والتحقق (Validation) ---

        private static ExamType ParseExamType(string value)
        {
            return Enum.TryParse(value, ignoreCase: true, out ExamType parsed) ? parsed : ExamType.Coursework;
        }

        private static DateTime ParseDate(string value)
        {
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime parsed) ? parsed : DateTime.MinValue;
        }

        private static decimal ReadDecimal(SqliteDataReader reader, int ordinal)
        {
            object value = reader.GetValue(ordinal);
            return value switch
            {
                double d => Convert.ToDecimal(d, CultureInfo.InvariantCulture),
                float f => Convert.ToDecimal(f, CultureInfo.InvariantCulture),
                int i => Convert.ToDecimal(i, CultureInfo.InvariantCulture),
                long l => Convert.ToDecimal(l, CultureInfo.InvariantCulture),
                decimal m => m,
                _ => Convert.ToDecimal(value, CultureInfo.InvariantCulture)
            };
        }

        private static decimal ValidatePositive(decimal value, string fieldName)
        {
            if (value <= 0m) throw new ArgumentException($"{fieldName} يجب أن تكون أكبر من صفر.");
            return value;
        }

        private static void ValidateScore(decimal value, decimal maxScore, string fieldName)
        {
            if (value < 0m) throw new ArgumentException($"{fieldName} لا يمكن أن تكون سالبة.");
            if (value > maxScore) throw new ArgumentException($"{fieldName} لا يمكن أن تتجاوز الدرجة العظمى ({maxScore:0.##}).");
        }

        private static string NormalizeRequired(string value, string fieldName)
        {
            string normalized = (value ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalized)) throw new ArgumentException($"حقل {fieldName} مطلوب.");
            return normalized;
        }

        /// <summary>
        /// يفتح اتصالاً جديداً بقاعدة البيانات ويعيده جاهزاً للاستخدام.
        /// </summary>
        private SqliteConnection OpenConnection()
        {
            SqliteConnection connection = new(_connectionString);
            connection.Open();
            return connection;
        }
    }
}