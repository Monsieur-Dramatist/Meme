using Shared;
using System;
using System.Collections.Generic;
using System.Windows;

namespace MemeApp.WPF
{
    public class ViewManager : IViewModelHost
    {
        private readonly Dictionary<IViewModel, Func<Window>> _windowFactories = new();

        public void Register(IViewModel viewModel, Func<Window> windowFactory)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));
            if (windowFactory == null)
                throw new ArgumentNullException(nameof(windowFactory));

            _windowFactories[viewModel] = windowFactory;
        }

        public void Show(IViewModel viewModel)
        {
            var window = CreateConfiguredWindow(viewModel);
            window.Show();
        }

        public bool? ShowDialog(IViewModel viewModel)
        {
            var window = CreateConfiguredWindow(viewModel);
            return window.ShowDialog();
        }

        public int Run(IViewModel viewModel)
        {
            var window = CreateConfiguredWindow(viewModel);
            var app = System.Windows.Application.Current ?? new System.Windows.Application();
            return app.Run(window);
        }

        private Window CreateConfiguredWindow(IViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            if (!_windowFactories.TryGetValue(viewModel, out var factory))
                throw new InvalidOperationException("Окно для указанной ViewModel не зарегистрировано.");

            var window = factory();
            window.DataContext = viewModel;
            return window;
        }
    }
}