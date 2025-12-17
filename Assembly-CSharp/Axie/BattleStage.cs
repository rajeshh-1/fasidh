using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001119 RID: 4377
	public abstract class BattleStage : GameStage
	{
		// Token: 0x0600848F RID: 33935 RVA: 0x00131EB3 File Offset: 0x001300B3
		public BattleStage()
		{
		}

		// Token: 0x06008490 RID: 33936 RVA: 0x00131EC6 File Offset: 0x001300C6
		public BattleStage(IBattleGameInfo battleGameInfo)
		{
			this.battleInfo = battleGameInfo;
			this.CopyInfo();
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06008491 RID: 33937 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override GameStage.StageType type
		{
			get
			{
				return GameStage.StageType.BattlePvP;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06008492 RID: 33938 RVA: 0x00131EE6 File Offset: 0x001300E6
		public List<IFighterInfo> fighters { get; } = new List<IFighterInfo>();

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06008493 RID: 33939
		public abstract bool isReplay { get; }

		// Token: 0x06008494 RID: 33940 RVA: 0x00131EF0 File Offset: 0x001300F0
		public void CopyInfo()
		{
			for (int i = 0; i < this.battleInfo.GetTotalFighter(); i++)
			{
				IFighterInfo fighterInfo = new IFighterInfo();
				fighterInfo.CopyBaseInfo(this.battleInfo.GetFighterIndex(i));
				this.fighters.Add(fighterInfo);
			}
		}

		// Token: 0x04003E1C RID: 15900
		public IBattleGameInfo battleInfo;

		// Token: 0x04003E1D RID: 15901
		public BattleResultType result;
	}
}
