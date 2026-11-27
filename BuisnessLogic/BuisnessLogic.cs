using DataAccessLayer;
using MemeApp.Model;
using Microsoft.EntityFrameworkCore.Metadata;
using Shared;
using System.Collections.Generic;
using static BuisnessLogic.Logic;



namespace BuisnessLogic
{
    /// <summary>
    /// Класс-фасад бизнес-логики приложения. Делегирует выполнение операций соответствующим сервисам.
    /// </summary>
    public partial class Logic : ILogic, IAppModel
    {
        private readonly MemeReadAndFiltr _memeReadAndFiltr;
        private readonly MemeService _memeService;
        private readonly MemeStaticService _memeStaticService;

        /// <summary>
        /// Инициализирует класс бизнес-логики и создает внутренние сервисы.
        /// </summary>
        /// <param name="repository">Репозиторий для работы с БД.</param>
        public Logic(IRepository<Meme> repository)
        {
            _memeReadAndFiltr = new MemeReadAndFiltr(repository);
            _memeService = new MemeService(repository);
            _memeStaticService = new MemeStaticService(repository);
        }
        /// <summary>
         /// Добавляет мем
         /// </summary>
         /// <param name="n"> имя </param>
         /// <param name="c"> категория </param>
         /// <param name="a"> актуальность </param>
         /// <param name="e"> сообщение об ошибке </param>
         /// <returns></returns>
        public bool AddMeme(string n, string c, bool a, out string e) => _memeService.AddMeme(n, c, a, out e);

        /// <summary>
        /// Обновляет мем
        /// </summary>
        /// <param name="id"> айди </param>
        /// <param name="n"> имя </param>
        /// <param name="c"> категория </param>
        /// <param name="a"> актуальность </param>
        /// <param name="e"> сообщение об ошибке </param>
        /// <returns></returns>
        public bool UpdateMeme(int id, string n, string c, bool a, out string e) => _memeService.UpdateMeme(id, n, c, a, out e);

        /// <summary>
        /// Удаляет мем
        /// </summary>
        /// <param name="id"> айди </param>
        /// <param name="e"> сообщение об ошибке </param>
        /// <returns></returns>
        public bool DeleteMeme(int id, out string e) => _memeService.DeleteMeme(id, out e);

        /// <summary>
        /// Возвращает мемы c необязательными фильтрами
        /// </summary>
        /// <param name="onlyActual"> только актуальные </param>
        /// <param name="category"> категория </param>
        /// <returns></returns>
        public List<MemeDto> GetMemes(bool? onlyActual = null, string category = null) => _memeReadAndFiltr.GetMemes(onlyActual, category);

        /// <summary>
        /// Возвращает все мемы
        /// </summary>
        /// <returns></returns>
        public List<MemeDto> GetAllMemes() => _memeReadAndFiltr.GetAllMemes();

        /// <summary>
        /// Возвращает словарь «описание категории → количество мемов».
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, int> GetCategoryDistribution() => _memeStaticService.GetCategoryDistribution();

        /// <summary>
        /// Возвращает описание всех категорий
        /// </summary>
        /// <returns></returns>
        public List<string> GetCategoryNames() => _memeStaticService.GetCategoryNames();

    }
}