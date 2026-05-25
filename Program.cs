using Консольный_менеджер_задач;

var manager = new TaskManager();
while (true)
{
    Console.WriteLine("Выберите пункт меню:");
    Console.WriteLine("1. Добавить задачу");
    Console.WriteLine("2. Показать все задачи");
    Console.WriteLine("3. Найти задачу по заголовку");
    Console.WriteLine("4. Удалить задачу");
    Console.WriteLine("5. Сохранить в файл");
    Console.WriteLine("0. Выход");
    string? choiceinput = Console.ReadLine();
    string? title;
    manager.LoadFile("123.txt");
    switch (choiceinput)
    {
        case "1":
            Console.WriteLine("Вы выбрали: Добавить задачу");
            Console.WriteLine("Введите заголовок задачи: ");
            title = Console.ReadLine();
            manager.AddTask(title);
            break;
        case "2":
            Console.WriteLine("Вы выбрали: Показать все задачи");
            manager.ShowAllTask();
            break;
        case "3":
            Console.WriteLine("Вы выбрали: Найти задачу по заголовку");
            Console.WriteLine("Введите заголовок задачи для поиска: ");
            title = Console.ReadLine();
            manager.FindTask(title);
            break;
        case "4":
            Console.WriteLine("Вы выбрали: Удалить задачу");
            Console.WriteLine("Введите заголовок задачи для удаления: ");
            title = Console.ReadLine();
            manager.DeleteTask(title);
            break;
        case "5":
            Console.WriteLine("Вы выбрали: Сохранить в файл");
            manager.SaveToFile("123.txt");
            break;
        case "0":
            Console.WriteLine("Вы выбрали: Выход из программы");
            Console.WriteLine("Вы уверены, что хотите выйти? (1 - да, 2 - нет)");
            string? accept = Console.ReadLine();
            if (accept == "1")
            {
                return;
            }
            break;
        default:
            Console.WriteLine("Нет такого пункта меню. Попробуйте еще раз");
            break;
    }
}