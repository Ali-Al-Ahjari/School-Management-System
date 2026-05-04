using System;
using System.Collections.Generic;
using System.Linq;
using نظام_ادارة_مدرسة.Services;

namespace نظام_ادارة_مدرسة.Academic
{
    public enum ExamType
    {
        Coursework = 1,
        Midterm = 2,
        Final = 3
    }

    public static class ExamTypeExtensions
    {
        public static string ToArabicLabel(this ExamType examType)
        {
            return examType switch
            {
                ExamType.Coursework => "أعمال سنة",
                ExamType.Midterm => "نصفي",
                ExamType.Final => "نهائي",
                _ => "غير معروف"
            };
        }
    }

    public sealed class StudentProfile
    {
        public string StudentName { get; init; } = string.Empty;
        public string ClassName { get; init; } = string.Empty;
    }

    public sealed class ExamSetup
    {
        public string ClassName { get; init; } = string.Empty;
        public string SubjectName { get; init; } = string.Empty;
        public ExamType ExamType { get; init; }
        public decimal MaxScore { get; set; }
        public DateTime ExamDate { get; set; }
    }

    public sealed class GradeRecord
    {
        public string StudentName { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public decimal CourseworkScore { get; set; }
        public decimal MidtermScore { get; set; }
        public decimal FinalScore { get; set; }
        public decimal CourseworkMaxScore { get; set; }
        public decimal MidtermMaxScore { get; set; }
        public decimal FinalMaxScore { get; set; }

        public decimal TotalScore => CourseworkScore + MidtermScore + FinalScore;

        public decimal TotalMaxScore => CourseworkMaxScore + MidtermMaxScore + FinalMaxScore;

        public decimal AveragePercent =>
            TotalMaxScore <= 0m
                ? 0m
                : Math.Round((TotalScore / TotalMaxScore) * 100m, 2, MidpointRounding.AwayFromZero);

        public string GradeLabel => CalculateGradeLabel(AveragePercent);

        public static string CalculateGradeLabel(decimal averagePercent)
        {
            if (averagePercent >= 90m) return "ممتاز";
            if (averagePercent >= 80m) return "جيد جداً";
            if (averagePercent >= 70m) return "جيد";
            if (averagePercent >= 60m) return "مقبول";
            return "راسب";
        }
    }

    public sealed class ReportCardData
    {
        public string StudentName { get; init; } = string.Empty;
        public string ClassName { get; init; } = string.Empty;
        public DateTime IssueDate { get; init; } = DateTime.Today;
        public IReadOnlyList<GradeRecord> SubjectGrades { get; init; } = Array.Empty<GradeRecord>();

        public decimal OverallAveragePercent =>
            SubjectGrades.Count == 0
                ? 0m
                : Math.Round(SubjectGrades.Average(x => x.AveragePercent), 2, MidpointRounding.AwayFromZero);
    }

    public static class AcademicDataStore
    {
        public static IReadOnlyList<StudentProfile> GetStudents()
        {
            return AppServices.Academic.GetStudents();
        }

        public static StudentProfile? FindStudent(string studentName)
        {
            return AppServices.Academic.FindStudent(studentName);
        }

        public static IReadOnlyList<string> GetClassNames()
        {
            return AppServices.Academic.GetClassNames();
        }

        public static IReadOnlyList<string> GetSubjectsForClass(string className)
        {
            return AppServices.Academic.GetSubjectsForClass(className);
        }

        public static IReadOnlyList<ExamSetup> GetExamSetups()
        {
            return AppServices.Academic.GetExamSetups();
        }

        public static IReadOnlyList<GradeRecord> GetGradeRecords()
        {
            return AppServices.Academic.GetGradeRecords();
        }

        public static GradeRecord? GetGradeRecord(string studentName, string className, string subjectName)
        {
            return AppServices.Academic.GetGradeRecord(studentName, className, subjectName);
        }

        public static decimal GetMaxScore(string className, string subjectName, ExamType examType)
        {
            return AppServices.Academic.GetMaxScore(className, subjectName, examType);
        }

        public static void UpsertExamSetup(string className, string subjectName, ExamType examType, decimal maxScore, DateTime examDate)
        {
            AppServices.Academic.UpsertExamSetup(className, subjectName, examType, maxScore, examDate);
        }

        public static void SaveGrade(
            string studentName,
            string className,
            string subjectName,
            decimal courseworkScore,
            decimal midtermScore,
            decimal finalScore)
        {
            AppServices.Academic.SaveGrade(studentName, className, subjectName, courseworkScore, midtermScore, finalScore);
        }

        public static ReportCardData GetReportCardForStudent(string studentName)
        {
            return AppServices.Academic.GetReportCard(studentName);
        }
    }
}


