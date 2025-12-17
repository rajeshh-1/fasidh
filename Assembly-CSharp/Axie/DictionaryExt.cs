using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E14 RID: 3604
	public static class DictionaryExt
	{
		// Token: 0x060078FA RID: 30970 RVA: 0x0010DA90 File Offset: 0x0010BC90
		public static Dictionary<string, T> ToSafeDictionary<T>(this IEnumerable<T> items) where T : IIdentifiable
		{
			Dictionary<string, T> dictionary = new Dictionary<string, T>();
			foreach (T value in items)
			{
				dictionary[value.Id] = value;
			}
			return dictionary;
		}
	}
}
