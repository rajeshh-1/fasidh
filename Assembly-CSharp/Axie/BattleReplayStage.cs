using System;
using System.Collections.Generic;
using Origin.State;

namespace Axie
{
	// Token: 0x0200111A RID: 4378
	public class BattleReplayStage : BattleStage
	{
		// Token: 0x06008495 RID: 33941 RVA: 0x00131F37 File Offset: 0x00130137
		public BattleReplayStage()
		{
		}

		// Token: 0x06008496 RID: 33942 RVA: 0x00131F3F File Offset: 0x0013013F
		public BattleReplayStage(IBattleGameInfo battleGameInfo) : base(battleGameInfo)
		{
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06008497 RID: 33943 RVA: 0x0001F936 File Offset: 0x0001DB36
		public override bool isReplay
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x06008498 RID: 33944 RVA: 0x00131F48 File Offset: 0x00130148
		// (set) Token: 0x06008499 RID: 33945 RVA: 0x00131F50 File Offset: 0x00130150
		public virtual int winner { get; set; }

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x0600849A RID: 33946 RVA: 0x000AE491 File Offset: 0x000AC691
		public override GameStage.StageType type
		{
			get
			{
				return GameStage.StageType.BattleReplay;
			}
		}

		// Token: 0x0600849B RID: 33947 RVA: 0x00131F59 File Offset: 0x00130159
		public virtual IEnumerable<ActionMessage> GetActions()
		{
			return new List<ActionMessage>();
		}
	}
}
