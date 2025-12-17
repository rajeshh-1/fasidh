using System;

namespace Axie
{
	// Token: 0x0200111C RID: 4380
	public class PvEBattleStage : BattleStage
	{
		// Token: 0x060084A2 RID: 33954 RVA: 0x00131F3F File Offset: 0x0013013F
		public PvEBattleStage(IBattleGameInfo battleGameInfo) : base(battleGameInfo)
		{
		}

		// Token: 0x060084A3 RID: 33955 RVA: 0x001320D2 File Offset: 0x001302D2
		public PvEBattleStage(IBattleGameInfo battleGameInfo, PvEBattleStage.NodeData nodeData) : base(battleGameInfo)
		{
			this.Node = nodeData;
		}

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x060084A4 RID: 33956 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public override bool isReplay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x060084A5 RID: 33957 RVA: 0x0001F933 File Offset: 0x0001DB33
		public override GameStage.StageType type
		{
			get
			{
				return GameStage.StageType.BattlePvE;
			}
		}

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x060084A6 RID: 33958 RVA: 0x001320E2 File Offset: 0x001302E2
		// (set) Token: 0x060084A7 RID: 33959 RVA: 0x001320EA File Offset: 0x001302EA
		public PvEBattleStage.NodeData Node { get; private set; }

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x060084A8 RID: 33960 RVA: 0x001320F3 File Offset: 0x001302F3
		// (set) Token: 0x060084A9 RID: 33961 RVA: 0x001320FB File Offset: 0x001302FB
		public GauntletChooseBuffData ChooseBuffData { get; set; }

		// Token: 0x0200111D RID: 4381
		public class NodeData
		{
			// Token: 0x04003E23 RID: 15907
			public int level;

			// Token: 0x04003E24 RID: 15908
			public int nodeID;

			// Token: 0x04003E25 RID: 15909
			public int teamID;

			// Token: 0x04003E26 RID: 15910
			public string background;

			// Token: 0x04003E27 RID: 15911
			public string music;
		}
	}
}
