namespace Shared
{
    public interface IViewModelHost
    {
        /// <summary>
        /// Отображает окно, соответствующее переданной модели представления.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        void Show<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel;

        /// <summary>
        /// Отображает модальное окно, соответствующее переданной модели представления.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели представления.</typeparam>
        /// <param name="viewModel">Экземпляр модели представления.</param>
        /// <returns>Результат диалогового окна или <see langword="null"/>.</returns>
        bool? ShowDialog<TViewModel>(TViewModel viewModel) where TViewModel : class, IViewModel;
    }
}