using DataAccessLayer;
using MemeApp.Model;




namespace BuisnessLogic
{
public partial class Logic
    {
        public class MemeService
        {
            private readonly IRepository<Meme> repository;
            public MemeService(IRepository<Meme> repository)
            {
                this.repository = repository;
            }

            /// <summary>
            /// Добавляет новый мем. Проверяет, что название и категория заданы,
            /// и что категория существует.
            /// </summary>
            /// <param name="name">Название мема.</param>
            /// <param name="category">Название категории (описание).</param>
            /// <param name="isActual">Актуален ли мем.</param>
            /// <param name="error">Сообщение об ошибке, если добавление не удалось.</param>
            /// <returns>true, если мем добавлен.</returns>
            public bool AddMeme(string name, string category, bool isActual, out string error) //создать
            {
                error = null;

                if (string.IsNullOrWhiteSpace(name))
                {
                    error = "Название не может быть пустым";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(category))
                {
                    error = "Выберите категорию";
                    return false;
                }

                if (!EnumHelper.TryParseByDescription<Category>(category, out var enumCategory))
                {
                    error = $"Неизвестная категория: {category}";
                    return false;
                }

                Meme newMeme = new Meme
                {
                    Name = name.Trim(),
                    Category = enumCategory,
                    IsActual = isActual
                };

                try
                {
                    repository.Add(newMeme);
                    return true;
                }
                catch (Exception ex)
                {
                    error = $"Ошибка БД: {ex.Message}";
                    return false;
                }
            }

            /// <summary>
            /// Изменяет данные существующего мема. Проверяет, что мем
            /// существует, что название не пустое и что категория известна.
            /// </summary>
            /// <param name="id">Идентификатор изменяемого мема.</param>
            /// <param name="newName">Новое название.</param>
            /// <param name="newCategory">Новая категория (описание).</param>
            /// <param name="newIsActual">Новая актуальность.</param>
            /// <param name="error">Сообщение об ошибке, если изменение не удалось.</param>
            /// <returns>true, если мем изменён.</returns>
            public bool UpdateMeme(int id, string newName, string newCategory, bool newIsActual, out string error) //Обновление
            {
                error = null;

                Meme meme = repository.ReadById(id);
                if (meme == null)
                {
                    error = "Мем не найден";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(newName))
                {
                    error = "Название не может быть пустым";
                    return false;
                }

                if (!EnumHelper.TryParseByDescription<Category>(newCategory, out var enumCategory))
                {
                    error = $"Неизвестная категория: {newCategory}";
                    return false;
                }

                meme.Name = newName.Trim();
                meme.Category = enumCategory;
                meme.IsActual = newIsActual;
                try
                {
                    repository.Update(meme);
                    return true;
                }
                catch (Exception ex)
                {
                    error = $"Ошибка БД: {ex.Message}";
                    return false;
                }
            }

            /// <summary>
            /// Удаляет мем по идентификатору.
            /// </summary>
            /// <param name="id">Идентификатор мема.</param>
            /// <param name="error">Сообщение об ошибке, если мем не найден.</param>
            /// <returns>true, если мем удалён.</returns>
            public bool DeleteMeme(int id, out string error) //удаление
            {
                error = null;

                try
                {
                    repository.Delete(id);
                    return true;
                }
                catch (Exception ex)
                {
                    error = $"Ошибка БД: {ex.Message}";
                    return false;
                }
            }
        }
    }
}