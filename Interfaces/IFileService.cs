using System.Collections.Generic;

namespace EnglishCenterManagement.Interfaces
{
    public interface IFileService<T>
    {
        List<T> Load(string filePath);
        void Save(string filePath, List<T> data);
    }
}
