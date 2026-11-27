using System;
using System.Collections.Generic;
using MemeApp.Model;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления для консольного приложения для управления консолью
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Событие: консоль загружена и готова к работе
        /// </summary>
        event Action? Loaded;

        /// <summary>
        /// Событие: пользователь запросил добавление мема
        /// </summary>
        event Action? AddMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил удаление мема
        /// </summary>
        event Action? DeleteMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил обновление мема
        /// </summary>
        event Action? UpdateMemeRequested;

        /// <summary>
        /// Событие: пользователь запросил фильтр по актуальности
        /// </summary>
        event Action? FilterActualRequested;

        /// <summary>
        /// Событие: пользователь запросил фильтр по категории
        /// </summary>
        event Action? FilterCategoryRequested;


        /// <summary>
        /// Отображает главное меню в консоли
        /// </summary>
        void ShowMenu();

        /// <summary>
        /// Отображает список мемов в виде таблицы
        /// </summary>
        /// <param name="memes">Список мемов для отображения.</param>
        void ShowMemes(List<MemeDto> memes);

        /// <summary>
        /// Отображает сообщение пользователю.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);

        /// <summary>
        /// Отображает гистограмму распределения мемов по категориям.
        /// </summary>
        /// <param name="gisto">Словарь с количеством мемов по категориям.</param>
        void ShowCategoryDistribution(Dictionary<string, int> gisto);


        /// <summary>
        /// Получает введенное название мема
        /// </summary>
        string InputName { get; }

        /// <summary>
        /// Получает введенную категорию
        /// </summary>
        string InputCategory { get; }

        /// <summary>
        /// Получает введенную актуальность
        /// </summary>
        bool InputIsActual { get; }

        /// <summary>
        /// Получает введенный идентификатор
        /// </summary>
        int InputId { get; }
    }
}