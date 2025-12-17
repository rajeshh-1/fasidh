using System;

namespace Axie
{
	// Token: 0x02000F1D RID: 3869
	public interface ITurnAttackData
	{
		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06007C62 RID: 31842
		// (set) Token: 0x06007C63 RID: 31843
		string attackerId { get; set; }

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06007C64 RID: 31844
		// (set) Token: 0x06007C65 RID: 31845
		string defenderId { get; set; }

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06007C66 RID: 31846
		string attackAbilityId { get; }

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06007C67 RID: 31847
		AttackType attackAbilityType { get; }

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06007C68 RID: 31848
		string defenseAbilityId { get; }

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06007C69 RID: 31849
		// (set) Token: 0x06007C6A RID: 31850
		int multihit { get; set; }

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06007C6B RID: 31851
		int hitTimes { get; }

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06007C6C RID: 31852
		bool shouldCounter { get; }
	}
}
