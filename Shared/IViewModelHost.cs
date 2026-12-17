namespace Shared
{
    public interface IViewModelHost
    {
        void Show(IViewModel viewModel);
        bool? ShowDialog(IViewModel viewModel);
        int Run(IViewModel viewModel);
    }
}
