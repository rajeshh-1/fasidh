using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using Origin.Common;
using Origin.State;
using Steit.Codec;

namespace Axie
{
	// Token: 0x02000F11 RID: 3857
	public class BattleGameInfo : IBattleGameInfo
	{
		// Token: 0x06007C08 RID: 31752 RVA: 0x00115184 File Offset: 0x00113384
		public BattleGameInfo(BattleState bs)
		{
			this.battleState = bs;
			this.uuid = bs.BattleInfo.BattleUuid;
			this.battleType = bs.BattleInfo.BattleType;
			this.firstClientId = bs.Players[0].Info.UserId;
			this.firstTeamId = (bs.Players[0].Info.teamIdInt ?? -1);
			this.secondClientId = bs.Players[1].Info.UserId;
			this.secondTeamId = (bs.Players[1].Info.teamIdInt ?? -1);
			List<IFighterInfo> list = new List<IFighterInfo>();
			foreach (PlayerState playerState in bs.Players)
			{
				foreach (FighterState fighterState in playerState.Fighters)
				{
					if (fighterState.Info.IsAxie())
					{
						list.Add(new RustFighterInfo(fighterState));
					}
				}
			}
			this.fighters = list.ToArray();
		}

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06007C09 RID: 31753 RVA: 0x00115300 File Offset: 0x00113500
		// (set) Token: 0x06007C0A RID: 31754 RVA: 0x00115308 File Offset: 0x00113508
		public string viewerId { get; set; }

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06007C0B RID: 31755 RVA: 0x00115311 File Offset: 0x00113511
		// (set) Token: 0x06007C0C RID: 31756 RVA: 0x00115319 File Offset: 0x00113519
		public IFighterInfo[] fighters { get; set; }

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06007C0D RID: 31757 RVA: 0x00115322 File Offset: 0x00113522
		// (set) Token: 0x06007C0E RID: 31758 RVA: 0x0011532A File Offset: 0x0011352A
		public BattleState battleState { get; set; }

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06007C0F RID: 31759 RVA: 0x00115333 File Offset: 0x00113533
		// (set) Token: 0x06007C10 RID: 31760 RVA: 0x0011533B File Offset: 0x0011353B
		public string uuid { get; set; }

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x06007C11 RID: 31761 RVA: 0x00115344 File Offset: 0x00113544
		// (set) Token: 0x06007C12 RID: 31762 RVA: 0x0011534C File Offset: 0x0011354C
		public string firstClientId { get; set; }

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06007C13 RID: 31763 RVA: 0x00115355 File Offset: 0x00113555
		// (set) Token: 0x06007C14 RID: 31764 RVA: 0x0011535D File Offset: 0x0011355D
		public int firstTeamId { get; set; }

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06007C15 RID: 31765 RVA: 0x00115366 File Offset: 0x00113566
		// (set) Token: 0x06007C16 RID: 31766 RVA: 0x0011536E File Offset: 0x0011356E
		public string secondClientId { get; set; }

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06007C17 RID: 31767 RVA: 0x00115377 File Offset: 0x00113577
		// (set) Token: 0x06007C18 RID: 31768 RVA: 0x0011537F File Offset: 0x0011357F
		public int secondTeamId { get; set; }

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06007C19 RID: 31769 RVA: 0x00115388 File Offset: 0x00113588
		// (set) Token: 0x06007C1A RID: 31770 RVA: 0x00115390 File Offset: 0x00113590
		public string battleType { get; set; }

		// Token: 0x06007C1B RID: 31771 RVA: 0x00115399 File Offset: 0x00113599
		public IFighterInfo[] GetFighters()
		{
			return this.fighters;
		}

		// Token: 0x06007C1C RID: 31772 RVA: 0x001153A1 File Offset: 0x001135A1
		public int GetTotalFighter()
		{
			if (this.fighters == null)
			{
				return 0;
			}
			return this.fighters.Length;
		}

		// Token: 0x06007C1D RID: 31773 RVA: 0x001153B5 File Offset: 0x001135B5
		public IFighterInfo GetFighterIndex(int idx)
		{
			if (this.fighters == null || idx >= this.fighters.Length)
			{
				return null;
			}
			return this.fighters[idx];
		}

		// Token: 0x06007C1E RID: 31774 RVA: 0x001153D4 File Offset: 0x001135D4
		public static BattleGameInfo FromJObject(JObject jData)
		{
			BattleStateData battleStateData = jData.ToObject<BattleStateData>();
			if (battleStateData == null)
			{
				return null;
			}
			battleStateData.Preprocess();
			BattleState battleState = BattleState.Deserialize(new ByteReader(battleStateData.data), null);
			battleState.myIndex = Math.Max(0, battleStateData.playerIndex);
			battleState.startMessageIndex = battleStateData.currentIndex;
			battleState.cardPlayHints = (from x in battleStateData.cardPlayHints
			select CardPlayHint.Deserialize(new ByteReader(x), null)).ToList<CardPlayHint>();
			battleState.ApplyDataToFighters(battleStateData.topRanks);
			BattleConnector.instance.BeginNewBattle(battleState.startMessageIndex);
			return new BattleGameInfo(battleState);
		}
	}
}
