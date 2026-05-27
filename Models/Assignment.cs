using System;
using System.Collections.Generic;
using EnglishCenterManagement.Services;

namespace EnglishCenterManagement.Models
{
    public class Assignment
    {
        public string AssignmentId { get; set; }
        public string CourseId { get; set; }
        public string Title { get; set; }
        public List<Question> Questions { get; set; }

        public Assignment()
        {
            AssignmentId = string.Empty;
            CourseId = string.Empty;
            Title = string.Empty;
            Questions = new List<Question>();
        }

        public Assignment(string assignmentId, string courseId, string title)
        {
            AssignmentId = assignmentId == null ? string.Empty : assignmentId.Trim();
            CourseId = courseId == null ? string.Empty : courseId.Trim();
            Title = title == null ? string.Empty : title.Trim();
            Questions = new List<Question>();
        }

        public void GenerateSampleQuestions()
        {
            Questions.Clear();
            Questions.Add(new Question("Q001", "Choose the correct sentence.", "She go to school.", "She goes to school.", "She going to school.", "She gone to school.", "B"));
            Questions.Add(new Question("Q002", "What is the opposite of 'expensive'?", "Cheap", "Large", "Fast", "Heavy", "A"));
            Questions.Add(new Question("Q003", "Choose the correct answer: I have lived here ___ 2020.", "for", "since", "at", "on", "B"));
            Questions.Add(new Question("Q004", "Which word is a noun?", "Beautiful", "Quickly", "Teacher", "Run", "C"));
            Questions.Add(new Question("Q005", "Choose the correct question form.", "Where you live?", "Where do you live?", "Where does you live?", "Where are you live?", "B"));
        }

        public double TakeAssignment()
        {
            if (Questions == null || Questions.Count == 0)
            {
                Console.WriteLine("Bai tap chua co cau hoi.");
                return 0;
            }

            List<string> answers = new List<string>();
            for (int i = 0; i < Questions.Count; i++)
            {
                Questions[i].DisplayQuestion(i + 1);
                string answer = InputHelper.ReadAnswerABCD("Nhap dap an A/B/C/D: ");
                answers.Add(answer);
            }

            double score = CalculateScore(answers);
            Console.WriteLine();
            Console.WriteLine("Diem bai lam: {0:0.00}/10", score);
            return score;
        }

        public double CalculateScore(List<string> answers)
        {
            if (Questions == null || Questions.Count == 0 || answers == null)
            {
                return 0;
            }

            int correctCount = 0;
            for (int i = 0; i < Questions.Count && i < answers.Count; i++)
            {
                if (string.Equals(Questions[i].CorrectAnswer, answers[i], StringComparison.OrdinalIgnoreCase))
                {
                    correctCount++;
                }
            }

            return CalculateScore(correctCount, Questions.Count);
        }

        // Method overloading: same method name, different parameter list.
        public double CalculateScore(int correctCount, int totalQuestions)
        {
            if (totalQuestions == 0)
            {
                return 0;
            }

            return (double)correctCount / totalQuestions * 10;
        }

        public string ToCsv()
        {
            List<string> questionData = new List<string>();
            if (Questions != null)
            {
                for (int i = 0; i < Questions.Count; i++)
                {
                    questionData.Add(Questions[i].ToDataString());
                }
            }

            return string.Format("{0},{1},{2},{3}",
                CleanValue(AssignmentId),
                CleanValue(CourseId),
                CleanValue(Title),
                CleanValue(string.Join("|", questionData.ToArray())));
        }

        public static Assignment FromCsv(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return null;
            }

            string[] parts = line.Split(',');
            if (parts.Length < 4)
            {
                return null;
            }

            Assignment assignment = new Assignment(parts[0], parts[1], parts[2]);
            string[] questionParts = parts[3].Split('|');
            for (int i = 0; i < questionParts.Length; i++)
            {
                Question question = Question.FromDataString(questionParts[i]);
                if (question != null)
                {
                    assignment.Questions.Add(question);
                }
            }

            return assignment;
        }

        private static string CleanValue(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Replace(",", " ")
                        .Replace("\r", " ")
                        .Replace("\n", " ")
                        .Trim();
        }
    }
}
