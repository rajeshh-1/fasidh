using System;
using Core;

namespace Axie
{
	// Token: 0x02000CA4 RID: 3236
	public interface ICollectionRuneView
	{
		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060071B4 RID: 29108
		ComponentLinker Linker { get; }

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060071B5 RID: 29109
		RuneInfo RuneInfo { get; }

		// Token: 0x060071B6 RID: 29110
		void Setup(RuneInfo runeInfo);
	}
}
