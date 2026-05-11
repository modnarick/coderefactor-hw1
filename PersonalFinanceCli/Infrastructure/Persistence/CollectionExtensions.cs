using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceCli.Infrastructure.Persistence
{
    public static class CollectionExtensions
    {
        public static int GetNextId<T>(this ICollection<T> collection, Func<T, int> idSelector)
        {
            return collection.Count == 0 ? 1 : collection.Max(idSelector) + 1;
        }
    }
}
