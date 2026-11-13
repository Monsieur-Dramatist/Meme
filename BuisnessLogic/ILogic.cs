using MemeApp.Model;




namespace BuisnessLogic
{
    /// <summary>
    /// Интерфейс бизнес логики
    /// </summary>
    public interface ILogic
    {
        /// <summary>
        /// Добавляет мем
        /// </summary>
        /// <param name="n"> имя </param>
        /// <param name="c"> категория </param>
        /// <param name="a"> актуальность </param>
        /// <param name="e"> сообщение об ошибке </param>
        /// <returns></returns>
        public bool AddMeme(string n, string c, bool a, out string e);

        /// <summary>
        /// Обновляет мем
        /// </summary>
        /// <param name="id"> айди </param>
        /// <param name="n"> имя </param>
        /// <param name="c"> категория </param>
        /// <param name="a"> актуальность </param>
        /// <param name="e"> сообщение об ошибке </param>
        /// <returns></returns>
        public bool UpdateMeme(int id, string n, string c, bool a, out string e);

        /// <summary>
        /// Удаляет мем
        /// </summary>
        /// <param name="id"> айди </param>
        /// <param name="e"> сообщение об ошибке </param>
        /// <returns></returns>
        public bool DeleteMeme(int id, out string e);

        /// <summary>
        /// Возвращает все мемы
        /// </summary>
        /// <param name="onlyActual"> только актуальные </param>
        /// <param name="category"> категория </param>
        /// <returns></returns>
        public List<MemeDto> GetMemes(bool? onlyActual = null, string category = null);

        /// <summary>
        /// Возвращает словарь «описание категории → количество мемов».
        /// </summary>
        /// <returns></returns>

        /// <summary>
        /// Возвращает все мемы
        /// </summary>
        /// <returns></returns>
        public List<MemeDto> GetAllMemes();

        public Dictionary<string, int> GetCategoryDistribution();

        /// <summary>
        /// Возвращает описание всех категорий
        /// </summary>
        /// <returns></returns>
        public List<string> GetCategoryNames();
    }
}