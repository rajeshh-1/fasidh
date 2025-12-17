using System;
using System.Collections.Generic;

namespace Core
{
	// Token: 0x020013E5 RID: 5093
	public static class QueueExt
	{
		// Token: 0x06009223 RID: 37411 RVA: 0x0015E0CC File Offset: 0x0015C2CC
		public static bool TryDequeue<T>(this Queue<T> queue, out T value)
		{
			if (queue.Count > 0)
			{
				value = queue.Dequeue();
				return true;
			}
			value = default(T);
			return false;
		}
	}
}
