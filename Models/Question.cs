using System;

namespace EnglishCenterManagement.Models
{
    public class Question
    {
        public string QuestionId { get; set; }
        public string Content { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }

        public Question()
        {
            QuestionId = string.Empty;
            Content = string.Empty;
            OptionA = string.Empty;
            OptionB = string.Empty;
            OptionC = string.Empty;
            OptionD = string.Empty;
            CorrectAnswer = "A";
        }

        public Question(string questionId, string content, string optionA, string optionB, string optionC, string optionD, string correctAnswer)
        {
            QuestionId = questionId == null ? string.Empty : questionId.Trim();
            Content = content == null ? string.Empty : content.Trim();
            OptionA = optionA == null ? string.Empty : optionA.Trim();
            OptionB = optionB == null ? string.Empty : optionB.Trim();
            OptionC = optionC == null ? string.Empty : optionC.Trim();
            OptionD = optionD == null ? string.Empty : optionD.Trim();
            CorrectAnswer = string.IsNullOrWhiteSpace(correctAnswer) ? "A" : correctAnswer.Trim().ToUpper();
        }

        public void DisplayQuestion(int index)
        {
            Console.WriteLine();
            Console.WriteLine("Cau {0}: {1}", index, Content);
            Console.WriteLine("A. {0}", OptionA);
            Console.WriteLine("B. {0}", OptionB);
            Console.WriteLine("C. {0}", OptionC);
            Console.WriteLine("D. {0}", OptionD);
        }

        public string ToDataString()
        {
            return string.Format("{0}~{1}~{2}~{3}~{4}~{5}~{6}",
                CleanValue(QuestionId),
                CleanValue(Content),
                CleanValue(OptionA),
                CleanValue(OptionB),
                CleanValue(OptionC),
                CleanValue(OptionD),
                CleanValue(CorrectAnswer));
        }

        public static Question FromDataString(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            string[] parts = value.Split('~');
            if (parts.Length < 7)
            {
                return null;
            }

            return new Question(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6]);
        }

        private static string CleanValue(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Replace("~", " ")
                        .Replace("|", " ")
                        .Replace(",", " ")
                        .Replace("\r", " ")
                        .Replace("\n", " ")
                        .Trim();
        }
    }
}
