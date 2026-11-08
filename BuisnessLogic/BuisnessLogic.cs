using DataAccessLayer;
using MemeApp.Model;
using System.Collections.Generic;




namespace BuisnessLogic
{
    /// <summary>
    /// Класс-фасад бизнес-логики приложения. Делегирует выполнение операций соответствующим сервисам.
    /// </summary>
    public partial class Logic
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

        public bool AddMeme(string n, string c, bool a, out string e) => _memeService.AddMeme(n, c, a, out e);
        public bool UpdateMeme(int id, string n, string c, bool a, out string e) => _memeService.UpdateMeme(id, n, c, a, out e);
        public bool DeleteMeme(int id, out string e) => _memeService.DeleteMeme(id, out e);

        public List<MemeDto> GetMemes(bool? onlyActual = null, string category = null) => _memeReadAndFiltr.GetMemes(onlyActual, category);
        public List<MemeDto> GetAllMemes() => _memeReadAndFiltr.GetAllMemes();

        public Dictionary<string, int> GetCategoryDistribution() => _memeStaticService.GetCategoryDistribution();
        public List<string> GetCategoryNames() => _memeStaticService.GetCategoryNames();
    }
}