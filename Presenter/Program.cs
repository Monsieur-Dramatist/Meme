using BuisnessLogic;
using Ninject;
using Shared;
using System.Windows.Forms;
using MemeApp.WinForms;

namespace Presenter
{
    internal static class Program
    {
        /// <summary>
        /// Инициализирует зависимости (Ninject), создает Презентер и запускает цикл обработки сообщений WinForms
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IKernel kernel = new StandardKernel(new SimpleConfigModule());

            ILogic logic = kernel.Get<ILogic>();

            var form = new Form1(); 
            var presenter = new MainPresenter(form, logic);

            Application.Run(form);
        }
    }
}