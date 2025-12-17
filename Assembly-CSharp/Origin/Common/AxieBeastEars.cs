using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200049F RID: 1183
	public sealed class AxieBeastEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06003A0F RID: 14863 RVA: 0x00067A25 File Offset: 0x00065C25
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06003A10 RID: 14864 RVA: 0x00067A2D File Offset: 0x00065C2D
		// (set) Token: 0x06003A11 RID: 14865 RVA: 0x00067A35 File Offset: 0x00065C35
		public uint Tag { get; set; }

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06003A12 RID: 14866 RVA: 0x00067A3E File Offset: 0x00065C3E
		// (set) Token: 0x06003A13 RID: 14867 RVA: 0x00067A46 File Offset: 0x00065C46
		public IState Variant { get; set; }

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x06003A14 RID: 14868 RVA: 0x00067A4F File Offset: 0x00065C4F
		[JsonIgnore]
		public AxieBeastEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Unknown;
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06003A15 RID: 14869 RVA: 0x00067A5C File Offset: 0x00065C5C
		[JsonIgnore]
		public AxieBeastEars.Nyan NyanVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Nyan;
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06003A16 RID: 14870 RVA: 0x00067A69 File Offset: 0x00065C69
		[JsonIgnore]
		public AxieBeastEars.NutCracker NutCrackerVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.NutCracker;
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06003A17 RID: 14871 RVA: 0x00067A76 File Offset: 0x00065C76
		[JsonIgnore]
		public AxieBeastEars.InnocentLamb InnocentLambVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.InnocentLamb;
			}
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06003A18 RID: 14872 RVA: 0x00067A83 File Offset: 0x00065C83
		[JsonIgnore]
		public AxieBeastEars.Zen ZenVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Zen;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06003A19 RID: 14873 RVA: 0x00067A90 File Offset: 0x00065C90
		[JsonIgnore]
		public AxieBeastEars.Puppy PuppyVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Puppy;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06003A1A RID: 14874 RVA: 0x00067A9D File Offset: 0x00065C9D
		[JsonIgnore]
		public AxieBeastEars.Belieber BelieberVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Belieber;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06003A1B RID: 14875 RVA: 0x00067AAA File Offset: 0x00065CAA
		[JsonIgnore]
		public AxieBeastEars.BeastNewEars1 BeastNewEars1Variant
		{
			get
			{
				return this.Variant as AxieBeastEars.BeastNewEars1;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06003A1C RID: 14876 RVA: 0x00067AB7 File Offset: 0x00065CB7
		[JsonIgnore]
		public AxieBeastEars.Foxy FoxyVariant
		{
			get
			{
				return this.Variant as AxieBeastEars.Foxy;
			}
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x00067AC4 File Offset: 0x00065CC4
		public AxieBeastEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x00067AD0 File Offset: 0x00065CD0
		public AxieBeastEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastEars.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastEars.BeastNewEars1(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastEars.Nyan(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastEars.Foxy(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastEars.NutCracker(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBeastEars.InnocentLamb(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBeastEars.Zen(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBeastEars.Puppy(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBeastEars.Belieber(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBeastEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x00067C2A File Offset: 0x00065E2A
		public static AxieBeastEars NewUnknown(Path path = null)
		{
			return new AxieBeastEars(path, 0U);
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x00067C33 File Offset: 0x00065E33
		public static AxieBeastEars NewNyan(Path path = null)
		{
			return new AxieBeastEars(path, 2U);
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x00067C3C File Offset: 0x00065E3C
		public static AxieBeastEars NewNutCracker(Path path = null)
		{
			return new AxieBeastEars(path, 4U);
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x00067C45 File Offset: 0x00065E45
		public static AxieBeastEars NewInnocentLamb(Path path = null)
		{
			return new AxieBeastEars(path, 6U);
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x00067C4E File Offset: 0x00065E4E
		public static AxieBeastEars NewZen(Path path = null)
		{
			return new AxieBeastEars(path, 8U);
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x00067C57 File Offset: 0x00065E57
		public static AxieBeastEars NewPuppy(Path path = null)
		{
			return new AxieBeastEars(path, 10U);
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x00067C61 File Offset: 0x00065E61
		public static AxieBeastEars NewBelieber(Path path = null)
		{
			return new AxieBeastEars(path, 12U);
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x00067C6B File Offset: 0x00065E6B
		public static AxieBeastEars NewBeastNewEars1(Path path = null)
		{
			return new AxieBeastEars(path, 1U);
		}

		// Token: 0x06003A27 RID: 14887 RVA: 0x00067C74 File Offset: 0x00065E74
		public static AxieBeastEars NewFoxy(Path path = null)
		{
			return new AxieBeastEars(path, 3U);
		}

		// Token: 0x1400025D RID: 605
		// (add) Token: 0x06003A28 RID: 14888 RVA: 0x00067C80 File Offset: 0x00065E80
		// (remove) Token: 0x06003A29 RID: 14889 RVA: 0x00067CB4 File Offset: 0x00065EB4
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastEars>> OnUpdate;

		// Token: 0x06003A2A RID: 14890 RVA: 0x00067CE7 File Offset: 0x00065EE7
		public static void ClearUpdateHandlers()
		{
			AxieBeastEars.OnUpdate = null;
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x00067CEF File Offset: 0x00065EEF
		public static AxieBeastEars Deserialize(IReader reader, Path path = null)
		{
			AxieBeastEars axieBeastEars = new AxieBeastEars(path);
			axieBeastEars.Replace(reader, false);
			return axieBeastEars;
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x00067D00 File Offset: 0x00065F00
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

		// Token: 0x06003A2D RID: 14893 RVA: 0x00067D91 File Offset: 0x00065F91
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x00067DA4 File Offset: 0x00065FA4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastEars.BeastNewEars1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastEars.Nyan.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastEars.Foxy.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastEars.NutCracker.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBeastEars.InnocentLamb.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastEars.Zen.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastEars.Puppy.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBeastEars.Belieber.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003A2F RID: 14895 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003A30 RID: 14896 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x00067EF8 File Offset: 0x000660F8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastEars> e = new VariantUpdateEventArgs<AxieBeastEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastEars>> onUpdate = AxieBeastEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003A33 RID: 14899 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x00067F3D File Offset: 0x0006613D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001290 RID: 4752
		public const uint UnknownTag = 0U;

		// Token: 0x04001291 RID: 4753
		public const uint NyanTag = 2U;

		// Token: 0x04001292 RID: 4754
		public const uint NutCrackerTag = 4U;

		// Token: 0x04001293 RID: 4755
		public const uint InnocentLambTag = 6U;

		// Token: 0x04001294 RID: 4756
		public const uint ZenTag = 8U;

		// Token: 0x04001295 RID: 4757
		public const uint PuppyTag = 10U;

		// Token: 0x04001296 RID: 4758
		public const uint BelieberTag = 12U;

		// Token: 0x04001297 RID: 4759
		public const uint BeastNewEars1Tag = 1U;

		// Token: 0x04001298 RID: 4760
		public const uint FoxyTag = 3U;

		// Token: 0x020004A0 RID: 1184
		public sealed class Unknown : IState
		{
			// Token: 0x17000BFF RID: 3071
			// (get) Token: 0x06003A36 RID: 14902 RVA: 0x00067F45 File Offset: 0x00066145
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A37 RID: 14903 RVA: 0x00067F4D File Offset: 0x0006614D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A38 RID: 14904 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A39 RID: 14905 RVA: 0x00067F65 File Offset: 0x00066165
			internal static AxieBeastEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Unknown unknown = new AxieBeastEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003A3A RID: 14906 RVA: 0x00067F78 File Offset: 0x00066178
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A3B RID: 14907 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A3C RID: 14908 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A3D RID: 14909 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A3E RID: 14910 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A3F RID: 14911 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A40 RID: 14912 RVA: 0x00067F90 File Offset: 0x00066190
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A1 RID: 1185
		public sealed class Nyan : IState
		{
			// Token: 0x17000C00 RID: 3072
			// (get) Token: 0x06003A41 RID: 14913 RVA: 0x00067FB9 File Offset: 0x000661B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A42 RID: 14914 RVA: 0x00067FC1 File Offset: 0x000661C1
			internal Nyan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A43 RID: 14915 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A44 RID: 14916 RVA: 0x00067FD9 File Offset: 0x000661D9
			internal static AxieBeastEars.Nyan Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Nyan nyan = new AxieBeastEars.Nyan(path);
				nyan.Replace(reader, false);
				return nyan;
			}

			// Token: 0x06003A45 RID: 14917 RVA: 0x00067FEC File Offset: 0x000661EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A46 RID: 14918 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A47 RID: 14919 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A48 RID: 14920 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A49 RID: 14921 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A4A RID: 14922 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A4B RID: 14923 RVA: 0x00068004 File Offset: 0x00066204
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Nyan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Nyan> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Nyan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A2 RID: 1186
		public sealed class NutCracker : IState
		{
			// Token: 0x17000C01 RID: 3073
			// (get) Token: 0x06003A4C RID: 14924 RVA: 0x0006802D File Offset: 0x0006622D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A4D RID: 14925 RVA: 0x00068035 File Offset: 0x00066235
			internal NutCracker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A4E RID: 14926 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A4F RID: 14927 RVA: 0x0006804D File Offset: 0x0006624D
			internal static AxieBeastEars.NutCracker Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.NutCracker nutCracker = new AxieBeastEars.NutCracker(path);
				nutCracker.Replace(reader, false);
				return nutCracker;
			}

			// Token: 0x06003A50 RID: 14928 RVA: 0x00068060 File Offset: 0x00066260
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A51 RID: 14929 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A52 RID: 14930 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A53 RID: 14931 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A54 RID: 14932 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A55 RID: 14933 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A56 RID: 14934 RVA: 0x00068078 File Offset: 0x00066278
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.NutCracker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.NutCracker> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.NutCracker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A3 RID: 1187
		public sealed class InnocentLamb : IState
		{
			// Token: 0x17000C02 RID: 3074
			// (get) Token: 0x06003A57 RID: 14935 RVA: 0x000680A1 File Offset: 0x000662A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A58 RID: 14936 RVA: 0x000680A9 File Offset: 0x000662A9
			internal InnocentLamb(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A59 RID: 14937 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A5A RID: 14938 RVA: 0x000680C1 File Offset: 0x000662C1
			internal static AxieBeastEars.InnocentLamb Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.InnocentLamb innocentLamb = new AxieBeastEars.InnocentLamb(path);
				innocentLamb.Replace(reader, false);
				return innocentLamb;
			}

			// Token: 0x06003A5B RID: 14939 RVA: 0x000680D4 File Offset: 0x000662D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A5C RID: 14940 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A5D RID: 14941 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A5E RID: 14942 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A5F RID: 14943 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A60 RID: 14944 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A61 RID: 14945 RVA: 0x000680EC File Offset: 0x000662EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.InnocentLamb>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.InnocentLamb> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.InnocentLamb>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A4 RID: 1188
		public sealed class Zen : IState
		{
			// Token: 0x17000C03 RID: 3075
			// (get) Token: 0x06003A62 RID: 14946 RVA: 0x00068115 File Offset: 0x00066315
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A63 RID: 14947 RVA: 0x0006811D File Offset: 0x0006631D
			internal Zen(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A64 RID: 14948 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A65 RID: 14949 RVA: 0x00068135 File Offset: 0x00066335
			internal static AxieBeastEars.Zen Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Zen zen = new AxieBeastEars.Zen(path);
				zen.Replace(reader, false);
				return zen;
			}

			// Token: 0x06003A66 RID: 14950 RVA: 0x00068148 File Offset: 0x00066348
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A67 RID: 14951 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A68 RID: 14952 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A69 RID: 14953 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A6A RID: 14954 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A6B RID: 14955 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A6C RID: 14956 RVA: 0x00068160 File Offset: 0x00066360
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Zen>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Zen> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Zen>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A5 RID: 1189
		public sealed class Puppy : IState
		{
			// Token: 0x17000C04 RID: 3076
			// (get) Token: 0x06003A6D RID: 14957 RVA: 0x00068189 File Offset: 0x00066389
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A6E RID: 14958 RVA: 0x00068191 File Offset: 0x00066391
			internal Puppy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A6F RID: 14959 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A70 RID: 14960 RVA: 0x000681A9 File Offset: 0x000663A9
			internal static AxieBeastEars.Puppy Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Puppy puppy = new AxieBeastEars.Puppy(path);
				puppy.Replace(reader, false);
				return puppy;
			}

			// Token: 0x06003A71 RID: 14961 RVA: 0x000681BC File Offset: 0x000663BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A72 RID: 14962 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A73 RID: 14963 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A74 RID: 14964 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A75 RID: 14965 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A76 RID: 14966 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A77 RID: 14967 RVA: 0x000681D4 File Offset: 0x000663D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Puppy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Puppy> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Puppy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A6 RID: 1190
		public sealed class Belieber : IState
		{
			// Token: 0x17000C05 RID: 3077
			// (get) Token: 0x06003A78 RID: 14968 RVA: 0x000681FD File Offset: 0x000663FD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A79 RID: 14969 RVA: 0x00068205 File Offset: 0x00066405
			internal Belieber(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A7A RID: 14970 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A7B RID: 14971 RVA: 0x0006821D File Offset: 0x0006641D
			internal static AxieBeastEars.Belieber Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Belieber belieber = new AxieBeastEars.Belieber(path);
				belieber.Replace(reader, false);
				return belieber;
			}

			// Token: 0x06003A7C RID: 14972 RVA: 0x00068230 File Offset: 0x00066430
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A7D RID: 14973 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A7E RID: 14974 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A7F RID: 14975 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A80 RID: 14976 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A81 RID: 14977 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A82 RID: 14978 RVA: 0x00068248 File Offset: 0x00066448
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Belieber>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Belieber> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Belieber>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A7 RID: 1191
		public sealed class BeastNewEars1 : IState
		{
			// Token: 0x17000C06 RID: 3078
			// (get) Token: 0x06003A83 RID: 14979 RVA: 0x00068271 File Offset: 0x00066471
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A84 RID: 14980 RVA: 0x00068279 File Offset: 0x00066479
			internal BeastNewEars1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A85 RID: 14981 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A86 RID: 14982 RVA: 0x00068291 File Offset: 0x00066491
			internal static AxieBeastEars.BeastNewEars1 Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.BeastNewEars1 beastNewEars = new AxieBeastEars.BeastNewEars1(path);
				beastNewEars.Replace(reader, false);
				return beastNewEars;
			}

			// Token: 0x06003A87 RID: 14983 RVA: 0x000682A4 File Offset: 0x000664A4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A88 RID: 14984 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A89 RID: 14985 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A8A RID: 14986 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A8B RID: 14987 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A8C RID: 14988 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A8D RID: 14989 RVA: 0x000682BC File Offset: 0x000664BC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.BeastNewEars1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.BeastNewEars1> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.BeastNewEars1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004A8 RID: 1192
		public sealed class Foxy : IState
		{
			// Token: 0x17000C07 RID: 3079
			// (get) Token: 0x06003A8E RID: 14990 RVA: 0x000682E5 File Offset: 0x000664E5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A8F RID: 14991 RVA: 0x000682ED File Offset: 0x000664ED
			internal Foxy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A90 RID: 14992 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A91 RID: 14993 RVA: 0x00068305 File Offset: 0x00066505
			internal static AxieBeastEars.Foxy Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEars.Foxy foxy = new AxieBeastEars.Foxy(path);
				foxy.Replace(reader, false);
				return foxy;
			}

			// Token: 0x06003A92 RID: 14994 RVA: 0x00068318 File Offset: 0x00066518
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A93 RID: 14995 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A94 RID: 14996 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A95 RID: 14997 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A96 RID: 14998 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A97 RID: 14999 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A98 RID: 15000 RVA: 0x00068330 File Offset: 0x00066530
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEars.Foxy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEars.Foxy> e = new FieldUpdateEventArgs<TValue, AxieBeastEars.Foxy>(tag, newValue, oldValue, this);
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
