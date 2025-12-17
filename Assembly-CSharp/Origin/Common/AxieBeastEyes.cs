using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004A9 RID: 1193
	public sealed class AxieBeastEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06003A99 RID: 15001 RVA: 0x00068359 File Offset: 0x00066559
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06003A9A RID: 15002 RVA: 0x00068361 File Offset: 0x00066561
		// (set) Token: 0x06003A9B RID: 15003 RVA: 0x00068369 File Offset: 0x00066569
		public uint Tag { get; set; }

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06003A9C RID: 15004 RVA: 0x00068372 File Offset: 0x00066572
		// (set) Token: 0x06003A9D RID: 15005 RVA: 0x0006837A File Offset: 0x0006657A
		public IState Variant { get; set; }

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06003A9E RID: 15006 RVA: 0x00068383 File Offset: 0x00066583
		[JsonIgnore]
		public AxieBeastEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Unknown;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06003A9F RID: 15007 RVA: 0x00068390 File Offset: 0x00066590
		[JsonIgnore]
		public AxieBeastEyes.Zeal ZealVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Zeal;
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x06003AA0 RID: 15008 RVA: 0x0006839D File Offset: 0x0006659D
		[JsonIgnore]
		public AxieBeastEyes.LittlePeas LittlePeasVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.LittlePeas;
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06003AA1 RID: 15009 RVA: 0x000683AA File Offset: 0x000665AA
		[JsonIgnore]
		public AxieBeastEyes.Puppy PuppyVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Puppy;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06003AA2 RID: 15010 RVA: 0x000683B7 File Offset: 0x000665B7
		[JsonIgnore]
		public AxieBeastEyes.Chubby ChubbyVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Chubby;
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06003AA3 RID: 15011 RVA: 0x000683C4 File Offset: 0x000665C4
		[JsonIgnore]
		public AxieBeastEyes.BeastNewEyes1 BeastNewEyes1Variant
		{
			get
			{
				return this.Variant as AxieBeastEyes.BeastNewEyes1;
			}
		}

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06003AA4 RID: 15012 RVA: 0x000683D1 File Offset: 0x000665D1
		[JsonIgnore]
		public AxieBeastEyes.Sparky SparkyVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Sparky;
			}
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06003AA5 RID: 15013 RVA: 0x000683DE File Offset: 0x000665DE
		[JsonIgnore]
		public AxieBeastEyes.Sobby SobbyVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Sobby;
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x000683EB File Offset: 0x000665EB
		[JsonIgnore]
		public AxieBeastEyes.NutCracker NutCrackerVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.NutCracker;
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x000683F8 File Offset: 0x000665F8
		[JsonIgnore]
		public AxieBeastEyes.Daydreaming DaydreamingVariant
		{
			get
			{
				return this.Variant as AxieBeastEyes.Daydreaming;
			}
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x00068405 File Offset: 0x00066605
		public AxieBeastEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x00068410 File Offset: 0x00066610
		public AxieBeastEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastEyes.BeastNewEyes1(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastEyes.Zeal(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastEyes.Sparky(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastEyes.LittlePeas(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBeastEyes.Sobby(this.Path.GetNested(5U));
				return;
			case 7U:
				this.Variant = new AxieBeastEyes.NutCracker(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxieBeastEyes.Puppy(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxieBeastEyes.Daydreaming(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxieBeastEyes.Chubby(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieBeastEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x0006857A File Offset: 0x0006677A
		public static AxieBeastEyes NewUnknown(Path path = null)
		{
			return new AxieBeastEyes(path, 0U);
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x00068583 File Offset: 0x00066783
		public static AxieBeastEyes NewZeal(Path path = null)
		{
			return new AxieBeastEyes(path, 2U);
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x0006858C File Offset: 0x0006678C
		public static AxieBeastEyes NewLittlePeas(Path path = null)
		{
			return new AxieBeastEyes(path, 4U);
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x00068595 File Offset: 0x00066795
		public static AxieBeastEyes NewPuppy(Path path = null)
		{
			return new AxieBeastEyes(path, 8U);
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x0006859E File Offset: 0x0006679E
		public static AxieBeastEyes NewChubby(Path path = null)
		{
			return new AxieBeastEyes(path, 10U);
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x000685A8 File Offset: 0x000667A8
		public static AxieBeastEyes NewBeastNewEyes1(Path path = null)
		{
			return new AxieBeastEyes(path, 1U);
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x000685B1 File Offset: 0x000667B1
		public static AxieBeastEyes NewSparky(Path path = null)
		{
			return new AxieBeastEyes(path, 3U);
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x000685BA File Offset: 0x000667BA
		public static AxieBeastEyes NewSobby(Path path = null)
		{
			return new AxieBeastEyes(path, 5U);
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x000685C3 File Offset: 0x000667C3
		public static AxieBeastEyes NewNutCracker(Path path = null)
		{
			return new AxieBeastEyes(path, 7U);
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000685CC File Offset: 0x000667CC
		public static AxieBeastEyes NewDaydreaming(Path path = null)
		{
			return new AxieBeastEyes(path, 9U);
		}

		// Token: 0x1400025E RID: 606
		// (add) Token: 0x06003AB4 RID: 15028 RVA: 0x000685D8 File Offset: 0x000667D8
		// (remove) Token: 0x06003AB5 RID: 15029 RVA: 0x0006860C File Offset: 0x0006680C
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastEyes>> OnUpdate;

		// Token: 0x06003AB6 RID: 15030 RVA: 0x0006863F File Offset: 0x0006683F
		public static void ClearUpdateHandlers()
		{
			AxieBeastEyes.OnUpdate = null;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x00068647 File Offset: 0x00066847
		public static AxieBeastEyes Deserialize(IReader reader, Path path = null)
		{
			AxieBeastEyes axieBeastEyes = new AxieBeastEyes(path);
			axieBeastEyes.Replace(reader, false);
			return axieBeastEyes;
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x00068658 File Offset: 0x00066858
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
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x000686E8 File Offset: 0x000668E8
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x000686FC File Offset: 0x000668FC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastEyes.BeastNewEyes1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastEyes.Zeal.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastEyes.Sparky.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastEyes.LittlePeas.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBeastEyes.Sobby.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieBeastEyes.NutCracker.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastEyes.Puppy.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxieBeastEyes.Daydreaming.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastEyes.Chubby.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x00068864 File Offset: 0x00066A64
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastEyes> e = new VariantUpdateEventArgs<AxieBeastEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastEyes>> onUpdate = AxieBeastEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x000688A9 File Offset: 0x00066AA9
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040012A6 RID: 4774
		public const uint UnknownTag = 0U;

		// Token: 0x040012A7 RID: 4775
		public const uint ZealTag = 2U;

		// Token: 0x040012A8 RID: 4776
		public const uint LittlePeasTag = 4U;

		// Token: 0x040012A9 RID: 4777
		public const uint PuppyTag = 8U;

		// Token: 0x040012AA RID: 4778
		public const uint ChubbyTag = 10U;

		// Token: 0x040012AB RID: 4779
		public const uint BeastNewEyes1Tag = 1U;

		// Token: 0x040012AC RID: 4780
		public const uint SparkyTag = 3U;

		// Token: 0x040012AD RID: 4781
		public const uint SobbyTag = 5U;

		// Token: 0x040012AE RID: 4782
		public const uint NutCrackerTag = 7U;

		// Token: 0x040012AF RID: 4783
		public const uint DaydreamingTag = 9U;

		// Token: 0x020004AA RID: 1194
		public sealed class Unknown : IState
		{
			// Token: 0x17000C15 RID: 3093
			// (get) Token: 0x06003AC2 RID: 15042 RVA: 0x000688B1 File Offset: 0x00066AB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003AC3 RID: 15043 RVA: 0x000688B9 File Offset: 0x00066AB9
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003AC4 RID: 15044 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003AC5 RID: 15045 RVA: 0x000688D1 File Offset: 0x00066AD1
			internal static AxieBeastEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Unknown unknown = new AxieBeastEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003AC6 RID: 15046 RVA: 0x000688E4 File Offset: 0x00066AE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003AC7 RID: 15047 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003AC8 RID: 15048 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003AC9 RID: 15049 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003ACA RID: 15050 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003ACB RID: 15051 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003ACC RID: 15052 RVA: 0x000688FC File Offset: 0x00066AFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004AB RID: 1195
		public sealed class Zeal : IState
		{
			// Token: 0x17000C16 RID: 3094
			// (get) Token: 0x06003ACD RID: 15053 RVA: 0x00068925 File Offset: 0x00066B25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003ACE RID: 15054 RVA: 0x0006892D File Offset: 0x00066B2D
			internal Zeal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003ACF RID: 15055 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003AD0 RID: 15056 RVA: 0x00068945 File Offset: 0x00066B45
			internal static AxieBeastEyes.Zeal Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Zeal zeal = new AxieBeastEyes.Zeal(path);
				zeal.Replace(reader, false);
				return zeal;
			}

			// Token: 0x06003AD1 RID: 15057 RVA: 0x00068958 File Offset: 0x00066B58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003AD2 RID: 15058 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003AD3 RID: 15059 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003AD4 RID: 15060 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AD5 RID: 15061 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AD6 RID: 15062 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AD7 RID: 15063 RVA: 0x00068970 File Offset: 0x00066B70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Zeal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Zeal> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Zeal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004AC RID: 1196
		public sealed class LittlePeas : IState
		{
			// Token: 0x17000C17 RID: 3095
			// (get) Token: 0x06003AD8 RID: 15064 RVA: 0x00068999 File Offset: 0x00066B99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003AD9 RID: 15065 RVA: 0x000689A1 File Offset: 0x00066BA1
			internal LittlePeas(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003ADA RID: 15066 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003ADB RID: 15067 RVA: 0x000689B9 File Offset: 0x00066BB9
			internal static AxieBeastEyes.LittlePeas Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.LittlePeas littlePeas = new AxieBeastEyes.LittlePeas(path);
				littlePeas.Replace(reader, false);
				return littlePeas;
			}

			// Token: 0x06003ADC RID: 15068 RVA: 0x000689CC File Offset: 0x00066BCC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003ADD RID: 15069 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003ADE RID: 15070 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003ADF RID: 15071 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AE0 RID: 15072 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AE1 RID: 15073 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AE2 RID: 15074 RVA: 0x000689E4 File Offset: 0x00066BE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.LittlePeas>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.LittlePeas> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.LittlePeas>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004AD RID: 1197
		public sealed class Puppy : IState
		{
			// Token: 0x17000C18 RID: 3096
			// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x00068A0D File Offset: 0x00066C0D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003AE4 RID: 15076 RVA: 0x00068A15 File Offset: 0x00066C15
			internal Puppy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003AE5 RID: 15077 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003AE6 RID: 15078 RVA: 0x00068A2D File Offset: 0x00066C2D
			internal static AxieBeastEyes.Puppy Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Puppy puppy = new AxieBeastEyes.Puppy(path);
				puppy.Replace(reader, false);
				return puppy;
			}

			// Token: 0x06003AE7 RID: 15079 RVA: 0x00068A40 File Offset: 0x00066C40
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003AE8 RID: 15080 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003AE9 RID: 15081 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003AEA RID: 15082 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AEB RID: 15083 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AEC RID: 15084 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AED RID: 15085 RVA: 0x00068A58 File Offset: 0x00066C58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Puppy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Puppy> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Puppy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004AE RID: 1198
		public sealed class Chubby : IState
		{
			// Token: 0x17000C19 RID: 3097
			// (get) Token: 0x06003AEE RID: 15086 RVA: 0x00068A81 File Offset: 0x00066C81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003AEF RID: 15087 RVA: 0x00068A89 File Offset: 0x00066C89
			internal Chubby(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003AF0 RID: 15088 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003AF1 RID: 15089 RVA: 0x00068AA1 File Offset: 0x00066CA1
			internal static AxieBeastEyes.Chubby Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Chubby chubby = new AxieBeastEyes.Chubby(path);
				chubby.Replace(reader, false);
				return chubby;
			}

			// Token: 0x06003AF2 RID: 15090 RVA: 0x00068AB4 File Offset: 0x00066CB4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003AF3 RID: 15091 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003AF4 RID: 15092 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003AF5 RID: 15093 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AF6 RID: 15094 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AF7 RID: 15095 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003AF8 RID: 15096 RVA: 0x00068ACC File Offset: 0x00066CCC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Chubby>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Chubby> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Chubby>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004AF RID: 1199
		public sealed class BeastNewEyes1 : IState
		{
			// Token: 0x17000C1A RID: 3098
			// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x00068AF5 File Offset: 0x00066CF5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003AFA RID: 15098 RVA: 0x00068AFD File Offset: 0x00066CFD
			internal BeastNewEyes1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003AFB RID: 15099 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003AFC RID: 15100 RVA: 0x00068B15 File Offset: 0x00066D15
			internal static AxieBeastEyes.BeastNewEyes1 Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.BeastNewEyes1 beastNewEyes = new AxieBeastEyes.BeastNewEyes1(path);
				beastNewEyes.Replace(reader, false);
				return beastNewEyes;
			}

			// Token: 0x06003AFD RID: 15101 RVA: 0x00068B28 File Offset: 0x00066D28
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003AFE RID: 15102 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003AFF RID: 15103 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B00 RID: 15104 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B01 RID: 15105 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B02 RID: 15106 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B03 RID: 15107 RVA: 0x00068B40 File Offset: 0x00066D40
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.BeastNewEyes1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.BeastNewEyes1> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.BeastNewEyes1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B0 RID: 1200
		public sealed class Sparky : IState
		{
			// Token: 0x17000C1B RID: 3099
			// (get) Token: 0x06003B04 RID: 15108 RVA: 0x00068B69 File Offset: 0x00066D69
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B05 RID: 15109 RVA: 0x00068B71 File Offset: 0x00066D71
			internal Sparky(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B06 RID: 15110 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B07 RID: 15111 RVA: 0x00068B89 File Offset: 0x00066D89
			internal static AxieBeastEyes.Sparky Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Sparky sparky = new AxieBeastEyes.Sparky(path);
				sparky.Replace(reader, false);
				return sparky;
			}

			// Token: 0x06003B08 RID: 15112 RVA: 0x00068B9C File Offset: 0x00066D9C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B09 RID: 15113 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B0A RID: 15114 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B0B RID: 15115 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B0C RID: 15116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B0D RID: 15117 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B0E RID: 15118 RVA: 0x00068BB4 File Offset: 0x00066DB4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Sparky>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Sparky> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Sparky>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B1 RID: 1201
		public sealed class Sobby : IState
		{
			// Token: 0x17000C1C RID: 3100
			// (get) Token: 0x06003B0F RID: 15119 RVA: 0x00068BDD File Offset: 0x00066DDD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B10 RID: 15120 RVA: 0x00068BE5 File Offset: 0x00066DE5
			internal Sobby(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B11 RID: 15121 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B12 RID: 15122 RVA: 0x00068BFD File Offset: 0x00066DFD
			internal static AxieBeastEyes.Sobby Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Sobby sobby = new AxieBeastEyes.Sobby(path);
				sobby.Replace(reader, false);
				return sobby;
			}

			// Token: 0x06003B13 RID: 15123 RVA: 0x00068C10 File Offset: 0x00066E10
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B14 RID: 15124 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B15 RID: 15125 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B16 RID: 15126 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B17 RID: 15127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B18 RID: 15128 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B19 RID: 15129 RVA: 0x00068C28 File Offset: 0x00066E28
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Sobby>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Sobby> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Sobby>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B2 RID: 1202
		public sealed class NutCracker : IState
		{
			// Token: 0x17000C1D RID: 3101
			// (get) Token: 0x06003B1A RID: 15130 RVA: 0x00068C51 File Offset: 0x00066E51
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B1B RID: 15131 RVA: 0x00068C59 File Offset: 0x00066E59
			internal NutCracker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B1C RID: 15132 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B1D RID: 15133 RVA: 0x00068C71 File Offset: 0x00066E71
			internal static AxieBeastEyes.NutCracker Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.NutCracker nutCracker = new AxieBeastEyes.NutCracker(path);
				nutCracker.Replace(reader, false);
				return nutCracker;
			}

			// Token: 0x06003B1E RID: 15134 RVA: 0x00068C84 File Offset: 0x00066E84
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B1F RID: 15135 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B20 RID: 15136 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B21 RID: 15137 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B22 RID: 15138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B23 RID: 15139 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B24 RID: 15140 RVA: 0x00068C9C File Offset: 0x00066E9C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.NutCracker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.NutCracker> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.NutCracker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004B3 RID: 1203
		public sealed class Daydreaming : IState
		{
			// Token: 0x17000C1E RID: 3102
			// (get) Token: 0x06003B25 RID: 15141 RVA: 0x00068CC5 File Offset: 0x00066EC5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003B26 RID: 15142 RVA: 0x00068CCD File Offset: 0x00066ECD
			internal Daydreaming(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003B27 RID: 15143 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003B28 RID: 15144 RVA: 0x00068CE5 File Offset: 0x00066EE5
			internal static AxieBeastEyes.Daydreaming Deserialize(IReader reader, Path path = null)
			{
				AxieBeastEyes.Daydreaming daydreaming = new AxieBeastEyes.Daydreaming(path);
				daydreaming.Replace(reader, false);
				return daydreaming;
			}

			// Token: 0x06003B29 RID: 15145 RVA: 0x00068CF8 File Offset: 0x00066EF8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003B2A RID: 15146 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003B2B RID: 15147 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003B2C RID: 15148 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B2D RID: 15149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B2E RID: 15150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003B2F RID: 15151 RVA: 0x00068D10 File Offset: 0x00066F10
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastEyes.Daydreaming>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastEyes.Daydreaming> e = new FieldUpdateEventArgs<TValue, AxieBeastEyes.Daydreaming>(tag, newValue, oldValue, this);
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
