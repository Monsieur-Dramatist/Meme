using DataAccessLayer;
using MemeApp.Model;
using Microsoft.EntityFrameworkCore.Metadata;
using Shared;
using System.Collections.Generic;
using static BuisnessLogic.Logic;



namespace BuisnessLogic
{
    /// <summary>
    /// Класс-фасад бизнес-логики приложения. Делегирует выполнение операций соответствующим сервисам
    /// </summary>
    public partial class Logic : ILogic
    {
        private readonly MemeReadAndFiltr _memeReadAndFiltr;
        private readonly MemeService _memeService;
        private readonly MemeStaticService _memeStaticService;

        public event Action<string>? OperationSucceeded;
        public event Action<string>? OperationFailed;
        public event Action? DataChanged;

        /// <summary>
        /// Инициализирует класс бизнес-логики и создает внутренние сервисы.
        /// </summary>
        /// <param name="repository">Репозиторий для работы с БД.</param>
        public Logic(IRepository<Meme> repository)
        {
            if (repository == null)
                throw new ArgumentNullException(nameof(repository));
            _memeService = new MemeService(repository, msg => OperationFailed?.Invoke(msg));
            _memeReadAndFiltr = new MemeReadAndFiltr(repository);
            _memeStaticService = new MemeStaticService(repository);
        }


        /// <summary>
        /// Добавляет новый мем
        /// </summary>
        /// <param name="meme">DTO нового мема</param>
        /// <returns>true, если мем добавлен</returns>
        public bool AddMeme(MemeDto meme)
        {
            bool result = _memeService.AddMeme(meme);
            if (result)
            {
                OperationSucceeded?.Invoke("Мем добавлен");
                DataChanged?.Invoke(GetMemes());
            }
            return result;
        }

        /// <summary>
        /// Обновляет существующий мем
        /// </summary>
        /// <param name="meme">DTO с обновленными данными мема</param>
        /// <returns>true, если мем успешно обновлён</returns>
        public bool UpdateMeme(MemeDto meme)
        {
            bool result = _memeService.UpdateMeme(meme);
            if (result)
            {
                OperationSucceeded?.Invoke("Мем обновлён");
                DataChanged?.Invoke(GetMemes());
            }
            return result;
        }

        /// <summary>
        /// Удаляет мем по айди
        /// </summary>
        /// <param name="id">айди мема</param>
        /// <returns>true, если мем успешно удалён</returns>
        public bool DeleteMeme(int id)
        {
            bool result = _memeService.DeleteMeme(id);
            if (result)
            {
                OperationSucceeded?.Invoke("Мем удалён");
                DataChanged?.Invoke(GetMemes());
            }
            return result;
        }

        /// <summary>
        /// Возвращает мемы с необязательными фильтрами
        /// </summary>
        public List<MemeDto> GetMemes(bool? onlyActual = null, string category = null) => _memeReadAndFiltr.GetMemes(onlyActual, category);

        /// <summary>
        /// Возвращает все мемы
        /// </summary>
        public List<MemeDto> GetAllMemes() => _memeReadAndFiltr.GetAllMemes();

        /// <summary>
        /// Возвращает словарь «описание категории - количество мемов»
        /// </summary>
        public Dictionary<string, int> GetCategoryDistribution() => _memeStaticService.GetCategoryDistribution();

        /// <summary>
        /// Возвращает описание всех категорий
        /// </summary>
        public List<string> GetCategoryNames() => _memeStaticService.GetCategoryNames();
    }
}