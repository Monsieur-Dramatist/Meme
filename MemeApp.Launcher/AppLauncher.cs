/*using BuisnessLogic;
using MemeApp.ConsoleApp;
using MemeApp.WinForms;
using Ninject;
using Presenter;
using Shared;
using System;
using System.Windows.Forms;

namespace MemeApp.Launcher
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
}*/

// кароче удали старый и раскоменти этот, когда сделаешь свою часть. хотя тут тебе точно надо что-то менять
using BuisnessLogic;
using MemeApp.ConsoleApp;
using MemeApp.WinForms;
using MemeApp.WPF;
using Ninject;
using Presenter;
using Shared;
using System;
using System.Windows.Forms;

namespace MemeApp.Launcher
{
    /// <summary>
    /// Точка сборки (Composition Root) приложения
    /// </summary>
    public static class AppLauncher
    {
        /// <summary>
        /// Точка входа в приложение. Спрашивает у пользователя тип интерфейса, настраивает зависимости и запускает выбранное представление
        /// </summary>
        [STAThread]
        public static void Main(string[] args)
        {
            Console.WriteLine("Выберите представление (View):");
            Console.WriteLine("1. Консоль");
            Console.WriteLine("2. Windows Forms");
            Console.WriteLine("3. WPF");
            string choice = Console.ReadLine();

            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            if (choice == "1")
            {
                var view = new ConsoleView();
                var presenter = new MainPresenter(view, logic);
                view.Run();
            }
            else if (choice == "2")
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
                var form = new Form1();
                var presenter = new MainPresenter(form, logic);
                System.Windows.Forms.Application.Run(form);
            }
            else if (choice == "3")
            {
                var viewManager = kernel.Get<ViewManager>();
                // Когда напарник добавит ViewModelManager и MainViewModel в Presenter,
                // здесь останется зарегистрировать <MainViewModel, MainWindow> и показать ViewModel через viewManager.Show(...)
                Console.WriteLine("WPF ViewManager готов. Ожидается подключение ViewModel от напарника.");
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
            }
        }
    }
}
