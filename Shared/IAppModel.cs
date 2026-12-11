using MemeApp.Model;
using System.Collections.Generic;

namespace Shared
{
    ///<summary>
    ///Интерфейс бизнес-логики
    ///</summary>
    public interface IAppModel
    {
        /// <summary>
        /// Добавляет новый мем в хранилище.
        /// </summary>
        /// <param name="name">Название мема.</param>
        /// <param name="category">Категория мема.</param>
        /// <param name="isActual">Признак актуальности мема.</param>
        /// <param name="error">Сообщение об ошибке при неудаче.</param>
        /// <returns><see langword="true"/>, если добавление прошло успешно; иначе <see langword="false"/>.</returns>
        bool AddMeme(string name, string category, bool isActual, out string error);

        /// <summary>
        /// Обновляет данные существующего мема по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мема.</param>
        /// <param name="newName">Новое название мема.</param>
        /// <param name="newCategory">Новая категория мема.</param>
        /// <param name="newIsActual">Новый признак актуальности.</param>
        /// <param name="error">Сообщение об ошибке при неудаче.</param>
        /// <returns><see langword="true"/>, если обновление прошло успешно; иначе <see langword="false"/>.</returns>
        bool UpdateMeme(int id, string newName, string newCategory, bool newIsActual, out string error);

        /// <summary>
        /// Удаляет мем по указанному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор мема.</param>
        /// <param name="error">Сообщение об ошибке при неудаче.</param>
        /// <returns><see langword="true"/>, если удаление прошло успешно; иначе <see langword="false"/>.</returns>
        bool DeleteMeme(int id, out string error);

        /// <summary>
        /// Возвращает список мемов с учётом фильтров актуальности и категории.
        /// </summary>
        /// <param name="onlyActual">Фильтр по актуальности или <see langword="null"/> для всех записей.</param>
        /// <param name="category">Название категории для фильтрации или <see langword="null"/>.</param>
        /// <returns>Список DTO мемов.</returns>
        List<MemeDto> GetMemes(bool? onlyActual = null, string category = null);

        /// <summary>
        /// Возвращает полный список всех мемов.
        /// </summary>
        /// <returns>Список всех DTO мемов.</returns>
        List<MemeDto> GetAllMemes();

        /// <summary>
        /// Возвращает список доступных названий категорий.
        /// </summary>
        /// <returns>Список строк с названиями категорий.</returns>
        List<string> GetCategoryNames();
    }
}