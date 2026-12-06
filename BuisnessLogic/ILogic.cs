using MemeApp.Model;
using Shared;
using System;
using System.Collections.Generic;

namespace BuisnessLogic
{
    /// <summary>
    /// Интерфейс бизнес-логики приложения
    /// </summary>
    public interface ILogic
    {
        /// <summary>
        /// Событие успешного выполнения операции
        /// </summary>
        event Action<string>? OperationSucceeded;

        /// <summary>
        /// Событие ошибки выполнения операции
        /// </summary>
        event Action<string>? OperationFailed;

        /// <summary>
        /// Событие изменения данных (для обновления View)
        /// </summary>
        event Action<List<MemeDto>>? DataChanged;

        /// <summary>
        /// Добавляет новый мем
        /// </summary>
        /// <param name="meme">Объект DTO с данными нового мема.</param>
        /// <returns>true, если мем успешно добавлен.</returns>
        bool AddMeme(MemeDto meme);

        /// <summary>
        /// Обновляет мем
        /// </summary>
        /// <param name="meme">Объект DTO с обновленными данными мема (Id должен быть задан).</param>
        /// <returns>true, если мем успешно обновлён.</returns>
        bool UpdateMeme(MemeDto meme);

        /// <summary>
        /// Удаляет мем по айди
        /// </summary>
        /// <param name="id">Идентификатор мема.</param>
        /// <returns>true, если мем успешно удалён.</returns>
        bool DeleteMeme(int id);

        /// <summary>
        /// Возвращает список мемов с необязательными фильтрами.
        /// </summary>
        /// <param name="onlyActual">Если true — возвращает только актуальные мемы.</param>
        /// <param name="category">Название категории для фильтрации (null — без фильтра).</param>
        /// <returns>Список DTO мемов.</returns>
        List<MemeDto> GetMemes(bool? onlyActual = null, string category = null);

        /// <summary>
        /// Возвращает список всех мемов
        /// </summary>
        /// <returns>Список DTO мемов.</returns>
        List<MemeDto> GetAllMemes();

        /// <summary>
        /// Возвращает словарь «описание категории количество мемов»
        /// </summary>
        /// <returns>Словарь распределения мемов по категориям.</returns>
        Dictionary<string, int> GetCategoryDistribution();

        /// <summary>
        /// Возвращает список всех доступных категорий (описаний)
        /// </summary>
        /// <returns>Список строк-описаний категорий.</returns>
        List<string> GetCategoryNames();
    }
}