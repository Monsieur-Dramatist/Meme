using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using BuisnessLogic;
using MemeApp.Model;

namespace Presenter
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogic _logic;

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
        public ICommand UpdateMemeCommand { get; }
        public ICommand DeleteMemeCommand { get; }
        public ICommand FilterActualCommand { get; }
        public ICommand FilterCategoryCommand { get; }

        /// <summary>
        /// Инициализирует модель представления, связывает команды с действиями и загружает начальные данные.
        /// </summary>
        /// <param name="logic">Сервис бизнес-логики приложения.</param>
        public MainViewModel(ILogic logic)
        {
            _logic = logic;

            AddMemeCommand = new RelayCommand(AddMeme);
            UpdateMemeCommand = new RelayCommand(UpdateMeme);
            DeleteMemeCommand = new RelayCommand(DeleteMeme);
            FilterActualCommand = new RelayCommand(FilterActual);
            FilterCategoryCommand = new RelayCommand(FilterCategory);

            Initialize();
        }

        /// <summary>
        /// Загружает список категорий и обновляет коллекцию мемов.
        /// </summary>
        public void Initialize()
        {
            Categories = _logic.GetCategoryNames();
            RefreshMemes();
        }

        /// <summary>
        /// Запрашивает актуальный список мемов с учётом активных фильтров и обновляет коллекцию <see cref="Memes"/>.
        /// </summary>
        private void RefreshMemes()
        {
            bool? onlyActual = _showingOnlyActual ? true : null;
            List<MemeDto> items = _logic.GetMemes(onlyActual, _activeCategoryFilter);
            Memes = new BindingList<MemeDto>(items);
        }

        /// <summary>
        /// Добавляет новый мем по введённым полям или записывает текст ошибки в <see cref="StatusMessage"/>.
        /// </summary>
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

        /// <summary>
        /// Обновляет выбранный мем по текущим значениям полей ввода и сохраняет выделение элемента.
        /// </summary>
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

        /// <summary>
        /// Удаляет выбранный мем и при успехе обновляет список и очищает поля ввода.
        /// </summary>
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

        /// <summary>
        /// Переключает фильтр отображения только актуальных мемов и обновляет список.
        /// </summary>
        private void FilterActual()
        {
            _showingOnlyActual = !_showingOnlyActual;
            RefreshMemes();
        }

        /// <summary>
        /// Включает, переключает или сбрасывает фильтр по выбранной категории и обновляет список.
        /// </summary>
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

        /// <summary>
        /// Сбрасывает поля ввода, выбранный элемент и путь к изображению.
        /// </summary>
        private void ClearInputs()
        {
            InputName = string.Empty;
            InputCategory = string.Empty;
            InputIsActual = false;
            SelectedMeme = null;
            SelectedMemeImagePath = null;
        }

        /// <summary>
        /// Ищет файл изображения мема по названию в каталоге <c>Images</c> относительно базовой директории приложения.
        /// </summary>
        /// <param name="memeName">Название мема.</param>
        /// <returns>Полный путь к найденному файлу изображения или <see langword="null"/>, если файл не найден.</returns>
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