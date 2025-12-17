using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004D6 RID: 1238
	public sealed class AxieBeastTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06003D21 RID: 15649 RVA: 0x0006B33D File Offset: 0x0006953D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x0006B345 File Offset: 0x00069545
		// (set) Token: 0x06003D23 RID: 15651 RVA: 0x0006B34D File Offset: 0x0006954D
		public uint Tag { get; set; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x0006B356 File Offset: 0x00069556
		// (set) Token: 0x06003D25 RID: 15653 RVA: 0x0006B35E File Offset: 0x0006955E
		public IState Variant { get; set; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06003D26 RID: 15654 RVA: 0x0006B367 File Offset: 0x00069567
		[JsonIgnore]
		public AxieBeastTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Unknown;
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06003D27 RID: 15655 RVA: 0x0006B374 File Offset: 0x00069574
		[JsonIgnore]
		public AxieBeastTail.Cottontail CottontailVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Cottontail;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06003D28 RID: 15656 RVA: 0x0006B381 File Offset: 0x00069581
		[JsonIgnore]
		public AxieBeastTail.Rice RiceVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Rice;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06003D29 RID: 15657 RVA: 0x0006B38E File Offset: 0x0006958E
		[JsonIgnore]
		public AxieBeastTail.Shiba ShibaVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Shiba;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06003D2A RID: 15658 RVA: 0x0006B39B File Offset: 0x0006959B
		[JsonIgnore]
		public AxieBeastTail.Hare HareVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Hare;
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003D2B RID: 15659 RVA: 0x0006B3A8 File Offset: 0x000695A8
		[JsonIgnore]
		public AxieBeastTail.NutCracker NutCrackerVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.NutCracker;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06003D2C RID: 15660 RVA: 0x0006B3B5 File Offset: 0x000695B5
		[JsonIgnore]
		public AxieBeastTail.Gerbil GerbilVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Gerbil;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06003D2D RID: 15661 RVA: 0x0006B3C2 File Offset: 0x000695C2
		[JsonIgnore]
		public AxieBeastTail.BeastNewTail1 BeastNewTail1Variant
		{
			get
			{
				return this.Variant as AxieBeastTail.BeastNewTail1;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x0006B3CF File Offset: 0x000695CF
		[JsonIgnore]
		public AxieBeastTail.BubaBrush BubaBrushVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.BubaBrush;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x0006B3DC File Offset: 0x000695DC
		[JsonIgnore]
		public AxieBeastTail.Pangolin PangolinVariant
		{
			get
			{
				return this.Variant as AxieBeastTail.Pangolin;
			}
		}

		// Token: 0x06003D30 RID: 15664 RVA: 0x0006B3E9 File Offset: 0x000695E9
		public AxieBeastTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003D31 RID: 15665 RVA: 0x0006B3F4 File Offset: 0x000695F4
		public AxieBeastTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastTail.BeastNewTail1(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastTail.Cottontail(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastTail.BubaBrush(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastTail.Rice(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBeastTail.Pangolin(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxieBeastTail.Shiba(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBeastTail.Hare(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBeastTail.NutCracker(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBeastTail.Gerbil(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBeastTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x0006B566 File Offset: 0x00069766
		public static AxieBeastTail NewUnknown(Path path = null)
		{
			return new AxieBeastTail(path, 0U);
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x0006B56F File Offset: 0x0006976F
		public static AxieBeastTail NewCottontail(Path path = null)
		{
			return new AxieBeastTail(path, 2U);
		}

		// Token: 0x06003D34 RID: 15668 RVA: 0x0006B578 File Offset: 0x00069778
		public static AxieBeastTail NewRice(Path path = null)
		{
			return new AxieBeastTail(path, 4U);
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x0006B581 File Offset: 0x00069781
		public static AxieBeastTail NewShiba(Path path = null)
		{
			return new AxieBeastTail(path, 6U);
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x0006B58A File Offset: 0x0006978A
		public static AxieBeastTail NewHare(Path path = null)
		{
			return new AxieBeastTail(path, 8U);
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x0006B593 File Offset: 0x00069793
		public static AxieBeastTail NewNutCracker(Path path = null)
		{
			return new AxieBeastTail(path, 10U);
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x0006B59D File Offset: 0x0006979D
		public static AxieBeastTail NewGerbil(Path path = null)
		{
			return new AxieBeastTail(path, 12U);
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x0006B5A7 File Offset: 0x000697A7
		public static AxieBeastTail NewBeastNewTail1(Path path = null)
		{
			return new AxieBeastTail(path, 1U);
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x0006B5B0 File Offset: 0x000697B0
		public static AxieBeastTail NewBubaBrush(Path path = null)
		{
			return new AxieBeastTail(path, 3U);
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x0006B5B9 File Offset: 0x000697B9
		public static AxieBeastTail NewPangolin(Path path = null)
		{
			return new AxieBeastTail(path, 5U);
		}

		// Token: 0x14000268 RID: 616
		// (add) Token: 0x06003D3C RID: 15676 RVA: 0x0006B5C4 File Offset: 0x000697C4
		// (remove) Token: 0x06003D3D RID: 15677 RVA: 0x0006B5F8 File Offset: 0x000697F8
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastTail>> OnUpdate;

		// Token: 0x06003D3E RID: 15678 RVA: 0x0006B62B File Offset: 0x0006982B
		public static void ClearUpdateHandlers()
		{
			AxieBeastTail.OnUpdate = null;
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x0006B633 File Offset: 0x00069833
		public static AxieBeastTail Deserialize(IReader reader, Path path = null)
		{
			AxieBeastTail axieBeastTail = new AxieBeastTail(path);
			axieBeastTail.Replace(reader, false);
			return axieBeastTail;
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x0006B644 File Offset: 0x00069844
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
			case 6U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x0006B6DC File Offset: 0x000698DC
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x0006B6F0 File Offset: 0x000698F0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastTail.BeastNewTail1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastTail.Cottontail.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastTail.BubaBrush.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastTail.Rice.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBeastTail.Pangolin.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBeastTail.Shiba.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastTail.Hare.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastTail.NutCracker.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBeastTail.Gerbil.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x0006B860 File Offset: 0x00069A60
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastTail> e = new VariantUpdateEventArgs<AxieBeastTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastTail>> onUpdate = AxieBeastTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x0006B8A5 File Offset: 0x00069AA5
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001314 RID: 4884
		public const uint UnknownTag = 0U;

		// Token: 0x04001315 RID: 4885
		public const uint CottontailTag = 2U;

		// Token: 0x04001316 RID: 4886
		public const uint RiceTag = 4U;

		// Token: 0x04001317 RID: 4887
		public const uint ShibaTag = 6U;

		// Token: 0x04001318 RID: 4888
		public const uint HareTag = 8U;

		// Token: 0x04001319 RID: 4889
		public const uint NutCrackerTag = 10U;

		// Token: 0x0400131A RID: 4890
		public const uint GerbilTag = 12U;

		// Token: 0x0400131B RID: 4891
		public const uint BeastNewTail1Tag = 1U;

		// Token: 0x0400131C RID: 4892
		public const uint BubaBrushTag = 3U;

		// Token: 0x0400131D RID: 4893
		public const uint PangolinTag = 5U;

		// Token: 0x020004D7 RID: 1239
		public sealed class Unknown : IState
		{
			// Token: 0x17000C79 RID: 3193
			// (get) Token: 0x06003D4A RID: 15690 RVA: 0x0006B8AD File Offset: 0x00069AAD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D4B RID: 15691 RVA: 0x0006B8B5 File Offset: 0x00069AB5
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D4C RID: 15692 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D4D RID: 15693 RVA: 0x0006B8CD File Offset: 0x00069ACD
			internal static AxieBeastTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Unknown unknown = new AxieBeastTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003D4E RID: 15694 RVA: 0x0006B8E0 File Offset: 0x00069AE0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D4F RID: 15695 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D50 RID: 15696 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D51 RID: 15697 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D52 RID: 15698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D53 RID: 15699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D54 RID: 15700 RVA: 0x0006B8F8 File Offset: 0x00069AF8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D8 RID: 1240
		public sealed class Cottontail : IState
		{
			// Token: 0x17000C7A RID: 3194
			// (get) Token: 0x06003D55 RID: 15701 RVA: 0x0006B921 File Offset: 0x00069B21
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D56 RID: 15702 RVA: 0x0006B929 File Offset: 0x00069B29
			internal Cottontail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D57 RID: 15703 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D58 RID: 15704 RVA: 0x0006B941 File Offset: 0x00069B41
			internal static AxieBeastTail.Cottontail Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Cottontail cottontail = new AxieBeastTail.Cottontail(path);
				cottontail.Replace(reader, false);
				return cottontail;
			}

			// Token: 0x06003D59 RID: 15705 RVA: 0x0006B954 File Offset: 0x00069B54
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D5A RID: 15706 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D5B RID: 15707 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D5C RID: 15708 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D5D RID: 15709 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D5E RID: 15710 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D5F RID: 15711 RVA: 0x0006B96C File Offset: 0x00069B6C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Cottontail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Cottontail> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Cottontail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D9 RID: 1241
		public sealed class Rice : IState
		{
			// Token: 0x17000C7B RID: 3195
			// (get) Token: 0x06003D60 RID: 15712 RVA: 0x0006B995 File Offset: 0x00069B95
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D61 RID: 15713 RVA: 0x0006B99D File Offset: 0x00069B9D
			internal Rice(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D62 RID: 15714 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D63 RID: 15715 RVA: 0x0006B9B5 File Offset: 0x00069BB5
			internal static AxieBeastTail.Rice Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Rice rice = new AxieBeastTail.Rice(path);
				rice.Replace(reader, false);
				return rice;
			}

			// Token: 0x06003D64 RID: 15716 RVA: 0x0006B9C8 File Offset: 0x00069BC8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D65 RID: 15717 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D66 RID: 15718 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D67 RID: 15719 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D68 RID: 15720 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D69 RID: 15721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D6A RID: 15722 RVA: 0x0006B9E0 File Offset: 0x00069BE0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Rice>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Rice> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Rice>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DA RID: 1242
		public sealed class Shiba : IState
		{
			// Token: 0x17000C7C RID: 3196
			// (get) Token: 0x06003D6B RID: 15723 RVA: 0x0006BA09 File Offset: 0x00069C09
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D6C RID: 15724 RVA: 0x0006BA11 File Offset: 0x00069C11
			internal Shiba(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D6D RID: 15725 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D6E RID: 15726 RVA: 0x0006BA29 File Offset: 0x00069C29
			internal static AxieBeastTail.Shiba Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Shiba shiba = new AxieBeastTail.Shiba(path);
				shiba.Replace(reader, false);
				return shiba;
			}

			// Token: 0x06003D6F RID: 15727 RVA: 0x0006BA3C File Offset: 0x00069C3C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D70 RID: 15728 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D71 RID: 15729 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D72 RID: 15730 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D73 RID: 15731 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D74 RID: 15732 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D75 RID: 15733 RVA: 0x0006BA54 File Offset: 0x00069C54
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Shiba>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Shiba> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Shiba>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DB RID: 1243
		public sealed class Hare : IState
		{
			// Token: 0x17000C7D RID: 3197
			// (get) Token: 0x06003D76 RID: 15734 RVA: 0x0006BA7D File Offset: 0x00069C7D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D77 RID: 15735 RVA: 0x0006BA85 File Offset: 0x00069C85
			internal Hare(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D78 RID: 15736 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D79 RID: 15737 RVA: 0x0006BA9D File Offset: 0x00069C9D
			internal static AxieBeastTail.Hare Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Hare hare = new AxieBeastTail.Hare(path);
				hare.Replace(reader, false);
				return hare;
			}

			// Token: 0x06003D7A RID: 15738 RVA: 0x0006BAB0 File Offset: 0x00069CB0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D7B RID: 15739 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D7C RID: 15740 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D7D RID: 15741 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D7E RID: 15742 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D7F RID: 15743 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D80 RID: 15744 RVA: 0x0006BAC8 File Offset: 0x00069CC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Hare>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Hare> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Hare>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DC RID: 1244
		public sealed class NutCracker : IState
		{
			// Token: 0x17000C7E RID: 3198
			// (get) Token: 0x06003D81 RID: 15745 RVA: 0x0006BAF1 File Offset: 0x00069CF1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D82 RID: 15746 RVA: 0x0006BAF9 File Offset: 0x00069CF9
			internal NutCracker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D83 RID: 15747 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D84 RID: 15748 RVA: 0x0006BB11 File Offset: 0x00069D11
			internal static AxieBeastTail.NutCracker Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.NutCracker nutCracker = new AxieBeastTail.NutCracker(path);
				nutCracker.Replace(reader, false);
				return nutCracker;
			}

			// Token: 0x06003D85 RID: 15749 RVA: 0x0006BB24 File Offset: 0x00069D24
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D86 RID: 15750 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D87 RID: 15751 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D88 RID: 15752 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D89 RID: 15753 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D8A RID: 15754 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D8B RID: 15755 RVA: 0x0006BB3C File Offset: 0x00069D3C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.NutCracker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.NutCracker> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.NutCracker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DD RID: 1245
		public sealed class Gerbil : IState
		{
			// Token: 0x17000C7F RID: 3199
			// (get) Token: 0x06003D8C RID: 15756 RVA: 0x0006BB65 File Offset: 0x00069D65
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D8D RID: 15757 RVA: 0x0006BB6D File Offset: 0x00069D6D
			internal Gerbil(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D8E RID: 15758 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D8F RID: 15759 RVA: 0x0006BB85 File Offset: 0x00069D85
			internal static AxieBeastTail.Gerbil Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Gerbil gerbil = new AxieBeastTail.Gerbil(path);
				gerbil.Replace(reader, false);
				return gerbil;
			}

			// Token: 0x06003D90 RID: 15760 RVA: 0x0006BB98 File Offset: 0x00069D98
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D91 RID: 15761 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D92 RID: 15762 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D93 RID: 15763 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D94 RID: 15764 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D95 RID: 15765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D96 RID: 15766 RVA: 0x0006BBB0 File Offset: 0x00069DB0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Gerbil>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Gerbil> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Gerbil>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DE RID: 1246
		public sealed class BeastNewTail1 : IState
		{
			// Token: 0x17000C80 RID: 3200
			// (get) Token: 0x06003D97 RID: 15767 RVA: 0x0006BBD9 File Offset: 0x00069DD9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003D98 RID: 15768 RVA: 0x0006BBE1 File Offset: 0x00069DE1
			internal BeastNewTail1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003D99 RID: 15769 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003D9A RID: 15770 RVA: 0x0006BBF9 File Offset: 0x00069DF9
			internal static AxieBeastTail.BeastNewTail1 Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.BeastNewTail1 beastNewTail = new AxieBeastTail.BeastNewTail1(path);
				beastNewTail.Replace(reader, false);
				return beastNewTail;
			}

			// Token: 0x06003D9B RID: 15771 RVA: 0x0006BC0C File Offset: 0x00069E0C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003D9C RID: 15772 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003D9D RID: 15773 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003D9E RID: 15774 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D9F RID: 15775 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DA0 RID: 15776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DA1 RID: 15777 RVA: 0x0006BC24 File Offset: 0x00069E24
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.BeastNewTail1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.BeastNewTail1> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.BeastNewTail1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004DF RID: 1247
		public sealed class BubaBrush : IState
		{
			// Token: 0x17000C81 RID: 3201
			// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x0006BC4D File Offset: 0x00069E4D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003DA3 RID: 15779 RVA: 0x0006BC55 File Offset: 0x00069E55
			internal BubaBrush(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003DA4 RID: 15780 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003DA5 RID: 15781 RVA: 0x0006BC6D File Offset: 0x00069E6D
			internal static AxieBeastTail.BubaBrush Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.BubaBrush bubaBrush = new AxieBeastTail.BubaBrush(path);
				bubaBrush.Replace(reader, false);
				return bubaBrush;
			}

			// Token: 0x06003DA6 RID: 15782 RVA: 0x0006BC80 File Offset: 0x00069E80
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003DA7 RID: 15783 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003DA8 RID: 15784 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003DA9 RID: 15785 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DAA RID: 15786 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DAB RID: 15787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DAC RID: 15788 RVA: 0x0006BC98 File Offset: 0x00069E98
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.BubaBrush>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.BubaBrush> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.BubaBrush>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004E0 RID: 1248
		public sealed class Pangolin : IState
		{
			// Token: 0x17000C82 RID: 3202
			// (get) Token: 0x06003DAD RID: 15789 RVA: 0x0006BCC1 File Offset: 0x00069EC1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003DAE RID: 15790 RVA: 0x0006BCC9 File Offset: 0x00069EC9
			internal Pangolin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003DAF RID: 15791 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003DB0 RID: 15792 RVA: 0x0006BCE1 File Offset: 0x00069EE1
			internal static AxieBeastTail.Pangolin Deserialize(IReader reader, Path path = null)
			{
				AxieBeastTail.Pangolin pangolin = new AxieBeastTail.Pangolin(path);
				pangolin.Replace(reader, false);
				return pangolin;
			}

			// Token: 0x06003DB1 RID: 15793 RVA: 0x0006BCF4 File Offset: 0x00069EF4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003DB2 RID: 15794 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003DB3 RID: 15795 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003DB4 RID: 15796 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DB5 RID: 15797 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DB6 RID: 15798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003DB7 RID: 15799 RVA: 0x0006BD0C File Offset: 0x00069F0C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastTail.Pangolin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastTail.Pangolin> e = new FieldUpdateEventArgs<TValue, AxieBeastTail.Pangolin>(tag, newValue, oldValue, this);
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
