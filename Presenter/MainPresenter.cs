using Shared;
using System.Collections.Generic;
using System.Linq;
using MemeApp.Model;

namespace Presenter
{
    /// <summary>
    /// Презентер, связывающий форму и логику.
    /// </summary>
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

        private void SubscribeToEvents()
        {
            _view.Loaded += OnLoaded;
            _view.AddMemeRequested += OnAddMeme;
            _view.UpdateMemeRequested += OnUpdateMeme;
            _view.DeleteMemeRequested += OnDeleteMeme;
            _view.FilterActualRequested += OnFilterActual;
            _view.FilterCategoryRequested += OnFilterCategory;
        }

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

        private void OnAddMeme()
        {
            if (_model.AddMeme(_view.InputName, _view.InputCategory, _view.InputIsActual, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        private void OnUpdateMeme()
        {
            if (_model.UpdateMeme(_view.InputId, _view.InputName, _view.InputCategory, _view.InputIsActual, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        private void OnDeleteMeme()
        {
            if (_model.DeleteMeme(_view.InputId, out string error))
            {
                RefreshGrid();
            }
            else _view.ShowMessage(error);
        }

        private void OnFilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            RefreshGrid();
        }

        private void OnFilterCategory()
        {
            string selected = _view.InputCategory;
            if (string.IsNullOrWhiteSpace(selected)) _currentCategory = null;
            else if (_currentCategory == selected) _currentCategory = null;
            else _currentCategory = selected;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            _view.ShowMemes(_model.GetMemes(onlyActual: _showingOnlyActual ? true : (bool?)null, category: _currentCategory));
        }
    }
}