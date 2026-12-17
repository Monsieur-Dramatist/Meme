using System;
using Shared;

namespace Presenter
{
    public class ViewModelManager
    {
        private readonly IViewModelHost _viewHost;

        public event Action<IViewModel>? ViewModelShown;

        public ViewModelManager(IViewModelHost viewHost)
        {
            _viewHost = viewHost ?? throw new ArgumentNullException(nameof(viewHost));
        }

        public void ShowViewModel(IViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            _viewHost.Show(viewModel);
            ViewModelShown?.Invoke(viewModel);
        }

        public bool? ShowDialogViewModel(IViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            return _viewHost.ShowDialog(viewModel);
        }

        public int RunViewModel(IViewModel viewModel)
        {
            if (viewModel == null)
                throw new ArgumentNullException(nameof(viewModel));

            return _viewHost.Run(viewModel);
        }
    }
}