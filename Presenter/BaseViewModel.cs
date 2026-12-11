using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Shared;

namespace Presenter
{
    public abstract class BaseViewModel : INotifyPropertyChanged, IViewModel
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Генерирует событие <see cref="PropertyChanged"/> при изменении свойства модели представления.
        /// </summary>
        /// <param name="propertyName">Имя изменившегося свойства; подставляется автоматически.</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Записывает новое значение в поле при его отличии от текущего и вызывает уведомление об изменении свойства.
        /// </summary>
        /// <typeparam name="T">Тип значения поля.</typeparam>
        /// <param name="field">Ссылка на поле.</param>
        /// <param name="value">Новое значение.</param>
        /// <param name="propertyName">Имя свойства; подставляется автоматически.</param>
        /// <returns><see langword="true"/>, если значение было обновлено; иначе <see langword="false"/>.</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}