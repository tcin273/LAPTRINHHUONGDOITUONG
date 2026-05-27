using System;
using System.Collections.Generic;
using EnglishCenterManagement.Models;

namespace EnglishCenterManagement.Services
{
    public class AssignmentService
    {
        public List<Assignment> Assignments { get; private set; }

        public AssignmentService()
        {
            Assignments = new List<Assignment>();
        }

        public void SetAssignments(List<Assignment> assignments)
        {
            Assignments = assignments ?? new List<Assignment>();
        }

        public Assignment GenerateAssignment(string courseId, string title)
        {
            Assignment assignment = new Assignment(GenerateNextId(), courseId, title);
            assignment.GenerateSampleQuestions();
            Assignments.Add(assignment);
            return assignment;
        }

        public Assignment GetById(string assignmentId)
        {
            if (string.IsNullOrWhiteSpace(assignmentId))
            {
                return null;
            }

            for (int i = 0; i < Assignments.Count; i++)
            {
                if (string.Equals(Assignments[i].AssignmentId, assignmentId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return Assignments[i];
                }
            }

            return null;
        }

        public List<Assignment> GetByCourseId(string courseId)
        {
            List<Assignment> result = new List<Assignment>();
            if (string.IsNullOrWhiteSpace(courseId))
            {
                return result;
            }

            for (int i = 0; i < Assignments.Count; i++)
            {
                if (string.Equals(Assignments[i].CourseId, courseId.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(Assignments[i]);
                }
            }

            return result;
        }

        public void RemoveByCourse(string courseId)
        {
            for (int i = Assignments.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Assignments[i].CourseId, courseId, StringComparison.OrdinalIgnoreCase))
                {
                    Assignments.RemoveAt(i);
                }
            }
        }

        public bool HasByCourseId(string courseId)
        {
            return GetByCourseId(courseId).Count > 0;
        }

        public void DisplayAll()
        {
            if (Assignments.Count == 0)
            {
                Console.WriteLine("Khong co bai tap nao.");
                return;
            }

            Console.WriteLine("{0,-10} {1,-10} {2,-30} {3,8}",
                "Ma BT", "Khoa", "Tieu de", "So cau");
            Console.WriteLine(new string('-', 64));

            for (int i = 0; i < Assignments.Count; i++)
            {
                Console.WriteLine("{0,-10} {1,-10} {2,-30} {3,8}",
                    Assignments[i].AssignmentId,
                    Assignments[i].CourseId,
                    Assignments[i].Title,
                    Assignments[i].Questions.Count);
            }
        }

        public void DisplayAssignments(List<Assignment> assignments)
        {
            if (assignments == null || assignments.Count == 0)
            {
                Console.WriteLine("Khong co bai tap nao.");
                return;
            }

            Console.WriteLine("{0,-5} {1,-10} {2,-30} {3,8}",
                "STT", "Ma BT", "Tieu de", "So cau");
            Console.WriteLine(new string('-', 58));

            for (int i = 0; i < assignments.Count; i++)
            {
                Console.WriteLine("{0,-5} {1,-10} {2,-30} {3,8}",
                    i + 1,
                    assignments[i].AssignmentId,
                    assignments[i].Title,
                    assignments[i].Questions.Count);
            }
        }

        private string GenerateNextId()
        {
            int index = Assignments.Count + 1;
            string id;
            bool exists;

            do
            {
                id = "ASM" + index.ToString("000");
                exists = GetById(id) != null;
                if (exists)
                {
                    index++;
                }
            }
            while (exists);

            return id;
        }
    }
}
