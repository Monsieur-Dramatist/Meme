using BuisnessLogic;
using MemeApp.ConsoleApp;
using MemeApp.WinForms;
using Ninject;
using Presenter;
using Shared;
using System;
using System.Windows.Forms;

namespace MemeApp.Launcherы
{
    /// <summary>
    /// Точка сборки (Composition Root) приложения
    /// </summary>
    public static class AppLauncher
    {
        /// <summary>
        /// Точка входа в приложение. Спрашивает у пользователя тип интерфейса, настраивает зависимости и запускает Презентер
        /// </summary>
        [STAThread]
        public static void Main(string[] args)
        {
            Console.WriteLine("Выберите представление (View):");
            Console.WriteLine("1. Консоль");
            Console.WriteLine("2. Windows Forms");
            string choice = Console.ReadLine();

            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            if (choice == "1")
            {
                var view = new ConsoleView(); // Если тут ошибка, значит namespace в ConsoleView.cs другой!
                var presenter = new MainPresenter(view, logic);
                view.Run();
            }
            else if (choice == "2")
            {
                // Прописываем System.Windows.Forms полностью, чтобы не было неоднозначности
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
                var form = new Form1();
                var presenter = new MainPresenter(form, logic);
                System.Windows.Forms.Application.Run(form);
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
            }
        }
    }
}