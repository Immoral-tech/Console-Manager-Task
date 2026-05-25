using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.WebSockets;
using System.Text;

namespace Консольный_менеджер_задач
{
    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        public void AddTask(string title) 
        {
            TaskItem newTask = new TaskItem()
            {
                Title = title,
                IsCompleted = false,
                CreatedAt = DateTime.Now
            };

            tasks.Add(newTask);

            Console.WriteLine($"Задача \"{title}\" добавлена");
        }
        public void ShowAllTask () 
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст.");
                return;
            }

            Console.WriteLine("\n Ваши задачи:");
            for (int i = 0; i < tasks.Count; i++)
            {
                string status = tasks[i].IsCompleted ? "[V]" : "[ ]";
                Console.WriteLine($"{i + 1}. {status} {tasks[i].Title} (Создана: {tasks[i].CreatedAt})");
            }
        }
        public void FindTask (string titlePart)
        {
            var found = tasks.Where(t => t.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("Ничего не найдено.");
            }
            else
            {
                Console.WriteLine("Найденнные задачи: ");
                foreach (var task in found)
                {
                    Console.WriteLine($"- {task.Title} ({(task.IsCompleted ? "выполнена" : "активна")})");
                }    
            }
        }
        public void DeleteTask (string titlePart) 
        {
            var taskToDelete = tasks.FirstOrDefault(t => t.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase));

            if (taskToDelete == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }
            else
            {
                tasks.Remove(taskToDelete);
                Console.WriteLine($"Задача \"{taskToDelete.Title}\" удалена.");
            }
        }
        public void SaveToFile (string filePath) 
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var task in tasks)
                {
                    writer.WriteLine($"{task.Title}|{task.IsCompleted}|{task.CreatedAt:yyyy-MM-dd HH:mm:ss}");
                }
            }
            Console.WriteLine($"Задачи сохранены в {filePath}");
        }
        public void LoadFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }
            using (var reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 3)
                    {
                        var task = new TaskItem
                        {
                            Title = parts[0],
                            IsCompleted = bool.Parse(parts[1]),
                            CreatedAt = DateTime.ParseExact(parts[2], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                        };
                        tasks.Add(task);
                    }
                }
            }
            Console.WriteLine($"Задачи загружены из {filePath}");
        }
    }
}
