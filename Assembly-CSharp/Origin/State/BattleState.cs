using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Axie;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200024F RID: 591
	public sealed class BattleState : IState
	{
		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x00039115 File Offset: 0x00037315
		public GameMode gameMode
		{
			get
			{
				return HttpConstants.Current.gameModeDictV2.Values.FirstOrDefault((GameMode m) => m.battleTypes.Contains(this.BattleInfo.BattleType)) ?? HttpConstants.Current.gameModeDictV2.Values.First<GameMode>();
			}
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x0003914F File Offset: 0x0003734F
		public bool IsCardKept(uint cardId)
		{
			return this.keptCardsInTurns.ContainsKey(this.TurnNumber) && this.keptCardsInTurns[this.TurnNumber].Contains(cardId);
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00039180 File Offset: 0x00037380
		public List<StatusState> GetAllStatuses()
		{
			List<StatusState> list = new List<StatusState>(this.Statuses);
			foreach (PlayerSecretState playerSecretState in this.PlayerSecrets)
			{
				if (BattleData.instance.liveMode != LiveMode.Live || playerSecretState.playerState.PlayerIndex == this.myIndex)
				{
					list.AddRange(playerSecretState.Statuses);
				}
			}
			return list;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00039204 File Offset: 0x00037404
		public void ApplyDataToFighters(List<int> topRanks = null)
		{
			foreach (PlayerState playerState in this.Players)
			{
				playerState.battleState = this;
				PlayerState playerState2 = playerState;
				if (playerState2.secretState == null)
				{
					playerState2.secretState = this.<ApplyDataToFighters>g__GetPlayerSecretState|9_0(playerState);
				}
				if (topRanks != null)
				{
					playerState.Info.topRank = topRanks.SafeGet(playerState.PlayerIndex);
				}
				if (playerState.secretState != null)
				{
					playerState.secretState.playerState = playerState;
					playerState.secretState.battleState = this;
				}
				foreach (FighterState fighterState in playerState.Fighters)
				{
					fighterState.battleState = this;
					fighterState.playerState = playerState;
					FighterState fighterState2 = fighterState;
					if (fighterState2.secretState == null)
					{
						fighterState2.secretState = this.<ApplyDataToFighters>g__GetFighterSecretState|9_1(fighterState);
					}
					if (fighterState.secretState != null)
					{
						fighterState.secretState.battleState = this;
						fighterState.secretState.fighterState = fighterState;
					}
				}
			}
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0003933C File Offset: 0x0003753C
		public void SetPlayerNFighterToCards()
		{
			foreach (CardState cardState in this.AllCards())
			{
				if (cardState.FighterIndex.IsSome)
				{
					cardState.fighterState = this.Fighters[(int)cardState.FighterIndex.ValueOrDefault];
				}
				cardState.playerState = this.Players[(int)cardState.PlayerIndex];
			}
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x000393C8 File Offset: 0x000375C8
		public List<CardState> AllCards()
		{
			return this.CardDict.Values.ToList<CardState>();
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x000393DC File Offset: 0x000375DC
		public CardState GetCard(string id)
		{
			uint id2;
			if (!uint.TryParse(id, out id2))
			{
				return null;
			}
			return this.GetCard(id2);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x000393FC File Offset: 0x000375FC
		public CardState GetCard(uint id)
		{
			return this.CardDict.SafeGet(id, null);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0003940B File Offset: 0x0003760B
		public List<CardState> GetCards(IEnumerable<CardState> list)
		{
			return this.GetCards(from x in list
			select x.uniqueId);
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x00039438 File Offset: 0x00037638
		public List<CardState> GetCards(IEnumerable<uint> ids)
		{
			return (from x in ids
			select this.CardDict.SafeGet(x, null)).ToList<CardState>();
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00039451 File Offset: 0x00037651
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x00039459 File Offset: 0x00037659
		// (set) Token: 0x060016BC RID: 5820 RVA: 0x00039461 File Offset: 0x00037661
		public BattleSecretState BattleSecret { get; set; }

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x0003946A File Offset: 0x0003766A
		// (set) Token: 0x060016BE RID: 5822 RVA: 0x00039472 File Offset: 0x00037672
		public uint TurnNumber { get; set; }

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x0003947B File Offset: 0x0003767B
		// (set) Token: 0x060016C0 RID: 5824 RVA: 0x00039483 File Offset: 0x00037683
		public uint TurnPlayerIndex { get; set; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x0003948C File Offset: 0x0003768C
		// (set) Token: 0x060016C2 RID: 5826 RVA: 0x00039494 File Offset: 0x00037694
		public StateList<PlayerState> Players { get; set; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060016C3 RID: 5827 RVA: 0x0003949D File Offset: 0x0003769D
		// (set) Token: 0x060016C4 RID: 5828 RVA: 0x000394A5 File Offset: 0x000376A5
		public StateList<PlayerSecretState> PlayerSecrets { get; set; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x000394AE File Offset: 0x000376AE
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x000394B6 File Offset: 0x000376B6
		public StateList<FighterState> Fighters { get; set; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x000394BF File Offset: 0x000376BF
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x000394C7 File Offset: 0x000376C7
		public StateList<StatusState> Statuses { get; set; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x000394D0 File Offset: 0x000376D0
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x000394D8 File Offset: 0x000376D8
		public uint CardCounter { get; set; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x000394E1 File Offset: 0x000376E1
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x000394E9 File Offset: 0x000376E9
		public uint StatusCounter { get; set; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x000394F2 File Offset: 0x000376F2
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x000394FA File Offset: 0x000376FA
		public Vector<Vector<uint>> DrawOrders { get; set; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00039503 File Offset: 0x00037703
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x0003950B File Offset: 0x0003770B
		public uint ChimeraWaveNumber { get; set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00039514 File Offset: 0x00037714
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x0003951C File Offset: 0x0003771C
		public Maybe<uint> Winner { get; set; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x00039525 File Offset: 0x00037725
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x0003952D File Offset: 0x0003772D
		public uint TotalChimeraWave { get; set; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00039536 File Offset: 0x00037736
		// (set) Token: 0x060016D6 RID: 5846 RVA: 0x0003953E File Offset: 0x0003773E
		public Option<uint> PveNodeId { get; set; }

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00039547 File Offset: 0x00037747
		// (set) Token: 0x060016D8 RID: 5848 RVA: 0x0003954F File Offset: 0x0003774F
		public BattleInfo BattleInfo { get; set; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x00039558 File Offset: 0x00037758
		// (set) Token: 0x060016DA RID: 5850 RVA: 0x00039560 File Offset: 0x00037760
		public byte MaxEnergy { get; set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060016DB RID: 5851 RVA: 0x00039569 File Offset: 0x00037769
		// (set) Token: 0x060016DC RID: 5852 RVA: 0x00039571 File Offset: 0x00037771
		public StateMap<CardState> CardDict { get; set; }

		// Token: 0x060016DD RID: 5853 RVA: 0x0003957C File Offset: 0x0003777C
		public BattleState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.BattleSecret = new BattleSecretState(this.Path.GetNested(0U));
			this.Players = new StateList<PlayerState>(this.Path.GetNested(3U), null);
			this.PlayerSecrets = new StateList<PlayerSecretState>(this.Path.GetNested(4U), null);
			this.Fighters = new StateList<FighterState>(this.Path.GetNested(5U), null);
			this.Statuses = new StateList<StatusState>(this.Path.GetNested(6U), null);
			this.DrawOrders = new Vector<Vector<uint>>(this.Path.GetNested(9U), null);
			this.Winner = new Maybe<uint>(this.Path.GetNested(11U));
			this.PveNodeId = new Option<uint>(this.Path.GetNested(14U));
			this.BattleInfo = new BattleInfo(this.Path.GetNested(16U));
			this.CardDict = new StateMap<CardState>(this.Path.GetNested(18U), null);
		}

		// Token: 0x1400013A RID: 314
		// (add) Token: 0x060016DE RID: 5854 RVA: 0x000396A8 File Offset: 0x000378A8
		// (remove) Token: 0x060016DF RID: 5855 RVA: 0x000396DC File Offset: 0x000378DC
		public static event EventHandler<FieldUpdateEventArgs<BattleSecretState, BattleState>> OnBattleSecretUpdate;

		// Token: 0x1400013B RID: 315
		// (add) Token: 0x060016E0 RID: 5856 RVA: 0x00039710 File Offset: 0x00037910
		// (remove) Token: 0x060016E1 RID: 5857 RVA: 0x00039744 File Offset: 0x00037944
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnTurnNumberUpdate;

		// Token: 0x1400013C RID: 316
		// (add) Token: 0x060016E2 RID: 5858 RVA: 0x00039778 File Offset: 0x00037978
		// (remove) Token: 0x060016E3 RID: 5859 RVA: 0x000397AC File Offset: 0x000379AC
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnTurnPlayerIndexUpdate;

		// Token: 0x1400013D RID: 317
		// (add) Token: 0x060016E4 RID: 5860 RVA: 0x000397E0 File Offset: 0x000379E0
		// (remove) Token: 0x060016E5 RID: 5861 RVA: 0x00039814 File Offset: 0x00037A14
		public static event EventHandler<FieldUpdateEventArgs<StateList<PlayerState>, BattleState>> OnPlayersUpdate;

		// Token: 0x1400013E RID: 318
		// (add) Token: 0x060016E6 RID: 5862 RVA: 0x00039848 File Offset: 0x00037A48
		// (remove) Token: 0x060016E7 RID: 5863 RVA: 0x0003987C File Offset: 0x00037A7C
		public static event EventHandler<FieldUpdateEventArgs<StateList<PlayerSecretState>, BattleState>> OnPlayerSecretsUpdate;

		// Token: 0x1400013F RID: 319
		// (add) Token: 0x060016E8 RID: 5864 RVA: 0x000398B0 File Offset: 0x00037AB0
		// (remove) Token: 0x060016E9 RID: 5865 RVA: 0x000398E4 File Offset: 0x00037AE4
		public static event EventHandler<FieldUpdateEventArgs<StateList<FighterState>, BattleState>> OnFightersUpdate;

		// Token: 0x14000140 RID: 320
		// (add) Token: 0x060016EA RID: 5866 RVA: 0x00039918 File Offset: 0x00037B18
		// (remove) Token: 0x060016EB RID: 5867 RVA: 0x0003994C File Offset: 0x00037B4C
		public static event EventHandler<FieldUpdateEventArgs<StateList<StatusState>, BattleState>> OnStatusesUpdate;

		// Token: 0x14000141 RID: 321
		// (add) Token: 0x060016EC RID: 5868 RVA: 0x00039980 File Offset: 0x00037B80
		// (remove) Token: 0x060016ED RID: 5869 RVA: 0x000399B4 File Offset: 0x00037BB4
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnCardCounterUpdate;

		// Token: 0x14000142 RID: 322
		// (add) Token: 0x060016EE RID: 5870 RVA: 0x000399E8 File Offset: 0x00037BE8
		// (remove) Token: 0x060016EF RID: 5871 RVA: 0x00039A1C File Offset: 0x00037C1C
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnStatusCounterUpdate;

		// Token: 0x14000143 RID: 323
		// (add) Token: 0x060016F0 RID: 5872 RVA: 0x00039A50 File Offset: 0x00037C50
		// (remove) Token: 0x060016F1 RID: 5873 RVA: 0x00039A84 File Offset: 0x00037C84
		public static event EventHandler<FieldUpdateEventArgs<Vector<Vector<uint>>, BattleState>> OnDrawOrdersUpdate;

		// Token: 0x14000144 RID: 324
		// (add) Token: 0x060016F2 RID: 5874 RVA: 0x00039AB8 File Offset: 0x00037CB8
		// (remove) Token: 0x060016F3 RID: 5875 RVA: 0x00039AEC File Offset: 0x00037CEC
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnChimeraWaveNumberUpdate;

		// Token: 0x14000145 RID: 325
		// (add) Token: 0x060016F4 RID: 5876 RVA: 0x00039B20 File Offset: 0x00037D20
		// (remove) Token: 0x060016F5 RID: 5877 RVA: 0x00039B54 File Offset: 0x00037D54
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, BattleState>> OnWinnerUpdate;

		// Token: 0x14000146 RID: 326
		// (add) Token: 0x060016F6 RID: 5878 RVA: 0x00039B88 File Offset: 0x00037D88
		// (remove) Token: 0x060016F7 RID: 5879 RVA: 0x00039BBC File Offset: 0x00037DBC
		public static event EventHandler<FieldUpdateEventArgs<uint, BattleState>> OnTotalChimeraWaveUpdate;

		// Token: 0x14000147 RID: 327
		// (add) Token: 0x060016F8 RID: 5880 RVA: 0x00039BF0 File Offset: 0x00037DF0
		// (remove) Token: 0x060016F9 RID: 5881 RVA: 0x00039C24 File Offset: 0x00037E24
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, BattleState>> OnPveNodeIdUpdate;

		// Token: 0x14000148 RID: 328
		// (add) Token: 0x060016FA RID: 5882 RVA: 0x00039C58 File Offset: 0x00037E58
		// (remove) Token: 0x060016FB RID: 5883 RVA: 0x00039C8C File Offset: 0x00037E8C
		public static event EventHandler<FieldUpdateEventArgs<BattleInfo, BattleState>> OnBattleInfoUpdate;

		// Token: 0x14000149 RID: 329
		// (add) Token: 0x060016FC RID: 5884 RVA: 0x00039CC0 File Offset: 0x00037EC0
		// (remove) Token: 0x060016FD RID: 5885 RVA: 0x00039CF4 File Offset: 0x00037EF4
		public static event EventHandler<FieldUpdateEventArgs<byte, BattleState>> OnMaxEnergyUpdate;

		// Token: 0x1400014A RID: 330
		// (add) Token: 0x060016FE RID: 5886 RVA: 0x00039D28 File Offset: 0x00037F28
		// (remove) Token: 0x060016FF RID: 5887 RVA: 0x00039D5C File Offset: 0x00037F5C
		public static event EventHandler<FieldUpdateEventArgs<StateMap<CardState>, BattleState>> OnCardDictUpdate;

		// Token: 0x06001700 RID: 5888 RVA: 0x00039D8F File Offset: 0x00037F8F
		public static void ClearBattleSecretUpdateHandlers()
		{
			BattleState.OnBattleSecretUpdate = null;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00039D97 File Offset: 0x00037F97
		public static void ClearTurnNumberUpdateHandlers()
		{
			BattleState.OnTurnNumberUpdate = null;
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x00039D9F File Offset: 0x00037F9F
		public static void ClearTurnPlayerIndexUpdateHandlers()
		{
			BattleState.OnTurnPlayerIndexUpdate = null;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00039DA7 File Offset: 0x00037FA7
		public static void ClearPlayersUpdateHandlers()
		{
			BattleState.OnPlayersUpdate = null;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00039DAF File Offset: 0x00037FAF
		public static void ClearPlayerSecretsUpdateHandlers()
		{
			BattleState.OnPlayerSecretsUpdate = null;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00039DB7 File Offset: 0x00037FB7
		public static void ClearFightersUpdateHandlers()
		{
			BattleState.OnFightersUpdate = null;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00039DBF File Offset: 0x00037FBF
		public static void ClearStatusesUpdateHandlers()
		{
			BattleState.OnStatusesUpdate = null;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00039DC7 File Offset: 0x00037FC7
		public static void ClearCardCounterUpdateHandlers()
		{
			BattleState.OnCardCounterUpdate = null;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00039DCF File Offset: 0x00037FCF
		public static void ClearStatusCounterUpdateHandlers()
		{
			BattleState.OnStatusCounterUpdate = null;
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x00039DD7 File Offset: 0x00037FD7
		public static void ClearDrawOrdersUpdateHandlers()
		{
			BattleState.OnDrawOrdersUpdate = null;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x00039DDF File Offset: 0x00037FDF
		public static void ClearChimeraWaveNumberUpdateHandlers()
		{
			BattleState.OnChimeraWaveNumberUpdate = null;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00039DE7 File Offset: 0x00037FE7
		public static void ClearWinnerUpdateHandlers()
		{
			BattleState.OnWinnerUpdate = null;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00039DEF File Offset: 0x00037FEF
		public static void ClearTotalChimeraWaveUpdateHandlers()
		{
			BattleState.OnTotalChimeraWaveUpdate = null;
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x00039DF7 File Offset: 0x00037FF7
		public static void ClearPveNodeIdUpdateHandlers()
		{
			BattleState.OnPveNodeIdUpdate = null;
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00039DFF File Offset: 0x00037FFF
		public static void ClearBattleInfoUpdateHandlers()
		{
			BattleState.OnBattleInfoUpdate = null;
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x00039E07 File Offset: 0x00038007
		public static void ClearMaxEnergyUpdateHandlers()
		{
			BattleState.OnMaxEnergyUpdate = null;
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x00039E0F File Offset: 0x0003800F
		public static void ClearCardDictUpdateHandlers()
		{
			BattleState.OnCardDictUpdate = null;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00039E18 File Offset: 0x00038018
		public static void ClearUpdateHandlers()
		{
			BattleState.OnBattleSecretUpdate = null;
			BattleState.OnTurnNumberUpdate = null;
			BattleState.OnTurnPlayerIndexUpdate = null;
			BattleState.OnPlayersUpdate = null;
			BattleState.OnPlayerSecretsUpdate = null;
			BattleState.OnFightersUpdate = null;
			BattleState.OnStatusesUpdate = null;
			BattleState.OnCardCounterUpdate = null;
			BattleState.OnStatusCounterUpdate = null;
			BattleState.OnDrawOrdersUpdate = null;
			BattleState.OnChimeraWaveNumberUpdate = null;
			BattleState.OnWinnerUpdate = null;
			BattleState.OnTotalChimeraWaveUpdate = null;
			BattleState.OnPveNodeIdUpdate = null;
			BattleState.OnBattleInfoUpdate = null;
			BattleState.OnMaxEnergyUpdate = null;
			BattleState.OnCardDictUpdate = null;
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00039E8B File Offset: 0x0003808B
		public static BattleState Deserialize(IReader reader, Path path = null)
		{
			BattleState battleState = new BattleState(path);
			battleState.Replace(reader, false);
			return battleState;
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x00039E9C File Offset: 0x0003809C
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Varint);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Varint);
			case 8U:
				return new WireType?(WireType.Varint);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Varint);
			case 11U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Varint);
			case 14U:
				return new WireType?(WireType.Sized);
			case 16U:
				return new WireType?(WireType.Sized);
			case 17U:
				return new WireType?(WireType.Varint);
			case 18U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x00039F80 File Offset: 0x00038180
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.BattleSecret;
			case 3U:
				return this.Players;
			case 4U:
				return this.PlayerSecrets;
			case 5U:
				return this.Fighters;
			case 6U:
				return this.Statuses;
			case 9U:
				return this.DrawOrders;
			case 11U:
				return this.Winner;
			case 14U:
				return this.PveNodeId;
			case 16U:
				return this.BattleInfo;
			case 18U:
				return this.CardDict;
			}
			return null;
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x0003A028 File Offset: 0x00038228
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.BattleSecret = this.MaybeNotify<BattleSecretState>(0U, BattleSecretState.Deserialize(reader, this.Path.GetNested(0U)), this.BattleSecret, BattleState.OnBattleSecretUpdate, shouldNotify);
				return;
			case 1U:
				this.TurnNumber = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.TurnNumber, BattleState.OnTurnNumberUpdate, shouldNotify);
				return;
			case 2U:
				this.TurnPlayerIndex = this.MaybeNotify<uint>(2U, reader.ReadUInt32(), this.TurnPlayerIndex, BattleState.OnTurnPlayerIndexUpdate, shouldNotify);
				return;
			case 3U:
				this.Players = this.MaybeNotify<StateList<PlayerState>>(3U, StateList<PlayerState>.Deserialize(reader, this.Path.GetNested(3U)), this.Players, BattleState.OnPlayersUpdate, shouldNotify);
				return;
			case 4U:
				this.PlayerSecrets = this.MaybeNotify<StateList<PlayerSecretState>>(4U, StateList<PlayerSecretState>.Deserialize(reader, this.Path.GetNested(4U)), this.PlayerSecrets, BattleState.OnPlayerSecretsUpdate, shouldNotify);
				return;
			case 5U:
				this.Fighters = this.MaybeNotify<StateList<FighterState>>(5U, StateList<FighterState>.Deserialize(reader, this.Path.GetNested(5U)), this.Fighters, BattleState.OnFightersUpdate, shouldNotify);
				return;
			case 6U:
				this.Statuses = this.MaybeNotify<StateList<StatusState>>(6U, StateList<StatusState>.Deserialize(reader, this.Path.GetNested(6U)), this.Statuses, BattleState.OnStatusesUpdate, shouldNotify);
				return;
			case 7U:
				this.CardCounter = this.MaybeNotify<uint>(7U, reader.ReadUInt32(), this.CardCounter, BattleState.OnCardCounterUpdate, shouldNotify);
				return;
			case 8U:
				this.StatusCounter = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.StatusCounter, BattleState.OnStatusCounterUpdate, shouldNotify);
				return;
			case 9U:
				this.DrawOrders = this.MaybeNotify<Vector<Vector<uint>>>(9U, Vector<Vector<uint>>.Deserialize(reader, this.Path.GetNested(9U)), this.DrawOrders, BattleState.OnDrawOrdersUpdate, shouldNotify);
				return;
			case 10U:
				this.ChimeraWaveNumber = this.MaybeNotify<uint>(10U, reader.ReadUInt32(), this.ChimeraWaveNumber, BattleState.OnChimeraWaveNumberUpdate, shouldNotify);
				return;
			case 11U:
				this.Winner = this.MaybeNotify<Maybe<uint>>(11U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(11U)), this.Winner, BattleState.OnWinnerUpdate, shouldNotify);
				return;
			case 13U:
				this.TotalChimeraWave = this.MaybeNotify<uint>(13U, reader.ReadUInt32(), this.TotalChimeraWave, BattleState.OnTotalChimeraWaveUpdate, shouldNotify);
				return;
			case 14U:
				this.PveNodeId = this.MaybeNotify<Option<uint>>(14U, Option<uint>.Deserialize(reader, this.Path.GetNested(14U)), this.PveNodeId, BattleState.OnPveNodeIdUpdate, shouldNotify);
				return;
			case 16U:
				this.BattleInfo = this.MaybeNotify<BattleInfo>(16U, BattleInfo.Deserialize(reader, this.Path.GetNested(16U)), this.BattleInfo, BattleState.OnBattleInfoUpdate, shouldNotify);
				return;
			case 17U:
				this.MaxEnergy = this.MaybeNotify<byte>(17U, reader.ReadByte(), this.MaxEnergy, BattleState.OnMaxEnergyUpdate, shouldNotify);
				return;
			case 18U:
				this.CardDict = this.MaybeNotify<StateMap<CardState>>(18U, StateMap<CardState>.Deserialize(reader, this.Path.GetNested(18U)), this.CardDict, BattleState.OnCardDictUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0003A34C File Offset: 0x0003854C
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BattleState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, BattleState> e = new FieldUpdateEventArgs<TValue, BattleState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x0003A38D File Offset: 0x0003858D
		[CompilerGenerated]
		private PlayerSecretState <ApplyDataToFighters>g__GetPlayerSecretState|9_0(PlayerState playerState)
		{
			return this.PlayerSecrets[this.Players.IndexOf(playerState)];
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0003A3A8 File Offset: 0x000385A8
		[CompilerGenerated]
		private FighterSecretState <ApplyDataToFighters>g__GetFighterSecretState|9_1(FighterState fighterState)
		{
			PlayerSecretState playerSecretState = this.PlayerSecrets[(int)fighterState.PlayerIndex];
			if (playerSecretState.FighterSecrets.ContainsKey((uint)fighterState.FighterIndex))
			{
				return playerSecretState.FighterSecrets[(uint)fighterState.FighterIndex];
			}
			return new FighterSecretState(null);
		}

		// Token: 0x04000A97 RID: 2711
		public int myIndex;

		// Token: 0x04000A98 RID: 2712
		[JsonIgnore]
		public int startMessageIndex;

		// Token: 0x04000A99 RID: 2713
		public List<CardPlayHint> cardPlayHints = new List<CardPlayHint>();

		// Token: 0x04000A9A RID: 2714
		public readonly Dictionary<uint, List<uint>> keptCardsInTurns = new Dictionary<uint, List<uint>>();

		// Token: 0x04000A9B RID: 2715
		public float turnRemainTime;
	}
}
