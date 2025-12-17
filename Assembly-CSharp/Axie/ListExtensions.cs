using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001223 RID: 4643
	public static class ListExtensions
	{
		// Token: 0x060089EB RID: 35307 RVA: 0x001430C0 File Offset: 0x001412C0
		public static List<T> SortAscBy<T>(this List<T> list, Func<T, int> func)
		{
			if (list == null)
			{
				return null;
			}
			list.Sort((T a, T b) => func(a).CompareTo(func(b)));
			return list;
		}

		// Token: 0x060089EC RID: 35308 RVA: 0x001430F4 File Offset: 0x001412F4
		public static List<T> SortAscBy<T>(this List<T> list, Func<T, float> func)
		{
			if (list == null)
			{
				return null;
			}
			list.Sort((T a, T b) => func(a).CompareTo(func(b)));
			return list;
		}

		// Token: 0x060089ED RID: 35309 RVA: 0x00143128 File Offset: 0x00141328
		public static List<T> SortDescBy<T>(this List<T> list, Func<T, int> func)
		{
			if (list == null)
			{
				return null;
			}
			list.Sort((T a, T b) => func(b).CompareTo(func(a)));
			return list;
		}

		// Token: 0x060089EE RID: 35310 RVA: 0x0014315C File Offset: 0x0014135C
		public static List<T> SortDescBy<T>(this List<T> list, Func<T, float> func)
		{
			if (list == null)
			{
				return null;
			}
			list.Sort((T a, T b) => func(b).CompareTo(func(a)));
			return list;
		}
	}
}
