using System;
using System.Collections.Generic;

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
        /// Собирает данные из полей ввода и возвращает их в виде DTO
        /// </summary>
        /// <returns>MemeDto с данными</returns>
        MemeDto GetInputMemeData();

        /// <summary>
        /// Возвращает идентификатор мема, выбранного в интерфейсе
        /// </summary>
        /// <returns>ID выбранного мема или 0, если ничего не выбрано</returns>
        int GetSelectedMemeId();

        /// <summary>
        /// Возвращает выбранную пользователем категорию
        /// </summary>
        /// <returns>Название категории</returns>
        string GetSelectedCategory();


        /// <summary>
        /// Отображает список мемов в интерфейсе
        /// </summary>
        /// <param name="memes">Список DTO мемов для отображения</param>
        void DisplayMemes(List<MemeDto> memes);

        /// <summary>
        /// Заполняет список доступных категорий
        /// </summary>
        /// <param name="categories">Список названий категорий</param>
        void DisplayCategories(List<string> categories);

        /// <summary>
        /// Отображает гистограмму распределения мемов по категориям
        /// </summary>
        /// <param name="gisto">Словарь с количеством мемов по категориям</param>
        void ShowCategoryDistribution(Dictionary<string, int> gisto);

        /// <summary>
        /// Отображает сообщение пользователю
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        void ShowMessage(string message);

        /// <summary>
        /// Отображает сообщение об ошибке пользователю.
        /// </summary>
        /// <param name="error">Текст ошибки</param>
        void ShowError(string error);

        /// <summary>
        /// Очищает поля ввода после успешного действия
        /// </summary>
        void ClearInputs();
    }
}