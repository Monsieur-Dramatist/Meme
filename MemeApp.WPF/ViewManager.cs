using Shared;
using System;
using System.Collections.Generic;
using System.Windows;

namespace MemeApp.WPF
{
    public class ViewManager: IViewModelHost
    {
        private readonly Dictionary<Type, Func<IViewModel, Window>> _factories = new();

        /// <summary>
        /// Регистрирует фабрику создания окна для указанного типа ViewModel с назначением контекста данных.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <typeparam name="TWindow">Тип окна WPF.</typeparam>
        public void Register<TViewModel, TWindow>()
            where TViewModel : class, IViewModel
            where TWindow : Window, new()
        {
            _factories[typeof(TViewModel)] = vm => new TWindow { DataContext = vm };
        }

        /// <summary>
        /// Создаёт и открывает немодальное окно для переданной ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        public void Show<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            createWindow(viewModel).Show();
        }

        /// <summary>
        /// Создаёт и открывает модальное окно для переданной ViewModel.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        /// <returns>Результат диалогового окна или <see langword="null"/>.</returns>
        public bool? ShowDialog<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            return createWindow(viewModel).ShowDialog();
        }
    }
}