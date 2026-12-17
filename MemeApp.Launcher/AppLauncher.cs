using BuisnessLogic;
using MemeApp.ConsoleApp;
using MemeApp.WinForms;
using MemeApp.WPF;
using Ninject;
using Presenter;
using Shared;
using System;
using System.Linq;

namespace MemeApp.Launcher
{
    /// <summary>
    /// Точка сборки (Composition Root) приложения
    /// </summary>
    public static class AppLauncher
    {
        /// <summary>
        /// Точка входа в приложение. Запрашивает у пользователя тип интерфейса, настраивает зависимости через Ninject и запускает выбранное представление.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        [STAThread]
        public static void Main(string[] args)
        {
            Console.WriteLine("Выберите представление (View):");
            Console.WriteLine("1. Консоль");
            Console.WriteLine("2. Windows Forms");
            Console.WriteLine("3. WPF");
            string? choice = Console.ReadLine()?.Trim();

            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            if (choice == "1")
            {
                var consoleApp = new Program(logic);
                consoleApp.Run();
            }
            else if (choice == "2")
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                var form = new Form1();
                IAppModel? appModel = kernel.TryGet<IAppModel>() ?? logic as IAppModel;

                if (appModel != null)
                {
                    _ = new MainPresenter(form, appModel);
                }

                System.Windows.Forms.Application.Run(form);
            }
            else if (choice == "3")
            {
                var viewModelManager = kernel.Get<ViewModelManager>();
                var viewManager = kernel.Get<ViewManager>();
                var mainViewModel = kernel.Get<MainViewModel>();

                mainViewModel.SetDialogHandler(dialogVm =>
                {
                    viewManager.Register(dialogVm, () =>
                    {
                        var dialogWindow = new MemeDialogWindow();
                        dialogVm.RequestClose += result =>
                        {
                            if (dialogWindow.IsLoaded && System.Windows.Interop.ComponentDispatcher.IsThreadModal)
                            {
                                dialogWindow.DialogResult = result;
                            }
                            else
                            {
                                dialogWindow.Close();
                            }
                        };
                        return dialogWindow;
                    });
                    return viewModelManager.ShowDialogViewModel(dialogVm);
                });

                viewManager.Register(mainViewModel, () => new MainWindow());
                viewModelManager.RunViewModel(mainViewModel);
            }
        }
    }
}