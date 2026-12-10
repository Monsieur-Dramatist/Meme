using DataAccessLayer;
using MemeApp.Model;
using Microsoft.EntityFrameworkCore;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MemeApp.WPF;

namespace BuisnessLogic
{
    /// <summary>
    /// Модуль конфигурации Ninject для внедрения зависимостей.
    /// Связывает интерфейсы с их конкретными реализациями (принцип D).
    /// </summary>
    public class SimpleConfigModule:NinjectModule
    {
        /// <summary>
        /// Настраивает привязки (Bind) для контекста БД и репозитория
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
        }
    }
}
