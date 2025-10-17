using GradeManagement;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace GradeManagement.Tests
{
    [TestClass]
    public class GradeManagerTests
    {
        private GradeManager gradeManager;

        [TestInitialize]
        public void Setup()
        {
            gradeManager = new GradeManager();
        }

        [TestMethod]
        public void AddStudent_ShouldAddStudentSuccessfully()
        {
            var student = new Student(1, "John Doe");

            gradeManager.AddStudent(student);
            var students = gradeManager.GetAllStudents();

            Assert.AreEqual(1, students.Count);
            Assert.AreEqual("John Doe", students[0].Name);
        }

        [TestMethod]
        public void AddGrade_ShouldAddGradeSuccessfully()
        {
            var student = new Student(1, "Jane Smith");
            gradeManager.AddStudent(student);

            gradeManager.AddGrade(1, 85);
            gradeManager.AddGrade(1, 90);

            Assert.AreEqual(2, student.Grades.Count);
        }

        [TestMethod]
        public void CalculateAverageGrade_ShouldReturnCorrectAverage()
        {
            var student = new Student(1, "Bob Wilson");
            gradeManager.AddStudent(student);
            gradeManager.AddGrade(1, 80);
            gradeManager.AddGrade(1, 90);
            gradeManager.AddGrade(1, 100);

            double average = gradeManager.CalculateAverageGrade(1);

            Assert.AreEqual(90, average);
        }

        [TestMethod]
        public void GetLetterGrade_ShouldReturnCorrectLetterGrades()
        {
            Assert.AreEqual('A', gradeManager.GetLetterGrade(95));
            Assert.AreEqual('B', gradeManager.GetLetterGrade(85));
            Assert.AreEqual('C', gradeManager.GetLetterGrade(75));
            Assert.AreEqual('D', gradeManager.GetLetterGrade(65));
            Assert.AreEqual('F', gradeManager.GetLetterGrade(55));
        }

        [TestMethod]
        public void GetClassAverage_ShouldReturnCorrectClassAverage()
        {
            var student1 = new Student(1, "Student One");
            var student2 = new Student(2, "Student Two");
            gradeManager.AddStudent(student1);
            gradeManager.AddStudent(student2);

            gradeManager.AddGrade(1, 80);
            gradeManager.AddGrade(1, 100);
            gradeManager.AddGrade(2, 70);
            gradeManager.AddGrade(2, 90);

            double classAverage = gradeManager.GetClassAverage();

            Assert.AreEqual(85, classAverage);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddGrade_ShouldThrowExceptionForInvalidGrade()
        {
            var student = new Student(1, "Test Student");
            gradeManager.AddStudent(student);

            gradeManager.AddGrade(1, 150);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AddStudent_ShouldThrowExceptionForNullStudent()
        {
            gradeManager.AddStudent(null);
        }
    }
}