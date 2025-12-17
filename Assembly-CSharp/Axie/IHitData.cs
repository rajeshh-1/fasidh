using System;

namespace Axie
{
	// Token: 0x02000F1C RID: 3868
	public interface IHitData
	{
		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x06007C5E RID: 31838
		// (set) Token: 0x06007C5F RID: 31839
		bool shouldHit { get; set; }

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x06007C60 RID: 31840
		// (set) Token: 0x06007C61 RID: 31841
		bool shouldCrit { get; set; }
	}
}
