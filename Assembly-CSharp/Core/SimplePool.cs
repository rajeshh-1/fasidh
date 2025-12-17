using System;

namespace Core
{
	// Token: 0x020013E6 RID: 5094
	public class SimplePool<T> : Pool<T> where T : new()
	{
		// Token: 0x06009224 RID: 37412 RVA: 0x0015E0ED File Offset: 0x0015C2ED
		public SimplePool() : base(() => Activator.CreateInstance<T>())
		{
		}
	}
}
