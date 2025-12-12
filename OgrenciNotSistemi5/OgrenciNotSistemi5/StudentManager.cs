using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGradeSystem
{
    public class StudentManager
    {
        private List<Student> students;
        private int nextId = 1;

        public StudentManager()
        {
            students = new List<Student>();
            CreateSampleStudents();
        }

        private void CreateSampleStudents()
        {
            // 15 örnek öğrenci oluştur
            for (int i = 1; i <= 15; i++)
            {
                var student = new Student
                {
                    Id = nextId++,
                    StudentNumber = $"2024{100 + i:D3}",
                    FirstName = $"Öğrenci{i}",
                    LastName = $"Soyad{i}",
                    Hours = 0,
                    Practice = 0,
                    TeamWork = 0,
                    MidTerm = 0,
                    FinalExam = 0,
                    Score = 0,
                    Grade = "F"
                };
                students.Add(student);
            }
        }

        // Yeni öğrenci ekle
        public void AddStudent(Student student)
        {
            student.Id = nextId++;
            student.CalculateGrade(); // Not hesapla
            students.Add(student);
        }

        // Öğrenci güncelle
        public void UpdateStudent(Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (student != null)
            {
                student.FirstName = updatedStudent.FirstName;
                student.LastName = updatedStudent.LastName;
                student.StudentNumber = updatedStudent.StudentNumber;
                student.Hours = updatedStudent.Hours;
                student.Practice = updatedStudent.Practice;
                student.TeamWork = updatedStudent.TeamWork;
                student.MidTerm = updatedStudent.MidTerm;
                student.FinalExam = updatedStudent.FinalExam;
                student.CalculateGrade(); // Notu yeniden hesapla
            }
        }

        // Öğrenci sil
        public void DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
            }
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public Student GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public List<Student> GetStudentsByGrade(string grade)
        {
            return students.Where(s => s.Grade.Equals(grade, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Student> SearchStudents(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return students;

            string searchLower = searchText.ToLower();
            return students.Where(s =>
                s.FullName.ToLower().Contains(searchLower) ||
                s.StudentNumber.ToLower().Contains(searchLower) ||
                s.Grade.ToLower() == searchLower
            ).ToList();
        }

        public int GetStudentCount()
        {
            return students.Count;
        }

        public Dictionary<string, int> GetGradeStatistics()
        {
            return students
                .GroupBy(s => s.Grade)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}