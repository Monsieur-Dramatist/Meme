using System;
using System.Collections.Generic;
using System.Windows.Input;

namespace Presenter
{
    /// <summary>
    /// Модель представления диалогового окна добавления мема.
    /// </summary>
    public class MemeDialogViewModel : BaseViewModel
    {
        private string _name = string.Empty;
        private string _category = string.Empty;
        private bool _isActual;

        public event Action<bool>? RequestClose;

        /// <summary>Название мема.</summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>Категория мема.</summary>
        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        /// <summary>Признак актуальности мема.</summary>
        public bool IsActual
        {
            get => _isActual;
            set => SetProperty(ref _isActual, value);
        }

        /// <summary>Список доступных категорий.</summary>
        public List<string> Categories { get; }

        /// <summary>Команда сохранения.</summary>
        public ICommand ConfirmCommand { get; }

        /// <summary>Команда отмены.</summary>
        public ICommand CancelCommand { get; }

        /// <summary>Создаёт модель диалога с указанным списком категорий.</summary>
        public MemeDialogViewModel(List<string> categories)
        {
            Categories = categories;
            ConfirmCommand = new RelayCommand(() => RequestClose?.Invoke(true));
            CancelCommand = new RelayCommand(() => RequestClose?.Invoke(false));
        }
    }
}