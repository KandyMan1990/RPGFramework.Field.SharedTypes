#if ENABLE_RPG_FRAMEWORK_DEBUG
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RPGFramework.Field.SharedTypes
{
    /// <summary>Reads the name of every field the game has, for the debug room to list.</summary>
    public interface IDebugFieldNameLoader
    {
        /// <summary>Every field's name, read from its bundle; a field is asked for by its name's hash.</summary>
        Task<IReadOnlyList<string>> LoadAsync();
    }
}
#endif
