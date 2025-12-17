using System;

namespace Axie
{
	// Token: 0x0200111E RID: 4382
	public class PvPBattleStage : BattleStage
	{
		// Token: 0x060084AB RID: 33963 RVA: 0x00131F3F File Offset: 0x0013013F
		public PvPBattleStage(IBattleGameInfo battleGameInfo) : base(battleGameInfo)
		{
		}

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x060084AC RID: 33964 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public override bool isReplay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x060084AD RID: 33965 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override GameStage.StageType type
		{
			get
			{
				return GameStage.StageType.BattlePvP;
			}
		}
	}
}
