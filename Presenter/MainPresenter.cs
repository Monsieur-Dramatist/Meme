using Shared;
using System.Collections.Generic;
using System.Linq;
using MemeApp.Model;

namespace Presenter
{
    /// <summary>
    /// Инициализирует презентер с заданными представлением и моделью и подписывается на события представления.
    /// </summary>
    /// <param name="view">Экземпляр представления.</param>
    /// <param name="model">Экземпляр модели приложения.</param>
    public class MainPresenter
    {
        private readonly IView _view;
        private readonly IAppModel _model;
        private bool _showingOnlyActual = false;
        private string? _currentCategory = null;

        public MainPresenter(IView view, IAppModel model)
        {
            _view = view;
            _model = model;
            SubscribeToEvents();
        }

        /// <summary>
        /// Подписывает обработчики презентера на события представления.
        /// </summary>
        private void SubscribeToEvents()
        {
            _view.Loaded += OnLoaded;
            _view.AddMemeRequested += OnAddMeme;
            _view.UpdateMemeRequested += OnUpdateMeme;
            _view.DeleteMemeRequested += OnDeleteMeme;
            _view.FilterActualRequested += OnFilterActual;
            _view.FilterCategoryRequested += OnFilterCategory;
        }

        /// <summary>
        /// Обрабатывает загрузку представления: заполняет модель стартовыми данными при пустом списке и обновляет таблицу.
        /// </summary>
        private void OnLoaded()
        {
            if (!_model.GetAllMemes().Any())
            {
                _model.AddMeme("НЕвеселый", "АИС", true, out _);
                _model.AddMeme("ТЕРПИ", "Университет", true, out _);
                _model.AddMeme("Чиловый парень", "Жизнь", true, out _);
                _model.AddMeme("Синий чебупель", "Преподы", true, out _);
            }
            RefreshGrid();
        }

        /// <summary>
        /// Обрабатывает запрос на добавление нового мема по данным из представления и обновляет список или выводит сообщение об ошибке.
        /// </summary>
        private void OnAddMeme()
        {
            if (_model.AddMeme(_view.InputName, _view.InputCategory, _view.InputIsActual, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        /// <summary>
        /// Обрабатывает запрос на обновление выбранного мема и обновляет таблицу или выводит сообщение об ошибке.
        /// </summary>
        private void OnUpdateMeme()
        {
            if (_model.UpdateMeme(_view.InputId, _view.InputName, _view.InputCategory, _view.InputIsActual, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        /// <summary>
        /// Обрабатывает запрос на удаление выбранного мема и обновляет таблицу или выводит сообщение об ошибке.
        /// </summary>
        private void OnDeleteMeme()
        {
            if (_model.DeleteMeme(_view.InputId, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        /// <summary>
        /// Переключает режим фильтрации только по актуальным мемам и обновляет отображаемый список.
        /// </summary>
        private void OnFilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            RefreshGrid();
        }

        /// <summary>
        /// Переключает или сбрасывает фильтр по выбранной категории и обновляет отображаемый список.
        /// </summary>
        private void OnFilterCategory()
        {
            string selected = _view.InputCategory;
            if (string.IsNullOrWhiteSpace(selected)) _currentCategory = null;
            else if (_currentCategory == selected) _currentCategory = null;
            else _currentCategory = selected;
            RefreshGrid();
        }

        /// <summary>
        /// Запрашивает отфильтрованный список мемов из модели и передаёт его в представление для отображения.
        /// </summary>
        private void RefreshGrid()
        {
            _view.ShowMemes(_model.GetMemes(onlyActual: _showingOnlyActual ? true : (bool?)null, category: _currentCategory));
        }
    }
}