using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Shared
{
    /// <summary>
    /// DTO (Data Transfer Object) для передачи данных о меме. Реализует INotifyPropertyChanged для привязки данных в WPF (MVVM)
    /// </summary>
    public class MemeDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private string _category = string.Empty;
        private bool _isActual;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value);
        }

        public bool IsActual
        {
            get => _isActual;
            set => SetProperty(ref _isActual, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}