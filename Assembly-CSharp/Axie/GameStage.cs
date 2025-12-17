using System;

namespace Axie
{
	// Token: 0x02001116 RID: 4374
	public class GameStage
	{
		// Token: 0x170016EF RID: 5871
		// (get) Token: 0x0600848B RID: 33931 RVA: 0x00131EA3 File Offset: 0x001300A3
		public virtual GameStage.StageType type { get; }

		// Token: 0x02001117 RID: 4375
		public enum StageType
		{
			// Token: 0x04003E18 RID: 15896
			Home,
			// Token: 0x04003E19 RID: 15897
			BattlePvP,
			// Token: 0x04003E1A RID: 15898
			BattlePvE,
			// Token: 0x04003E1B RID: 15899
			BattleReplay
		}
	}
}
