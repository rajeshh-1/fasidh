using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020011E7 RID: 4583
	internal static class ListPool<T>
	{
		// Token: 0x0600882C RID: 34860 RVA: 0x0013CD83 File Offset: 0x0013AF83
		private static void Clear(List<T> l)
		{
			l.Clear();
		}

		// Token: 0x0600882D RID: 34861 RVA: 0x0013CD8B File Offset: 0x0013AF8B
		public static List<T> Get()
		{
			return ListPool<T>.s_ListPool.Get();
		}

		// Token: 0x0600882E RID: 34862 RVA: 0x0013CD97 File Offset: 0x0013AF97
		public static void Release(List<T> toRelease)
		{
			ListPool<T>.s_ListPool.Release(toRelease);
		}

		// Token: 0x04004081 RID: 16513
		private static readonly ObjectPool<List<T>> s_ListPool = new ObjectPool<List<T>>(null, new UnityAction<List<T>>(ListPool<T>.Clear));
	}
}
