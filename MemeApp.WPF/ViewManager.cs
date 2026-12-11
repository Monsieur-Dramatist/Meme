using Shared;
using System;
using System.Collections.Generic;
using System.Windows;

namespace MemeApp.WPF
{
    public class ViewManager : IViewModelHost
    {
        private readonly Dictionary<Type, Func<IViewModel, Window>> _factories = new();

        /// <summary>
        /// Регистрирует фабрику создания окна для указанного типа ViewModel с назначением контекста данных.
        /// </summary>
        public void Register<TViewModel, TWindow>()
            where TViewModel : class, IViewModel
            where TWindow : Window, new()
        {
            _factories[typeof(TViewModel)] = vm => new TWindow { DataContext = vm };
        }

        /// <summary>
        /// Создаёт и открывает немодальное окно для переданной ViewModel.
        /// </summary>
        public void Show<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            createWindow(viewModel).Show();
        }

        /// <summary>
        /// Создаёт и открывает модальное окно для переданной ViewModel.
        /// </summary>
        public bool? ShowDialog<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            return createWindow(viewModel).ShowDialog();
        }

        /// <summary>
        /// Создаёт окно для переданной ViewModel и запускает главный цикл сообщений WPF до закрытия окна.
        /// </summary>
        public int Run<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            var window = createWindow(viewModel);
            var app = System.Windows.Application.Current ?? new System.Windows.Application();
            return app.Run(window);
        }
    }
}