using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x020013A1 RID: 5025
	public static class RangeExtension
	{
		// Token: 0x060090F8 RID: 37112 RVA: 0x0015B5D8 File Offset: 0x001597D8
		public static List<int> GetExclusive(this Range first, Range second)
		{
			List<int> list = ListPool<int>.Get();
			for (int i = 0; i < first.count; i++)
			{
				int num = first.from + i;
				if (!second.Contains(num))
				{
					list.Add(num);
				}
			}
			return list;
		}
	}
}
