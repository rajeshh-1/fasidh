using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x0200139D RID: 5021
	public class HashSetList<T> : List<T>
	{
		// Token: 0x060090E3 RID: 37091 RVA: 0x0015B46C File Offset: 0x0015966C
		public HashSetList()
		{
		}

		// Token: 0x060090E4 RID: 37092 RVA: 0x0015B474 File Offset: 0x00159674
		public HashSetList(IEnumerable<T> collection) : base(collection)
		{
		}

		// Token: 0x060090E5 RID: 37093 RVA: 0x0015B47D File Offset: 0x0015967D
		public new void Add(T item)
		{
			this.TryAdd(item);
		}

		// Token: 0x060090E6 RID: 37094 RVA: 0x0015B487 File Offset: 0x00159687
		public bool TryAdd(T item)
		{
			bool flag = base.Contains(item);
			if (!flag)
			{
				base.Add(item);
			}
			return !flag;
		}
	}
}
