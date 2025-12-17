using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004F5 RID: 1269
	public sealed class AxieBirdEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06003ECC RID: 16076 RVA: 0x0006CFA1 File Offset: 0x0006B1A1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06003ECD RID: 16077 RVA: 0x0006CFA9 File Offset: 0x0006B1A9
		// (set) Token: 0x06003ECE RID: 16078 RVA: 0x0006CFB1 File Offset: 0x0006B1B1
		public uint Tag { get; set; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06003ECF RID: 16079 RVA: 0x0006CFBA File Offset: 0x0006B1BA
		// (set) Token: 0x06003ED0 RID: 16080 RVA: 0x0006CFC2 File Offset: 0x0006B1C2
		public IState Variant { get; set; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06003ED1 RID: 16081 RVA: 0x0006CFCB File Offset: 0x0006B1CB
		[JsonIgnore]
		public AxieBirdEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Unknown;
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x0006CFD8 File Offset: 0x0006B1D8
		[JsonIgnore]
		public AxieBirdEyes.Mavis MavisVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Mavis;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06003ED3 RID: 16083 RVA: 0x0006CFE5 File Offset: 0x0006B1E5
		[JsonIgnore]
		public AxieBirdEyes.Lucas LucasVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Lucas;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x0006CFF2 File Offset: 0x0006B1F2
		[JsonIgnore]
		public AxieBirdEyes.LittleOwl LittleOwlVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.LittleOwl;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06003ED5 RID: 16085 RVA: 0x0006CFFF File Offset: 0x0006B1FF
		[JsonIgnore]
		public AxieBirdEyes.Robin RobinVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Robin;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06003ED6 RID: 16086 RVA: 0x0006D00C File Offset: 0x0006B20C
		[JsonIgnore]
		public AxieBirdEyes.Concentrate ConcentrateVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Concentrate;
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06003ED7 RID: 16087 RVA: 0x0006D019 File Offset: 0x0006B219
		[JsonIgnore]
		public AxieBirdEyes.Passion PassionVariant
		{
			get
			{
				return this.Variant as AxieBirdEyes.Passion;
			}
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x0006D026 File Offset: 0x0006B226
		public AxieBirdEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x0006D030 File Offset: 0x0006B230
		public AxieBirdEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdEyes.Concentrate(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdEyes.Mavis(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBirdEyes.Passion(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBirdEyes.Lucas(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxieBirdEyes.LittleOwl(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdEyes.Robin(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxieBirdEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x0006D151 File Offset: 0x0006B351
		public static AxieBirdEyes NewUnknown(Path path = null)
		{
			return new AxieBirdEyes(path, 0U);
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x0006D15A File Offset: 0x0006B35A
		public static AxieBirdEyes NewMavis(Path path = null)
		{
			return new AxieBirdEyes(path, 2U);
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x0006D163 File Offset: 0x0006B363
		public static AxieBirdEyes NewLucas(Path path = null)
		{
			return new AxieBirdEyes(path, 4U);
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x0006D16C File Offset: 0x0006B36C
		public static AxieBirdEyes NewLittleOwl(Path path = null)
		{
			return new AxieBirdEyes(path, 8U);
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x0006D175 File Offset: 0x0006B375
		public static AxieBirdEyes NewRobin(Path path = null)
		{
			return new AxieBirdEyes(path, 10U);
		}

		// Token: 0x06003EDF RID: 16095 RVA: 0x0006D17F File Offset: 0x0006B37F
		public static AxieBirdEyes NewConcentrate(Path path = null)
		{
			return new AxieBirdEyes(path, 1U);
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x0006D188 File Offset: 0x0006B388
		public static AxieBirdEyes NewPassion(Path path = null)
		{
			return new AxieBirdEyes(path, 3U);
		}

		// Token: 0x1400026B RID: 619
		// (add) Token: 0x06003EE1 RID: 16097 RVA: 0x0006D194 File Offset: 0x0006B394
		// (remove) Token: 0x06003EE2 RID: 16098 RVA: 0x0006D1C8 File Offset: 0x0006B3C8
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdEyes>> OnUpdate;

		// Token: 0x06003EE3 RID: 16099 RVA: 0x0006D1FB File Offset: 0x0006B3FB
		public static void ClearUpdateHandlers()
		{
			AxieBirdEyes.OnUpdate = null;
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x0006D203 File Offset: 0x0006B403
		public static AxieBirdEyes Deserialize(IReader reader, Path path = null)
		{
			AxieBirdEyes axieBirdEyes = new AxieBirdEyes(path);
			axieBirdEyes.Replace(reader, false);
			return axieBirdEyes;
		}

		// Token: 0x06003EE5 RID: 16101 RVA: 0x0006D214 File Offset: 0x0006B414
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x0006D28F File Offset: 0x0006B48F
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x0006D2A4 File Offset: 0x0006B4A4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdEyes.Concentrate.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdEyes.Mavis.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBirdEyes.Passion.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdEyes.Lucas.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdEyes.LittleOwl.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdEyes.Robin.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x0006D3B4 File Offset: 0x0006B5B4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdEyes> e = new VariantUpdateEventArgs<AxieBirdEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdEyes>> onUpdate = AxieBirdEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x06003EED RID: 16109 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06003EEE RID: 16110 RVA: 0x0006D3F9 File Offset: 0x0006B5F9
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001358 RID: 4952
		public const uint UnknownTag = 0U;

		// Token: 0x04001359 RID: 4953
		public const uint MavisTag = 2U;

		// Token: 0x0400135A RID: 4954
		public const uint LucasTag = 4U;

		// Token: 0x0400135B RID: 4955
		public const uint LittleOwlTag = 8U;

		// Token: 0x0400135C RID: 4956
		public const uint RobinTag = 10U;

		// Token: 0x0400135D RID: 4957
		public const uint ConcentrateTag = 1U;

		// Token: 0x0400135E RID: 4958
		public const uint PassionTag = 3U;

		// Token: 0x020004F6 RID: 1270
		public sealed class Unknown : IState
		{
			// Token: 0x17000CB7 RID: 3255
			// (get) Token: 0x06003EEF RID: 16111 RVA: 0x0006D401 File Offset: 0x0006B601
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EF0 RID: 16112 RVA: 0x0006D409 File Offset: 0x0006B609
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EF1 RID: 16113 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EF2 RID: 16114 RVA: 0x0006D421 File Offset: 0x0006B621
			internal static AxieBirdEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Unknown unknown = new AxieBirdEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06003EF3 RID: 16115 RVA: 0x0006D434 File Offset: 0x0006B634
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EF4 RID: 16116 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003EF5 RID: 16117 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003EF6 RID: 16118 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EF7 RID: 16119 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EF8 RID: 16120 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003EF9 RID: 16121 RVA: 0x0006D44C File Offset: 0x0006B64C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F7 RID: 1271
		public sealed class Mavis : IState
		{
			// Token: 0x17000CB8 RID: 3256
			// (get) Token: 0x06003EFA RID: 16122 RVA: 0x0006D475 File Offset: 0x0006B675
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003EFB RID: 16123 RVA: 0x0006D47D File Offset: 0x0006B67D
			internal Mavis(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003EFC RID: 16124 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003EFD RID: 16125 RVA: 0x0006D495 File Offset: 0x0006B695
			internal static AxieBirdEyes.Mavis Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Mavis mavis = new AxieBirdEyes.Mavis(path);
				mavis.Replace(reader, false);
				return mavis;
			}

			// Token: 0x06003EFE RID: 16126 RVA: 0x0006D4A8 File Offset: 0x0006B6A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003EFF RID: 16127 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F00 RID: 16128 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F01 RID: 16129 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F02 RID: 16130 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F03 RID: 16131 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F04 RID: 16132 RVA: 0x0006D4C0 File Offset: 0x0006B6C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Mavis>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Mavis> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Mavis>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F8 RID: 1272
		public sealed class Lucas : IState
		{
			// Token: 0x17000CB9 RID: 3257
			// (get) Token: 0x06003F05 RID: 16133 RVA: 0x0006D4E9 File Offset: 0x0006B6E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F06 RID: 16134 RVA: 0x0006D4F1 File Offset: 0x0006B6F1
			internal Lucas(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F07 RID: 16135 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F08 RID: 16136 RVA: 0x0006D509 File Offset: 0x0006B709
			internal static AxieBirdEyes.Lucas Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Lucas lucas = new AxieBirdEyes.Lucas(path);
				lucas.Replace(reader, false);
				return lucas;
			}

			// Token: 0x06003F09 RID: 16137 RVA: 0x0006D51C File Offset: 0x0006B71C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F0A RID: 16138 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F0B RID: 16139 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F0C RID: 16140 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F0D RID: 16141 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F0E RID: 16142 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F0F RID: 16143 RVA: 0x0006D534 File Offset: 0x0006B734
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Lucas>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Lucas> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Lucas>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004F9 RID: 1273
		public sealed class LittleOwl : IState
		{
			// Token: 0x17000CBA RID: 3258
			// (get) Token: 0x06003F10 RID: 16144 RVA: 0x0006D55D File Offset: 0x0006B75D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F11 RID: 16145 RVA: 0x0006D565 File Offset: 0x0006B765
			internal LittleOwl(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F12 RID: 16146 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F13 RID: 16147 RVA: 0x0006D57D File Offset: 0x0006B77D
			internal static AxieBirdEyes.LittleOwl Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.LittleOwl littleOwl = new AxieBirdEyes.LittleOwl(path);
				littleOwl.Replace(reader, false);
				return littleOwl;
			}

			// Token: 0x06003F14 RID: 16148 RVA: 0x0006D590 File Offset: 0x0006B790
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F15 RID: 16149 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F16 RID: 16150 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F17 RID: 16151 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F18 RID: 16152 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F19 RID: 16153 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F1A RID: 16154 RVA: 0x0006D5A8 File Offset: 0x0006B7A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.LittleOwl>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.LittleOwl> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.LittleOwl>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004FA RID: 1274
		public sealed class Robin : IState
		{
			// Token: 0x17000CBB RID: 3259
			// (get) Token: 0x06003F1B RID: 16155 RVA: 0x0006D5D1 File Offset: 0x0006B7D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F1C RID: 16156 RVA: 0x0006D5D9 File Offset: 0x0006B7D9
			internal Robin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F1D RID: 16157 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F1E RID: 16158 RVA: 0x0006D5F1 File Offset: 0x0006B7F1
			internal static AxieBirdEyes.Robin Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Robin robin = new AxieBirdEyes.Robin(path);
				robin.Replace(reader, false);
				return robin;
			}

			// Token: 0x06003F1F RID: 16159 RVA: 0x0006D604 File Offset: 0x0006B804
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F20 RID: 16160 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F21 RID: 16161 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F22 RID: 16162 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F23 RID: 16163 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F24 RID: 16164 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F25 RID: 16165 RVA: 0x0006D61C File Offset: 0x0006B81C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Robin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Robin> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Robin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004FB RID: 1275
		public sealed class Concentrate : IState
		{
			// Token: 0x17000CBC RID: 3260
			// (get) Token: 0x06003F26 RID: 16166 RVA: 0x0006D645 File Offset: 0x0006B845
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F27 RID: 16167 RVA: 0x0006D64D File Offset: 0x0006B84D
			internal Concentrate(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F28 RID: 16168 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F29 RID: 16169 RVA: 0x0006D665 File Offset: 0x0006B865
			internal static AxieBirdEyes.Concentrate Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Concentrate concentrate = new AxieBirdEyes.Concentrate(path);
				concentrate.Replace(reader, false);
				return concentrate;
			}

			// Token: 0x06003F2A RID: 16170 RVA: 0x0006D678 File Offset: 0x0006B878
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F2B RID: 16171 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F2C RID: 16172 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F2D RID: 16173 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F2E RID: 16174 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F2F RID: 16175 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F30 RID: 16176 RVA: 0x0006D690 File Offset: 0x0006B890
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Concentrate>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Concentrate> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Concentrate>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004FC RID: 1276
		public sealed class Passion : IState
		{
			// Token: 0x17000CBD RID: 3261
			// (get) Token: 0x06003F31 RID: 16177 RVA: 0x0006D6B9 File Offset: 0x0006B8B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003F32 RID: 16178 RVA: 0x0006D6C1 File Offset: 0x0006B8C1
			internal Passion(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003F33 RID: 16179 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003F34 RID: 16180 RVA: 0x0006D6D9 File Offset: 0x0006B8D9
			internal static AxieBirdEyes.Passion Deserialize(IReader reader, Path path = null)
			{
				AxieBirdEyes.Passion passion = new AxieBirdEyes.Passion(path);
				passion.Replace(reader, false);
				return passion;
			}

			// Token: 0x06003F35 RID: 16181 RVA: 0x0006D6EC File Offset: 0x0006B8EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003F36 RID: 16182 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003F37 RID: 16183 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003F38 RID: 16184 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F39 RID: 16185 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F3A RID: 16186 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003F3B RID: 16187 RVA: 0x0006D704 File Offset: 0x0006B904
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdEyes.Passion>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdEyes.Passion> e = new FieldUpdateEventArgs<TValue, AxieBirdEyes.Passion>(tag, newValue, oldValue, this);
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
