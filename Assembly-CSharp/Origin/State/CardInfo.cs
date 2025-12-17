using System;
using Newtonsoft.Json;
using Origin.Common;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000251 RID: 593
	public sealed class CardInfo : IState
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001721 RID: 5921 RVA: 0x0003A406 File Offset: 0x00038606
		[JsonIgnore]
		public string PartClass
		{
			get
			{
				return this.Source.PartClass;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001722 RID: 5922 RVA: 0x0003A413 File Offset: 0x00038613
		[JsonIgnore]
		public string PartType
		{
			get
			{
				return this.Source.PartType;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001723 RID: 5923 RVA: 0x0003A420 File Offset: 0x00038620
		[JsonIgnore]
		public int PartValue
		{
			get
			{
				return this.Source.PartValue;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001724 RID: 5924 RVA: 0x0003A42D File Offset: 0x0003862D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x0003A435 File Offset: 0x00038635
		// (set) Token: 0x06001726 RID: 5926 RVA: 0x0003A43D File Offset: 0x0003863D
		public uint Id { get; set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x0003A446 File Offset: 0x00038646
		// (set) Token: 0x06001728 RID: 5928 RVA: 0x0003A44E File Offset: 0x0003864E
		public uint Code { get; set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001729 RID: 5929 RVA: 0x0003A457 File Offset: 0x00038657
		// (set) Token: 0x0600172A RID: 5930 RVA: 0x0003A45F File Offset: 0x0003865F
		public CardSource Source { get; set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x0003A468 File Offset: 0x00038668
		// (set) Token: 0x0600172C RID: 5932 RVA: 0x0003A470 File Offset: 0x00038670
		public AbilityType AbilityType { get; set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x0003A479 File Offset: 0x00038679
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x0003A481 File Offset: 0x00038681
		public DamageType DamageType { get; set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x0003A48A File Offset: 0x0003868A
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x0003A492 File Offset: 0x00038692
		public uint OriginalPlayerIndex { get; set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x0003A49B File Offset: 0x0003869B
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x0003A4A3 File Offset: 0x000386A3
		public Option<uint> OriginalFighterIndex { get; set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x0003A4AC File Offset: 0x000386AC
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x0003A4B4 File Offset: 0x000386B4
		public Option<string> EnhanceCardId { get; set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x0003A4BD File Offset: 0x000386BD
		// (set) Token: 0x06001736 RID: 5942 RVA: 0x0003A4C5 File Offset: 0x000386C5
		public Vector<AbilityTag> Tags { get; set; }

		// Token: 0x06001737 RID: 5943 RVA: 0x0003A4D0 File Offset: 0x000386D0
		public CardInfo(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.Source = new CardSource(this.Path.GetNested(2U));
			this.AbilityType = new AbilityType(this.Path.GetNested(3U));
			this.DamageType = new DamageType(this.Path.GetNested(4U));
			this.OriginalFighterIndex = new Option<uint>(this.Path.GetNested(6U));
			this.EnhanceCardId = new Option<string>(this.Path.GetNested(7U));
			this.Tags = new Vector<AbilityTag>(this.Path.GetNested(8U), null);
		}

		// Token: 0x1400014B RID: 331
		// (add) Token: 0x06001738 RID: 5944 RVA: 0x0003A580 File Offset: 0x00038780
		// (remove) Token: 0x06001739 RID: 5945 RVA: 0x0003A5B4 File Offset: 0x000387B4
		public static event EventHandler<FieldUpdateEventArgs<uint, CardInfo>> OnIdUpdate;

		// Token: 0x1400014C RID: 332
		// (add) Token: 0x0600173A RID: 5946 RVA: 0x0003A5E8 File Offset: 0x000387E8
		// (remove) Token: 0x0600173B RID: 5947 RVA: 0x0003A61C File Offset: 0x0003881C
		public static event EventHandler<FieldUpdateEventArgs<uint, CardInfo>> OnCodeUpdate;

		// Token: 0x1400014D RID: 333
		// (add) Token: 0x0600173C RID: 5948 RVA: 0x0003A650 File Offset: 0x00038850
		// (remove) Token: 0x0600173D RID: 5949 RVA: 0x0003A684 File Offset: 0x00038884
		public static event EventHandler<FieldUpdateEventArgs<CardSource, CardInfo>> OnSourceUpdate;

		// Token: 0x1400014E RID: 334
		// (add) Token: 0x0600173E RID: 5950 RVA: 0x0003A6B8 File Offset: 0x000388B8
		// (remove) Token: 0x0600173F RID: 5951 RVA: 0x0003A6EC File Offset: 0x000388EC
		public static event EventHandler<FieldUpdateEventArgs<AbilityType, CardInfo>> OnAbilityTypeUpdate;

		// Token: 0x1400014F RID: 335
		// (add) Token: 0x06001740 RID: 5952 RVA: 0x0003A720 File Offset: 0x00038920
		// (remove) Token: 0x06001741 RID: 5953 RVA: 0x0003A754 File Offset: 0x00038954
		public static event EventHandler<FieldUpdateEventArgs<DamageType, CardInfo>> OnDamageTypeUpdate;

		// Token: 0x14000150 RID: 336
		// (add) Token: 0x06001742 RID: 5954 RVA: 0x0003A788 File Offset: 0x00038988
		// (remove) Token: 0x06001743 RID: 5955 RVA: 0x0003A7BC File Offset: 0x000389BC
		public static event EventHandler<FieldUpdateEventArgs<uint, CardInfo>> OnOriginalPlayerIndexUpdate;

		// Token: 0x14000151 RID: 337
		// (add) Token: 0x06001744 RID: 5956 RVA: 0x0003A7F0 File Offset: 0x000389F0
		// (remove) Token: 0x06001745 RID: 5957 RVA: 0x0003A824 File Offset: 0x00038A24
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, CardInfo>> OnOriginalFighterIndexUpdate;

		// Token: 0x14000152 RID: 338
		// (add) Token: 0x06001746 RID: 5958 RVA: 0x0003A858 File Offset: 0x00038A58
		// (remove) Token: 0x06001747 RID: 5959 RVA: 0x0003A88C File Offset: 0x00038A8C
		public static event EventHandler<FieldUpdateEventArgs<Option<string>, CardInfo>> OnEnhanceCardIdUpdate;

		// Token: 0x14000153 RID: 339
		// (add) Token: 0x06001748 RID: 5960 RVA: 0x0003A8C0 File Offset: 0x00038AC0
		// (remove) Token: 0x06001749 RID: 5961 RVA: 0x0003A8F4 File Offset: 0x00038AF4
		public static event EventHandler<FieldUpdateEventArgs<Vector<AbilityTag>, CardInfo>> OnTagsUpdate;

		// Token: 0x0600174A RID: 5962 RVA: 0x0003A927 File Offset: 0x00038B27
		public static void ClearIdUpdateHandlers()
		{
			CardInfo.OnIdUpdate = null;
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0003A92F File Offset: 0x00038B2F
		public static void ClearCodeUpdateHandlers()
		{
			CardInfo.OnCodeUpdate = null;
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0003A937 File Offset: 0x00038B37
		public static void ClearSourceUpdateHandlers()
		{
			CardInfo.OnSourceUpdate = null;
		}

		// Token: 0x0600174D RID: 5965 RVA: 0x0003A93F File Offset: 0x00038B3F
		public static void ClearAbilityTypeUpdateHandlers()
		{
			CardInfo.OnAbilityTypeUpdate = null;
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0003A947 File Offset: 0x00038B47
		public static void ClearDamageTypeUpdateHandlers()
		{
			CardInfo.OnDamageTypeUpdate = null;
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0003A94F File Offset: 0x00038B4F
		public static void ClearOriginalPlayerIndexUpdateHandlers()
		{
			CardInfo.OnOriginalPlayerIndexUpdate = null;
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0003A957 File Offset: 0x00038B57
		public static void ClearOriginalFighterIndexUpdateHandlers()
		{
			CardInfo.OnOriginalFighterIndexUpdate = null;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0003A95F File Offset: 0x00038B5F
		public static void ClearEnhanceCardIdUpdateHandlers()
		{
			CardInfo.OnEnhanceCardIdUpdate = null;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0003A967 File Offset: 0x00038B67
		public static void ClearTagsUpdateHandlers()
		{
			CardInfo.OnTagsUpdate = null;
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0003A96F File Offset: 0x00038B6F
		public static void ClearUpdateHandlers()
		{
			CardInfo.OnIdUpdate = null;
			CardInfo.OnCodeUpdate = null;
			CardInfo.OnSourceUpdate = null;
			CardInfo.OnAbilityTypeUpdate = null;
			CardInfo.OnDamageTypeUpdate = null;
			CardInfo.OnOriginalPlayerIndexUpdate = null;
			CardInfo.OnOriginalFighterIndexUpdate = null;
			CardInfo.OnEnhanceCardIdUpdate = null;
			CardInfo.OnTagsUpdate = null;
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0003A9A7 File Offset: 0x00038BA7
		public static CardInfo Deserialize(IReader reader, Path path = null)
		{
			CardInfo cardInfo = new CardInfo(path);
			cardInfo.Replace(reader, false);
			return cardInfo;
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0003A9B8 File Offset: 0x00038BB8
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Varint);
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0003AA3C File Offset: 0x00038C3C
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 2U:
				return this.Source;
			case 3U:
				return this.AbilityType;
			case 4U:
				return this.DamageType;
			case 6U:
				return this.OriginalFighterIndex;
			case 7U:
				return this.EnhanceCardId;
			case 8U:
				return this.Tags;
			}
			return null;
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0003AA9C File Offset: 0x00038C9C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.Id = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.Id, CardInfo.OnIdUpdate, shouldNotify);
				return;
			case 1U:
				this.Code = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.Code, CardInfo.OnCodeUpdate, shouldNotify);
				return;
			case 2U:
				this.Source = this.MaybeNotify<CardSource>(2U, CardSource.Deserialize(reader, this.Path.GetNested(2U)), this.Source, CardInfo.OnSourceUpdate, shouldNotify);
				return;
			case 3U:
				this.AbilityType = this.MaybeNotify<AbilityType>(3U, AbilityType.Deserialize(reader, this.Path.GetNested(3U)), this.AbilityType, CardInfo.OnAbilityTypeUpdate, shouldNotify);
				return;
			case 4U:
				this.DamageType = this.MaybeNotify<DamageType>(4U, DamageType.Deserialize(reader, this.Path.GetNested(4U)), this.DamageType, CardInfo.OnDamageTypeUpdate, shouldNotify);
				return;
			case 5U:
				this.OriginalPlayerIndex = this.MaybeNotify<uint>(5U, reader.ReadUInt32(), this.OriginalPlayerIndex, CardInfo.OnOriginalPlayerIndexUpdate, shouldNotify);
				return;
			case 6U:
				this.OriginalFighterIndex = this.MaybeNotify<Option<uint>>(6U, Option<uint>.Deserialize(reader, this.Path.GetNested(6U)), this.OriginalFighterIndex, CardInfo.OnOriginalFighterIndexUpdate, shouldNotify);
				return;
			case 7U:
				this.EnhanceCardId = this.MaybeNotify<Option<string>>(7U, Option<string>.Deserialize(reader, this.Path.GetNested(7U)), this.EnhanceCardId, CardInfo.OnEnhanceCardIdUpdate, shouldNotify);
				return;
			case 8U:
				this.Tags = this.MaybeNotify<Vector<AbilityTag>>(8U, Vector<AbilityTag>.Deserialize(reader, this.Path.GetNested(8U)), this.Tags, CardInfo.OnTagsUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001759 RID: 5977 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0003AC50 File Offset: 0x00038E50
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardInfo>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, CardInfo> e = new FieldUpdateEventArgs<TValue, CardInfo>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
