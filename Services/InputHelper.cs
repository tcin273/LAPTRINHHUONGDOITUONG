using System;

namespace EnglishCenterManagement.Services
{
    public static class InputHelper
    {
        public static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                int value;

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Du lieu khong duoc de trong.");
                    continue;
                }

                if (!int.TryParse(input.Trim(), out value))
                {
                    Console.WriteLine("Vui long nhap so nguyen hop le.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine("Gia tri phai nam trong khoang {0} den {1}.", min, max);
                    continue;
                }

                return value;
            }
        }

        public static double ReadDouble(string message, double min)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                double value;

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Du lieu khong duoc de trong.");
                    continue;
                }

                if (!double.TryParse(input.Trim(), out value))
                {
                    Console.WriteLine("Vui long nhap so hop le.");
                    continue;
                }

                if (value < min)
                {
                    Console.WriteLine("Gia tri phai lon hon hoac bang {0}.", min);
                    continue;
                }

                return value;
            }
        }

        public static string ReadNonEmptyString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Du lieu khong duoc de trong.");
                    continue;
                }

                return input.Trim();
            }
        }

        public static string ReadSafeId(string message)
        {
            while (true)
            {
                string value = ReadNonEmptyString(message);
                if (IsValidId(value))
                {
                    return value;
                }

                Console.WriteLine("ID khong duoc chua dau phay, dau cham phay, dau | hoac dau ~.");
            }
        }

        public static string ReadEmail(string message)
        {
            while (true)
            {
                string value = ReadNonEmptyString(message);
                if (IsValidEmail(value))
                {
                    return value;
                }

                Console.WriteLine("Email khong hop le. Vi du hop le: student@example.com.");
            }
        }

        public static string ReadPhone(string message)
        {
            while (true)
            {
                string value = ReadNonEmptyString(message);
                if (IsValidPhone(value))
                {
                    return value;
                }

                Console.WriteLine("So dien thoai chi gom 9 den 11 chu so.");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                DateTime value;

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ngay khong duoc de trong.");
                    continue;
                }

                if (!DateTime.TryParse(input.Trim(), out value))
                {
                    Console.WriteLine("Ngay sai dinh dang. Vi du hop le: 20/05/2004.");
                    continue;
                }

                return value;
            }
        }

        public static DateTime ReadPastOrTodayDate(string message)
        {
            while (true)
            {
                DateTime value = ReadDate(message);
                if (value.Date <= DateTime.Today)
                {
                    return value;
                }

                Console.WriteLine("Ngay khong duoc lon hon ngay hien tai.");
            }
        }

        public static int ReadMenuChoice(int min, int max)
        {
            return ReadInt("Chon chuc nang: ", min, max);
        }

        public static string ReadAnswerABCD(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Dap an khong duoc de trong.");
                    continue;
                }

                string answer = input.Trim().ToUpper();
                if (answer == "A" || answer == "B" || answer == "C" || answer == "D")
                {
                    return answer;
                }

                Console.WriteLine("Chi duoc nhap A, B, C hoac D.");
            }
        }

        public static bool ReadYesNo(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Vui long nhap Y hoac N.");
                    continue;
                }

                string value = input.Trim().ToUpper();
                if (value == "Y")
                {
                    return true;
                }

                if (value == "N")
                {
                    return false;
                }

                Console.WriteLine("Vui long nhap Y hoac N.");
            }
        }

        public static bool IsValidId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string trimmed = value.Trim();
            return trimmed.IndexOf(',') < 0
                && trimmed.IndexOf(';') < 0
                && trimmed.IndexOf('|') < 0
                && trimmed.IndexOf('~') < 0;
        }

        public static bool IsValidEmail(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string trimmed = value.Trim();
            int atIndex = trimmed.IndexOf('@');
            int lastDotIndex = trimmed.LastIndexOf('.');
            return atIndex > 0
                && lastDotIndex > atIndex + 1
                && lastDotIndex < trimmed.Length - 1;
        }

        public static bool IsValidPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string trimmed = value.Trim();
            if (trimmed.Length < 9 || trimmed.Length > 11)
            {
                return false;
            }

            for (int i = 0; i < trimmed.Length; i++)
            {
                if (!char.IsDigit(trimmed[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
