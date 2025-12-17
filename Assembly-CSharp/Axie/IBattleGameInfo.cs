using System;
using Origin.State;

namespace Axie
{
	// Token: 0x02000F22 RID: 3874
	public interface IBattleGameInfo
	{
		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06007C74 RID: 31860
		// (set) Token: 0x06007C75 RID: 31861
		string viewerId { get; set; }

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06007C76 RID: 31862
		// (set) Token: 0x06007C77 RID: 31863
		BattleState battleState { get; set; }

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06007C78 RID: 31864
		string uuid { get; }

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06007C79 RID: 31865
		string firstClientId { get; }

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06007C7A RID: 31866
		int firstTeamId { get; }

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06007C7B RID: 31867
		string secondClientId { get; }

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06007C7C RID: 31868
		int secondTeamId { get; }

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06007C7D RID: 31869
		string battleType { get; }

		// Token: 0x06007C7E RID: 31870
		IFighterInfo[] GetFighters();

		// Token: 0x06007C7F RID: 31871
		IFighterInfo GetFighterIndex(int idx);

		// Token: 0x06007C80 RID: 31872
		int GetTotalFighter();
	}
}
