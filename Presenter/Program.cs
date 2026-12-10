using BuisnessLogic;
using DataAccessLayer;
using Ninject;
using Shared;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            // 1. Создаем контейнер Ninject
            IKernel kernel = new StandardKernel(new SimpleConfigModule());

            // 2. Получаем логику (Model)
            ILogic logic = kernel.Get<ILogic>();
            IAppModel model = (IAppModel)logic;

            // 3. Создаем форму и презентер
            var form = new MemeApp.WinForms.Form1();
            var presenter = new MainPresenter((IView)form, model);

            // 4. Запускаем
            System.Windows.Forms.Application.Run(form);
        }
    }
}