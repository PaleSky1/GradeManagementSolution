using System;
using GradeManagement;

namespace GradeManagementApp
{
    class Program
    {
        static GradeManager gradeManager = new GradeManager();

        static void Main(string[] args)
        {
            Console.WriteLine("========== STUDENT GRADE MANAGEMENT SYSTEM ==========\n");

            var student1 = new Student(1, "Alice Johnson");
            var student2 = new Student(2, "Bob Martinez");
            var student3 = new Student(3, "Charlie Davis");

            gradeManager.AddStudent(student1);
            gradeManager.AddStudent(student2);
            gradeManager.AddStudent(student3);

            gradeManager.AddGrade(1, 92);
            gradeManager.AddGrade(1, 88);
            gradeManager.AddGrade(1, 95);

            gradeManager.AddGrade(2, 78);
            gradeManager.AddGrade(2, 85);
            gradeManager.AddGrade(2, 82);

            gradeManager.AddGrade(3, 88);
            gradeManager.AddGrade(3, 91);
            gradeManager.AddGrade(3, 86);

            Console.WriteLine("--- STUDENT GRADES AND AVERAGES ---\n");
            foreach (var student in gradeManager.GetAllStudents())
            {
                double average = gradeManager.CalculateAverageGrade(student.StudentID);
                char letterGrade = gradeManager.GetLetterGrade(average);

                Console.WriteLine($"Student ID: {student.StudentID}");
                Console.WriteLine($"Name: {student.Name}");
                Console.WriteLine($"Grades: {string.Join(", ", student.Grades)}");
                Console.WriteLine($"Average: {average:F2}");
                Console.WriteLine($"Letter Grade: {letterGrade}");
                Console.WriteLine();
            }
            Console.WriteLine("--- CLASS STATISTICS ---\n");
            Console.WriteLine($"Class Average: {gradeManager.GetClassAverage():F2}");
            Console.WriteLine($"Highest Student Average: {gradeManager.GetHighestAverage():F2}");
            Console.WriteLine($"Lowest Student Average: {gradeManager.GetLowestAverage():F2}");

            Console.WriteLine("\n========== END OF REPORT ==========");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}