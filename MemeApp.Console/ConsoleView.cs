using Shared;
using System;
using System.Collections.Generic;

namespace MemeApp.ConsoleApp
{
    /// <summary>
    /// Отвечает за ввод/вывод данных в консоль и генерацию событий
    /// </summary>
    public class ConsoleView : IView
    {
        public event Action? Loaded;
        public event Action? AddMemeRequested;
        public event Action? DeleteMemeRequested;
        public event Action? UpdateMemeRequested;
        public event Action? FilterActualRequested;
        public event Action? FilterCategoryRequested;

        /// <summary>
        /// Запускает цикл работы консольного приложения (главное меню).
        /// </summary>
        public void Run()
        {
            Loaded?.Invoke();

            while (true)
            {
                Console.WriteLine("\n--- МЕНЮ ---");
                Console.WriteLine("1. Добавить | 2. Удалить | 3. Обновить | 4. Фильтр по актуальности | 5. Все мемы | 6. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": AddMemeRequested?.Invoke(); break;
                    case "2": DeleteMemeRequested?.Invoke(); break;
                    case "3": UpdateMemeRequested?.Invoke(); break;
                    case "4": FilterActualRequested?.Invoke(); break;
                    case "5": FilterCategoryRequested?.Invoke(); break;
                    case "6": return;
                }
            }
        }

        /// <summary>
        /// Запрашивает у пользователя данные для создания или изменения мема
        /// </summary>
        /// <returns>DTO с введенными данными</returns>
        public MemeDto GetInputMemeData()
        {
            Console.Write("ID (0 для нового): ");
            int.TryParse(Console.ReadLine(), out int id);

            Console.Write("Название: ");
            string name = Console.ReadLine();

            Console.Write("Категория: ");
            string cat = Console.ReadLine();

            Console.Write("Актуален (1/0): ");
            bool isActual = Console.ReadLine() == "1";

            return new MemeDto { Id = id, Name = name ?? "", Category = cat ?? "", IsActual = isActual };
        }

        /// <summary>
        /// Запрашивает у пользователя айди мема для удаления/изменения
        /// </summary>
        /// <returns>Введенный ID (0 при ошибке ввода)</returns>
        public int GetSelectedMemeId()
        {
            Console.Write("Введите ID мема: ");
            int.TryParse(Console.ReadLine(), out int id);
            return id;
        }

        /// <summary>
        /// Запрашивает у пользователя название категории для фильтрации
        /// </summary>
        /// <returns>Введенная строка категории</returns>
        public string GetSelectedCategory()
        {
            Console.Write("Введите категорию: ");
            return Console.ReadLine() ?? "";
        }

        /// <summary>
        /// Выводит список мемов в консоль в виде таблицы
        /// </summary>
        /// <param name="memes">Список DTO мемов</param>
        public void DisplayMemes(List<MemeDto> memes)
        {
            Console.WriteLine(ConsoleTableFormatter.FormatTable(memes));
        }

        public void DisplayCategories(List<string> categories) { }
        public void ShowCategoryDistribution(Dictionary<string, int> gisto) { }

        /// <summary>
        /// Выводит информационное сообщение
        /// </summary>
        public void ShowMessage(string message) => Console.WriteLine(message);

        /// <summary>
        /// Выводит сообщение об ошибке
        /// </summary>
        public void ShowError(string error) => Console.WriteLine($"ОШИБКА: {error}");

        public void ClearInputs() { }
    }
}