using BuisnessLogic;
using DataAccessLayer;
using MemeApp.Model;
using MemeApp.WPF;
using Microsoft.EntityFrameworkCore;
using Ninject;
using Ninject.Modules;
using Presenter;
using Shared;

namespace MemeApp.Launcher
{
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Настраивает привязки зависимостей в контейнере Ninject для работы контекста БД, репозитория, логики и менеджеров представлений.
        /// </summary>
        public override void Load()
        {
            Bind<DbContextOptions<AppDbContext>>().ToMethod(context =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Admin\source\repos\Monsieur-Dramatist\Meme\DataAccessLayer\MemeDatabase.mdf;Integrated Security=True");
                return optionsBuilder.Options;
            }).InSingletonScope();

            Bind<AppDbContext>().ToSelf().InSingletonScope();
            Bind<IRepository<Meme>>().To<EntityRepository>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();
            Bind<ViewManager>().ToSelf().InSingletonScope();
            Bind<IViewModelHost>().ToMethod(ctx => ctx.Kernel.Get<ViewManager>()).InSingletonScope();
            Bind<ViewModelManager>().ToSelf().InSingletonScope();
            Bind<MainViewModel>().ToSelf();
        }
    }
}