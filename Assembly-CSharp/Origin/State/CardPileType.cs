using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000253 RID: 595
	public sealed class CardPileType : IEnumState, IState
	{
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x0003AC7C File Offset: 0x00038E7C
		public PileType PileType
		{
			get
			{
				switch (this.Tag)
				{
				case 0U:
					return PileType.Draw;
				case 1U:
					return PileType.Discard;
				case 2U:
					return PileType.Banish;
				case 3U:
					return PileType.Hand;
				case 4U:
					return PileType.Transform;
				case 5U:
					return PileType.Removal;
				default:
					return PileType.Discard;
				}
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x0003ACBD File Offset: 0x00038EBD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x0003ACC5 File Offset: 0x00038EC5
		// (set) Token: 0x0600175F RID: 5983 RVA: 0x0003ACCD File Offset: 0x00038ECD
		public uint Tag { get; set; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001760 RID: 5984 RVA: 0x0003ACD6 File Offset: 0x00038ED6
		// (set) Token: 0x06001761 RID: 5985 RVA: 0x0003ACDE File Offset: 0x00038EDE
		public IState Variant { get; set; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001762 RID: 5986 RVA: 0x0003ACE7 File Offset: 0x00038EE7
		[JsonIgnore]
		public CardPileType.Draw DrawVariant
		{
			get
			{
				return this.Variant as CardPileType.Draw;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x0003ACF4 File Offset: 0x00038EF4
		[JsonIgnore]
		public CardPileType.Discard DiscardVariant
		{
			get
			{
				return this.Variant as CardPileType.Discard;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x0003AD01 File Offset: 0x00038F01
		[JsonIgnore]
		public CardPileType.Banish BanishVariant
		{
			get
			{
				return this.Variant as CardPileType.Banish;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x0003AD0E File Offset: 0x00038F0E
		[JsonIgnore]
		public CardPileType.Hand HandVariant
		{
			get
			{
				return this.Variant as CardPileType.Hand;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x0003AD1B File Offset: 0x00038F1B
		[JsonIgnore]
		public CardPileType.Transform TransformVariant
		{
			get
			{
				return this.Variant as CardPileType.Transform;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x0003AD28 File Offset: 0x00038F28
		[JsonIgnore]
		public CardPileType.Removal RemovalVariant
		{
			get
			{
				return this.Variant as CardPileType.Removal;
			}
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0003AD35 File Offset: 0x00038F35
		public CardPileType(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0003AD40 File Offset: 0x00038F40
		public CardPileType(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new CardPileType.Draw(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new CardPileType.Discard(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new CardPileType.Banish(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new CardPileType.Hand(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new CardPileType.Transform(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new CardPileType.Removal(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new CardPileType.Draw(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0003AE34 File Offset: 0x00039034
		public static CardPileType NewDraw(Path path = null)
		{
			return new CardPileType(path, 0U);
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0003AE3D File Offset: 0x0003903D
		public static CardPileType NewDiscard(Path path = null)
		{
			return new CardPileType(path, 1U);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0003AE46 File Offset: 0x00039046
		public static CardPileType NewBanish(Path path = null)
		{
			return new CardPileType(path, 2U);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0003AE4F File Offset: 0x0003904F
		public static CardPileType NewHand(Path path = null)
		{
			return new CardPileType(path, 3U);
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0003AE58 File Offset: 0x00039058
		public static CardPileType NewTransform(Path path = null)
		{
			return new CardPileType(path, 4U);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x0003AE61 File Offset: 0x00039061
		public static CardPileType NewRemoval(Path path = null)
		{
			return new CardPileType(path, 5U);
		}

		// Token: 0x14000154 RID: 340
		// (add) Token: 0x06001770 RID: 6000 RVA: 0x0003AE6C File Offset: 0x0003906C
		// (remove) Token: 0x06001771 RID: 6001 RVA: 0x0003AEA0 File Offset: 0x000390A0
		public static event EventHandler<VariantUpdateEventArgs<CardPileType>> OnUpdate;

		// Token: 0x06001772 RID: 6002 RVA: 0x0003AED3 File Offset: 0x000390D3
		public static void ClearUpdateHandlers()
		{
			CardPileType.OnUpdate = null;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x0003AEDB File Offset: 0x000390DB
		public static CardPileType Deserialize(IReader reader, Path path = null)
		{
			CardPileType cardPileType = new CardPileType(path);
			cardPileType.Replace(reader, false);
			return cardPileType;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0003AEEC File Offset: 0x000390EC
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0003AF4C File Offset: 0x0003914C
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x0003AF60 File Offset: 0x00039160
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, CardPileType.Draw.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, CardPileType.Discard.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, CardPileType.Banish.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, CardPileType.Hand.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, CardPileType.Transform.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, CardPileType.Removal.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x0003B040 File Offset: 0x00039240
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<CardPileType> e = new VariantUpdateEventArgs<CardPileType>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<CardPileType>> onUpdate = CardPileType.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000ADC RID: 2780
		public const uint DrawTag = 0U;

		// Token: 0x04000ADD RID: 2781
		public const uint DiscardTag = 1U;

		// Token: 0x04000ADE RID: 2782
		public const uint BanishTag = 2U;

		// Token: 0x04000ADF RID: 2783
		public const uint HandTag = 3U;

		// Token: 0x04000AE0 RID: 2784
		public const uint TransformTag = 4U;

		// Token: 0x04000AE1 RID: 2785
		public const uint RemovalTag = 5U;

		// Token: 0x02000254 RID: 596
		public sealed class Draw : IState
		{
			// Token: 0x17000667 RID: 1639
			// (get) Token: 0x0600177B RID: 6011 RVA: 0x0003B085 File Offset: 0x00039285
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600177C RID: 6012 RVA: 0x0003B08D File Offset: 0x0003928D
			internal Draw(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600177D RID: 6013 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600177E RID: 6014 RVA: 0x0003B0A5 File Offset: 0x000392A5
			internal static CardPileType.Draw Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Draw draw = new CardPileType.Draw(path);
				draw.Replace(reader, false);
				return draw;
			}

			// Token: 0x0600177F RID: 6015 RVA: 0x0003B0B8 File Offset: 0x000392B8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001780 RID: 6016 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001781 RID: 6017 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001782 RID: 6018 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001783 RID: 6019 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001784 RID: 6020 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001785 RID: 6021 RVA: 0x0003B0D0 File Offset: 0x000392D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Draw>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Draw> e = new FieldUpdateEventArgs<TValue, CardPileType.Draw>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000255 RID: 597
		public sealed class Discard : IState
		{
			// Token: 0x17000668 RID: 1640
			// (get) Token: 0x06001786 RID: 6022 RVA: 0x0003B0F9 File Offset: 0x000392F9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001787 RID: 6023 RVA: 0x0003B101 File Offset: 0x00039301
			internal Discard(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001788 RID: 6024 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001789 RID: 6025 RVA: 0x0003B119 File Offset: 0x00039319
			internal static CardPileType.Discard Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Discard discard = new CardPileType.Discard(path);
				discard.Replace(reader, false);
				return discard;
			}

			// Token: 0x0600178A RID: 6026 RVA: 0x0003B12C File Offset: 0x0003932C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600178B RID: 6027 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600178C RID: 6028 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600178D RID: 6029 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600178E RID: 6030 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600178F RID: 6031 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001790 RID: 6032 RVA: 0x0003B144 File Offset: 0x00039344
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Discard>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Discard> e = new FieldUpdateEventArgs<TValue, CardPileType.Discard>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000256 RID: 598
		public sealed class Banish : IState
		{
			// Token: 0x17000669 RID: 1641
			// (get) Token: 0x06001791 RID: 6033 RVA: 0x0003B16D File Offset: 0x0003936D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001792 RID: 6034 RVA: 0x0003B175 File Offset: 0x00039375
			internal Banish(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001793 RID: 6035 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001794 RID: 6036 RVA: 0x0003B18D File Offset: 0x0003938D
			internal static CardPileType.Banish Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Banish banish = new CardPileType.Banish(path);
				banish.Replace(reader, false);
				return banish;
			}

			// Token: 0x06001795 RID: 6037 RVA: 0x0003B1A0 File Offset: 0x000393A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001796 RID: 6038 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001797 RID: 6039 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001798 RID: 6040 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001799 RID: 6041 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600179A RID: 6042 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600179B RID: 6043 RVA: 0x0003B1B8 File Offset: 0x000393B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Banish>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Banish> e = new FieldUpdateEventArgs<TValue, CardPileType.Banish>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000257 RID: 599
		public sealed class Hand : IState
		{
			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x0600179C RID: 6044 RVA: 0x0003B1E1 File Offset: 0x000393E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600179D RID: 6045 RVA: 0x0003B1E9 File Offset: 0x000393E9
			internal Hand(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600179E RID: 6046 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600179F RID: 6047 RVA: 0x0003B201 File Offset: 0x00039401
			internal static CardPileType.Hand Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Hand hand = new CardPileType.Hand(path);
				hand.Replace(reader, false);
				return hand;
			}

			// Token: 0x060017A0 RID: 6048 RVA: 0x0003B214 File Offset: 0x00039414
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060017A1 RID: 6049 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060017A2 RID: 6050 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060017A3 RID: 6051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017A4 RID: 6052 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017A5 RID: 6053 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017A6 RID: 6054 RVA: 0x0003B22C File Offset: 0x0003942C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Hand>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Hand> e = new FieldUpdateEventArgs<TValue, CardPileType.Hand>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000258 RID: 600
		public sealed class Transform : IState
		{
			// Token: 0x1700066B RID: 1643
			// (get) Token: 0x060017A7 RID: 6055 RVA: 0x0003B255 File Offset: 0x00039455
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060017A8 RID: 6056 RVA: 0x0003B25D File Offset: 0x0003945D
			internal Transform(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060017A9 RID: 6057 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060017AA RID: 6058 RVA: 0x0003B275 File Offset: 0x00039475
			internal static CardPileType.Transform Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Transform transform = new CardPileType.Transform(path);
				transform.Replace(reader, false);
				return transform;
			}

			// Token: 0x060017AB RID: 6059 RVA: 0x0003B288 File Offset: 0x00039488
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060017AC RID: 6060 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060017AD RID: 6061 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060017AE RID: 6062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017AF RID: 6063 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017B0 RID: 6064 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017B1 RID: 6065 RVA: 0x0003B2A0 File Offset: 0x000394A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Transform>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Transform> e = new FieldUpdateEventArgs<TValue, CardPileType.Transform>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000259 RID: 601
		public sealed class Removal : IState
		{
			// Token: 0x1700066C RID: 1644
			// (get) Token: 0x060017B2 RID: 6066 RVA: 0x0003B2C9 File Offset: 0x000394C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060017B3 RID: 6067 RVA: 0x0003B2D1 File Offset: 0x000394D1
			internal Removal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060017B4 RID: 6068 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060017B5 RID: 6069 RVA: 0x0003B2E9 File Offset: 0x000394E9
			internal static CardPileType.Removal Deserialize(IReader reader, Path path = null)
			{
				CardPileType.Removal removal = new CardPileType.Removal(path);
				removal.Replace(reader, false);
				return removal;
			}

			// Token: 0x060017B6 RID: 6070 RVA: 0x0003B2FC File Offset: 0x000394FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060017B7 RID: 6071 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060017B8 RID: 6072 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060017B9 RID: 6073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017BA RID: 6074 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017BB RID: 6075 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060017BC RID: 6076 RVA: 0x0003B314 File Offset: 0x00039514
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPileType.Removal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, CardPileType.Removal> e = new FieldUpdateEventArgs<TValue, CardPileType.Removal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
