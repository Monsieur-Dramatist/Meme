using BuisnessLogic;
using DataAccessLayer;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MemeApp.ConsoleApp
{
    internal class Program
    {
        private readonly ILogic bl;

        /// <summary>
        /// Конструктор консольного приложения. Принимает бизнес-логику (DI).
        /// </summary>
        public Program(ILogic logic)
        {
            bl = logic;
        }

        /// <summary>
        /// Возвращает текст главного меню для вывода в консоль.
        /// </summary>
        string ShowMainMenu()
        {
            string mainMenuText = "Главное меню:" +
                    "\n1. Добавить новый мем" + 
                    "\n2. Удалить мем" +
                    "\n3. Изменить мем" +
                    "\n4. Вывести список актуальных мемов" +
                    "\n5. Вывести список всех мемов в виде таблицы" + 
                    "\n6. Вывести список всех мемов по категориям" + 
                    "\n7. Выход";
            return mainMenuText;
        }

        /// <summary>
        /// Ждёт нажатия Enter и очищает консоль.
        /// </summary>
        void Stop()
        {
            Console.WriteLine("Нажмите Enter для продолжения");
            Console.ReadLine();
            Console.Clear();
        }

        /// <summary>
        /// Считывает номер пункта меню в диапазоне [min, max].
        /// Повторяет ввод, пока не будет получено корректное число.
        /// </summary>
        int ReadMenuChoice(int min, int max, string text = "Введите номер пункта: ")
        {
            while (true)
            {
                Console.WriteLine(text);
                string menuUserChoiceString = Console.ReadLine().Trim();

                if (int.TryParse(menuUserChoiceString, out int menuUserChoice)
                    && menuUserChoice >= min && menuUserChoice <= max)
                {
                    return menuUserChoice;
                }
                Console.WriteLine($"Неверный ввод. Введите число от {min} до {max}.");
            }
        }

        /// <summary>
        /// Считывает целое число. Повторяет запрос при ошибке ввода.
        /// </summary>
        int ReadInt(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine()?.Trim() ?? "";

                if (int.TryParse(input, out int number))
                    return number;

                Console.WriteLine("Неверный ввод. Введите целое число.");
            }
        }

        /// <summary>
        /// Считывает булево значение: 1 — да, 0 — нет.
        /// </summary>
        bool ReadBool(string text)
        {
            while (true)
            {
                Console.Write(text + " (1 — да, 0 — нет): ");
                string input = Console.ReadLine()?.Trim() ?? "";

                if (input == "1") return true;
                if (input == "0") return false;

                Console.WriteLine("Неверный ввод. Введите 1 или 0.");
            }
        }

        /// <summary>
        /// Предлагает пользователю выбрать категорию из списка,
        /// полученного через <see cref="Logic.GetCategoryNames"/>.
        /// </summary>
        string AskCategory()
        {
            var categories = bl.GetCategoryNames();

            Console.WriteLine("Выберите категорию:");
            for (int i = 0; i < categories.Count; i++)
                Console.WriteLine($"{i + 1}. {categories[i]}");

            int index = ReadMenuChoice(1, categories.Count) - 1;
            return categories[index];
        }

        /// <summary>
        /// Точка входа. Реализует меню из 7 пунктов.
        /// Для каждой операции вызывает соответствующий метод
        /// <see cref="Logic"/> и выводит результат.
        /// </summary>
        static void Main(string[] args)

        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();

            Program app = new Program(logic); // Передаем логику в конструктор
            app.Run(); // Запускаем основной цикл
        }

        /// <summary>
        /// Запускает основной цикл работы консольного приложения, инициализирует базу данных мемами, если она пуста
        /// </summary>
        public void Run()
        {
            if (!bl.GetAllMemes().Any())
            {
                bl.AddMeme("НЕвеселый", "АИС", true, out _);
                bl.AddMeme("ТЕРПИ", "Университет", true, out _);
                bl.AddMeme("Чиловый парень", "Жизнь", true, out _);
                bl.AddMeme("Синий чебупель", "Преподы", true, out _);
            }
            bool isMenuActive = true;

            while (isMenuActive)
            {
                Console.WriteLine(ShowMainMenu());
                int mainMenuUserChoice = ReadMenuChoice(1, 7);
                Console.Clear();

                switch (mainMenuUserChoice)
                {
                    case 1:
                        Console.WriteLine("Добавление нового мема");
                        Console.WriteLine("Введите название мема:");
                        string name = Console.ReadLine().Trim();
                        string categoryForAdd = AskCategory();
                        bool isActualForAdd = ReadBool("Мем актуален?");

                        if (bl.AddMeme(name, categoryForAdd, isActualForAdd, out string errorInAdd))
                        {
                            Console.WriteLine("Мем успешно добавлен");
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: {errorInAdd}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Удаление мема");
                        Console.WriteLine("\nВсе мемы:");
                        var memes = bl.GetAllMemes();
                        string table = ConsoleTableFormatter.FormatTable(memes);
                        Console.WriteLine(table);

                        int deleteMenuChoice = ReadInt("Введите id мема для его удаления или 0, чтобы выйти в меню: ");
                        if (deleteMenuChoice == 0)
                        {
                            Console.WriteLine("Вы выбрали выйти в главное меню");
                            break;
                        }
                        if (bl.DeleteMeme(deleteMenuChoice, out string errorInDelete))
                        {
                            Console.WriteLine("Мем успешно удалён");
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: {errorInDelete}");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Изменение мема");
                        Console.WriteLine("\nВсе мемы:");
                        // Заново получаем актуальную таблицу для изменения
                        var memesForUpdate = bl.GetAllMemes();
                        Console.WriteLine(ConsoleTableFormatter.FormatTable(memesForUpdate));

                        int updateId = ReadInt("Введите id мема для его изменения или 0, чтобы выйти в меню:");
                        if (updateId == 0)
                        {
                            Console.WriteLine("Вы выбрали выйти в главное меню");
                            break;
                        }

                        Console.WriteLine("Введите новое название:");
                        string newName = Console.ReadLine().Trim();

                        string newCategory = AskCategory();
                        bool newIsActual = ReadBool("Мем актуален?");

                        if (bl.UpdateMeme(updateId, newName, newCategory, newIsActual, out string errorInUpdate))
                        {
                            Console.WriteLine("Мем успешно изменён");
                        }
                        else
                        {
                            Console.WriteLine($"Ошибка: {errorInUpdate}");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Актуальные мемы:");
                        var actualMemes = bl.GetMemes(onlyActual: true);
                        if (actualMemes.Count == 0)
                        {
                            Console.WriteLine("Актуальных мемов нет.");
                        }
                        else
                        {
                            foreach (var m in actualMemes)
                            {
                                Console.WriteLine($"{m.Id}. {m.Name} | {m.Category}");
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("Список всех мемов");
                        var allMemes = bl.GetAllMemes();
                        Console.WriteLine(ConsoleTableFormatter.FormatTable(allMemes));
                        break;

                    case 6:
                        Console.WriteLine("Гистограмма распределения мемов по категориям:");
                        Dictionary<string, int> gisto = bl.GetCategoryDistribution();
                        if (gisto.Count == 0)
                        {
                            Console.WriteLine("Нет мемов");
                        }
                        foreach (KeyValuePair<string, int> pair in gisto)
                        {
                            Console.WriteLine($"{pair.Key}: {pair.Value}");
                        }
                        break;

                    case 7:
                        Console.WriteLine("До новых встреч!");
                        isMenuActive = false;
                        break;
                }
                Stop();
            }
        }
    }
}