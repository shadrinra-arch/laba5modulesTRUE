using System;
using System.Collections.Generic;
using System.Text;
using task_5.Composite;

namespace task_5.Adapters
{
    public interface IStorageAdapter
    {
        List<string> ListFiles(string path);
        byte[] ReadFile(string path); // сделаем возвращающим содержимое файла
        void WriteFile(string path, string content);
        void DeleteFile(string path);
    }

    public class FileSystemAdapter : IStorageAdapter
    {
        private Folder _root;

        public FileSystemAdapter(Folder root)
        {
            _root = root;
        }

        public List<string> ListFiles(string path)
        {
            var folder = FindItem(path) as Folder;
            return folder?.GetChildren().Select(c => c.Name).ToList() ?? new List<string>();
        }

        public byte[] ReadFile(string path)
        {
            var file = FindItem(path) as FileItem;
            return file?.Content ?? Array.Empty<byte>();
        }

        public void WriteFile(string path, string content)
        {
            // Упрощенная логика: поиск родительской папки и создание файла
            string fileName = path.Split('/').Last();
            var file = new FileItem(fileName, content.Length) { Content = null };
            _root.Add(file);
        }

        public void DeleteFile(string path)
        {
            var item = FindItem(path);
            if (item != null) _root.Remove(item);
        }

        // Вспомогательный метод для имитации поиска по пути
        private FileSystemItem? FindItem(string path)
        {
            if (path == "/" || string.IsNullOrEmpty(path)) return _root;
            return _root.GetChildren().FirstOrDefault(c => c.Name == path.Trim('/'));
        }
    }

    public interface IAdaptingInterface : IForAdapter
    {
        string SomeOtherFunction(string path);
    }
}
