using MemeApp.Model;
using System.Collections.Generic;

namespace Shared
{
    ///<summary>
    ///Интерфейс бизнес-логики
    ///</summary>
    public interface IAppModel
    {
        bool AddMeme(string name, string category, bool isActual, out string error);
        bool UpdateMeme(int id, string newName, string newCategory, bool newIsActual, out string error);
        bool DeleteMeme(int id, out string error);
        List<MemeDto> GetMemes(bool? onlyActual = null, string category = null);
        List<MemeDto> GetAllMemes();
        List<string> GetCategoryNames();
    }
}