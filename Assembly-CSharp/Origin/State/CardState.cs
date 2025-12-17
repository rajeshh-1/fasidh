using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using Core;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Builtins;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200025D RID: 605
	public sealed class CardState : IState
	{
		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0003BBF1 File Offset: 0x00039DF1
		[JsonIgnore]
		public uint uniqueId
		{
			get
			{
				return this.Info.Id;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x0003BBFE File Offset: 0x00039DFE
		[JsonIgnore]
		public int energy
		{
			get
			{
				if (this.EnergyCost.NumberVariant != null)
				{
					return (int)this.EnergyCost.NumberVariant.Energy;
				}
				if (this.EnergyCost.XVariant != null)
				{
					return -1;
				}
				EnergyCost.None noneVariant = this.EnergyCost.NoneVariant;
				return 0;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0003BC3A File Offset: 0x00039E3A
		[JsonIgnore]
		public string abilityId
		{
			get
			{
				return string.Format("{0}-{1}-{2:D2}", this.Info.PartClass, this.Info.PartType, this.Info.PartValue).ToLower();
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x0003BC74 File Offset: 0x00039E74
		public bool playable
		{
			get
			{
				AbilityType.Status statusVariant = this.Info.AbilityType.StatusVariant;
				if (((statusVariant != null) ? statusVariant.F0.UnplayableVariant : null) != null)
				{
					return false;
				}
				AbilityType.Curse curseVariant = this.Info.AbilityType.CurseVariant;
				return ((curseVariant != null) ? curseVariant.Playability.UnplayableVariant : null) == null;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0003BCCC File Offset: 0x00039ECC
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0003BCD4 File Offset: 0x00039ED4
		public CardPlayHint hint { get; private set; }

		// Token: 0x0600180C RID: 6156 RVA: 0x0003BCDD File Offset: 0x00039EDD
		public void SetHint(CardPlayHint h)
		{
			this.hint = h;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0003BCE6 File Offset: 0x00039EE6
		public bool CanTarget(uint fighterIndex)
		{
			return this.hint != null && this.hint.NumOptions.IsSome && this.hint.TargetCandidates.Contains(fighterIndex);
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0003BD15 File Offset: 0x00039F15
		public bool NeedTargetPosition
		{
			get
			{
				return this.hint != null && this.hint.NumPositions.IsSome && this.hint.PositionCandidates.Count > 0;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600180F RID: 6159 RVA: 0x0003BD48 File Offset: 0x00039F48
		public List<int> PositionCandidates
		{
			get
			{
				if (this.hint != null)
				{
					return (from x in this.hint.PositionCandidates
					select (int)x).ToList<int>();
				}
				return new List<int>();
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0003BD97 File Offset: 0x00039F97
		public int[] Customs
		{
			get
			{
				return new int[]
				{
					(int)this.Custom1,
					(int)this.Custom2,
					(int)this.Custom3
				};
			}
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0003BDBC File Offset: 0x00039FBC
		public List<string> vfxAttributes()
		{
			List<string> list = new List<string>();
			PlayerState playerState = this.playerState;
			if (((playerState != null) ? playerState.battleState : null) != null)
			{
				BattleState battleState = this.playerState.battleState;
				if (battleState.IsCardKept(this.Info.Id))
				{
					list.Add("Retain");
				}
				if (this.fighterState != null)
				{
					uint fighterIndex = (uint)this.fighterState.FighterIndex;
					if ((from x in battleState.GetAllStatuses()
					where x.AffectedFighterIndices.Contains(fighterIndex)
					select x).Any((StatusState x) => x.Info.statusCode == "Sleep"))
					{
						list.Add("Sleep");
					}
				}
			}
			CardInfo cardInfo = CardInfoDictionary.Find(this.abilityId);
			if (cardInfo != null && this.playerState != null && this.playerState.castedCards.Count == 0)
			{
				if (cardInfo.refTooltips.Contains("Initial"))
				{
					list.Add("Initial");
				}
				else if (this.Info.EnhanceCardId.IsSome)
				{
					string valueOrDefault = this.Info.EnhanceCardId.ValueOrDefault;
					CharmInfo item;
					if (Locator<DataSystem>.Instance.Get<CharmInfos>(null).TryGet(valueOrDefault, out item) && item.Item().refTooltips.Contains("Initial"))
					{
						list.Add("Initial");
					}
				}
			}
			if (this.Info.AbilityType.PowerVariant != null)
			{
				list.Add("Exile");
			}
			if (this.Banish)
			{
				list.Add("Banish");
			}
			if (this.Retain)
			{
				list.Add("Retain");
			}
			if (this.Ethereal)
			{
				list.Add("Ethereal");
			}
			if (this.Disabled > 0U)
			{
				list.Add("Disabled");
			}
			if (this.Innate)
			{
				list.Add("Innate");
			}
			if (this.NoDiscard)
			{
				list.Add("Return");
			}
			if (this.Unstable)
			{
				list.Add("Unstable");
			}
			if (this.Degrade)
			{
				list.Add("Degrade");
			}
			if (this.Limit > 0U)
			{
				list.Add("Limit");
			}
			if (this.Halt)
			{
				list.Add("Halt");
			}
			return list;
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x0003C000 File Offset: 0x0003A200
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001813 RID: 6163 RVA: 0x0003C008 File Offset: 0x0003A208
		// (set) Token: 0x06001814 RID: 6164 RVA: 0x0003C010 File Offset: 0x0003A210
		public CardInfo Info { get; set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x0003C019 File Offset: 0x0003A219
		// (set) Token: 0x06001816 RID: 6166 RVA: 0x0003C021 File Offset: 0x0003A221
		public uint PlayerIndex { get; set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x0003C02A File Offset: 0x0003A22A
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x0003C032 File Offset: 0x0003A232
		public Maybe<uint> FighterIndex { get; set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x0003C03B File Offset: 0x0003A23B
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x0003C043 File Offset: 0x0003A243
		public EnergyCost EnergyCost { get; set; }

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x0003C04C File Offset: 0x0003A24C
		// (set) Token: 0x0600181C RID: 6172 RVA: 0x0003C054 File Offset: 0x0003A254
		public bool Banish { get; set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x0600181D RID: 6173 RVA: 0x0003C05D File Offset: 0x0003A25D
		// (set) Token: 0x0600181E RID: 6174 RVA: 0x0003C065 File Offset: 0x0003A265
		public bool Retain { get; set; }

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x0600181F RID: 6175 RVA: 0x0003C06E File Offset: 0x0003A26E
		// (set) Token: 0x06001820 RID: 6176 RVA: 0x0003C076 File Offset: 0x0003A276
		public bool Ethereal { get; set; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06001821 RID: 6177 RVA: 0x0003C07F File Offset: 0x0003A27F
		// (set) Token: 0x06001822 RID: 6178 RVA: 0x0003C087 File Offset: 0x0003A287
		public uint Disabled { get; set; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06001823 RID: 6179 RVA: 0x0003C090 File Offset: 0x0003A290
		// (set) Token: 0x06001824 RID: 6180 RVA: 0x0003C098 File Offset: 0x0003A298
		public uint Damage { get; set; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001825 RID: 6181 RVA: 0x0003C0A1 File Offset: 0x0003A2A1
		// (set) Token: 0x06001826 RID: 6182 RVA: 0x0003C0A9 File Offset: 0x0003A2A9
		public byte Hits { get; set; }

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001827 RID: 6183 RVA: 0x0003C0B2 File Offset: 0x0003A2B2
		// (set) Token: 0x06001828 RID: 6184 RVA: 0x0003C0BA File Offset: 0x0003A2BA
		public uint Shield { get; set; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x0003C0C3 File Offset: 0x0003A2C3
		// (set) Token: 0x0600182A RID: 6186 RVA: 0x0003C0CB File Offset: 0x0003A2CB
		public uint Healing { get; set; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x0003C0D4 File Offset: 0x0003A2D4
		// (set) Token: 0x0600182C RID: 6188 RVA: 0x0003C0DC File Offset: 0x0003A2DC
		public uint Custom1 { get; set; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x0003C0E5 File Offset: 0x0003A2E5
		// (set) Token: 0x0600182E RID: 6190 RVA: 0x0003C0ED File Offset: 0x0003A2ED
		public uint Custom2 { get; set; }

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x0003C0F6 File Offset: 0x0003A2F6
		// (set) Token: 0x06001830 RID: 6192 RVA: 0x0003C0FE File Offset: 0x0003A2FE
		public uint Custom3 { get; set; }

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x0003C107 File Offset: 0x0003A307
		// (set) Token: 0x06001832 RID: 6194 RVA: 0x0003C10F File Offset: 0x0003A30F
		public bool Innate { get; set; }

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x0003C118 File Offset: 0x0003A318
		// (set) Token: 0x06001834 RID: 6196 RVA: 0x0003C120 File Offset: 0x0003A320
		public bool NoDiscard { get; set; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x0003C129 File Offset: 0x0003A329
		// (set) Token: 0x06001836 RID: 6198 RVA: 0x0003C131 File Offset: 0x0003A331
		public bool Unstable { get; set; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x0003C13A File Offset: 0x0003A33A
		// (set) Token: 0x06001838 RID: 6200 RVA: 0x0003C142 File Offset: 0x0003A342
		public bool Degrade { get; set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x0003C14B File Offset: 0x0003A34B
		// (set) Token: 0x0600183A RID: 6202 RVA: 0x0003C153 File Offset: 0x0003A353
		public uint Limit { get; set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x0003C15C File Offset: 0x0003A35C
		// (set) Token: 0x0600183C RID: 6204 RVA: 0x0003C164 File Offset: 0x0003A364
		public bool Halt { get; set; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x0003C16D File Offset: 0x0003A36D
		// (set) Token: 0x0600183E RID: 6206 RVA: 0x0003C175 File Offset: 0x0003A375
		public uint KeepInHand { get; set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x0003C17E File Offset: 0x0003A37E
		// (set) Token: 0x06001840 RID: 6208 RVA: 0x0003C186 File Offset: 0x0003A386
		public bool Cancelable { get; set; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x0003C18F File Offset: 0x0003A38F
		// (set) Token: 0x06001842 RID: 6210 RVA: 0x0003C197 File Offset: 0x0003A397
		public bool Fade { get; set; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x0003C1A0 File Offset: 0x0003A3A0
		// (set) Token: 0x06001844 RID: 6212 RVA: 0x0003C1A8 File Offset: 0x0003A3A8
		public bool Exile { get; set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0003C1B1 File Offset: 0x0003A3B1
		// (set) Token: 0x06001846 RID: 6214 RVA: 0x0003C1B9 File Offset: 0x0003A3B9
		public bool IsCloned { get; set; }

		// Token: 0x06001847 RID: 6215 RVA: 0x0003C1C4 File Offset: 0x0003A3C4
		public CardState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Info = new CardInfo(this.Path.GetNested(0U));
			this.FighterIndex = new Maybe<uint>(this.Path.GetNested(2U));
			this.EnergyCost = new EnergyCost(this.Path.GetNested(3U));
		}

		// Token: 0x1400015B RID: 347
		// (add) Token: 0x06001848 RID: 6216 RVA: 0x0003C22C File Offset: 0x0003A42C
		// (remove) Token: 0x06001849 RID: 6217 RVA: 0x0003C260 File Offset: 0x0003A460
		public static event EventHandler<FieldUpdateEventArgs<CardInfo, CardState>> OnInfoUpdate;

		// Token: 0x1400015C RID: 348
		// (add) Token: 0x0600184A RID: 6218 RVA: 0x0003C294 File Offset: 0x0003A494
		// (remove) Token: 0x0600184B RID: 6219 RVA: 0x0003C2C8 File Offset: 0x0003A4C8
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnPlayerIndexUpdate;

		// Token: 0x1400015D RID: 349
		// (add) Token: 0x0600184C RID: 6220 RVA: 0x0003C2FC File Offset: 0x0003A4FC
		// (remove) Token: 0x0600184D RID: 6221 RVA: 0x0003C330 File Offset: 0x0003A530
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, CardState>> OnFighterIndexUpdate;

		// Token: 0x1400015E RID: 350
		// (add) Token: 0x0600184E RID: 6222 RVA: 0x0003C364 File Offset: 0x0003A564
		// (remove) Token: 0x0600184F RID: 6223 RVA: 0x0003C398 File Offset: 0x0003A598
		public static event EventHandler<FieldUpdateEventArgs<EnergyCost, CardState>> OnEnergyCostUpdate;

		// Token: 0x1400015F RID: 351
		// (add) Token: 0x06001850 RID: 6224 RVA: 0x0003C3CC File Offset: 0x0003A5CC
		// (remove) Token: 0x06001851 RID: 6225 RVA: 0x0003C400 File Offset: 0x0003A600
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnBanishUpdate;

		// Token: 0x14000160 RID: 352
		// (add) Token: 0x06001852 RID: 6226 RVA: 0x0003C434 File Offset: 0x0003A634
		// (remove) Token: 0x06001853 RID: 6227 RVA: 0x0003C468 File Offset: 0x0003A668
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnRetainUpdate;

		// Token: 0x14000161 RID: 353
		// (add) Token: 0x06001854 RID: 6228 RVA: 0x0003C49C File Offset: 0x0003A69C
		// (remove) Token: 0x06001855 RID: 6229 RVA: 0x0003C4D0 File Offset: 0x0003A6D0
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnEtherealUpdate;

		// Token: 0x14000162 RID: 354
		// (add) Token: 0x06001856 RID: 6230 RVA: 0x0003C504 File Offset: 0x0003A704
		// (remove) Token: 0x06001857 RID: 6231 RVA: 0x0003C538 File Offset: 0x0003A738
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnDisabledUpdate;

		// Token: 0x14000163 RID: 355
		// (add) Token: 0x06001858 RID: 6232 RVA: 0x0003C56C File Offset: 0x0003A76C
		// (remove) Token: 0x06001859 RID: 6233 RVA: 0x0003C5A0 File Offset: 0x0003A7A0
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnDamageUpdate;

		// Token: 0x14000164 RID: 356
		// (add) Token: 0x0600185A RID: 6234 RVA: 0x0003C5D4 File Offset: 0x0003A7D4
		// (remove) Token: 0x0600185B RID: 6235 RVA: 0x0003C608 File Offset: 0x0003A808
		public static event EventHandler<FieldUpdateEventArgs<byte, CardState>> OnHitsUpdate;

		// Token: 0x14000165 RID: 357
		// (add) Token: 0x0600185C RID: 6236 RVA: 0x0003C63C File Offset: 0x0003A83C
		// (remove) Token: 0x0600185D RID: 6237 RVA: 0x0003C670 File Offset: 0x0003A870
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnShieldUpdate;

		// Token: 0x14000166 RID: 358
		// (add) Token: 0x0600185E RID: 6238 RVA: 0x0003C6A4 File Offset: 0x0003A8A4
		// (remove) Token: 0x0600185F RID: 6239 RVA: 0x0003C6D8 File Offset: 0x0003A8D8
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnHealingUpdate;

		// Token: 0x14000167 RID: 359
		// (add) Token: 0x06001860 RID: 6240 RVA: 0x0003C70C File Offset: 0x0003A90C
		// (remove) Token: 0x06001861 RID: 6241 RVA: 0x0003C740 File Offset: 0x0003A940
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnCustom1Update;

		// Token: 0x14000168 RID: 360
		// (add) Token: 0x06001862 RID: 6242 RVA: 0x0003C774 File Offset: 0x0003A974
		// (remove) Token: 0x06001863 RID: 6243 RVA: 0x0003C7A8 File Offset: 0x0003A9A8
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnCustom2Update;

		// Token: 0x14000169 RID: 361
		// (add) Token: 0x06001864 RID: 6244 RVA: 0x0003C7DC File Offset: 0x0003A9DC
		// (remove) Token: 0x06001865 RID: 6245 RVA: 0x0003C810 File Offset: 0x0003AA10
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnCustom3Update;

		// Token: 0x1400016A RID: 362
		// (add) Token: 0x06001866 RID: 6246 RVA: 0x0003C844 File Offset: 0x0003AA44
		// (remove) Token: 0x06001867 RID: 6247 RVA: 0x0003C878 File Offset: 0x0003AA78
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnInnateUpdate;

		// Token: 0x1400016B RID: 363
		// (add) Token: 0x06001868 RID: 6248 RVA: 0x0003C8AC File Offset: 0x0003AAAC
		// (remove) Token: 0x06001869 RID: 6249 RVA: 0x0003C8E0 File Offset: 0x0003AAE0
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnNoDiscardUpdate;

		// Token: 0x1400016C RID: 364
		// (add) Token: 0x0600186A RID: 6250 RVA: 0x0003C914 File Offset: 0x0003AB14
		// (remove) Token: 0x0600186B RID: 6251 RVA: 0x0003C948 File Offset: 0x0003AB48
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnUnstableUpdate;

		// Token: 0x1400016D RID: 365
		// (add) Token: 0x0600186C RID: 6252 RVA: 0x0003C97C File Offset: 0x0003AB7C
		// (remove) Token: 0x0600186D RID: 6253 RVA: 0x0003C9B0 File Offset: 0x0003ABB0
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnDegradeUpdate;

		// Token: 0x1400016E RID: 366
		// (add) Token: 0x0600186E RID: 6254 RVA: 0x0003C9E4 File Offset: 0x0003ABE4
		// (remove) Token: 0x0600186F RID: 6255 RVA: 0x0003CA18 File Offset: 0x0003AC18
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnLimitUpdate;

		// Token: 0x1400016F RID: 367
		// (add) Token: 0x06001870 RID: 6256 RVA: 0x0003CA4C File Offset: 0x0003AC4C
		// (remove) Token: 0x06001871 RID: 6257 RVA: 0x0003CA80 File Offset: 0x0003AC80
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnHaltUpdate;

		// Token: 0x14000170 RID: 368
		// (add) Token: 0x06001872 RID: 6258 RVA: 0x0003CAB4 File Offset: 0x0003ACB4
		// (remove) Token: 0x06001873 RID: 6259 RVA: 0x0003CAE8 File Offset: 0x0003ACE8
		public static event EventHandler<FieldUpdateEventArgs<uint, CardState>> OnKeepInHandUpdate;

		// Token: 0x14000171 RID: 369
		// (add) Token: 0x06001874 RID: 6260 RVA: 0x0003CB1C File Offset: 0x0003AD1C
		// (remove) Token: 0x06001875 RID: 6261 RVA: 0x0003CB50 File Offset: 0x0003AD50
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnCancelableUpdate;

		// Token: 0x14000172 RID: 370
		// (add) Token: 0x06001876 RID: 6262 RVA: 0x0003CB84 File Offset: 0x0003AD84
		// (remove) Token: 0x06001877 RID: 6263 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnFadeUpdate;

		// Token: 0x14000173 RID: 371
		// (add) Token: 0x06001878 RID: 6264 RVA: 0x0003CBEC File Offset: 0x0003ADEC
		// (remove) Token: 0x06001879 RID: 6265 RVA: 0x0003CC20 File Offset: 0x0003AE20
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnExileUpdate;

		// Token: 0x14000174 RID: 372
		// (add) Token: 0x0600187A RID: 6266 RVA: 0x0003CC54 File Offset: 0x0003AE54
		// (remove) Token: 0x0600187B RID: 6267 RVA: 0x0003CC88 File Offset: 0x0003AE88
		public static event EventHandler<FieldUpdateEventArgs<bool, CardState>> OnIsClonedUpdate;

		// Token: 0x0600187C RID: 6268 RVA: 0x0003CCBB File Offset: 0x0003AEBB
		public static void ClearInfoUpdateHandlers()
		{
			CardState.OnInfoUpdate = null;
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0003CCC3 File Offset: 0x0003AEC3
		public static void ClearPlayerIndexUpdateHandlers()
		{
			CardState.OnPlayerIndexUpdate = null;
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x0003CCCB File Offset: 0x0003AECB
		public static void ClearFighterIndexUpdateHandlers()
		{
			CardState.OnFighterIndexUpdate = null;
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x0003CCD3 File Offset: 0x0003AED3
		public static void ClearEnergyCostUpdateHandlers()
		{
			CardState.OnEnergyCostUpdate = null;
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x0003CCDB File Offset: 0x0003AEDB
		public static void ClearBanishUpdateHandlers()
		{
			CardState.OnBanishUpdate = null;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x0003CCE3 File Offset: 0x0003AEE3
		public static void ClearRetainUpdateHandlers()
		{
			CardState.OnRetainUpdate = null;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x0003CCEB File Offset: 0x0003AEEB
		public static void ClearEtherealUpdateHandlers()
		{
			CardState.OnEtherealUpdate = null;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x0003CCF3 File Offset: 0x0003AEF3
		public static void ClearDisabledUpdateHandlers()
		{
			CardState.OnDisabledUpdate = null;
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x0003CCFB File Offset: 0x0003AEFB
		public static void ClearDamageUpdateHandlers()
		{
			CardState.OnDamageUpdate = null;
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0003CD03 File Offset: 0x0003AF03
		public static void ClearHitsUpdateHandlers()
		{
			CardState.OnHitsUpdate = null;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0003CD0B File Offset: 0x0003AF0B
		public static void ClearShieldUpdateHandlers()
		{
			CardState.OnShieldUpdate = null;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0003CD13 File Offset: 0x0003AF13
		public static void ClearHealingUpdateHandlers()
		{
			CardState.OnHealingUpdate = null;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0003CD1B File Offset: 0x0003AF1B
		public static void ClearCustom1UpdateHandlers()
		{
			CardState.OnCustom1Update = null;
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0003CD23 File Offset: 0x0003AF23
		public static void ClearCustom2UpdateHandlers()
		{
			CardState.OnCustom2Update = null;
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x0003CD2B File Offset: 0x0003AF2B
		public static void ClearCustom3UpdateHandlers()
		{
			CardState.OnCustom3Update = null;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0003CD33 File Offset: 0x0003AF33
		public static void ClearInnateUpdateHandlers()
		{
			CardState.OnInnateUpdate = null;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0003CD3B File Offset: 0x0003AF3B
		public static void ClearNoDiscardUpdateHandlers()
		{
			CardState.OnNoDiscardUpdate = null;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0003CD43 File Offset: 0x0003AF43
		public static void ClearUnstableUpdateHandlers()
		{
			CardState.OnUnstableUpdate = null;
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0003CD4B File Offset: 0x0003AF4B
		public static void ClearDegradeUpdateHandlers()
		{
			CardState.OnDegradeUpdate = null;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0003CD53 File Offset: 0x0003AF53
		public static void ClearLimitUpdateHandlers()
		{
			CardState.OnLimitUpdate = null;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x0003CD5B File Offset: 0x0003AF5B
		public static void ClearHaltUpdateHandlers()
		{
			CardState.OnHaltUpdate = null;
		}

		// Token: 0x06001891 RID: 6289 RVA: 0x0003CD63 File Offset: 0x0003AF63
		public static void ClearKeepInHandUpdateHandlers()
		{
			CardState.OnKeepInHandUpdate = null;
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x0003CD6B File Offset: 0x0003AF6B
		public static void ClearCancelableUpdateHandlers()
		{
			CardState.OnCancelableUpdate = null;
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x0003CD73 File Offset: 0x0003AF73
		public static void ClearFadeUpdateHandlers()
		{
			CardState.OnFadeUpdate = null;
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x0003CD7B File Offset: 0x0003AF7B
		public static void ClearExileUpdateHandlers()
		{
			CardState.OnExileUpdate = null;
		}

		// Token: 0x06001895 RID: 6293 RVA: 0x0003CD83 File Offset: 0x0003AF83
		public static void ClearIsClonedUpdateHandlers()
		{
			CardState.OnIsClonedUpdate = null;
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x0003CD8C File Offset: 0x0003AF8C
		public static void ClearUpdateHandlers()
		{
			CardState.OnInfoUpdate = null;
			CardState.OnPlayerIndexUpdate = null;
			CardState.OnFighterIndexUpdate = null;
			CardState.OnEnergyCostUpdate = null;
			CardState.OnBanishUpdate = null;
			CardState.OnRetainUpdate = null;
			CardState.OnEtherealUpdate = null;
			CardState.OnDisabledUpdate = null;
			CardState.OnDamageUpdate = null;
			CardState.OnHitsUpdate = null;
			CardState.OnShieldUpdate = null;
			CardState.OnHealingUpdate = null;
			CardState.OnCustom1Update = null;
			CardState.OnCustom2Update = null;
			CardState.OnCustom3Update = null;
			CardState.OnInnateUpdate = null;
			CardState.OnNoDiscardUpdate = null;
			CardState.OnUnstableUpdate = null;
			CardState.OnDegradeUpdate = null;
			CardState.OnLimitUpdate = null;
			CardState.OnHaltUpdate = null;
			CardState.OnKeepInHandUpdate = null;
			CardState.OnCancelableUpdate = null;
			CardState.OnFadeUpdate = null;
			CardState.OnExileUpdate = null;
			CardState.OnIsClonedUpdate = null;
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x0003CE35 File Offset: 0x0003B035
		public static CardState Deserialize(IReader reader, Path path = null)
		{
			CardState cardState = new CardState(path);
			cardState.Replace(reader, false);
			return cardState;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x0003CE48 File Offset: 0x0003B048
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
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
				return new WireType?(WireType.Varint);
			case 25U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0003CF87 File Offset: 0x0003B187
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.Info;
			case 2U:
				return this.FighterIndex;
			case 3U:
				return this.EnergyCost;
			}
			return null;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0003CFB8 File Offset: 0x0003B1B8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Info = this.MaybeNotify<CardInfo>(0U, CardInfo.Deserialize(reader, this.Path.GetNested(0U)), this.Info, CardState.OnInfoUpdate, shouldNotify);
				return;
			case 1U:
				this.PlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.PlayerIndex, CardState.OnPlayerIndexUpdate, shouldNotify);
				return;
			case 2U:
				this.FighterIndex = this.MaybeNotify<Maybe<uint>>(2U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.FighterIndex, CardState.OnFighterIndexUpdate, shouldNotify);
				return;
			case 3U:
				this.EnergyCost = this.MaybeNotify<EnergyCost>(3U, EnergyCost.Deserialize(reader, this.Path.GetNested(3U)), this.EnergyCost, CardState.OnEnergyCostUpdate, shouldNotify);
				return;
			case 4U:
				this.Banish = this.MaybeNotify<bool>(4U, reader.ReadBoolean(), this.Banish, CardState.OnBanishUpdate, shouldNotify);
				return;
			case 5U:
				this.Retain = this.MaybeNotify<bool>(5U, reader.ReadBoolean(), this.Retain, CardState.OnRetainUpdate, shouldNotify);
				return;
			case 6U:
				this.Ethereal = this.MaybeNotify<bool>(6U, reader.ReadBoolean(), this.Ethereal, CardState.OnEtherealUpdate, shouldNotify);
				return;
			case 7U:
				this.Disabled = this.MaybeNotify<uint>(7U, reader.ReadUInt32(), this.Disabled, CardState.OnDisabledUpdate, shouldNotify);
				return;
			case 8U:
				this.Damage = this.MaybeNotify<uint>(8U, reader.ReadUInt32(), this.Damage, CardState.OnDamageUpdate, shouldNotify);
				return;
			case 9U:
				this.Hits = this.MaybeNotify<byte>(9U, reader.ReadByte(), this.Hits, CardState.OnHitsUpdate, shouldNotify);
				return;
			case 10U:
				this.Shield = this.MaybeNotify<uint>(10U, reader.ReadUInt32(), this.Shield, CardState.OnShieldUpdate, shouldNotify);
				return;
			case 11U:
				this.Healing = this.MaybeNotify<uint>(11U, reader.ReadUInt32(), this.Healing, CardState.OnHealingUpdate, shouldNotify);
				return;
			case 12U:
				this.Custom1 = this.MaybeNotify<uint>(12U, reader.ReadUInt32(), this.Custom1, CardState.OnCustom1Update, shouldNotify);
				return;
			case 13U:
				this.Custom2 = this.MaybeNotify<uint>(13U, reader.ReadUInt32(), this.Custom2, CardState.OnCustom2Update, shouldNotify);
				return;
			case 14U:
				this.Custom3 = this.MaybeNotify<uint>(14U, reader.ReadUInt32(), this.Custom3, CardState.OnCustom3Update, shouldNotify);
				return;
			case 15U:
				this.Innate = this.MaybeNotify<bool>(15U, reader.ReadBoolean(), this.Innate, CardState.OnInnateUpdate, shouldNotify);
				return;
			case 16U:
				this.NoDiscard = this.MaybeNotify<bool>(16U, reader.ReadBoolean(), this.NoDiscard, CardState.OnNoDiscardUpdate, shouldNotify);
				return;
			case 17U:
				this.Unstable = this.MaybeNotify<bool>(17U, reader.ReadBoolean(), this.Unstable, CardState.OnUnstableUpdate, shouldNotify);
				return;
			case 18U:
				this.Degrade = this.MaybeNotify<bool>(18U, reader.ReadBoolean(), this.Degrade, CardState.OnDegradeUpdate, shouldNotify);
				return;
			case 19U:
				this.Limit = this.MaybeNotify<uint>(19U, reader.ReadUInt32(), this.Limit, CardState.OnLimitUpdate, shouldNotify);
				return;
			case 20U:
				this.Halt = this.MaybeNotify<bool>(20U, reader.ReadBoolean(), this.Halt, CardState.OnHaltUpdate, shouldNotify);
				return;
			case 21U:
				this.KeepInHand = this.MaybeNotify<uint>(21U, reader.ReadUInt32(), this.KeepInHand, CardState.OnKeepInHandUpdate, shouldNotify);
				return;
			case 22U:
				this.Cancelable = this.MaybeNotify<bool>(22U, reader.ReadBoolean(), this.Cancelable, CardState.OnCancelableUpdate, shouldNotify);
				return;
			case 23U:
				this.Fade = this.MaybeNotify<bool>(23U, reader.ReadBoolean(), this.Fade, CardState.OnFadeUpdate, shouldNotify);
				return;
			case 24U:
				this.Exile = this.MaybeNotify<bool>(24U, reader.ReadBoolean(), this.Exile, CardState.OnExileUpdate, shouldNotify);
				return;
			case 25U:
				this.IsCloned = this.MaybeNotify<bool>(25U, reader.ReadBoolean(), this.IsCloned, CardState.OnIsClonedUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0003D3D0 File Offset: 0x0003B5D0
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, CardState> e = new FieldUpdateEventArgs<TValue, CardState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}

		// Token: 0x04000AFE RID: 2814
		[JsonIgnore]
		public FighterState fighterState;

		// Token: 0x04000AFF RID: 2815
		[JsonIgnore]
		public PlayerState playerState;
	}
}
