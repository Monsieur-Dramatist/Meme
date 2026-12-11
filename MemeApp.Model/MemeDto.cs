using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MemeApp.Model
{
    public class MemeDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private string _category = string.Empty;
        private bool _isActual;

        public int Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public string Category
        {
            get => _category;
            set => SetField(ref _category, value);
        }

        public bool IsActual
        {
            get => _isActual;
            set => SetField(ref _isActual, value);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вызывает событие изменения свойства с указанием его имени.
        /// </summary>
        /// <param name="propertyName">Имя изменившегося свойства; подставляется автоматически.</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Обновляет значение поля, если оно отличается от текущего, и уведомляет подписчиков об изменении свойства.
        /// </summary>
        /// <typeparam name="T">Тип изменяемого поля.</typeparam>
        /// <param name="field">Ссылка наbacking-поле свойства.</param>
        /// <param name="value">Новое значение.</param>
        /// <param name="propertyName">Имя свойства; подставляется автоматически.</param>
        /// <returns><see langword="true"/>, если значение изменилось; иначе <see langword="false"/>.</returns>
        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}