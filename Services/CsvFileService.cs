using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using EnglishCenterManagement.Interfaces;

namespace EnglishCenterManagement.Services
{
    public class CsvFileService<T> : IFileService<T> where T : class
    {
        private readonly Func<string, T> _fromCsv;
        private readonly Func<T, string> _toCsv;
        private readonly string _header;

        public CsvFileService(Func<string, T> fromCsv, Func<T, string> toCsv, string header)
        {
            _fromCsv = fromCsv;
            _toCsv = toCsv;
            _header = header;
        }

        public List<T> Load(string filePath)
        {
            List<T> data = new List<T>();
            EnsureFile(filePath);

            try
            {
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    if (i == 0 && IsHeader(line))
                    {
                        continue;
                    }

                    try
                    {
                        T item = _fromCsv(line);
                        if (item != null)
                        {
                            data.Add(item);
                        }
                        else
                        {
                            Console.WriteLine("Canh bao: Bo qua dong CSV sai dinh dang trong file {0}: dong {1}", Path.GetFileName(filePath), i + 1);
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Canh bao: Bo qua dong CSV loi trong file {0}: dong {1}", Path.GetFileName(filePath), i + 1);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Khong the doc file {0}. Loi: {1}", filePath, ex.Message);
            }

            return data;
        }

        public void Save(string filePath, List<T> data)
        {
            EnsureDirectory(filePath);

            try
            {
                List<string> lines = new List<string>();
                if (!string.IsNullOrWhiteSpace(_header))
                {
                    lines.Add(_header);
                }

                if (data != null)
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        lines.Add(_toCsv(data[i]));
                    }
                }

                File.WriteAllLines(filePath, lines.ToArray(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Khong the ghi file {0}. Loi: {1}", filePath, ex.Message);
            }
        }

        private void EnsureFile(string filePath)
        {
            EnsureDirectory(filePath);
            if (!File.Exists(filePath))
            {
                using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    if (!string.IsNullOrWhiteSpace(_header))
                    {
                        writer.WriteLine(_header);
                    }
                }
            }
        }

        private void EnsureDirectory(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        private bool IsHeader(string line)
        {
            if (string.IsNullOrWhiteSpace(_header))
            {
                return false;
            }

            return string.Equals(line.Trim(), _header.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
