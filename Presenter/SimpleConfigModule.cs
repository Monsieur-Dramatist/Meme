using BuisnessLogic;
using DataAccessLayer;
using MemeApp.Model;
using Microsoft.EntityFrameworkCore;
using Ninject.Modules;
using Presenter.ViewModels;

namespace Presenter
{
    public class SimpleConfigModule : NinjectModule
    {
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

            Bind<MainViewModel>().ToSelf(); // <-- Добавили
        }
    }
}