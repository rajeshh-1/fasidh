using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005BF RID: 1471
	public sealed class AxiePartType : IEnumState, IState
	{
		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06004B0C RID: 19212 RVA: 0x0007C9FD File Offset: 0x0007ABFD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06004B0D RID: 19213 RVA: 0x0007CA05 File Offset: 0x0007AC05
		// (set) Token: 0x06004B0E RID: 19214 RVA: 0x0007CA0D File Offset: 0x0007AC0D
		public uint Tag { get; set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06004B0F RID: 19215 RVA: 0x0007CA16 File Offset: 0x0007AC16
		// (set) Token: 0x06004B10 RID: 19216 RVA: 0x0007CA1E File Offset: 0x0007AC1E
		public IState Variant { get; set; }

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06004B11 RID: 19217 RVA: 0x0007CA27 File Offset: 0x0007AC27
		[JsonIgnore]
		public AxiePartType.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxiePartType.Eyes;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06004B12 RID: 19218 RVA: 0x0007CA34 File Offset: 0x0007AC34
		[JsonIgnore]
		public AxiePartType.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxiePartType.Ears;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06004B13 RID: 19219 RVA: 0x0007CA41 File Offset: 0x0007AC41
		[JsonIgnore]
		public AxiePartType.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxiePartType.Mouth;
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06004B14 RID: 19220 RVA: 0x0007CA4E File Offset: 0x0007AC4E
		[JsonIgnore]
		public AxiePartType.Horn HornVariant
		{
			get
			{
				return this.Variant as AxiePartType.Horn;
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06004B15 RID: 19221 RVA: 0x0007CA5B File Offset: 0x0007AC5B
		[JsonIgnore]
		public AxiePartType.Back BackVariant
		{
			get
			{
				return this.Variant as AxiePartType.Back;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06004B16 RID: 19222 RVA: 0x0007CA68 File Offset: 0x0007AC68
		[JsonIgnore]
		public AxiePartType.Tail TailVariant
		{
			get
			{
				return this.Variant as AxiePartType.Tail;
			}
		}

		// Token: 0x06004B17 RID: 19223 RVA: 0x0007CA75 File Offset: 0x0007AC75
		public AxiePartType(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004B18 RID: 19224 RVA: 0x0007CA80 File Offset: 0x0007AC80
		public AxiePartType(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePartType.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePartType.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePartType.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePartType.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePartType.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePartType.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxiePartType.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06004B19 RID: 19225 RVA: 0x0007CB74 File Offset: 0x0007AD74
		public static AxiePartType NewEyes(Path path = null)
		{
			return new AxiePartType(path, 0U);
		}

		// Token: 0x06004B1A RID: 19226 RVA: 0x0007CB7D File Offset: 0x0007AD7D
		public static AxiePartType NewEars(Path path = null)
		{
			return new AxiePartType(path, 1U);
		}

		// Token: 0x06004B1B RID: 19227 RVA: 0x0007CB86 File Offset: 0x0007AD86
		public static AxiePartType NewMouth(Path path = null)
		{
			return new AxiePartType(path, 2U);
		}

		// Token: 0x06004B1C RID: 19228 RVA: 0x0007CB8F File Offset: 0x0007AD8F
		public static AxiePartType NewHorn(Path path = null)
		{
			return new AxiePartType(path, 3U);
		}

		// Token: 0x06004B1D RID: 19229 RVA: 0x0007CB98 File Offset: 0x0007AD98
		public static AxiePartType NewBack(Path path = null)
		{
			return new AxiePartType(path, 4U);
		}

		// Token: 0x06004B1E RID: 19230 RVA: 0x0007CBA1 File Offset: 0x0007ADA1
		public static AxiePartType NewTail(Path path = null)
		{
			return new AxiePartType(path, 5U);
		}

		// Token: 0x140002BF RID: 703
		// (add) Token: 0x06004B1F RID: 19231 RVA: 0x0007CBAC File Offset: 0x0007ADAC
		// (remove) Token: 0x06004B20 RID: 19232 RVA: 0x0007CBE0 File Offset: 0x0007ADE0
		public static event EventHandler<VariantUpdateEventArgs<AxiePartType>> OnUpdate;

		// Token: 0x06004B21 RID: 19233 RVA: 0x0007CC13 File Offset: 0x0007AE13
		public static void ClearUpdateHandlers()
		{
			AxiePartType.OnUpdate = null;
		}

		// Token: 0x06004B22 RID: 19234 RVA: 0x0007CC1B File Offset: 0x0007AE1B
		public static AxiePartType Deserialize(IReader reader, Path path = null)
		{
			AxiePartType axiePartType = new AxiePartType(path);
			axiePartType.Replace(reader, false);
			return axiePartType;
		}

		// Token: 0x06004B23 RID: 19235 RVA: 0x0007CC2C File Offset: 0x0007AE2C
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

		// Token: 0x06004B24 RID: 19236 RVA: 0x0007CC8C File Offset: 0x0007AE8C
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004B25 RID: 19237 RVA: 0x0007CCA0 File Offset: 0x0007AEA0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePartType.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePartType.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePartType.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePartType.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePartType.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePartType.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06004B26 RID: 19238 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B27 RID: 19239 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B28 RID: 19240 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x0007CD80 File Offset: 0x0007AF80
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePartType> e = new VariantUpdateEventArgs<AxiePartType>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePartType>> onUpdate = AxiePartType.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06004B2A RID: 19242 RVA: 0x0007CDC5 File Offset: 0x0007AFC5
		public string Name
		{
			get
			{
				return this.Variant.GetType().Name.ToLower();
			}
		}

		// Token: 0x06004B2B RID: 19243 RVA: 0x0007CDDC File Offset: 0x0007AFDC
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04001591 RID: 5521
		public const uint EyesTag = 0U;

		// Token: 0x04001592 RID: 5522
		public const uint EarsTag = 1U;

		// Token: 0x04001593 RID: 5523
		public const uint MouthTag = 2U;

		// Token: 0x04001594 RID: 5524
		public const uint HornTag = 3U;

		// Token: 0x04001595 RID: 5525
		public const uint BackTag = 4U;

		// Token: 0x04001596 RID: 5526
		public const uint TailTag = 5U;

		// Token: 0x020005C0 RID: 1472
		public sealed class Eyes : IState
		{
			// Token: 0x17000E9A RID: 3738
			// (get) Token: 0x06004B2C RID: 19244 RVA: 0x0007CDE4 File Offset: 0x0007AFE4
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B2D RID: 19245 RVA: 0x0007CDEC File Offset: 0x0007AFEC
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B2E RID: 19246 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B2F RID: 19247 RVA: 0x0007CE04 File Offset: 0x0007B004
			internal static AxiePartType.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Eyes eyes = new AxiePartType.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x06004B30 RID: 19248 RVA: 0x0007CE14 File Offset: 0x0007B014
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B31 RID: 19249 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B32 RID: 19250 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B33 RID: 19251 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B34 RID: 19252 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B35 RID: 19253 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B36 RID: 19254 RVA: 0x0007CE2C File Offset: 0x0007B02C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Eyes> e = new FieldUpdateEventArgs<TValue, AxiePartType.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C1 RID: 1473
		public sealed class Ears : IState
		{
			// Token: 0x17000E9B RID: 3739
			// (get) Token: 0x06004B37 RID: 19255 RVA: 0x0007CE55 File Offset: 0x0007B055
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B38 RID: 19256 RVA: 0x0007CE5D File Offset: 0x0007B05D
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B39 RID: 19257 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B3A RID: 19258 RVA: 0x0007CE75 File Offset: 0x0007B075
			internal static AxiePartType.Ears Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Ears ears = new AxiePartType.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06004B3B RID: 19259 RVA: 0x0007CE88 File Offset: 0x0007B088
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B3C RID: 19260 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B3D RID: 19261 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B3E RID: 19262 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B3F RID: 19263 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B40 RID: 19264 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B41 RID: 19265 RVA: 0x0007CEA0 File Offset: 0x0007B0A0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Ears> e = new FieldUpdateEventArgs<TValue, AxiePartType.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C2 RID: 1474
		public sealed class Mouth : IState
		{
			// Token: 0x17000E9C RID: 3740
			// (get) Token: 0x06004B42 RID: 19266 RVA: 0x0007CEC9 File Offset: 0x0007B0C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B43 RID: 19267 RVA: 0x0007CED1 File Offset: 0x0007B0D1
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B44 RID: 19268 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B45 RID: 19269 RVA: 0x0007CEE9 File Offset: 0x0007B0E9
			internal static AxiePartType.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Mouth mouth = new AxiePartType.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06004B46 RID: 19270 RVA: 0x0007CEFC File Offset: 0x0007B0FC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B47 RID: 19271 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B48 RID: 19272 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B49 RID: 19273 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B4A RID: 19274 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B4B RID: 19275 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B4C RID: 19276 RVA: 0x0007CF14 File Offset: 0x0007B114
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Mouth> e = new FieldUpdateEventArgs<TValue, AxiePartType.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C3 RID: 1475
		public sealed class Horn : IState
		{
			// Token: 0x17000E9D RID: 3741
			// (get) Token: 0x06004B4D RID: 19277 RVA: 0x0007CF3D File Offset: 0x0007B13D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B4E RID: 19278 RVA: 0x0007CF45 File Offset: 0x0007B145
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B4F RID: 19279 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B50 RID: 19280 RVA: 0x0007CF5D File Offset: 0x0007B15D
			internal static AxiePartType.Horn Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Horn horn = new AxiePartType.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06004B51 RID: 19281 RVA: 0x0007CF70 File Offset: 0x0007B170
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B52 RID: 19282 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B53 RID: 19283 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B54 RID: 19284 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B55 RID: 19285 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B56 RID: 19286 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B57 RID: 19287 RVA: 0x0007CF88 File Offset: 0x0007B188
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Horn> e = new FieldUpdateEventArgs<TValue, AxiePartType.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C4 RID: 1476
		public sealed class Back : IState
		{
			// Token: 0x17000E9E RID: 3742
			// (get) Token: 0x06004B58 RID: 19288 RVA: 0x0007CFB1 File Offset: 0x0007B1B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B59 RID: 19289 RVA: 0x0007CFB9 File Offset: 0x0007B1B9
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B5A RID: 19290 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B5B RID: 19291 RVA: 0x0007CFD1 File Offset: 0x0007B1D1
			internal static AxiePartType.Back Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Back back = new AxiePartType.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06004B5C RID: 19292 RVA: 0x0007CFE4 File Offset: 0x0007B1E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B5D RID: 19293 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B5E RID: 19294 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B5F RID: 19295 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B60 RID: 19296 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B61 RID: 19297 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B62 RID: 19298 RVA: 0x0007CFFC File Offset: 0x0007B1FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Back> e = new FieldUpdateEventArgs<TValue, AxiePartType.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C5 RID: 1477
		public sealed class Tail : IState
		{
			// Token: 0x17000E9F RID: 3743
			// (get) Token: 0x06004B63 RID: 19299 RVA: 0x0007D025 File Offset: 0x0007B225
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B64 RID: 19300 RVA: 0x0007D02D File Offset: 0x0007B22D
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B65 RID: 19301 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B66 RID: 19302 RVA: 0x0007D045 File Offset: 0x0007B245
			internal static AxiePartType.Tail Deserialize(IReader reader, Path path = null)
			{
				AxiePartType.Tail tail = new AxiePartType.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06004B67 RID: 19303 RVA: 0x0007D058 File Offset: 0x0007B258
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004B68 RID: 19304 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004B69 RID: 19305 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004B6A RID: 19306 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B6B RID: 19307 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B6C RID: 19308 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004B6D RID: 19309 RVA: 0x0007D070 File Offset: 0x0007B270
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePartType.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePartType.Tail> e = new FieldUpdateEventArgs<TValue, AxiePartType.Tail>(tag, newValue, oldValue, this);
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
