using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000539 RID: 1337
	public sealed class AxieBugHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x060042B2 RID: 17074 RVA: 0x00071C55 File Offset: 0x0006FE55
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x060042B3 RID: 17075 RVA: 0x00071C5D File Offset: 0x0006FE5D
		// (set) Token: 0x060042B4 RID: 17076 RVA: 0x00071C65 File Offset: 0x0006FE65
		public uint Tag { get; set; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x060042B5 RID: 17077 RVA: 0x00071C6E File Offset: 0x0006FE6E
		// (set) Token: 0x060042B6 RID: 17078 RVA: 0x00071C76 File Offset: 0x0006FE76
		public IState Variant { get; set; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x060042B7 RID: 17079 RVA: 0x00071C7F File Offset: 0x0006FE7F
		[JsonIgnore]
		public AxieBugHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Unknown;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x060042B8 RID: 17080 RVA: 0x00071C8C File Offset: 0x0006FE8C
		[JsonIgnore]
		public AxieBugHorn.Lagging LaggingVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Lagging;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x060042B9 RID: 17081 RVA: 0x00071C99 File Offset: 0x0006FE99
		[JsonIgnore]
		public AxieBugHorn.Antenna AntennaVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Antenna;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x060042BA RID: 17082 RVA: 0x00071CA6 File Offset: 0x0006FEA6
		[JsonIgnore]
		public AxieBugHorn.Caterpillars CaterpillarsVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Caterpillars;
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x060042BB RID: 17083 RVA: 0x00071CB3 File Offset: 0x0006FEB3
		[JsonIgnore]
		public AxieBugHorn.Pliers PliersVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Pliers;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x060042BC RID: 17084 RVA: 0x00071CC0 File Offset: 0x0006FEC0
		[JsonIgnore]
		public AxieBugHorn.Parasite ParasiteVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.Parasite;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x060042BD RID: 17085 RVA: 0x00071CCD File Offset: 0x0006FECD
		[JsonIgnore]
		public AxieBugHorn.LeafBug LeafBugVariant
		{
			get
			{
				return this.Variant as AxieBugHorn.LeafBug;
			}
		}

		// Token: 0x060042BE RID: 17086 RVA: 0x00071CDA File Offset: 0x0006FEDA
		public AxieBugHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x00071CE4 File Offset: 0x0006FEE4
		public AxieBugHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 2U:
				this.Variant = new AxieBugHorn.Lagging(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBugHorn.Antenna(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBugHorn.Caterpillars(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBugHorn.Pliers(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugHorn.Parasite(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBugHorn.LeafBug(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBugHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060042C0 RID: 17088 RVA: 0x00071E0E File Offset: 0x0007000E
		public static AxieBugHorn NewUnknown(Path path = null)
		{
			return new AxieBugHorn(path, 0U);
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x00071E17 File Offset: 0x00070017
		public static AxieBugHorn NewLagging(Path path = null)
		{
			return new AxieBugHorn(path, 2U);
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x00071E20 File Offset: 0x00070020
		public static AxieBugHorn NewAntenna(Path path = null)
		{
			return new AxieBugHorn(path, 4U);
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x00071E29 File Offset: 0x00070029
		public static AxieBugHorn NewCaterpillars(Path path = null)
		{
			return new AxieBugHorn(path, 6U);
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x00071E32 File Offset: 0x00070032
		public static AxieBugHorn NewPliers(Path path = null)
		{
			return new AxieBugHorn(path, 8U);
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x00071E3B File Offset: 0x0007003B
		public static AxieBugHorn NewParasite(Path path = null)
		{
			return new AxieBugHorn(path, 10U);
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x00071E45 File Offset: 0x00070045
		public static AxieBugHorn NewLeafBug(Path path = null)
		{
			return new AxieBugHorn(path, 12U);
		}

		// Token: 0x1400027F RID: 639
		// (add) Token: 0x060042C7 RID: 17095 RVA: 0x00071E50 File Offset: 0x00070050
		// (remove) Token: 0x060042C8 RID: 17096 RVA: 0x00071E84 File Offset: 0x00070084
		public static event EventHandler<VariantUpdateEventArgs<AxieBugHorn>> OnUpdate;

		// Token: 0x060042C9 RID: 17097 RVA: 0x00071EB7 File Offset: 0x000700B7
		public static void ClearUpdateHandlers()
		{
			AxieBugHorn.OnUpdate = null;
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x00071EBF File Offset: 0x000700BF
		public static AxieBugHorn Deserialize(IReader reader, Path path = null)
		{
			AxieBugHorn axieBugHorn = new AxieBugHorn(path);
			axieBugHorn.Replace(reader, false);
			return axieBugHorn;
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x00071ED0 File Offset: 0x000700D0
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 2U:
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

		// Token: 0x060042CC RID: 17100 RVA: 0x00071F53 File Offset: 0x00070153
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x00071F68 File Offset: 0x00070168
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugHorn.Lagging.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugHorn.Antenna.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBugHorn.Caterpillars.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugHorn.Pliers.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugHorn.Parasite.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBugHorn.LeafBug.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x00072084 File Offset: 0x00070284
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugHorn> e = new VariantUpdateEventArgs<AxieBugHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugHorn>> onUpdate = AxieBugHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x000720C9 File Offset: 0x000702C9
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001407 RID: 5127
		public const uint UnknownTag = 0U;

		// Token: 0x04001408 RID: 5128
		public const uint LaggingTag = 2U;

		// Token: 0x04001409 RID: 5129
		public const uint AntennaTag = 4U;

		// Token: 0x0400140A RID: 5130
		public const uint CaterpillarsTag = 6U;

		// Token: 0x0400140B RID: 5131
		public const uint PliersTag = 8U;

		// Token: 0x0400140C RID: 5132
		public const uint ParasiteTag = 10U;

		// Token: 0x0400140D RID: 5133
		public const uint LeafBugTag = 12U;

		// Token: 0x0200053A RID: 1338
		public sealed class Unknown : IState
		{
			// Token: 0x17000D50 RID: 3408
			// (get) Token: 0x060042D5 RID: 17109 RVA: 0x000720D1 File Offset: 0x000702D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060042D6 RID: 17110 RVA: 0x000720D9 File Offset: 0x000702D9
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060042D7 RID: 17111 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060042D8 RID: 17112 RVA: 0x000720F1 File Offset: 0x000702F1
			internal static AxieBugHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Unknown unknown = new AxieBugHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060042D9 RID: 17113 RVA: 0x00072104 File Offset: 0x00070304
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042DA RID: 17114 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042DB RID: 17115 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042DC RID: 17116 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042DD RID: 17117 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042DE RID: 17118 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042DF RID: 17119 RVA: 0x0007211C File Offset: 0x0007031C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200053B RID: 1339
		public sealed class Lagging : IState
		{
			// Token: 0x17000D51 RID: 3409
			// (get) Token: 0x060042E0 RID: 17120 RVA: 0x00072145 File Offset: 0x00070345
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060042E1 RID: 17121 RVA: 0x0007214D File Offset: 0x0007034D
			internal Lagging(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060042E2 RID: 17122 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060042E3 RID: 17123 RVA: 0x00072165 File Offset: 0x00070365
			internal static AxieBugHorn.Lagging Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Lagging lagging = new AxieBugHorn.Lagging(path);
				lagging.Replace(reader, false);
				return lagging;
			}

			// Token: 0x060042E4 RID: 17124 RVA: 0x00072178 File Offset: 0x00070378
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042E5 RID: 17125 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042E6 RID: 17126 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042E7 RID: 17127 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042E8 RID: 17128 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042E9 RID: 17129 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042EA RID: 17130 RVA: 0x00072190 File Offset: 0x00070390
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Lagging>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Lagging> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Lagging>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200053C RID: 1340
		public sealed class Antenna : IState
		{
			// Token: 0x17000D52 RID: 3410
			// (get) Token: 0x060042EB RID: 17131 RVA: 0x000721B9 File Offset: 0x000703B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060042EC RID: 17132 RVA: 0x000721C1 File Offset: 0x000703C1
			internal Antenna(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060042ED RID: 17133 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060042EE RID: 17134 RVA: 0x000721D9 File Offset: 0x000703D9
			internal static AxieBugHorn.Antenna Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Antenna antenna = new AxieBugHorn.Antenna(path);
				antenna.Replace(reader, false);
				return antenna;
			}

			// Token: 0x060042EF RID: 17135 RVA: 0x000721EC File Offset: 0x000703EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042F0 RID: 17136 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042F1 RID: 17137 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042F2 RID: 17138 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042F3 RID: 17139 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042F4 RID: 17140 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042F5 RID: 17141 RVA: 0x00072204 File Offset: 0x00070404
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Antenna>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Antenna> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Antenna>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200053D RID: 1341
		public sealed class Caterpillars : IState
		{
			// Token: 0x17000D53 RID: 3411
			// (get) Token: 0x060042F6 RID: 17142 RVA: 0x0007222D File Offset: 0x0007042D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060042F7 RID: 17143 RVA: 0x00072235 File Offset: 0x00070435
			internal Caterpillars(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060042F8 RID: 17144 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060042F9 RID: 17145 RVA: 0x0007224D File Offset: 0x0007044D
			internal static AxieBugHorn.Caterpillars Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Caterpillars caterpillars = new AxieBugHorn.Caterpillars(path);
				caterpillars.Replace(reader, false);
				return caterpillars;
			}

			// Token: 0x060042FA RID: 17146 RVA: 0x00072260 File Offset: 0x00070460
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060042FB RID: 17147 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060042FC RID: 17148 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060042FD RID: 17149 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042FE RID: 17150 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060042FF RID: 17151 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004300 RID: 17152 RVA: 0x00072278 File Offset: 0x00070478
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Caterpillars>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Caterpillars> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Caterpillars>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200053E RID: 1342
		public sealed class Pliers : IState
		{
			// Token: 0x17000D54 RID: 3412
			// (get) Token: 0x06004301 RID: 17153 RVA: 0x000722A1 File Offset: 0x000704A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004302 RID: 17154 RVA: 0x000722A9 File Offset: 0x000704A9
			internal Pliers(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004303 RID: 17155 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004304 RID: 17156 RVA: 0x000722C1 File Offset: 0x000704C1
			internal static AxieBugHorn.Pliers Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Pliers pliers = new AxieBugHorn.Pliers(path);
				pliers.Replace(reader, false);
				return pliers;
			}

			// Token: 0x06004305 RID: 17157 RVA: 0x000722D4 File Offset: 0x000704D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004306 RID: 17158 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004307 RID: 17159 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004308 RID: 17160 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004309 RID: 17161 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600430A RID: 17162 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600430B RID: 17163 RVA: 0x000722EC File Offset: 0x000704EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Pliers>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Pliers> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Pliers>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200053F RID: 1343
		public sealed class Parasite : IState
		{
			// Token: 0x17000D55 RID: 3413
			// (get) Token: 0x0600430C RID: 17164 RVA: 0x00072315 File Offset: 0x00070515
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600430D RID: 17165 RVA: 0x0007231D File Offset: 0x0007051D
			internal Parasite(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600430E RID: 17166 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600430F RID: 17167 RVA: 0x00072335 File Offset: 0x00070535
			internal static AxieBugHorn.Parasite Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.Parasite parasite = new AxieBugHorn.Parasite(path);
				parasite.Replace(reader, false);
				return parasite;
			}

			// Token: 0x06004310 RID: 17168 RVA: 0x00072348 File Offset: 0x00070548
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004311 RID: 17169 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004312 RID: 17170 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004313 RID: 17171 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004314 RID: 17172 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004315 RID: 17173 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004316 RID: 17174 RVA: 0x00072360 File Offset: 0x00070560
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.Parasite>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.Parasite> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.Parasite>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000540 RID: 1344
		public sealed class LeafBug : IState
		{
			// Token: 0x17000D56 RID: 3414
			// (get) Token: 0x06004317 RID: 17175 RVA: 0x00072389 File Offset: 0x00070589
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004318 RID: 17176 RVA: 0x00072391 File Offset: 0x00070591
			internal LeafBug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004319 RID: 17177 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600431A RID: 17178 RVA: 0x000723A9 File Offset: 0x000705A9
			internal static AxieBugHorn.LeafBug Deserialize(IReader reader, Path path = null)
			{
				AxieBugHorn.LeafBug leafBug = new AxieBugHorn.LeafBug(path);
				leafBug.Replace(reader, false);
				return leafBug;
			}

			// Token: 0x0600431B RID: 17179 RVA: 0x000723BC File Offset: 0x000705BC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600431C RID: 17180 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600431D RID: 17181 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600431E RID: 17182 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600431F RID: 17183 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004320 RID: 17184 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004321 RID: 17185 RVA: 0x000723D4 File Offset: 0x000705D4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugHorn.LeafBug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugHorn.LeafBug> e = new FieldUpdateEventArgs<TValue, AxieBugHorn.LeafBug>(tag, newValue, oldValue, this);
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
