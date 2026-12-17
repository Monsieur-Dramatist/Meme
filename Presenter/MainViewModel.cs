using BuisnessLogic;
using MemeApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Windows.Input;

namespace Presenter
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogic _logic;
        private Func<MemeDialogViewModel, bool?>? _openDialog;

        private bool _showingOnlyActual;
        private string? _activeCategoryFilter;

        private BindingList<MemeDto> _memes = new BindingList<MemeDto>();
        public BindingList<MemeDto> Memes
        {
            get => _memes;
            set => SetProperty(ref _memes, value);
        }

        private List<string> _categories = new List<string>();
        public List<string> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        private MemeDto? _selectedMeme;
        public MemeDto? SelectedMeme
        {
            get => _selectedMeme;
            set
            {
                if (SetProperty(ref _selectedMeme, value) && value != null)
                {
                    InputName = value.Name;
                    InputCategory = value.Category;
                    InputIsActual = value.IsActual;
                    SelectedMemeImagePath = ResolveImagePath(value.Name);
                }
            }
        }

        private string? _selectedCategory;
        public string? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        private string _inputName = string.Empty;
        public string InputName
        {
            get => _inputName;
            set => SetProperty(ref _inputName, value);
        }

        private string _inputCategory = string.Empty;
        public string InputCategory
        {
            get => _inputCategory;
            set => SetProperty(ref _inputCategory, value);
        }

        private bool _inputIsActual;
        public bool InputIsActual
        {
            get => _inputIsActual;
            set => SetProperty(ref _inputIsActual, value);
        }

        private string? _selectedMemeImagePath;
        public string? SelectedMemeImagePath
        {
            get => _selectedMemeImagePath;
            set => SetProperty(ref _selectedMemeImagePath, value);
        }

        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand AddMemeCommand { get; }
        public ICommand OpenAddDialogCommand { get; }
        public ICommand UpdateMemeCommand { get; }
        public ICommand DeleteMemeCommand { get; }
        public ICommand FilterActualCommand { get; }
        public ICommand FilterCategoryCommand { get; }

        public MainViewModel(ILogic logic)
        {
            _logic = logic;

            AddMemeCommand = new RelayCommand(AddMeme);
            OpenAddDialogCommand = new RelayCommand(OpenAddDialog);
            UpdateMemeCommand = new RelayCommand(UpdateMeme);
            DeleteMemeCommand = new RelayCommand(DeleteMeme);
            FilterActualCommand = new RelayCommand(FilterActual);
            FilterCategoryCommand = new RelayCommand(FilterCategory);

            Initialize();
        }

        /// <summary>Подключает обработчик открытия диалогового окна.</summary>
        public void SetDialogHandler(Func<MemeDialogViewModel, bool?> openDialog)
        {
            _openDialog = openDialog;
        }

        public void Initialize()
        {
            Categories = _logic.GetCategoryNames();
            RefreshMemes();
        }

        private void RefreshMemes()
        {
            bool? onlyActual = _showingOnlyActual ? true : null;
            List<MemeDto> items = _logic.GetMemes(onlyActual, _activeCategoryFilter);
            Memes = new BindingList<MemeDto>(items);
        }

        private void OpenAddDialog()
        {
            if (_openDialog == null)
                return;

            var dialogVm = new MemeDialogViewModel(Categories);
            if (_openDialog(dialogVm) == true)
            {
                if (_logic.AddMeme(dialogVm.Name, dialogVm.Category, dialogVm.IsActual, out string error))
                {
                    StatusMessage = string.Empty;
                    RefreshMemes();
                }
                else
                {
                    StatusMessage = error;
                }
            }
        }

        private void AddMeme()
        {
            if (_logic.AddMeme(InputName, InputCategory, InputIsActual, out string error))
            {
                StatusMessage = string.Empty;
                RefreshMemes();
                ClearInputs();
            }
            else
            {
                StatusMessage = error;
            }
        }

        private void UpdateMeme()
        {
            if (SelectedMeme == null)
            {
                StatusMessage = "Выберите мем для обновления.";
                return;
            }

            if (_logic.UpdateMeme(SelectedMeme.Id, InputName, InputCategory, InputIsActual, out string error))
            {
                StatusMessage = string.Empty;
                int updatedId = SelectedMeme.Id;
                RefreshMemes();
                SelectedMeme = Memes.FirstOrDefault(m => m.Id == updatedId);
            }
            else
            {
                StatusMessage = error;
            }
        }

        private void DeleteMeme()
        {
            if (SelectedMeme == null)
            {
                StatusMessage = "Выберите мем для удаления.";
                return;
            }

            if (_logic.DeleteMeme(SelectedMeme.Id, out string error))
            {
                StatusMessage = string.Empty;
                RefreshMemes();
                ClearInputs();
            }
            else
            {
                StatusMessage = error;
            }
        }

        private void FilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            RefreshMemes();
        }

        private void FilterCategory()
        {
            if (string.IsNullOrWhiteSpace(SelectedCategory))
            {
                _activeCategoryFilter = null;
            }
            else if (_activeCategoryFilter == SelectedCategory)
            {
                _activeCategoryFilter = null;
            }
            else
            {
                _activeCategoryFilter = SelectedCategory;
            }

            RefreshMemes();
        }

        private void ClearInputs()
        {
            InputName = string.Empty;
            InputCategory = string.Empty;
            InputIsActual = false;
            SelectedMeme = null;
            SelectedMemeImagePath = null;
        }

        private static string? ResolveImagePath(string memeName)
        {
            if (string.IsNullOrWhiteSpace(memeName))
                return null;

            string trimmed = memeName.Trim();
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] extensions = { ".jpg", ".png", ".jpeg" };

            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(baseDir, "Images", trimmed + ext);
                if (File.Exists(fullPath))
                    return fullPath;
            }

            return null;
        }
    }
}
