using System;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Models
{
    public abstract class Person : IDisplayable
    {
        private string _id;
        private string _fullName;
        private string _phone;
        private string _email;

        public string Id
        {
            get { return _id; }
            set { _id = value == null ? string.Empty : value.Trim(); }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value == null ? string.Empty : value.Trim(); }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value == null ? string.Empty : value.Trim(); }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value == null ? string.Empty : value.Trim(); }
        }

        protected Person()
        {
            Id = string.Empty;
            FullName = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
        }

        protected Person(string id, string fullName, string phone, string email)
        {
            Id = id;
            FullName = fullName;
            Phone = phone;
            Email = email;
        }

        public abstract void DisplayInfo();

        public virtual string ToCsv()
        {
            return string.Format("{0},{1},{2},{3}",
                CleanCsv(Id),
                CleanCsv(FullName),
                CleanCsv(Phone),
                CleanCsv(Email));
        }

        protected static string CleanCsv(string value)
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
