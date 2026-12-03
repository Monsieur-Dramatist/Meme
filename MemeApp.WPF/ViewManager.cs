using Shared;
using System;
using System.Collections.Generic;
using System.Windows;

namespace MemeApp.WPF
{
    public class ViewManager
    {
        private readonly Dictionary<Type, Func<IViewModel, Window>> _factories = new();

        public void Register<TViewModel, TWindow>()
            where TViewModel : class, IViewModel
            where TWindow : Window, new()
        {
            _factories[typeof(TViewModel)] = vm => new TWindow { DataContext = vm };
        }

        public void Show<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            createWindow(viewModel).Show();
        }

        public bool? ShowDialog<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (!_factories.TryGetValue(typeof(TViewModel), out var createWindow))
                throw new InvalidOperationException($"Окно для {typeof(TViewModel).Name} не зарегистрировано.");

            return createWindow(viewModel).ShowDialog();
        }
    }
}