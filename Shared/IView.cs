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

        // Методы для получения данных от пользователя (Presenter <- View)
        // Это решает проблему "что-то не так передаем"
        MemeDto GetInputMemeData();
        int GetSelectedMemeId();
        string GetSelectedCategory();


        // Методы обновления интерфейса (вызываются из Presenter)
        // Методы для отрисовки (Presenter -> View)
        void DisplayMemes(List<MemeDto> memes);
        void DisplayCategories(List<string> categories);
        void ShowCategoryDistribution(Dictionary<string, int> gisto);
        void ShowMessage(string message);
        void ShowError(string error);
        void ClearInputs();
    }
}