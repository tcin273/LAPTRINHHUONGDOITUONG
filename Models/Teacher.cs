using System;

namespace EnglishCenterManagement.Models
{
    public class Teacher : Person
    {
        public string Specialization { get; set; }
        public double SalaryPerSession { get; set; }
        public int TotalTeachingSessions { get; set; }

        public Teacher()
            : base()
        {
            Specialization = string.Empty;
            SalaryPerSession = 0;
            TotalTeachingSessions = 0;
        }

        public Teacher(string id, string fullName, string phone, string email, string specialization, double salaryPerSession, int totalTeachingSessions)
            : base(id, fullName, phone, email)
        {
            Specialization = specialization == null ? string.Empty : specialization.Trim();
            SalaryPerSession = salaryPerSession;
            TotalTeachingSessions = totalTeachingSessions;
        }

        public double CalculateSalary()
        {
            return SalaryPerSession * TotalTeachingSessions;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("{0,-10} {1,-25} {2,-14} {3,-26} {4,-16} {5,14:0} {6,8} {7,14:0}",
                Id,
                FullName,
                Phone,
                Email,
                Specialization,
                SalaryPerSession,
                TotalTeachingSessions,
                CalculateSalary());
        }

        public override string ToCsv()
        {
            return string.Format("{0},{1},{2},{3},{4},{5},{6}",
                CleanCsv(Id),
                CleanCsv(FullName),
                CleanCsv(Phone),
                CleanCsv(Email),
                CleanCsv(Specialization),
                SalaryPerSession,
                TotalTeachingSessions);
        }

        public static Teacher FromCsv(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(',');
            if (parts.Length < 7)
            {
                return null;
            }

            double salaryPerSession;
            int totalTeachingSessions;

            if (!double.TryParse(parts[5].Trim(), out salaryPerSession))
            {
                return null;
            }

            if (!int.TryParse(parts[6].Trim(), out totalTeachingSessions))
            {
                return null;
            }

            return new Teacher(parts[0], parts[1], parts[2], parts[3], parts[4], salaryPerSession, totalTeachingSessions);
        }
    }
}
