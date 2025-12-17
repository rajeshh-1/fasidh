using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002A3 RID: 675
	public sealed class PlayerState : IState
	{
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x0004509D File Offset: 0x0004329D
		[JsonIgnore]
		public int PlayerIndex
		{
			get
			{
				return this.battleState.Players.IndexOf(this);
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x000450B0 File Offset: 0x000432B0
		[JsonIgnore]
		public List<FighterState> Fighters
		{
			get
			{
				int playerIndex = this.PlayerIndex;
				return (from x in this.battleState.Fighters
				where (ulong)x.PlayerIndex == (ulong)((long)playerIndex)
				select x).ToList<FighterState>();
			}
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x000450F0 File Offset: 0x000432F0
		public List<CardState> GetCardsInHand()
		{
			return this.secretState.GetCardsInHand();
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00045100 File Offset: 0x00043300
		public List<CardState> GetDiscardPile()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.NewDiscardPile.Keys);
			list.AddRange(this.secretState.NewDiscardPile.Keys);
			return this.battleState.GetCards(list);
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x00045148 File Offset: 0x00043348
		public List<CardState> GetBanishPile()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.NewBanishPile.Keys);
			list.AddRange(this.secretState.NewBanishPile.Keys);
			return this.battleState.GetCards(list);
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00045190 File Offset: 0x00043390
		public List<CardState> GetDrawPile()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.secretState.NewDrawPile.Keys);
			return this.battleState.GetCards(list);
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x000451C8 File Offset: 0x000433C8
		public List<CardState> GetTransformPile()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.NewTransformPile.Keys);
			return this.battleState.GetCards(list);
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x000451F8 File Offset: 0x000433F8
		public List<CardState> GetRemovalPile()
		{
			List<uint> list = new List<uint>();
			list.AddRange(this.secretState.NewRemovalPile.Keys);
			return this.battleState.GetCards(list);
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x0004522D File Offset: 0x0004342D
		public bool LunarTributable
		{
			get
			{
				return (this.battleState == null || (ulong)this.battleState.TurnPlayerIndex == (ulong)((long)this.PlayerIndex)) && this.LunarTributeDisabled <= 0U && this.KeepableCardsClient > 0;
			}
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x00045262 File Offset: 0x00043462
		public List<CardState> GetAllCards()
		{
			return (from x in this.battleState.AllCards()
			where (ulong)x.PlayerIndex == (ulong)((long)this.PlayerIndex)
			select x).ToList<CardState>();
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00045285 File Offset: 0x00043485
		public int DiscardPileSize
		{
			get
			{
				return this.NewDiscardPile.Count + (int)this.SecretDiscardPileSize;
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x00045299 File Offset: 0x00043499
		public int BanishPileSize
		{
			get
			{
				return this.NewBanishPile.Count + (int)this.SecretBanishPileSize;
			}
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x000452B0 File Offset: 0x000434B0
		public FighterSecretState GetFighterSecretStateByCard(uint uniqueId)
		{
			return this.secretState.FighterSecrets.Values.FirstOrDefault((FighterSecretState t) => t.NewCardsInHand.ContainsKey(uniqueId));
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x000452EB File Offset: 0x000434EB
		public FighterState GetFighterStateByCard(uint uniqueId)
		{
			FighterSecretState fighterSecretStateByCard = this.GetFighterSecretStateByCard(uniqueId);
			if (fighterSecretStateByCard == null)
			{
				return null;
			}
			return fighterSecretStateByCard.fighterState;
		}

		// Token: 0x140001C0 RID: 448
		// (add) Token: 0x06001D58 RID: 7512 RVA: 0x00045300 File Offset: 0x00043500
		// (remove) Token: 0x06001D59 RID: 7513 RVA: 0x00045338 File Offset: 0x00043538
		public event PlayerState.EnergyEvent OnUpdateEnergyClient;

		// Token: 0x140001C1 RID: 449
		// (add) Token: 0x06001D5A RID: 7514 RVA: 0x00045370 File Offset: 0x00043570
		// (remove) Token: 0x06001D5B RID: 7515 RVA: 0x000453A8 File Offset: 0x000435A8
		public event PlayerState.KeepableCardsEvent OnUpdateKeepableCardsClient;

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000453DD File Offset: 0x000435DD
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x000453E8 File Offset: 0x000435E8
		public int EnergyClient
		{
			get
			{
				return this.energyClient;
			}
			set
			{
				int oldValue = this.energyClient;
				this.energyClient = value;
				PlayerState.EnergyEvent onUpdateEnergyClient = this.OnUpdateEnergyClient;
				if (onUpdateEnergyClient == null)
				{
					return;
				}
				onUpdateEnergyClient(value, oldValue, this);
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x00045416 File Offset: 0x00043616
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x00045420 File Offset: 0x00043620
		public int KeepableCardsClient
		{
			get
			{
				return this.keepableCardsClient;
			}
			set
			{
				int oldValue = this.keepableCardsClient;
				this.keepableCardsClient = value;
				PlayerState.KeepableCardsEvent onUpdateKeepableCardsClient = this.OnUpdateKeepableCardsClient;
				if (onUpdateKeepableCardsClient == null)
				{
					return;
				}
				onUpdateKeepableCardsClient(value, oldValue, this);
			}
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x0004544E File Offset: 0x0004364E
		public void ResetEnergyClient(int value = 0)
		{
			this.EnergyClient = value;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00045457 File Offset: 0x00043657
		public void ResetKeepableCardsClient(int value = 0)
		{
			this.KeepableCardsClient = value;
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x00045460 File Offset: 0x00043660
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x00045468 File Offset: 0x00043668
		// (set) Token: 0x06001D64 RID: 7524 RVA: 0x00045470 File Offset: 0x00043670
		public PlayerInfo Info { get; set; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x00045479 File Offset: 0x00043679
		// (set) Token: 0x06001D66 RID: 7526 RVA: 0x00045481 File Offset: 0x00043681
		public bool Surrendered { get; set; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001D67 RID: 7527 RVA: 0x0004548A File Offset: 0x0004368A
		// (set) Token: 0x06001D68 RID: 7528 RVA: 0x00045492 File Offset: 0x00043692
		public byte Energy { get; set; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001D69 RID: 7529 RVA: 0x0004549B File Offset: 0x0004369B
		// (set) Token: 0x06001D6A RID: 7530 RVA: 0x000454A3 File Offset: 0x000436A3
		public byte EnergyPerTurn { get; set; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001D6B RID: 7531 RVA: 0x000454AC File Offset: 0x000436AC
		// (set) Token: 0x06001D6C RID: 7532 RVA: 0x000454B4 File Offset: 0x000436B4
		public byte Remnants { get; set; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001D6D RID: 7533 RVA: 0x000454BD File Offset: 0x000436BD
		// (set) Token: 0x06001D6E RID: 7534 RVA: 0x000454C5 File Offset: 0x000436C5
		public byte MaxRemnants { get; set; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001D6F RID: 7535 RVA: 0x000454CE File Offset: 0x000436CE
		// (set) Token: 0x06001D70 RID: 7536 RVA: 0x000454D6 File Offset: 0x000436D6
		public byte EnergyBurstNumber { get; set; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001D71 RID: 7537 RVA: 0x000454DF File Offset: 0x000436DF
		// (set) Token: 0x06001D72 RID: 7538 RVA: 0x000454E7 File Offset: 0x000436E7
		public byte CardDrawPerTurn { get; set; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x000454F0 File Offset: 0x000436F0
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x000454F8 File Offset: 0x000436F8
		public uint DrawPileSize { get; set; }

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001D75 RID: 7541 RVA: 0x00045501 File Offset: 0x00043701
		// (set) Token: 0x06001D76 RID: 7542 RVA: 0x00045509 File Offset: 0x00043709
		public uint CardsInHandSize { get; set; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x00045512 File Offset: 0x00043712
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x0004551A File Offset: 0x0004371A
		public StateMap<bool> NewDiscardPile { get; set; }

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001D79 RID: 7545 RVA: 0x00045523 File Offset: 0x00043723
		// (set) Token: 0x06001D7A RID: 7546 RVA: 0x0004552B File Offset: 0x0004372B
		public StateMap<bool> NewBanishPile { get; set; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001D7B RID: 7547 RVA: 0x00045534 File Offset: 0x00043734
		// (set) Token: 0x06001D7C RID: 7548 RVA: 0x0004553C File Offset: 0x0004373C
		public StateMap<bool> NewTransformPile { get; set; }

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001D7D RID: 7549 RVA: 0x00045545 File Offset: 0x00043745
		// (set) Token: 0x06001D7E RID: 7550 RVA: 0x0004554D File Offset: 0x0004374D
		public uint SecretDiscardPileSize { get; set; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x00045556 File Offset: 0x00043756
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x0004555E File Offset: 0x0004375E
		public uint SecretBanishPileSize { get; set; }

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x00045567 File Offset: 0x00043767
		// (set) Token: 0x06001D82 RID: 7554 RVA: 0x0004556F File Offset: 0x0004376F
		public byte DrawBinding { get; set; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x00045578 File Offset: 0x00043778
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x00045580 File Offset: 0x00043780
		public byte DrawPromotion { get; set; }

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x00045589 File Offset: 0x00043789
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x00045591 File Offset: 0x00043791
		public bool Afk { get; set; }

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x0004559A File Offset: 0x0004379A
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x000455A2 File Offset: 0x000437A2
		public byte EnergyBinding { get; set; }

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x000455AB File Offset: 0x000437AB
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x000455B3 File Offset: 0x000437B3
		public byte EnergyPromotion { get; set; }

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x000455BC File Offset: 0x000437BC
		// (set) Token: 0x06001D8C RID: 7564 RVA: 0x000455C4 File Offset: 0x000437C4
		public uint LunarTributeDisabled { get; set; }

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x000455CD File Offset: 0x000437CD
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x000455D5 File Offset: 0x000437D5
		public uint FreeLunarTribute { get; set; }

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x000455DE File Offset: 0x000437DE
		// (set) Token: 0x06001D90 RID: 7568 RVA: 0x000455E6 File Offset: 0x000437E6
		public uint TurnCardsKeptNumber { get; set; }

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x000455EF File Offset: 0x000437EF
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x000455F7 File Offset: 0x000437F7
		public uint KeepableCardsNumber { get; set; }

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x00045600 File Offset: 0x00043800
		// (set) Token: 0x06001D94 RID: 7572 RVA: 0x00045608 File Offset: 0x00043808
		public uint TotalCardPlayed { get; set; }

		// Token: 0x06001D95 RID: 7573 RVA: 0x00045614 File Offset: 0x00043814
		public PlayerState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Info = new PlayerInfo(this.Path.GetNested(0U));
			this.NewDiscardPile = new StateMap<bool>(this.Path.GetNested(24U), null);
			this.NewBanishPile = new StateMap<bool>(this.Path.GetNested(25U), null);
			this.NewTransformPile = new StateMap<bool>(this.Path.GetNested(26U), null);
		}

		// Token: 0x140001C2 RID: 450
		// (add) Token: 0x06001D96 RID: 7574 RVA: 0x000456A4 File Offset: 0x000438A4
		// (remove) Token: 0x06001D97 RID: 7575 RVA: 0x000456D8 File Offset: 0x000438D8
		public static event EventHandler<FieldUpdateEventArgs<PlayerInfo, PlayerState>> OnInfoUpdate;

		// Token: 0x140001C3 RID: 451
		// (add) Token: 0x06001D98 RID: 7576 RVA: 0x0004570C File Offset: 0x0004390C
		// (remove) Token: 0x06001D99 RID: 7577 RVA: 0x00045740 File Offset: 0x00043940
		public static event EventHandler<FieldUpdateEventArgs<bool, PlayerState>> OnSurrenderedUpdate;

		// Token: 0x140001C4 RID: 452
		// (add) Token: 0x06001D9A RID: 7578 RVA: 0x00045774 File Offset: 0x00043974
		// (remove) Token: 0x06001D9B RID: 7579 RVA: 0x000457A8 File Offset: 0x000439A8
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnEnergyUpdate;

		// Token: 0x140001C5 RID: 453
		// (add) Token: 0x06001D9C RID: 7580 RVA: 0x000457DC File Offset: 0x000439DC
		// (remove) Token: 0x06001D9D RID: 7581 RVA: 0x00045810 File Offset: 0x00043A10
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnEnergyPerTurnUpdate;

		// Token: 0x140001C6 RID: 454
		// (add) Token: 0x06001D9E RID: 7582 RVA: 0x00045844 File Offset: 0x00043A44
		// (remove) Token: 0x06001D9F RID: 7583 RVA: 0x00045878 File Offset: 0x00043A78
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnRemnantsUpdate;

		// Token: 0x140001C7 RID: 455
		// (add) Token: 0x06001DA0 RID: 7584 RVA: 0x000458AC File Offset: 0x00043AAC
		// (remove) Token: 0x06001DA1 RID: 7585 RVA: 0x000458E0 File Offset: 0x00043AE0
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnMaxRemnantsUpdate;

		// Token: 0x140001C8 RID: 456
		// (add) Token: 0x06001DA2 RID: 7586 RVA: 0x00045914 File Offset: 0x00043B14
		// (remove) Token: 0x06001DA3 RID: 7587 RVA: 0x00045948 File Offset: 0x00043B48
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnEnergyBurstNumberUpdate;

		// Token: 0x140001C9 RID: 457
		// (add) Token: 0x06001DA4 RID: 7588 RVA: 0x0004597C File Offset: 0x00043B7C
		// (remove) Token: 0x06001DA5 RID: 7589 RVA: 0x000459B0 File Offset: 0x00043BB0
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnCardDrawPerTurnUpdate;

		// Token: 0x140001CA RID: 458
		// (add) Token: 0x06001DA6 RID: 7590 RVA: 0x000459E4 File Offset: 0x00043BE4
		// (remove) Token: 0x06001DA7 RID: 7591 RVA: 0x00045A18 File Offset: 0x00043C18
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnDrawPileSizeUpdate;

		// Token: 0x140001CB RID: 459
		// (add) Token: 0x06001DA8 RID: 7592 RVA: 0x00045A4C File Offset: 0x00043C4C
		// (remove) Token: 0x06001DA9 RID: 7593 RVA: 0x00045A80 File Offset: 0x00043C80
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnCardsInHandSizeUpdate;

		// Token: 0x140001CC RID: 460
		// (add) Token: 0x06001DAA RID: 7594 RVA: 0x00045AB4 File Offset: 0x00043CB4
		// (remove) Token: 0x06001DAB RID: 7595 RVA: 0x00045AE8 File Offset: 0x00043CE8
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerState>> OnNewDiscardPileUpdate;

		// Token: 0x140001CD RID: 461
		// (add) Token: 0x06001DAC RID: 7596 RVA: 0x00045B1C File Offset: 0x00043D1C
		// (remove) Token: 0x06001DAD RID: 7597 RVA: 0x00045B50 File Offset: 0x00043D50
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerState>> OnNewBanishPileUpdate;

		// Token: 0x140001CE RID: 462
		// (add) Token: 0x06001DAE RID: 7598 RVA: 0x00045B84 File Offset: 0x00043D84
		// (remove) Token: 0x06001DAF RID: 7599 RVA: 0x00045BB8 File Offset: 0x00043DB8
		public static event EventHandler<FieldUpdateEventArgs<StateMap<bool>, PlayerState>> OnNewTransformPileUpdate;

		// Token: 0x140001CF RID: 463
		// (add) Token: 0x06001DB0 RID: 7600 RVA: 0x00045BEC File Offset: 0x00043DEC
		// (remove) Token: 0x06001DB1 RID: 7601 RVA: 0x00045C20 File Offset: 0x00043E20
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnSecretDiscardPileSizeUpdate;

		// Token: 0x140001D0 RID: 464
		// (add) Token: 0x06001DB2 RID: 7602 RVA: 0x00045C54 File Offset: 0x00043E54
		// (remove) Token: 0x06001DB3 RID: 7603 RVA: 0x00045C88 File Offset: 0x00043E88
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnSecretBanishPileSizeUpdate;

		// Token: 0x140001D1 RID: 465
		// (add) Token: 0x06001DB4 RID: 7604 RVA: 0x00045CBC File Offset: 0x00043EBC
		// (remove) Token: 0x06001DB5 RID: 7605 RVA: 0x00045CF0 File Offset: 0x00043EF0
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnDrawBindingUpdate;

		// Token: 0x140001D2 RID: 466
		// (add) Token: 0x06001DB6 RID: 7606 RVA: 0x00045D24 File Offset: 0x00043F24
		// (remove) Token: 0x06001DB7 RID: 7607 RVA: 0x00045D58 File Offset: 0x00043F58
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnDrawPromotionUpdate;

		// Token: 0x140001D3 RID: 467
		// (add) Token: 0x06001DB8 RID: 7608 RVA: 0x00045D8C File Offset: 0x00043F8C
		// (remove) Token: 0x06001DB9 RID: 7609 RVA: 0x00045DC0 File Offset: 0x00043FC0
		public static event EventHandler<FieldUpdateEventArgs<bool, PlayerState>> OnAfkUpdate;

		// Token: 0x140001D4 RID: 468
		// (add) Token: 0x06001DBA RID: 7610 RVA: 0x00045DF4 File Offset: 0x00043FF4
		// (remove) Token: 0x06001DBB RID: 7611 RVA: 0x00045E28 File Offset: 0x00044028
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnEnergyBindingUpdate;

		// Token: 0x140001D5 RID: 469
		// (add) Token: 0x06001DBC RID: 7612 RVA: 0x00045E5C File Offset: 0x0004405C
		// (remove) Token: 0x06001DBD RID: 7613 RVA: 0x00045E90 File Offset: 0x00044090
		public static event EventHandler<FieldUpdateEventArgs<byte, PlayerState>> OnEnergyPromotionUpdate;

		// Token: 0x140001D6 RID: 470
		// (add) Token: 0x06001DBE RID: 7614 RVA: 0x00045EC4 File Offset: 0x000440C4
		// (remove) Token: 0x06001DBF RID: 7615 RVA: 0x00045EF8 File Offset: 0x000440F8
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnLunarTributeDisabledUpdate;

		// Token: 0x140001D7 RID: 471
		// (add) Token: 0x06001DC0 RID: 7616 RVA: 0x00045F2C File Offset: 0x0004412C
		// (remove) Token: 0x06001DC1 RID: 7617 RVA: 0x00045F60 File Offset: 0x00044160
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnFreeLunarTributeUpdate;

		// Token: 0x140001D8 RID: 472
		// (add) Token: 0x06001DC2 RID: 7618 RVA: 0x00045F94 File Offset: 0x00044194
		// (remove) Token: 0x06001DC3 RID: 7619 RVA: 0x00045FC8 File Offset: 0x000441C8
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnTurnCardsKeptNumberUpdate;

		// Token: 0x140001D9 RID: 473
		// (add) Token: 0x06001DC4 RID: 7620 RVA: 0x00045FFC File Offset: 0x000441FC
		// (remove) Token: 0x06001DC5 RID: 7621 RVA: 0x00046030 File Offset: 0x00044230
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnKeepableCardsNumberUpdate;

		// Token: 0x140001DA RID: 474
		// (add) Token: 0x06001DC6 RID: 7622 RVA: 0x00046064 File Offset: 0x00044264
		// (remove) Token: 0x06001DC7 RID: 7623 RVA: 0x00046098 File Offset: 0x00044298
		public static event EventHandler<FieldUpdateEventArgs<uint, PlayerState>> OnTotalCardPlayedUpdate;

		// Token: 0x06001DC8 RID: 7624 RVA: 0x000460CB File Offset: 0x000442CB
		public static void ClearInfoUpdateHandlers()
		{
			PlayerState.OnInfoUpdate = null;
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x000460D3 File Offset: 0x000442D3
		public static void ClearSurrenderedUpdateHandlers()
		{
			PlayerState.OnSurrenderedUpdate = null;
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x000460DB File Offset: 0x000442DB
		public static void ClearEnergyUpdateHandlers()
		{
			PlayerState.OnEnergyUpdate = null;
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x000460E3 File Offset: 0x000442E3
		public static void ClearEnergyPerTurnUpdateHandlers()
		{
			PlayerState.OnEnergyPerTurnUpdate = null;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000460EB File Offset: 0x000442EB
		public static void ClearRemnantsUpdateHandlers()
		{
			PlayerState.OnRemnantsUpdate = null;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x000460F3 File Offset: 0x000442F3
		public static void ClearMaxRemnantsUpdateHandlers()
		{
			PlayerState.OnMaxRemnantsUpdate = null;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000460FB File Offset: 0x000442FB
		public static void ClearEnergyBurstNumberUpdateHandlers()
		{
			PlayerState.OnEnergyBurstNumberUpdate = null;
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00046103 File Offset: 0x00044303
		public static void ClearCardDrawPerTurnUpdateHandlers()
		{
			PlayerState.OnCardDrawPerTurnUpdate = null;
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x0004610B File Offset: 0x0004430B
		public static void ClearDrawPileSizeUpdateHandlers()
		{
			PlayerState.OnDrawPileSizeUpdate = null;
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x00046113 File Offset: 0x00044313
		public static void ClearCardsInHandSizeUpdateHandlers()
		{
			PlayerState.OnCardsInHandSizeUpdate = null;
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x0004611B File Offset: 0x0004431B
		public static void ClearNewDiscardPileUpdateHandlers()
		{
			PlayerState.OnNewDiscardPileUpdate = null;
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x00046123 File Offset: 0x00044323
		public static void ClearNewBanishPileUpdateHandlers()
		{
			PlayerState.OnNewBanishPileUpdate = null;
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x0004612B File Offset: 0x0004432B
		public static void ClearNewTransformPileUpdateHandlers()
		{
			PlayerState.OnNewTransformPileUpdate = null;
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x00046133 File Offset: 0x00044333
		public static void ClearSecretDiscardPileSizeUpdateHandlers()
		{
			PlayerState.OnSecretDiscardPileSizeUpdate = null;
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0004613B File Offset: 0x0004433B
		public static void ClearSecretBanishPileSizeUpdateHandlers()
		{
			PlayerState.OnSecretBanishPileSizeUpdate = null;
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00046143 File Offset: 0x00044343
		public static void ClearDrawBindingUpdateHandlers()
		{
			PlayerState.OnDrawBindingUpdate = null;
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x0004614B File Offset: 0x0004434B
		public static void ClearDrawPromotionUpdateHandlers()
		{
			PlayerState.OnDrawPromotionUpdate = null;
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x00046153 File Offset: 0x00044353
		public static void ClearAfkUpdateHandlers()
		{
			PlayerState.OnAfkUpdate = null;
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x0004615B File Offset: 0x0004435B
		public static void ClearEnergyBindingUpdateHandlers()
		{
			PlayerState.OnEnergyBindingUpdate = null;
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00046163 File Offset: 0x00044363
		public static void ClearEnergyPromotionUpdateHandlers()
		{
			PlayerState.OnEnergyPromotionUpdate = null;
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0004616B File Offset: 0x0004436B
		public static void ClearLunarTributeDisabledUpdateHandlers()
		{
			PlayerState.OnLunarTributeDisabledUpdate = null;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x00046173 File Offset: 0x00044373
		public static void ClearFreeLunarTributeUpdateHandlers()
		{
			PlayerState.OnFreeLunarTributeUpdate = null;
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x0004617B File Offset: 0x0004437B
		public static void ClearTurnCardsKeptNumberUpdateHandlers()
		{
			PlayerState.OnTurnCardsKeptNumberUpdate = null;
		}

		// Token: 0x06001DDF RID: 7647 RVA: 0x00046183 File Offset: 0x00044383
		public static void ClearKeepableCardsNumberUpdateHandlers()
		{
			PlayerState.OnKeepableCardsNumberUpdate = null;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x0004618B File Offset: 0x0004438B
		public static void ClearTotalCardPlayedUpdateHandlers()
		{
			PlayerState.OnTotalCardPlayedUpdate = null;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x00046194 File Offset: 0x00044394
		public static void ClearUpdateHandlers()
		{
			PlayerState.OnInfoUpdate = null;
			PlayerState.OnSurrenderedUpdate = null;
			PlayerState.OnEnergyUpdate = null;
			PlayerState.OnEnergyPerTurnUpdate = null;
			PlayerState.OnRemnantsUpdate = null;
			PlayerState.OnMaxRemnantsUpdate = null;
			PlayerState.OnEnergyBurstNumberUpdate = null;
			PlayerState.OnCardDrawPerTurnUpdate = null;
			PlayerState.OnDrawPileSizeUpdate = null;
			PlayerState.OnCardsInHandSizeUpdate = null;
			PlayerState.OnNewDiscardPileUpdate = null;
			PlayerState.OnNewBanishPileUpdate = null;
			PlayerState.OnNewTransformPileUpdate = null;
			PlayerState.OnSecretDiscardPileSizeUpdate = null;
			PlayerState.OnSecretBanishPileSizeUpdate = null;
			PlayerState.OnDrawBindingUpdate = null;
			PlayerState.OnDrawPromotionUpdate = null;
			PlayerState.OnAfkUpdate = null;
			PlayerState.OnEnergyBindingUpdate = null;
			PlayerState.OnEnergyPromotionUpdate = null;
			PlayerState.OnLunarTributeDisabledUpdate = null;
			PlayerState.OnFreeLunarTributeUpdate = null;
			PlayerState.OnTurnCardsKeptNumberUpdate = null;
			PlayerState.OnKeepableCardsNumberUpdate = null;
			PlayerState.OnTotalCardPlayedUpdate = null;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x00046237 File Offset: 0x00044437
		public static PlayerState Deserialize(IReader reader, Path path = null)
		{
			PlayerState playerState = new PlayerState(path);
			playerState.Replace(reader, false);
			return playerState;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00046248 File Offset: 0x00044448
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
				return new WireType?(WireType.Varint);
			case 4U:
				return new WireType?(WireType.Varint);
			case 8U:
				return new WireType?(WireType.Varint);
			case 9U:
				return new WireType?(WireType.Varint);
			case 10U:
				return new WireType?(WireType.Varint);
			case 11U:
				return new WireType?(WireType.Varint);
			case 12U:
				return new WireType?(WireType.Varint);
			case 13U:
				return new WireType?(WireType.Varint);
			case 14U:
				return new WireType?(WireType.Varint);
			case 15U:
				return new WireType?(WireType.Varint);
			case 16U:
				return new WireType?(WireType.Varint);
			case 17U:
				return new WireType?(WireType.Varint);
			case 18U:
				return new WireType?(WireType.Varint);
			case 19U:
				return new WireType?(WireType.Varint);
			case 20U:
				return new WireType?(WireType.Varint);
			case 21U:
				return new WireType?(WireType.Varint);
			case 22U:
				return new WireType?(WireType.Varint);
			case 23U:
				return new WireType?(WireType.Varint);
			case 24U:
				return new WireType?(WireType.Sized);
			case 25U:
				return new WireType?(WireType.Sized);
			case 26U:
				return new WireType?(WireType.Sized);
			case 27U:
				return new WireType?(WireType.Varint);
			}
			return null;
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00046388 File Offset: 0x00044588
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.Info;
			}
			switch (tag)
			{
			case 24U:
				return this.NewDiscardPile;
			case 25U:
				return this.NewBanishPile;
			case 26U:
				return this.NewTransformPile;
			default:
				return null;
			}
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x000463C4 File Offset: 0x000445C4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Info = this.MaybeNotify<PlayerInfo>(0U, PlayerInfo.Deserialize(reader, this.Path.GetNested(0U)), this.Info, PlayerState.OnInfoUpdate, shouldNotify);
				return;
			case 1U:
				this.Surrendered = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.Surrendered, PlayerState.OnSurrenderedUpdate, shouldNotify);
				return;
			case 2U:
				this.Energy = this.MaybeNotify<byte>(2U, reader.ReadByte(), this.Energy, PlayerState.OnEnergyUpdate, shouldNotify);
				return;
			case 3U:
				this.DrawPileSize = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.DrawPileSize, PlayerState.OnDrawPileSizeUpdate, shouldNotify);
				return;
			case 4U:
				this.CardsInHandSize = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.CardsInHandSize, PlayerState.OnCardsInHandSizeUpdate, shouldNotify);
				return;
			case 8U:
				this.SecretDiscardPileSize = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.SecretDiscardPileSize, PlayerState.OnSecretDiscardPileSizeUpdate, shouldNotify);
				return;
			case 9U:
				this.SecretBanishPileSize = this.MaybeNotify<uint>(9U, reader.ReadUInt32(), this.SecretBanishPileSize, PlayerState.OnSecretBanishPileSizeUpdate, shouldNotify);
				return;
			case 10U:
				this.DrawBinding = this.MaybeNotify<byte>(10U, reader.ReadByte(), this.DrawBinding, PlayerState.OnDrawBindingUpdate, shouldNotify);
				return;
			case 11U:
				this.DrawPromotion = this.MaybeNotify<byte>(11U, reader.ReadByte(), this.DrawPromotion, PlayerState.OnDrawPromotionUpdate, shouldNotify);
				return;
			case 12U:
				this.Afk = this.MaybeNotify<bool>(12U, reader.ReadBoolean(), this.Afk, PlayerState.OnAfkUpdate, shouldNotify);
				return;
			case 13U:
				this.EnergyBinding = this.MaybeNotify<byte>(13U, reader.ReadByte(), this.EnergyBinding, PlayerState.OnEnergyBindingUpdate, shouldNotify);
				return;
			case 14U:
				this.EnergyPromotion = this.MaybeNotify<byte>(14U, reader.ReadByte(), this.EnergyPromotion, PlayerState.OnEnergyPromotionUpdate, shouldNotify);
				return;
			case 15U:
				this.LunarTributeDisabled = this.MaybeNotify<uint>(15U, reader.ReadUInt32(), this.LunarTributeDisabled, PlayerState.OnLunarTributeDisabledUpdate, shouldNotify);
				return;
			case 16U:
				this.FreeLunarTribute = this.MaybeNotify<uint>(16U, reader.ReadUInt32(), this.FreeLunarTribute, PlayerState.OnFreeLunarTributeUpdate, shouldNotify);
				return;
			case 17U:
				this.EnergyPerTurn = this.MaybeNotify<byte>(17U, reader.ReadByte(), this.EnergyPerTurn, PlayerState.OnEnergyPerTurnUpdate, shouldNotify);
				return;
			case 18U:
				this.Remnants = this.MaybeNotify<byte>(18U, reader.ReadByte(), this.Remnants, PlayerState.OnRemnantsUpdate, shouldNotify);
				return;
			case 19U:
				this.MaxRemnants = this.MaybeNotify<byte>(19U, reader.ReadByte(), this.MaxRemnants, PlayerState.OnMaxRemnantsUpdate, shouldNotify);
				return;
			case 20U:
				this.EnergyBurstNumber = this.MaybeNotify<byte>(20U, reader.ReadByte(), this.EnergyBurstNumber, PlayerState.OnEnergyBurstNumberUpdate, shouldNotify);
				return;
			case 21U:
				this.CardDrawPerTurn = this.MaybeNotify<byte>(21U, reader.ReadByte(), this.CardDrawPerTurn, PlayerState.OnCardDrawPerTurnUpdate, shouldNotify);
				return;
			case 22U:
				this.TurnCardsKeptNumber = this.MaybeNotify<uint>(22U, reader.ReadUInt32(), this.TurnCardsKeptNumber, PlayerState.OnTurnCardsKeptNumberUpdate, shouldNotify);
				return;
			case 23U:
				this.KeepableCardsNumber = this.MaybeNotify<uint>(23U, reader.ReadUInt32(), this.KeepableCardsNumber, PlayerState.OnKeepableCardsNumberUpdate, shouldNotify);
				return;
			case 24U:
				this.NewDiscardPile = this.MaybeNotify<StateMap<bool>>(24U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(24U)), this.NewDiscardPile, PlayerState.OnNewDiscardPileUpdate, shouldNotify);
				return;
			case 25U:
				this.NewBanishPile = this.MaybeNotify<StateMap<bool>>(25U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(25U)), this.NewBanishPile, PlayerState.OnNewBanishPileUpdate, shouldNotify);
				return;
			case 26U:
				this.NewTransformPile = this.MaybeNotify<StateMap<bool>>(26U, StateMap<bool>.Deserialize(reader, this.Path.GetNested(26U)), this.NewTransformPile, PlayerState.OnNewTransformPileUpdate, shouldNotify);
				return;
			case 27U:
				this.TotalCardPlayed = this.MaybeNotify<uint>(27U, reader.ReadUInt32(), this.TotalCardPlayed, PlayerState.OnTotalCardPlayedUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x000467D4 File Offset: 0x000449D4
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, PlayerState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, PlayerState> e = new FieldUpdateEventArgs<TValue, PlayerState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000C6B RID: 3179
		[JsonIgnore]
		public BattleState battleState;

		// Token: 0x04000C6C RID: 3180
		[JsonIgnore]
		public PlayerSecretState secretState;

		// Token: 0x04000C6D RID: 3181
		[JsonIgnore]
		public readonly List<uint> castedCards = new List<uint>();

		// Token: 0x04000C70 RID: 3184
		private int energyClient;

		// Token: 0x04000C71 RID: 3185
		private int keepableCardsClient;

		// Token: 0x020002A4 RID: 676
		// (Invoke) Token: 0x06001DEC RID: 7660
		public delegate void EnergyEvent(int newValue, int oldValue, PlayerState playerState);

		// Token: 0x020002A5 RID: 677
		// (Invoke) Token: 0x06001DF0 RID: 7664
		public delegate void KeepableCardsEvent(int newValue, int oldValue, PlayerState playerState);
	}
}
