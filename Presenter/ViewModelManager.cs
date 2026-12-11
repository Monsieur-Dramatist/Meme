using System;
using Shared;

namespace Presenter
{
    public class ViewModelManager
    {
        private readonly IViewModelHost _viewHost;

        public event Action<IViewModel>? ViewModelShown;

        /// <summary>
        /// Инициализирует менеджер моделей представления с хостом отображения окон.
        /// </summary>
        /// <param name="viewHost">Хост представлений для показа окон.</param>
        public ViewModelManager(IViewModelHost viewHost)
        {
            _viewHost = viewHost ?? throw new ArgumentNullException(nameof(viewHost));
        }

        /// <summary>
        /// Открывает окно для указанной модели представления и генерирует событие <see cref="ViewModelShown"/>.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        public void ShowViewModel<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            _viewHost.Show(viewModel);
            ViewModelShown?.Invoke(viewModel);
        }

        /// <summary>
        /// Открывает диалоговое окно для указанной модели представления.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        /// <returns>Результат диалогового окна или <see langword="null"/>.</returns>
        public bool? ShowDialogViewModel<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            return _viewHost.ShowDialog(viewModel);
        }
    }
}