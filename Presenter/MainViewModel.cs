using BuisnessLogic;
using Presenter.Infrastructure;
using Shared;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace Presenter.ViewModels
{
    /// <summary>
    /// ViewModel для главного окна приложения (WPF).
    /// Связывает данные из бизнес-логики (ILogic) с UI через привязки.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogic _logic;

        // --- Коллекции для UI ---
        private BindingList<MemeDto> _memes;
        public BindingList<MemeDto> Memes
        {
            get => _memes;
            set => SetProperty(ref _memes, value);
        }

        private List<string> _categories;
        public List<string> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        // --- Выбранные элементы ---
        private MemeDto? _selectedMeme;
        public MemeDto? SelectedMeme
        {
            get => _selectedMeme;
            set
            {
                if (SetProperty(ref _selectedMeme, value))
                {
                    // При выборе мема заполняем поля ввода
                    if (value != null)
                    {
                        InputName = value.Name;
                        InputCategory = value.Category;
                        InputIsActual = value.IsActual;
                        SelectedMemeImagePath = $"pack://application:,,,/Images/{value.Name}.jpg";
                    }
                }
            }
        }

        private string? _selectedCategory;
        public string? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        // --- Поля ввода ---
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

        // --- Команды ---
        public ICommand AddMemeCommand { get; }
        public ICommand UpdateMemeCommand { get; }
        public ICommand DeleteMemeCommand { get; }
        public ICommand FilterActualCommand { get; }
        public ICommand FilterCategoryCommand { get; }

        private bool _showingOnlyActual = false;

        /// <summary>
        /// Конструктор ViewModel. Инициализирует команды и загружает данные.
        /// </summary>
        public MainViewModel(ILogic logic)
        {
            _logic = logic;

            AddMemeCommand = new RelayCommand(OnAddMeme);
            UpdateMemeCommand = new RelayCommand(OnUpdateMeme);
            DeleteMemeCommand = new RelayCommand(OnDeleteMeme);
            FilterActualCommand = new RelayCommand(OnFilterActual);
            FilterCategoryCommand = new RelayCommand(OnFilterCategory);

            LoadData();
        }

        private void LoadData()
        {
            Categories = _logic.GetCategoryNames();
            LoadMemes();

            // Заполняем базу тестовыми данными, если она пуста
            if (Memes.Count == 0)
            {
                _logic.AddMeme(new MemeDto { Name = "НЕвеселый", Category = "АИС", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "ТЕРПИ", Category = "Университет", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "Чиловый парень", Category = "Жизнь", IsActual = true });
                _logic.AddMeme(new MemeDto { Name = "Синий чебупель", Category = "Преподы", IsActual = true });
                LoadMemes();
            }
        }

        private void LoadMemes()
        {
            var memesList = _logic.GetMemes(onlyActual: _showingOnlyActual ? true : null, category: _selectedCategory);
            Memes = new BindingList<MemeDto>(memesList);
        }

        private void OnAddMeme()
        {
            var newMeme = new MemeDto
            {
                Name = InputName,
                Category = InputCategory,
                IsActual = InputIsActual
            };
            _logic.AddMeme(newMeme);
            LoadMemes();
            ClearInputs();
        }

        private void OnUpdateMeme()
        {
            if (SelectedMeme == null) return;

            var updatedMeme = new MemeDto
            {
                Id = SelectedMeme.Id,
                Name = InputName,
                Category = InputCategory,
                IsActual = InputIsActual
            };
            _logic.UpdateMeme(updatedMeme);
            LoadMemes();
        }

        private void OnDeleteMeme()
        {
            if (SelectedMeme == null) return;

            _logic.DeleteMeme(SelectedMeme.Id);
            LoadMemes();
        }

        private void OnFilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            LoadMemes();
        }

        private void OnFilterCategory()
        {
            LoadMemes();
        }

        private void ClearInputs()
        {
            InputName = string.Empty;
            InputCategory = string.Empty;
            InputIsActual = false;
            SelectedMemeImagePath = null;
        }
    }
}