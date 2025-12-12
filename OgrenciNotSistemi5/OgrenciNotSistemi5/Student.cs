using System;

namespace StudentGradeSystem
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double Hours { get; set; }
        public double Practice { get; set; }
        public double TeamWork { get; set; }
        public double MidTerm { get; set; }
        public double FinalExam { get; set; }
        public double Score { get; set; }
        public string Grade { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        // Not ortalamasını hesapla
        public void CalculateGrade()
        {
            // Ağırlıklı ortalama hesapla (Vize %40, Final %60)
            Score = (MidTerm * 0.4) + (FinalExam * 0.6);

            // Harf notunu belirle
            if (Score >= 90) Grade = "A";
            else if (Score >= 80) Grade = "B";
            else if (Score >= 70) Grade = "C";
            else if (Score >= 60) Grade = "D";
            else Grade = "F";
        }
    }
}
