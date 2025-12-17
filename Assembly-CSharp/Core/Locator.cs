using System;

namespace Core
{
	// Token: 0x0200139F RID: 5023
	public class Locator<T>
	{
		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x060090EA RID: 37098 RVA: 0x0015B4DA File Offset: 0x001596DA
		// (set) Token: 0x060090EB RID: 37099 RVA: 0x0015B4E1 File Offset: 0x001596E1
		public static T Instance { get; private set; }

		// Token: 0x060090EC RID: 37100 RVA: 0x0015B4E9 File Offset: 0x001596E9
		public static void Set(T instance)
		{
			Locator<T>.Instance = instance;
		}
	}
}
