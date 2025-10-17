using System;
using System.Collections.Generic;
using System.Linq;

namespace GradeManagement
{
    public class Student
    {
        public int StudentID { get; set; }
        public string? Name { get; set; }
        public List<double> Grades { get; set; }

        public Student()
        {
            Grades = new List<double>();
        }

        public Student(int studentID, string name)
        {
            StudentID = studentID;
            Name = name;
            Grades = new List<double>();
        }
    }

    public class GradeManager
    {
        private List<Student> students;

        public GradeManager()
        {
            students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            students.Add(student);
        }

        public void AddGrade(int studentID, double grade)
        {
            if (grade < 0 || grade > 100)
                throw new ArgumentException("Grade must be between 0 and 100");

            var student = students.FirstOrDefault(s => s.StudentID == studentID);
            if (student == null)
                throw new InvalidOperationException("Student not found");

            student.Grades.Add(grade);
        }

        public double CalculateAverageGrade(int studentID)
        {
            var student = students.FirstOrDefault(s => s.StudentID == studentID);
            if (student == null)
                throw new InvalidOperationException("Student not found");

            if (student.Grades.Count == 0)
                return 0;

            return student.Grades.Average();
        }

        public char GetLetterGrade(double percentage)
        {
            if (percentage >= 90)
                return 'A';
            else if (percentage >= 80)
                return 'B';
            else if (percentage >= 70)
                return 'C';
            else if (percentage >= 60)
                return 'D';
            else
                return 'F';
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public double GetHighestAverage()
        {
            if (students.Count == 0)
                return 0;

            return students.Max(s => s.Grades.Count == 0 ? 0 : s.Grades.Average());
        }

        public double GetLowestAverage()
        {
            if (students.Count == 0)
                return 0;

            return students.Min(s => s.Grades.Count == 0 ? 0 : s.Grades.Average());
        }

        public double GetClassAverage()
        {
            if (students.Count == 0)
                return 0;

            var allGrades = students.SelectMany(s => s.Grades).ToList();
            if (allGrades.Count == 0)
                return 0;

            return allGrades.Average();
        }
    }
}