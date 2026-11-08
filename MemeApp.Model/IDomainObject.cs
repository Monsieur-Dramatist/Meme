using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemeApp.Model
{

    /// <summary>
    /// Базовый интерфейс для всех доменных сущностей для уникального Id.
    /// </summary>
    public interface IDomainObject
    {
        int Id { get; set; }
    }
}
