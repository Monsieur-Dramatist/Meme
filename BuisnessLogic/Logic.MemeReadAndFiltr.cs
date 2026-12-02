using DataAccessLayer;
using MemeApp.Model;
using Shared;




namespace BuisnessLogic
{
public partial class Logic
    {
        public class MemeReadAndFiltr
        {
            private readonly IRepository<Meme> repository;
            /// <summary>
            /// Конструктор бизнес-логики. Принимает репозиторий через DI (внедрение зависимостей)
            /// <param name="repository">Репозиторий для работы с базой данных.</param>
            public MemeReadAndFiltr(IRepository<Meme> repository)
            {
                this.repository = repository;
            }

            /// <summary>Возвращает все мемы. Обёртка над <see cref="GetMemes"/>.</summary
            public List<MemeDto> GetAllMemes() => GetMemes();

            /// <summary>
            /// Возвращает мемы выбранной категории.
            /// Обёртка над <see cref="GetMemes"/>.
            /// </summary>
            /// <param name="categoryName">Название категории.</param>
            public List<MemeDto> GetMemesByCategory(string categoryName) => GetMemes(category: categoryName);

            /// <summary>
            /// Возвращает мемы по признаку актуальности.
            /// Обёртка над <see cref="GetMemes"/>.
            /// </summary>
            /// <param name="isActual">true — актуальные, false — неактуальные.</param>
            public List<MemeDto> GetMemesByActualStatus(bool isActual) => GetMemes(onlyActual: isActual);

            /// <summary>
            /// Единый метод чтения мемов с необязательными фильтрами.
            /// Все остальные методы чтения (<see cref="GetAllMemes"/>,
            /// <see cref="GetMemesByCategory"/>, <see cref="GetMemesByActualStatus"/>)
            /// — тонкие обёртки над этим методом.
            ///
            /// Возвращает <see cref="MemeDto"/>: категория уже преобразована
            /// в строку через <see cref="EnumHelper.GetDescription"/>.
            /// </summary>
            /// <param name="onlyActual">
            /// true — только актуальные; null — без фильтра по актуальности.
            /// </param>
            /// <param name="category">
            /// Название категории; null или пусто — без фильтра по категории.
            /// </param>
            public List<MemeDto> GetMemes(bool? onlyActual = null, string category = null)
            {
                IEnumerable<Meme> query = repository.Readall();

                if (onlyActual == true)
                    query = query.Where(m => m.IsActual);

                if (!string.IsNullOrWhiteSpace(category) &&
                    EnumHelper.TryParseByDescription<Category>(category, out var cat))
                {
                    query = query.Where(m => m.Category == cat);
                }

                return query.Select(m => new MemeDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Category = EnumHelper.GetDescription(m.Category),
                    IsActual = m.IsActual
                }).ToList();
            }
        }
    }
}