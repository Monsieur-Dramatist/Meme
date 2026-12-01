using DataAccessLayer;
using MemeApp.Model;


//проверка проверка

namespace BuisnessLogic
{
public partial class Logic
    {
        public class MemeStaticService
        {
            private readonly IRepository<Meme> repository;
            /// <summary>
            /// Конструктор бизнес-логики. Принимает репозиторий через DI (внедрение зависимостей)
            /// <param name="repository">Репозиторий для работы с базой данных.</param>
            public MemeStaticService(IRepository<Meme> repository)
            {
                this.repository = repository;
            }
            //Бизнес функция 1: распределение по категориям
            /// <summary>
            /// Бизнес-функция: распределение мемов по категориям. Возвращает словарь «описание категории → количество мемов».
            /// </summary>
            public Dictionary<string, int> GetCategoryDistribution()
            {
                return repository.Readall()
                   .GroupBy(m => m.Category)
                   .ToDictionary(g => EnumHelper.GetDescription(g.Key), g => g.Count());
            }

            //для ComboBox
            /// <summary>
            /// Возвращает список описаний всех категорий.
            /// Используется для ComboBox в форме и для меню в консоли.
            /// </summary>
            public List<string> GetCategoryNames()
            {
                return EnumHelper.GetDescriptions<Category>();
            }
        }
    }
}