using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using Core;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000289 RID: 649
	public sealed class FighterState : IState
	{
		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000417C1 File Offset: 0x0003F9C1
		[JsonIgnore]
		public uint ShieldPublic
		{
			get
			{
				FighterSecretState fighterSecretState = this.secretState;
				return ((fighterSecretState != null) ? fighterSecretState.Shield : 0U) + this.Shield;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000417DC File Offset: 0x0003F9DC
		[JsonIgnore]
		public string FighterId
		{
			get
			{
				if (this.Info.IsAxie())
				{
					return this.Info.Id;
				}
				if (string.IsNullOrEmpty(this.fId))
				{
					this.fId = string.Format("{0}:{1}", this.Info.Id, this.FighterIndex);
				}
				return this.fId;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0004183B File Offset: 0x0003FA3B
		[JsonIgnore]
		public int FighterIndex
		{
			get
			{
				if (this.fIndex == -1)
				{
					this.fIndex = this.battleState.Fighters.IndexOf(this);
				}
				return this.fIndex;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x00041863 File Offset: 0x0003FA63
		[JsonIgnore]
		public bool CanAttack
		{
			get
			{
				return this.Disabled <= 0U && this.Meditate <= 0U && this.Stun <= 0U;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x00041888 File Offset: 0x0003FA88
		[JsonIgnore]
		public IEnumerable<CardState> Cards
		{
			get
			{
				uint fighterIndex = (uint)this.battleState.Fighters.IndexOf(this);
				return (from x in this.battleState.AllCards()
				where x.FighterIndex.IsSome && x.FighterIndex.ValueOrDefault == fighterIndex
				select x).ToList<CardState>();
			}
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000418D4 File Offset: 0x0003FAD4
		public IEnumerable<StatusState> GetRuneStatuses()
		{
			List<StatusState> list = new List<StatusState>();
			for (int i = 0; i < this.Info.Runes.Count; i++)
			{
				RuneInfo rune = this.Info.Runes[i];
				RuneInfos runeInfos = Locator<DataSystem>.Instance.Get<RuneInfos>(null);
				RuneInfo runeInfo = runeInfos.Get(rune.ItemId);
				if (runeInfo != null)
				{
					if (!HttpConstants.Current.battle.showAllSoloRunes && runeInfo.Item().refStatuses.Contains(HttpConstants.Current.battle.solo))
					{
						bool flag = false;
						Func<RuneInfo, bool> <>9__1;
						foreach (FighterState fighterState in (from x in this.battleState.Fighters.ToList<FighterState>()
						where x != this && x.PlayerIndex == this.PlayerIndex
						select x).ToList<FighterState>())
						{
							IEnumerable<RuneInfo> runes = fighterState.Info.Runes;
							Func<RuneInfo, bool> predicate;
							if ((predicate = <>9__1) == null)
							{
								predicate = (<>9__1 = ((RuneInfo r) => r.runeCode == rune.runeCode));
							}
							RuneInfo runeInfo2 = runes.FirstOrDefault(predicate);
							if (runeInfo2 != null)
							{
								RuneInfo runeInfo3 = runeInfos.Get(runeInfo2.ItemId);
								if (runeInfo3 != null)
								{
									if (runeInfo.tier < runeInfo3.tier)
									{
										flag = true;
										break;
									}
									if (runeInfo.tier == runeInfo3.tier && fighterState.Position < this.Position)
									{
										flag = true;
										break;
									}
								}
							}
						}
						if (flag)
						{
							break;
						}
					}
					string text = runeInfo.itemId.ToTitleCase().Replace("_", "");
					StatusInfos statusInfos = Locator<DataSystem>.Instance.Get<StatusInfos>(null);
					StatusInfo statusInfo = statusInfos.Get(text) ?? new StatusInfo();
					statusInfo.id = text;
					statusInfo.liName = runeInfo.Item().liName;
					statusInfo.liDesc = runeInfo.Item().liDesc;
					statusInfo.image = runeInfo.Item().image;
					statusInfo.showStack = true;
					statusInfo.showTurn = true;
					statusInfo.refOtherCards = runeInfo.Item().refOtherCards;
					statusInfo.refToolCards = runeInfo.Item().refToolCards;
					statusInfo.refStatuses = runeInfo.Item().refStatuses;
					statusInfo.refTooltips = runeInfo.Item().refTooltips;
					statusInfos.Upsert(statusInfo);
					StatusState item = StatusState.Create(1U, 0U, new Duration(null), new StateList<uint>(null, new List<uint>
					{
						(uint)this.FighterIndex
					}), StatusInfo.Create((uint)(i + this.FighterIndex * 100 + 1000), false, text));
					list.Add(item);
				}
			}
			return list;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x00041BA4 File Offset: 0x0003FDA4
		public int AxieType(BattleState bs)
		{
			if (!this.GetCardInfos(bs).Any((CardInfo x) => x != null && x.partValue % 2 == 1))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x00041BD8 File Offset: 0x0003FDD8
		private IEnumerable<CardInfo> GetCardInfos(BattleState bs)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			CardInfos cardInfos = instance.Get<CardInfos>(null);
			uint fighterIndex = (uint)bs.Fighters.IndexOf(this);
			return (from x in bs.AllCards()
			where x.FighterIndex.Is(fighterIndex)
			select cardInfos.Find((CardInfo y) => y.abilityId == x.abilityId)).ToList<CardInfo>();
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x00041C3D File Offset: 0x0003FE3D
		public bool IsSummon()
		{
			return Locator<DataSystem>.Instance.Get<SummonerInfos>(null).Has(this.Info.FighterCode);
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x00041C5A File Offset: 0x0003FE5A
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x00041C62 File Offset: 0x0003FE62
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x00041C6A File Offset: 0x0003FE6A
		public FighterInfo Info { get; set; }

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x00041C73 File Offset: 0x0003FE73
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x00041C7B File Offset: 0x0003FE7B
		public uint PlayerIndex { get; set; }

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x00041C84 File Offset: 0x0003FE84
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x00041C8C File Offset: 0x0003FE8C
		public byte Position { get; set; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x00041C95 File Offset: 0x0003FE95
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x00041C9D File Offset: 0x0003FE9D
		public uint MaxHp { get; set; }

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x00041CA6 File Offset: 0x0003FEA6
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x00041CAE File Offset: 0x0003FEAE
		public uint Hp { get; set; }

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x00041CB7 File Offset: 0x0003FEB7
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x00041CBF File Offset: 0x0003FEBF
		public uint Disabled { get; set; }

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x00041CC8 File Offset: 0x0003FEC8
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x00041CD0 File Offset: 0x0003FED0
		public uint AttackDisabled { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x00041CD9 File Offset: 0x0003FED9
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x00041CE1 File Offset: 0x0003FEE1
		public uint SkillDisabled { get; set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x00041CEA File Offset: 0x0003FEEA
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x00041CF2 File Offset: 0x0003FEF2
		public uint ShieldDisabled { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x00041CFB File Offset: 0x0003FEFB
		// (set) Token: 0x06001BA6 RID: 7078 RVA: 0x00041D03 File Offset: 0x0003FF03
		public uint PowerDisabled { get; set; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x00041D0C File Offset: 0x0003FF0C
		// (set) Token: 0x06001BA8 RID: 7080 RVA: 0x00041D14 File Offset: 0x0003FF14
		public bool IsAlive { get; set; }

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x00041D1D File Offset: 0x0003FF1D
		// (set) Token: 0x06001BAA RID: 7082 RVA: 0x00041D25 File Offset: 0x0003FF25
		public Option<ChimeraInfo> ChimeraInfo { get; set; }

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001BAB RID: 7083 RVA: 0x00041D2E File Offset: 0x0003FF2E
		// (set) Token: 0x06001BAC RID: 7084 RVA: 0x00041D36 File Offset: 0x0003FF36
		public StateList<Intent> Intents { get; set; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001BAD RID: 7085 RVA: 0x00041D3F File Offset: 0x0003FF3F
		// (set) Token: 0x06001BAE RID: 7086 RVA: 0x00041D47 File Offset: 0x0003FF47
		public uint Shield { get; set; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x00041D50 File Offset: 0x0003FF50
		// (set) Token: 0x06001BB0 RID: 7088 RVA: 0x00041D58 File Offset: 0x0003FF58
		public uint Meditate { get; set; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x00041D61 File Offset: 0x0003FF61
		// (set) Token: 0x06001BB2 RID: 7090 RVA: 0x00041D69 File Offset: 0x0003FF69
		public uint Stun { get; set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x00041D72 File Offset: 0x0003FF72
		// (set) Token: 0x06001BB4 RID: 7092 RVA: 0x00041D7A File Offset: 0x0003FF7A
		public uint Sleep { get; set; }

		// Token: 0x06001BB5 RID: 7093 RVA: 0x00041D84 File Offset: 0x0003FF84
		public FighterState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Info = new FighterInfo(this.Path.GetNested(0U));
			this.ChimeraInfo = new Option<ChimeraInfo>(this.Path.GetNested(11U));
			this.Intents = new StateList<Intent>(this.Path.GetNested(12U), null);
		}

		// Token: 0x1400019F RID: 415
		// (add) Token: 0x06001BB6 RID: 7094 RVA: 0x00041DF8 File Offset: 0x0003FFF8
		// (remove) Token: 0x06001BB7 RID: 7095 RVA: 0x00041E2C File Offset: 0x0004002C
		public static event EventHandler<FieldUpdateEventArgs<FighterInfo, FighterState>> OnInfoUpdate;

		// Token: 0x140001A0 RID: 416
		// (add) Token: 0x06001BB8 RID: 7096 RVA: 0x00041E60 File Offset: 0x00040060
		// (remove) Token: 0x06001BB9 RID: 7097 RVA: 0x00041E94 File Offset: 0x00040094
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnPlayerIndexUpdate;

		// Token: 0x140001A1 RID: 417
		// (add) Token: 0x06001BBA RID: 7098 RVA: 0x00041EC8 File Offset: 0x000400C8
		// (remove) Token: 0x06001BBB RID: 7099 RVA: 0x00041EFC File Offset: 0x000400FC
		public static event EventHandler<FieldUpdateEventArgs<byte, FighterState>> OnPositionUpdate;

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06001BBC RID: 7100 RVA: 0x00041F30 File Offset: 0x00040130
		// (remove) Token: 0x06001BBD RID: 7101 RVA: 0x00041F64 File Offset: 0x00040164
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnMaxHpUpdate;

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06001BBE RID: 7102 RVA: 0x00041F98 File Offset: 0x00040198
		// (remove) Token: 0x06001BBF RID: 7103 RVA: 0x00041FCC File Offset: 0x000401CC
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnHpUpdate;

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06001BC0 RID: 7104 RVA: 0x00042000 File Offset: 0x00040200
		// (remove) Token: 0x06001BC1 RID: 7105 RVA: 0x00042034 File Offset: 0x00040234
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnDisabledUpdate;

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06001BC2 RID: 7106 RVA: 0x00042068 File Offset: 0x00040268
		// (remove) Token: 0x06001BC3 RID: 7107 RVA: 0x0004209C File Offset: 0x0004029C
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnAttackDisabledUpdate;

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x06001BC4 RID: 7108 RVA: 0x000420D0 File Offset: 0x000402D0
		// (remove) Token: 0x06001BC5 RID: 7109 RVA: 0x00042104 File Offset: 0x00040304
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnSkillDisabledUpdate;

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x06001BC6 RID: 7110 RVA: 0x00042138 File Offset: 0x00040338
		// (remove) Token: 0x06001BC7 RID: 7111 RVA: 0x0004216C File Offset: 0x0004036C
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnShieldDisabledUpdate;

		// Token: 0x140001A8 RID: 424
		// (add) Token: 0x06001BC8 RID: 7112 RVA: 0x000421A0 File Offset: 0x000403A0
		// (remove) Token: 0x06001BC9 RID: 7113 RVA: 0x000421D4 File Offset: 0x000403D4
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnPowerDisabledUpdate;

		// Token: 0x140001A9 RID: 425
		// (add) Token: 0x06001BCA RID: 7114 RVA: 0x00042208 File Offset: 0x00040408
		// (remove) Token: 0x06001BCB RID: 7115 RVA: 0x0004223C File Offset: 0x0004043C
		public static event EventHandler<FieldUpdateEventArgs<bool, FighterState>> OnIsAliveUpdate;

		// Token: 0x140001AA RID: 426
		// (add) Token: 0x06001BCC RID: 7116 RVA: 0x00042270 File Offset: 0x00040470
		// (remove) Token: 0x06001BCD RID: 7117 RVA: 0x000422A4 File Offset: 0x000404A4
		public static event EventHandler<FieldUpdateEventArgs<Option<ChimeraInfo>, FighterState>> OnChimeraInfoUpdate;

		// Token: 0x140001AB RID: 427
		// (add) Token: 0x06001BCE RID: 7118 RVA: 0x000422D8 File Offset: 0x000404D8
		// (remove) Token: 0x06001BCF RID: 7119 RVA: 0x0004230C File Offset: 0x0004050C
		public static event EventHandler<FieldUpdateEventArgs<StateList<Intent>, FighterState>> OnIntentsUpdate;

		// Token: 0x140001AC RID: 428
		// (add) Token: 0x06001BD0 RID: 7120 RVA: 0x00042340 File Offset: 0x00040540
		// (remove) Token: 0x06001BD1 RID: 7121 RVA: 0x00042374 File Offset: 0x00040574
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnShieldUpdate;

		// Token: 0x140001AD RID: 429
		// (add) Token: 0x06001BD2 RID: 7122 RVA: 0x000423A8 File Offset: 0x000405A8
		// (remove) Token: 0x06001BD3 RID: 7123 RVA: 0x000423DC File Offset: 0x000405DC
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnMeditateUpdate;

		// Token: 0x140001AE RID: 430
		// (add) Token: 0x06001BD4 RID: 7124 RVA: 0x00042410 File Offset: 0x00040610
		// (remove) Token: 0x06001BD5 RID: 7125 RVA: 0x00042444 File Offset: 0x00040644
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnStunUpdate;

		// Token: 0x140001AF RID: 431
		// (add) Token: 0x06001BD6 RID: 7126 RVA: 0x00042478 File Offset: 0x00040678
		// (remove) Token: 0x06001BD7 RID: 7127 RVA: 0x000424AC File Offset: 0x000406AC
		public static event EventHandler<FieldUpdateEventArgs<uint, FighterState>> OnSleepUpdate;

		// Token: 0x06001BD8 RID: 7128 RVA: 0x000424DF File Offset: 0x000406DF
		public static void ClearInfoUpdateHandlers()
		{
			FighterState.OnInfoUpdate = null;
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x000424E7 File Offset: 0x000406E7
		public static void ClearPlayerIndexUpdateHandlers()
		{
			FighterState.OnPlayerIndexUpdate = null;
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x000424EF File Offset: 0x000406EF
		public static void ClearPositionUpdateHandlers()
		{
			FighterState.OnPositionUpdate = null;
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x000424F7 File Offset: 0x000406F7
		public static void ClearMaxHpUpdateHandlers()
		{
			FighterState.OnMaxHpUpdate = null;
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x000424FF File Offset: 0x000406FF
		public static void ClearHpUpdateHandlers()
		{
			FighterState.OnHpUpdate = null;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x00042507 File Offset: 0x00040707
		public static void ClearDisabledUpdateHandlers()
		{
			FighterState.OnDisabledUpdate = null;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0004250F File Offset: 0x0004070F
		public static void ClearAttackDisabledUpdateHandlers()
		{
			FighterState.OnAttackDisabledUpdate = null;
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00042517 File Offset: 0x00040717
		public static void ClearSkillDisabledUpdateHandlers()
		{
			FighterState.OnSkillDisabledUpdate = null;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x0004251F File Offset: 0x0004071F
		public static void ClearShieldDisabledUpdateHandlers()
		{
			FighterState.OnShieldDisabledUpdate = null;
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x00042527 File Offset: 0x00040727
		public static void ClearPowerDisabledUpdateHandlers()
		{
			FighterState.OnPowerDisabledUpdate = null;
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0004252F File Offset: 0x0004072F
		public static void ClearIsAliveUpdateHandlers()
		{
			FighterState.OnIsAliveUpdate = null;
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x00042537 File Offset: 0x00040737
		public static void ClearChimeraInfoUpdateHandlers()
		{
			FighterState.OnChimeraInfoUpdate = null;
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0004253F File Offset: 0x0004073F
		public static void ClearIntentsUpdateHandlers()
		{
			FighterState.OnIntentsUpdate = null;
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x00042547 File Offset: 0x00040747
		public static void ClearShieldUpdateHandlers()
		{
			FighterState.OnShieldUpdate = null;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0004254F File Offset: 0x0004074F
		public static void ClearMeditateUpdateHandlers()
		{
			FighterState.OnMeditateUpdate = null;
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x00042557 File Offset: 0x00040757
		public static void ClearStunUpdateHandlers()
		{
			FighterState.OnStunUpdate = null;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0004255F File Offset: 0x0004075F
		public static void ClearSleepUpdateHandlers()
		{
			FighterState.OnSleepUpdate = null;
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x00042568 File Offset: 0x00040768
		public static void ClearUpdateHandlers()
		{
			FighterState.OnInfoUpdate = null;
			FighterState.OnPlayerIndexUpdate = null;
			FighterState.OnPositionUpdate = null;
			FighterState.OnMaxHpUpdate = null;
			FighterState.OnHpUpdate = null;
			FighterState.OnDisabledUpdate = null;
			FighterState.OnAttackDisabledUpdate = null;
			FighterState.OnSkillDisabledUpdate = null;
			FighterState.OnShieldDisabledUpdate = null;
			FighterState.OnPowerDisabledUpdate = null;
			FighterState.OnIsAliveUpdate = null;
			FighterState.OnChimeraInfoUpdate = null;
			FighterState.OnIntentsUpdate = null;
			FighterState.OnShieldUpdate = null;
			FighterState.OnMeditateUpdate = null;
			FighterState.OnStunUpdate = null;
			FighterState.OnSleepUpdate = null;
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x000425DB File Offset: 0x000407DB
		public static FighterState Deserialize(IReader reader, Path path = null)
		{
			FighterState fighterState = new FighterState(path);
			fighterState.Replace(reader, false);
			return fighterState;
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x000425EC File Offset: 0x000407EC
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
			case 5U:
				return new WireType?(WireType.Varint);
			case 6U:
				return new WireType?(WireType.Varint);
			case 7U:
				return new WireType?(WireType.Varint);
			case 8U:
				return new WireType?(WireType.Varint);
			case 9U:
				return new WireType?(WireType.Varint);
			case 10U:
				return new WireType?(WireType.Varint);
			case 11U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			case 13U:
				return new WireType?(WireType.Varint);
			case 14U:
				return new WireType?(WireType.Varint);
			case 15U:
				return new WireType?(WireType.Varint);
			case 16U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x000426C5 File Offset: 0x000408C5
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.Info;
			}
			if (tag == 11U)
			{
				return this.ChimeraInfo;
			}
			if (tag != 12U)
			{
				return null;
			}
			return this.Intents;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000426EC File Offset: 0x000408EC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Info = this.MaybeNotify<FighterInfo>(0U, FighterInfo.Deserialize(reader, this.Path.GetNested(0U)), this.Info, FighterState.OnInfoUpdate, shouldNotify);
				return;
			case 1U:
				this.PlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.PlayerIndex, FighterState.OnPlayerIndexUpdate, shouldNotify);
				return;
			case 2U:
				this.Position = this.MaybeNotify<byte>(2U, reader.ReadByte(), this.Position, FighterState.OnPositionUpdate, shouldNotify);
				return;
			case 3U:
				this.MaxHp = this.MaybeNotify<uint>(3U, reader.ReadUInt32(), this.MaxHp, FighterState.OnMaxHpUpdate, shouldNotify);
				return;
			case 4U:
				this.Hp = this.MaybeNotify<uint>(4U, reader.ReadUInt32(), this.Hp, FighterState.OnHpUpdate, shouldNotify);
				return;
			case 5U:
				this.Disabled = this.MaybeNotify<uint>(5U, reader.ReadUInt32(), this.Disabled, FighterState.OnDisabledUpdate, shouldNotify);
				return;
			case 6U:
				this.AttackDisabled = this.MaybeNotify<uint>(6U, reader.ReadUInt32(), this.AttackDisabled, FighterState.OnAttackDisabledUpdate, shouldNotify);
				return;
			case 7U:
				this.SkillDisabled = this.MaybeNotify<uint>(7U, reader.ReadUInt32(), this.SkillDisabled, FighterState.OnSkillDisabledUpdate, shouldNotify);
				return;
			case 8U:
				this.ShieldDisabled = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.ShieldDisabled, FighterState.OnShieldDisabledUpdate, shouldNotify);
				return;
			case 9U:
				this.PowerDisabled = this.MaybeNotify<uint>(9U, reader.ReadUInt32(), this.PowerDisabled, FighterState.OnPowerDisabledUpdate, shouldNotify);
				return;
			case 10U:
				this.IsAlive = this.MaybeNotify<bool>(10U, reader.ReadBoolean(), this.IsAlive, FighterState.OnIsAliveUpdate, shouldNotify);
				return;
			case 11U:
				this.ChimeraInfo = this.MaybeNotify<Option<ChimeraInfo>>(11U, Option<Origin.State.ChimeraInfo>.Deserialize(reader, this.Path.GetNested(11U)), this.ChimeraInfo, FighterState.OnChimeraInfoUpdate, shouldNotify);
				return;
			case 12U:
				this.Intents = this.MaybeNotify<StateList<Intent>>(12U, StateList<Intent>.Deserialize(reader, this.Path.GetNested(12U)), this.Intents, FighterState.OnIntentsUpdate, shouldNotify);
				return;
			case 13U:
				this.Shield = this.MaybeNotify<uint>(13U, reader.ReadUInt32(), this.Shield, FighterState.OnShieldUpdate, shouldNotify);
				return;
			case 14U:
				this.Meditate = this.MaybeNotify<uint>(14U, reader.ReadUInt32(), this.Meditate, FighterState.OnMeditateUpdate, shouldNotify);
				return;
			case 15U:
				this.Stun = this.MaybeNotify<uint>(15U, reader.ReadUInt32(), this.Stun, FighterState.OnStunUpdate, shouldNotify);
				return;
			case 16U:
				this.Sleep = this.MaybeNotify<uint>(16U, reader.ReadUInt32(), this.Sleep, FighterState.OnSleepUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000429B0 File Offset: 0x00040BB0
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, FighterState> e = new FieldUpdateEventArgs<TValue, FighterState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000BF0 RID: 3056
		[JsonIgnore]
		public BattleState battleState;

		// Token: 0x04000BF1 RID: 3057
		[JsonIgnore]
		public PlayerState playerState;

		// Token: 0x04000BF2 RID: 3058
		[JsonIgnore]
		public FighterSecretState secretState;

		// Token: 0x04000BF3 RID: 3059
		private string fId;

		// Token: 0x04000BF4 RID: 3060
		private int fIndex = -1;
	}
}
