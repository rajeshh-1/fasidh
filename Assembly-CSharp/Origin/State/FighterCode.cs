using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200027C RID: 636
	public sealed class FighterCode : IEnumState, IState
	{
		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x0003FF25 File Offset: 0x0003E125
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x0003FF2D File Offset: 0x0003E12D
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x0003FF35 File Offset: 0x0003E135
		public uint Tag { get; set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x0003FF3E File Offset: 0x0003E13E
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x0003FF46 File Offset: 0x0003E146
		public IState Variant { get; set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001A8F RID: 6799 RVA: 0x0003FF4F File Offset: 0x0003E14F
		[JsonIgnore]
		public FighterCode.Axie AxieVariant
		{
			get
			{
				return this.Variant as FighterCode.Axie;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x0003FF5C File Offset: 0x0003E15C
		[JsonIgnore]
		public FighterCode.Trunk TrunkVariant
		{
			get
			{
				return this.Variant as FighterCode.Trunk;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x0003FF69 File Offset: 0x0003E169
		[JsonIgnore]
		public FighterCode.Mushroom MushroomVariant
		{
			get
			{
				return this.Variant as FighterCode.Mushroom;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x0003FF76 File Offset: 0x0003E176
		[JsonIgnore]
		public FighterCode.LittleRobin LittleRobinVariant
		{
			get
			{
				return this.Variant as FighterCode.LittleRobin;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x0003FF83 File Offset: 0x0003E183
		[JsonIgnore]
		public FighterCode.Chimera ChimeraVariant
		{
			get
			{
				return this.Variant as FighterCode.Chimera;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x0003FF90 File Offset: 0x0003E190
		[JsonIgnore]
		public FighterCode.Mavis MavisVariant
		{
			get
			{
				return this.Variant as FighterCode.Mavis;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x0003FF9D File Offset: 0x0003E19D
		[JsonIgnore]
		public FighterCode.Sparrow SparrowVariant
		{
			get
			{
				return this.Variant as FighterCode.Sparrow;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x0003FFAA File Offset: 0x0003E1AA
		[JsonIgnore]
		public FighterCode.TrueFanHermitCrab TrueFanHermitCrabVariant
		{
			get
			{
				return this.Variant as FighterCode.TrueFanHermitCrab;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x0003FFB7 File Offset: 0x0003E1B7
		[JsonIgnore]
		public FighterCode.FruitSloth FruitSlothVariant
		{
			get
			{
				return this.Variant as FighterCode.FruitSloth;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x0003FFC4 File Offset: 0x0003E1C4
		[JsonIgnore]
		public FighterCode.Clover CloverVariant
		{
			get
			{
				return this.Variant as FighterCode.Clover;
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0003FFD1 File Offset: 0x0003E1D1
		public FighterCode(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x0003FFDC File Offset: 0x0003E1DC
		public FighterCode(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new FighterCode.Axie(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new FighterCode.Trunk(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new FighterCode.Mushroom(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new FighterCode.LittleRobin(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new FighterCode.Chimera(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new FighterCode.Mavis(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new FighterCode.Sparrow(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new FighterCode.TrueFanHermitCrab(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new FighterCode.FruitSloth(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new FighterCode.Clover(this.Path.GetNested(9U));
				return;
			default:
				this.Variant = new FighterCode.Axie(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00040141 File Offset: 0x0003E341
		public static FighterCode NewAxie(Path path = null)
		{
			return new FighterCode(path, 0U);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0004014A File Offset: 0x0003E34A
		public static FighterCode NewTrunk(Path path = null)
		{
			return new FighterCode(path, 1U);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00040153 File Offset: 0x0003E353
		public static FighterCode NewMushroom(Path path = null)
		{
			return new FighterCode(path, 2U);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x0004015C File Offset: 0x0003E35C
		public static FighterCode NewLittleRobin(Path path = null)
		{
			return new FighterCode(path, 3U);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00040165 File Offset: 0x0003E365
		public static FighterCode NewChimera(Path path = null)
		{
			return new FighterCode(path, 4U);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0004016E File Offset: 0x0003E36E
		public static FighterCode NewMavis(Path path = null)
		{
			return new FighterCode(path, 5U);
		}

		// Token: 0x06001AA1 RID: 6817 RVA: 0x00040177 File Offset: 0x0003E377
		public static FighterCode NewSparrow(Path path = null)
		{
			return new FighterCode(path, 6U);
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00040180 File Offset: 0x0003E380
		public static FighterCode NewTrueFanHermitCrab(Path path = null)
		{
			return new FighterCode(path, 7U);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00040189 File Offset: 0x0003E389
		public static FighterCode NewFruitSloth(Path path = null)
		{
			return new FighterCode(path, 8U);
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00040192 File Offset: 0x0003E392
		public static FighterCode NewClover(Path path = null)
		{
			return new FighterCode(path, 9U);
		}

		// Token: 0x1400018F RID: 399
		// (add) Token: 0x06001AA5 RID: 6821 RVA: 0x0004019C File Offset: 0x0003E39C
		// (remove) Token: 0x06001AA6 RID: 6822 RVA: 0x000401D0 File Offset: 0x0003E3D0
		public static event EventHandler<VariantUpdateEventArgs<FighterCode>> OnUpdate;

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00040203 File Offset: 0x0003E403
		public static void ClearUpdateHandlers()
		{
			FighterCode.OnUpdate = null;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0004020B File Offset: 0x0003E40B
		public static FighterCode Deserialize(IReader reader, Path path = null)
		{
			FighterCode fighterCode = new FighterCode(path);
			fighterCode.Replace(reader, false);
			return fighterCode;
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0004021C File Offset: 0x0003E41C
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
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000402A8 File Offset: 0x0003E4A8
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000402BC File Offset: 0x0003E4BC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, FighterCode.Axie.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, FighterCode.Trunk.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, FighterCode.Mushroom.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, FighterCode.LittleRobin.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, FighterCode.Chimera.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, FighterCode.Mavis.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, FighterCode.Sparrow.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, FighterCode.TrueFanHermitCrab.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, FighterCode.FruitSloth.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, FighterCode.Clover.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0004041C File Offset: 0x0003E61C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<FighterCode> e = new VariantUpdateEventArgs<FighterCode>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<FighterCode>> onUpdate = FighterCode.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000BA9 RID: 2985
		public const string AxieStr = "Axie";

		// Token: 0x04000BAA RID: 2986
		public const string TrunkStr = "Trunk";

		// Token: 0x04000BAB RID: 2987
		public const string MushroomStr = "Mushroom";

		// Token: 0x04000BAC RID: 2988
		public const string LittleRobinStr = "LittleRobin";

		// Token: 0x04000BAD RID: 2989
		public const string ChimeraStr = "Chimera";

		// Token: 0x04000BAE RID: 2990
		public const string MavisStr = "Mavis";

		// Token: 0x04000BAF RID: 2991
		public const string SparrowStr = "Sparrow";

		// Token: 0x04000BB0 RID: 2992
		public const string TrueFanHermitCrabStr = "TrueFanHermitCrab";

		// Token: 0x04000BB1 RID: 2993
		public const string FruitSlothStr = "FruitSloth";

		// Token: 0x04000BB2 RID: 2994
		public const string CloverStr = "Clover";

		// Token: 0x04000BB3 RID: 2995
		public const uint AxieTag = 0U;

		// Token: 0x04000BB4 RID: 2996
		public const uint TrunkTag = 1U;

		// Token: 0x04000BB5 RID: 2997
		public const uint MushroomTag = 2U;

		// Token: 0x04000BB6 RID: 2998
		public const uint LittleRobinTag = 3U;

		// Token: 0x04000BB7 RID: 2999
		public const uint ChimeraTag = 4U;

		// Token: 0x04000BB8 RID: 3000
		public const uint MavisTag = 5U;

		// Token: 0x04000BB9 RID: 3001
		public const uint SparrowTag = 6U;

		// Token: 0x04000BBA RID: 3002
		public const uint TrueFanHermitCrabTag = 7U;

		// Token: 0x04000BBB RID: 3003
		public const uint FruitSlothTag = 8U;

		// Token: 0x04000BBC RID: 3004
		public const uint CloverTag = 9U;

		// Token: 0x0200027D RID: 637
		public sealed class Axie : IState
		{
			// Token: 0x170006FF RID: 1791
			// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x00040461 File Offset: 0x0003E661
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AB1 RID: 6833 RVA: 0x00040469 File Offset: 0x0003E669
			internal Axie(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AB2 RID: 6834 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001AB3 RID: 6835 RVA: 0x00040481 File Offset: 0x0003E681
			internal static FighterCode.Axie Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Axie axie = new FighterCode.Axie(path);
				axie.Replace(reader, false);
				return axie;
			}

			// Token: 0x06001AB4 RID: 6836 RVA: 0x00040494 File Offset: 0x0003E694
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AB5 RID: 6837 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AB6 RID: 6838 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AB7 RID: 6839 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AB8 RID: 6840 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AB9 RID: 6841 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ABA RID: 6842 RVA: 0x000404AC File Offset: 0x0003E6AC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Axie>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Axie> e = new FieldUpdateEventArgs<TValue, FighterCode.Axie>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200027E RID: 638
		public sealed class Trunk : IState
		{
			// Token: 0x17000700 RID: 1792
			// (get) Token: 0x06001ABB RID: 6843 RVA: 0x000404D5 File Offset: 0x0003E6D5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001ABC RID: 6844 RVA: 0x000404DD File Offset: 0x0003E6DD
			internal Trunk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001ABD RID: 6845 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001ABE RID: 6846 RVA: 0x000404F5 File Offset: 0x0003E6F5
			internal static FighterCode.Trunk Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Trunk trunk = new FighterCode.Trunk(path);
				trunk.Replace(reader, false);
				return trunk;
			}

			// Token: 0x06001ABF RID: 6847 RVA: 0x00040508 File Offset: 0x0003E708
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AC0 RID: 6848 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AC1 RID: 6849 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AC2 RID: 6850 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AC3 RID: 6851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AC4 RID: 6852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AC5 RID: 6853 RVA: 0x00040520 File Offset: 0x0003E720
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Trunk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Trunk> e = new FieldUpdateEventArgs<TValue, FighterCode.Trunk>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200027F RID: 639
		public sealed class Mushroom : IState
		{
			// Token: 0x17000701 RID: 1793
			// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x00040549 File Offset: 0x0003E749
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AC7 RID: 6855 RVA: 0x00040551 File Offset: 0x0003E751
			internal Mushroom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AC8 RID: 6856 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001AC9 RID: 6857 RVA: 0x00040569 File Offset: 0x0003E769
			internal static FighterCode.Mushroom Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Mushroom mushroom = new FighterCode.Mushroom(path);
				mushroom.Replace(reader, false);
				return mushroom;
			}

			// Token: 0x06001ACA RID: 6858 RVA: 0x0004057C File Offset: 0x0003E77C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001ACB RID: 6859 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001ACC RID: 6860 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001ACD RID: 6861 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ACE RID: 6862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ACF RID: 6863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AD0 RID: 6864 RVA: 0x00040594 File Offset: 0x0003E794
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Mushroom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Mushroom> e = new FieldUpdateEventArgs<TValue, FighterCode.Mushroom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000280 RID: 640
		public sealed class LittleRobin : IState
		{
			// Token: 0x17000702 RID: 1794
			// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x000405BD File Offset: 0x0003E7BD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AD2 RID: 6866 RVA: 0x000405C5 File Offset: 0x0003E7C5
			internal LittleRobin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AD3 RID: 6867 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001AD4 RID: 6868 RVA: 0x000405DD File Offset: 0x0003E7DD
			internal static FighterCode.LittleRobin Deserialize(IReader reader, Path path = null)
			{
				FighterCode.LittleRobin littleRobin = new FighterCode.LittleRobin(path);
				littleRobin.Replace(reader, false);
				return littleRobin;
			}

			// Token: 0x06001AD5 RID: 6869 RVA: 0x000405F0 File Offset: 0x0003E7F0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AD6 RID: 6870 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AD7 RID: 6871 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AD8 RID: 6872 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AD9 RID: 6873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ADA RID: 6874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001ADB RID: 6875 RVA: 0x00040608 File Offset: 0x0003E808
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.LittleRobin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.LittleRobin> e = new FieldUpdateEventArgs<TValue, FighterCode.LittleRobin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000281 RID: 641
		public sealed class Chimera : IState
		{
			// Token: 0x17000703 RID: 1795
			// (get) Token: 0x06001ADC RID: 6876 RVA: 0x00040631 File Offset: 0x0003E831
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001ADD RID: 6877 RVA: 0x00040639 File Offset: 0x0003E839
			internal Chimera(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001ADE RID: 6878 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001ADF RID: 6879 RVA: 0x00040651 File Offset: 0x0003E851
			internal static FighterCode.Chimera Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Chimera chimera = new FighterCode.Chimera(path);
				chimera.Replace(reader, false);
				return chimera;
			}

			// Token: 0x06001AE0 RID: 6880 RVA: 0x00040664 File Offset: 0x0003E864
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AE1 RID: 6881 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AE2 RID: 6882 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AE3 RID: 6883 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AE4 RID: 6884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AE5 RID: 6885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AE6 RID: 6886 RVA: 0x0004067C File Offset: 0x0003E87C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Chimera>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Chimera> e = new FieldUpdateEventArgs<TValue, FighterCode.Chimera>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000282 RID: 642
		public sealed class Mavis : IState
		{
			// Token: 0x17000704 RID: 1796
			// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x000406A5 File Offset: 0x0003E8A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AE8 RID: 6888 RVA: 0x000406AD File Offset: 0x0003E8AD
			internal Mavis(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AE9 RID: 6889 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001AEA RID: 6890 RVA: 0x000406C5 File Offset: 0x0003E8C5
			internal static FighterCode.Mavis Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Mavis mavis = new FighterCode.Mavis(path);
				mavis.Replace(reader, false);
				return mavis;
			}

			// Token: 0x06001AEB RID: 6891 RVA: 0x000406D8 File Offset: 0x0003E8D8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AEC RID: 6892 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AED RID: 6893 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AEE RID: 6894 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AEF RID: 6895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AF0 RID: 6896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AF1 RID: 6897 RVA: 0x000406F0 File Offset: 0x0003E8F0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Mavis>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Mavis> e = new FieldUpdateEventArgs<TValue, FighterCode.Mavis>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000283 RID: 643
		public sealed class Sparrow : IState
		{
			// Token: 0x17000705 RID: 1797
			// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x00040719 File Offset: 0x0003E919
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AF3 RID: 6899 RVA: 0x00040721 File Offset: 0x0003E921
			internal Sparrow(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AF4 RID: 6900 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001AF5 RID: 6901 RVA: 0x00040739 File Offset: 0x0003E939
			internal static FighterCode.Sparrow Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Sparrow sparrow = new FighterCode.Sparrow(path);
				sparrow.Replace(reader, false);
				return sparrow;
			}

			// Token: 0x06001AF6 RID: 6902 RVA: 0x0004074C File Offset: 0x0003E94C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001AF7 RID: 6903 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001AF8 RID: 6904 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001AF9 RID: 6905 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AFA RID: 6906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AFB RID: 6907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001AFC RID: 6908 RVA: 0x00040764 File Offset: 0x0003E964
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Sparrow>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Sparrow> e = new FieldUpdateEventArgs<TValue, FighterCode.Sparrow>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000284 RID: 644
		public sealed class TrueFanHermitCrab : IState
		{
			// Token: 0x17000706 RID: 1798
			// (get) Token: 0x06001AFD RID: 6909 RVA: 0x0004078D File Offset: 0x0003E98D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001AFE RID: 6910 RVA: 0x00040795 File Offset: 0x0003E995
			internal TrueFanHermitCrab(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001AFF RID: 6911 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001B00 RID: 6912 RVA: 0x000407AD File Offset: 0x0003E9AD
			internal static FighterCode.TrueFanHermitCrab Deserialize(IReader reader, Path path = null)
			{
				FighterCode.TrueFanHermitCrab trueFanHermitCrab = new FighterCode.TrueFanHermitCrab(path);
				trueFanHermitCrab.Replace(reader, false);
				return trueFanHermitCrab;
			}

			// Token: 0x06001B01 RID: 6913 RVA: 0x000407C0 File Offset: 0x0003E9C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001B02 RID: 6914 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001B03 RID: 6915 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001B04 RID: 6916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B05 RID: 6917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B06 RID: 6918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B07 RID: 6919 RVA: 0x000407D8 File Offset: 0x0003E9D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.TrueFanHermitCrab>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.TrueFanHermitCrab> e = new FieldUpdateEventArgs<TValue, FighterCode.TrueFanHermitCrab>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000285 RID: 645
		public sealed class FruitSloth : IState
		{
			// Token: 0x17000707 RID: 1799
			// (get) Token: 0x06001B08 RID: 6920 RVA: 0x00040801 File Offset: 0x0003EA01
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001B09 RID: 6921 RVA: 0x00040809 File Offset: 0x0003EA09
			internal FruitSloth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001B0A RID: 6922 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001B0B RID: 6923 RVA: 0x00040821 File Offset: 0x0003EA21
			internal static FighterCode.FruitSloth Deserialize(IReader reader, Path path = null)
			{
				FighterCode.FruitSloth fruitSloth = new FighterCode.FruitSloth(path);
				fruitSloth.Replace(reader, false);
				return fruitSloth;
			}

			// Token: 0x06001B0C RID: 6924 RVA: 0x00040834 File Offset: 0x0003EA34
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001B0D RID: 6925 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001B0E RID: 6926 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001B0F RID: 6927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B10 RID: 6928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B11 RID: 6929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B12 RID: 6930 RVA: 0x0004084C File Offset: 0x0003EA4C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.FruitSloth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.FruitSloth> e = new FieldUpdateEventArgs<TValue, FighterCode.FruitSloth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000286 RID: 646
		public sealed class Clover : IState
		{
			// Token: 0x17000708 RID: 1800
			// (get) Token: 0x06001B13 RID: 6931 RVA: 0x00040875 File Offset: 0x0003EA75
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001B14 RID: 6932 RVA: 0x0004087D File Offset: 0x0003EA7D
			internal Clover(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001B15 RID: 6933 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001B16 RID: 6934 RVA: 0x00040895 File Offset: 0x0003EA95
			internal static FighterCode.Clover Deserialize(IReader reader, Path path = null)
			{
				FighterCode.Clover clover = new FighterCode.Clover(path);
				clover.Replace(reader, false);
				return clover;
			}

			// Token: 0x06001B17 RID: 6935 RVA: 0x000408A8 File Offset: 0x0003EAA8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001B18 RID: 6936 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001B19 RID: 6937 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001B1A RID: 6938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B1B RID: 6939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B1C RID: 6940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001B1D RID: 6941 RVA: 0x000408C0 File Offset: 0x0003EAC0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, FighterCode.Clover>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, FighterCode.Clover> e = new FieldUpdateEventArgs<TValue, FighterCode.Clover>(tag, newValue, oldValue, this);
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
