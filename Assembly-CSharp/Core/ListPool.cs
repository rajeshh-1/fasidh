using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x0200139E RID: 5022
	public static class ListPool<T>
	{
		// Token: 0x060090E7 RID: 37095 RVA: 0x0015B49D File Offset: 0x0015969D
		public static List<T> Get()
		{
			if (ListPool<T>._queues.Count == 0)
			{
				return new List<T>();
			}
			return ListPool<T>._queues.Dequeue();
		}

		// Token: 0x060090E8 RID: 37096 RVA: 0x0015B4BB File Offset: 0x001596BB
		public static void Release(List<T> list)
		{
			list.Clear();
			ListPool<T>._queues.Enqueue(list);
		}

		// Token: 0x04004692 RID: 18066
		private static Queue<List<T>> _queues = new Queue<List<T>>();
	}
}
