using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MemeApp.Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Управляет подключением и таблицами бд
    /// </summary>
    public class AppDbContext:DbContext
    {
        public DbSet<Meme> Memes { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр
        /// </summary>
        /// <param name="options">Настройки подключения к БД.</param>
        public AppDbContext(DbContextOptions<AppDbContext>  options) : base(options)
        {
            Database.EnsureCreated();
        }

    }
}
