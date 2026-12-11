using BuisnessLogic;
using MemeApp.Model;
using Shared;
using System.Collections.Generic;
using System.Linq;

namespace Presenter
{
    /// <summary>
    /// Связывает форму и логику, отвечает за обработку событий от View,
    /// вызов методов бизнес-логики и обновление View.
    /// </summary>
    public class MainPresenter
    {
        private readonly IView _view;
        private readonly ILogic _logic;
        private bool _showingOnlyActual = false;
        private string? _currentCategory = null;

        /// <summary>
        /// Инициализирует Презентер, связывая его с View и Logic.
        /// </summary>
        /// <param name="view">Представление (форма или консоль).</param>
        /// <param name="logic">Бизнес-логика приложения.</param>
        public MainPresenter(IView view, ILogic logic)
        {
            _view = view;
            _logic = logic;
            SubscribeToEvents();
        }

        /// <summary>
        /// Подписывает методы Презентера на события View и Logic.
        /// </summary>
        private void SubscribeToEvents()
        {
            // Подписка на события View (действия пользователя)
            _view.Loaded += OnLoaded;
            _view.AddMemeRequested += OnAddMeme;
            _view.UpdateMemeRequested += OnUpdateMeme;
            _view.DeleteMemeRequested += OnDeleteMeme;
            _view.FilterActualRequested += OnFilterActual;
            _view.FilterCategoryRequested += OnFilterCategory;

            // Подписка на события Logic (результаты работы бизнес-логики)
            _logic.OperationFailed += (error) => _view.ShowError(error);
            _logic.OperationSucceeded += (msg) => _view.ShowMessage(msg);
            _logic.DataChanged += () => RefreshGrid(_logic.GetMemes(
                onlyActual: _showingOnlyActual ? true : (bool?)null,
                category: _currentCategory));
        }

        /// <summary>
        /// Обработчик загрузки View. Инициализирует тестовые данные (если база пуста),
        /// загружает категории и отправляет начальный список мемов в RefreshGrid.
        /// </summary>
        private void OnLoaded()
        {
            if (!_logic.GetAllMemes().Any())
            {
                _logic.AddMeme(new MemeDto { Name = "НЕвеселый", Category = "АИС", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "ТЕРПИ", Category = "Университет", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "Чиловый парень", Category = "Жизнь", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "Синий чебупель", Category = "Преподы", IsActual = true });
            }

            _view.DisplayCategories(_logic.GetCategoryNames());
            RefreshGrid(_logic.GetMemes(
                onlyActual: _showingOnlyActual ? true : (bool?)null,
                category: _currentCategory));
        }

        /// <summary>
        /// Обработчик запроса на добавление мема. Получает данные от View и передаёт в Logic.
        /// </summary>
        private void OnAddMeme()
        {
            MemeDto newMeme = _view.GetInputMemeData();
            _logic.AddMeme(newMeme);
        }

        /// <summary>
        /// Обработчик запроса на обновление мема. Получает данные и ID от View и передаёт в Logic.
        /// </summary>
        private void OnUpdateMeme()
        {
            MemeDto updatedMeme = _view.GetInputMemeData();
            updatedMeme.Id = _view.GetSelectedMemeId();
            _logic.UpdateMeme(updatedMeme);
        }

        /// <summary>
        /// Обработчик запроса на удаление мема. Получает ID от View и передаёт в Logic.
        /// </summary>
        private void OnDeleteMeme()
        {
            int id = _view.GetSelectedMemeId();
            _logic.DeleteMeme(id);
        }

        /// <summary>
        /// Обработчик фильтрации по актуальности. Переключает режим и передаёт актуальный список в RefreshGrid.
        /// </summary>
        private void OnFilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            RefreshGrid(_logic.GetMemes(
                onlyActual: _showingOnlyActual ? true : (bool?)null,
                category: _currentCategory));
        }

        /// <summary>
        /// Обработчик фильтрации по категории. Выбирает или сбрасывает категорию
        /// и передаёт актуальный список в RefreshGrid.
        /// </summary>
        private void OnFilterCategory()
        {
            string selected = _view.GetSelectedCategory();

            if (string.IsNullOrWhiteSpace(selected))
                _currentCategory = null;
            else if (_currentCategory == selected)
                _currentCategory = null;
            else
                _currentCategory = selected;

            RefreshGrid(_logic.GetMemes(
                onlyActual: _showingOnlyActual ? true : (bool?)null,
                category: _currentCategory));
        }

        /// <summary>
        /// Передаёт готовый список мемов напрямую во View без обращения к бизнес-логике.
        /// </summary>
        /// <param name="memes">Готовый список DTO мемов для отображения.</param>
        private void RefreshGrid(List<MemeDto> memes)
        {
            _view.DisplayMemes(memes);
        }
    }
}