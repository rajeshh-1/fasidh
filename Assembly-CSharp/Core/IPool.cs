using System;

namespace Core
{
	// Token: 0x020013E0 RID: 5088
	public interface IPool<T>
	{
		// Token: 0x060091FE RID: 37374
		T Get();

		// Token: 0x060091FF RID: 37375
		void Release(T item);

		// Token: 0x06009200 RID: 37376
		void Clear();
	}
}
