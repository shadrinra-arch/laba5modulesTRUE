using System;
using System.Collections.Generic;
using System.Text;
using task_5.Adapters;
using task_5.Composite;

namespace task_5
{
    public class FileManagerFacade
    {
        private readonly IStorageAdapter _local;
        private readonly IStorageAdapter _cloud;

        public FileManagerFacade(IStorageAdapter local, IStorageAdapter cloud)
        {
            _local = local;
            _cloud = cloud;
        }

        public void Backup(FileSystemItem fileComponent)
        {
            Console.WriteLine("Создаю резервное копирование...");

            fileComponent.Read();  // Вызов метода, который скрывает иерархию
            _cloud.WriteFile(fileComponent.Name, "data");

            Console.WriteLine("Резервное копирование завершено");
        }

        public void Sync(string path)
        {
            Console.WriteLine("Начало синхронизации");

            // Например, получаем компонент (файл или группу) по пути
            FileSystemItem component = GetComponentByPath(path);

            component.Read();

            // Для каждого файла или группы
            if (component is Folder group)
            {
                foreach (var child in group.GetChildren())
                {
                    _cloud.WriteFile(child.Name, "data");
                }
            }
            else
            {
                _cloud.WriteFile(component.Name, "data");
            }

            Console.WriteLine("Конец синхронизации");
        }

        private FileSystemItem GetComponentByPath(string path)
        {
            // Реализуйте метод поиска компонента по пути
            // Например, можете возвращать конкретный файл или группу
            throw new NotImplementedException();
        }
    }
}
