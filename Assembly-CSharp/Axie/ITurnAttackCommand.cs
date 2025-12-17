using System;

namespace Axie
{
	// Token: 0x02000F1B RID: 3867
	public interface ITurnAttackCommand : ITurnAttackData
	{
		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06007C58 RID: 31832
		// (set) Token: 0x06007C59 RID: 31833
		bool isCounteringAttack { get; set; }

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06007C5A RID: 31834
		// (set) Token: 0x06007C5B RID: 31835
		int hitIndex { get; set; }

		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06007C5C RID: 31836
		bool shouldHit { get; }

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x06007C5D RID: 31837
		bool shouldCrit { get; }
	}
}
