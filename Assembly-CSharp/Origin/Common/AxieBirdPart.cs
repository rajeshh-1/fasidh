using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200050D RID: 1293
	public sealed class AxieBirdPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x0600401C RID: 16412 RVA: 0x0006E661 File Offset: 0x0006C861
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x0600401D RID: 16413 RVA: 0x0006E669 File Offset: 0x0006C869
		// (set) Token: 0x0600401E RID: 16414 RVA: 0x0006E671 File Offset: 0x0006C871
		public uint Tag { get; set; }

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x0600401F RID: 16415 RVA: 0x0006E67A File Offset: 0x0006C87A
		// (set) Token: 0x06004020 RID: 16416 RVA: 0x0006E682 File Offset: 0x0006C882
		public IState Variant { get; set; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06004021 RID: 16417 RVA: 0x0006E68B File Offset: 0x0006C88B
		[JsonIgnore]
		public AxieBirdPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Eyes;
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06004022 RID: 16418 RVA: 0x0006E698 File Offset: 0x0006C898
		[JsonIgnore]
		public AxieBirdPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Ears;
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x0006E6A5 File Offset: 0x0006C8A5
		[JsonIgnore]
		public AxieBirdPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Mouth;
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06004024 RID: 16420 RVA: 0x0006E6B2 File Offset: 0x0006C8B2
		[JsonIgnore]
		public AxieBirdPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Horn;
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x0006E6BF File Offset: 0x0006C8BF
		[JsonIgnore]
		public AxieBirdPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Back;
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x0006E6CC File Offset: 0x0006C8CC
		[JsonIgnore]
		public AxieBirdPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieBirdPart.Tail;
			}
		}

		// Token: 0x06004027 RID: 16423 RVA: 0x0006E6D9 File Offset: 0x0006C8D9
		public AxieBirdPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x0006E6E4 File Offset: 0x0006C8E4
		public AxieBirdPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBirdPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBirdPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBirdPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieBirdPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x0006E7D8 File Offset: 0x0006C9D8
		public static AxieBirdPart NewEyes(Path path = null)
		{
			return new AxieBirdPart(path, 0U);
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x0006E7E1 File Offset: 0x0006C9E1
		public static AxieBirdPart NewEars(Path path = null)
		{
			return new AxieBirdPart(path, 1U);
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x0006E7EA File Offset: 0x0006C9EA
		public static AxieBirdPart NewMouth(Path path = null)
		{
			return new AxieBirdPart(path, 2U);
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x0006E7F3 File Offset: 0x0006C9F3
		public static AxieBirdPart NewHorn(Path path = null)
		{
			return new AxieBirdPart(path, 3U);
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x0006E7FC File Offset: 0x0006C9FC
		public static AxieBirdPart NewBack(Path path = null)
		{
			return new AxieBirdPart(path, 4U);
		}

		// Token: 0x0600402E RID: 16430 RVA: 0x0006E805 File Offset: 0x0006CA05
		public static AxieBirdPart NewTail(Path path = null)
		{
			return new AxieBirdPart(path, 5U);
		}

		// Token: 0x1400026E RID: 622
		// (add) Token: 0x0600402F RID: 16431 RVA: 0x0006E810 File Offset: 0x0006CA10
		// (remove) Token: 0x06004030 RID: 16432 RVA: 0x0006E844 File Offset: 0x0006CA44
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdPart>> OnUpdate;

		// Token: 0x06004031 RID: 16433 RVA: 0x0006E877 File Offset: 0x0006CA77
		public static void ClearUpdateHandlers()
		{
			AxieBirdPart.OnUpdate = null;
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x0006E87F File Offset: 0x0006CA7F
		public static AxieBirdPart Deserialize(IReader reader, Path path = null)
		{
			AxieBirdPart axieBirdPart = new AxieBirdPart(path);
			axieBirdPart.Replace(reader, false);
			return axieBirdPart;
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0006E890 File Offset: 0x0006CA90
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

		// Token: 0x06004034 RID: 16436 RVA: 0x0006E8F0 File Offset: 0x0006CAF0
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x0006E904 File Offset: 0x0006CB04
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBirdPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBirdPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x0006E9E4 File Offset: 0x0006CBE4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdPart> e = new VariantUpdateEventArgs<AxieBirdPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdPart>> onUpdate = AxieBirdPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x0006EA2C File Offset: 0x0006CC2C
		public AxiePartType PartType()
		{
			switch (this.Tag)
			{
			case 0U:
				return AxiePartType.NewEyes(null);
			case 1U:
				return AxiePartType.NewEars(null);
			case 2U:
				return AxiePartType.NewMouth(null);
			case 3U:
				return AxiePartType.NewHorn(null);
			case 4U:
				return AxiePartType.NewBack(null);
			case 5U:
				return AxiePartType.NewTail(null);
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x0600403C RID: 16444 RVA: 0x0006EA94 File Offset: 0x0006CC94
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBirdPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieBirdPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieBirdPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieBirdPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieBirdPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieBirdPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x0006EB5C File Offset: 0x0006CD5C
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBirdPart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxieBirdPart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxieBirdPart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxieBirdPart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxieBirdPart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxieBirdPart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x0400138E RID: 5006
		public const uint EyesTag = 0U;

		// Token: 0x0400138F RID: 5007
		public const uint EarsTag = 1U;

		// Token: 0x04001390 RID: 5008
		public const uint MouthTag = 2U;

		// Token: 0x04001391 RID: 5009
		public const uint HornTag = 3U;

		// Token: 0x04001392 RID: 5010
		public const uint BackTag = 4U;

		// Token: 0x04001393 RID: 5011
		public const uint TailTag = 5U;

		// Token: 0x0200050E RID: 1294
		public sealed class Eyes : IState
		{
			// Token: 0x17000CE9 RID: 3305
			// (get) Token: 0x0600403E RID: 16446 RVA: 0x0006EC58 File Offset: 0x0006CE58
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CEA RID: 3306
			// (get) Token: 0x0600403F RID: 16447 RVA: 0x0006EC60 File Offset: 0x0006CE60
			// (set) Token: 0x06004040 RID: 16448 RVA: 0x0006EC68 File Offset: 0x0006CE68
			public AxieBirdEyes F0 { get; set; }

			// Token: 0x06004041 RID: 16449 RVA: 0x0006EC71 File Offset: 0x0006CE71
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdEyes(this.Path.GetNested(0U));
			}

			// Token: 0x1400026F RID: 623
			// (add) Token: 0x06004042 RID: 16450 RVA: 0x0006ECA0 File Offset: 0x0006CEA0
			// (remove) Token: 0x06004043 RID: 16451 RVA: 0x0006ECD4 File Offset: 0x0006CED4
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdEyes, AxieBirdPart.Eyes>> OnF0Update;

			// Token: 0x06004044 RID: 16452 RVA: 0x0006ED07 File Offset: 0x0006CF07
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06004045 RID: 16453 RVA: 0x0006ED07 File Offset: 0x0006CF07
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06004046 RID: 16454 RVA: 0x0006ED0F File Offset: 0x0006CF0F
			internal static AxieBirdPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Eyes eyes = new AxieBirdPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x06004047 RID: 16455 RVA: 0x0006ED20 File Offset: 0x0006CF20
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004048 RID: 16456 RVA: 0x0006ED40 File Offset: 0x0006CF40
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004049 RID: 16457 RVA: 0x0006ED4D File Offset: 0x0006CF4D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdEyes>(0U, AxieBirdEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600404A RID: 16458 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600404B RID: 16459 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600404C RID: 16460 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600404D RID: 16461 RVA: 0x0006ED88 File Offset: 0x0006CF88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200050F RID: 1295
		public sealed class Ears : IState
		{
			// Token: 0x17000CEB RID: 3307
			// (get) Token: 0x0600404E RID: 16462 RVA: 0x0006EDB1 File Offset: 0x0006CFB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CEC RID: 3308
			// (get) Token: 0x0600404F RID: 16463 RVA: 0x0006EDB9 File Offset: 0x0006CFB9
			// (set) Token: 0x06004050 RID: 16464 RVA: 0x0006EDC1 File Offset: 0x0006CFC1
			public AxieBirdEars F0 { get; set; }

			// Token: 0x06004051 RID: 16465 RVA: 0x0006EDCA File Offset: 0x0006CFCA
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdEars(this.Path.GetNested(0U));
			}

			// Token: 0x14000270 RID: 624
			// (add) Token: 0x06004052 RID: 16466 RVA: 0x0006EDFC File Offset: 0x0006CFFC
			// (remove) Token: 0x06004053 RID: 16467 RVA: 0x0006EE30 File Offset: 0x0006D030
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdEars, AxieBirdPart.Ears>> OnF0Update;

			// Token: 0x06004054 RID: 16468 RVA: 0x0006EE63 File Offset: 0x0006D063
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004055 RID: 16469 RVA: 0x0006EE63 File Offset: 0x0006D063
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Ears.OnF0Update = null;
			}

			// Token: 0x06004056 RID: 16470 RVA: 0x0006EE6B File Offset: 0x0006D06B
			internal static AxieBirdPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Ears ears = new AxieBirdPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06004057 RID: 16471 RVA: 0x0006EE7C File Offset: 0x0006D07C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004058 RID: 16472 RVA: 0x0006EE9C File Offset: 0x0006D09C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004059 RID: 16473 RVA: 0x0006EEA9 File Offset: 0x0006D0A9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdEars>(0U, AxieBirdEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600405A RID: 16474 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600405B RID: 16475 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600405C RID: 16476 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600405D RID: 16477 RVA: 0x0006EEE4 File Offset: 0x0006D0E4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000510 RID: 1296
		public sealed class Mouth : IState
		{
			// Token: 0x17000CED RID: 3309
			// (get) Token: 0x0600405E RID: 16478 RVA: 0x0006EF0D File Offset: 0x0006D10D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CEE RID: 3310
			// (get) Token: 0x0600405F RID: 16479 RVA: 0x0006EF15 File Offset: 0x0006D115
			// (set) Token: 0x06004060 RID: 16480 RVA: 0x0006EF1D File Offset: 0x0006D11D
			public AxieBirdMouth F0 { get; set; }

			// Token: 0x06004061 RID: 16481 RVA: 0x0006EF26 File Offset: 0x0006D126
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdMouth(this.Path.GetNested(0U));
			}

			// Token: 0x14000271 RID: 625
			// (add) Token: 0x06004062 RID: 16482 RVA: 0x0006EF58 File Offset: 0x0006D158
			// (remove) Token: 0x06004063 RID: 16483 RVA: 0x0006EF8C File Offset: 0x0006D18C
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdMouth, AxieBirdPart.Mouth>> OnF0Update;

			// Token: 0x06004064 RID: 16484 RVA: 0x0006EFBF File Offset: 0x0006D1BF
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004065 RID: 16485 RVA: 0x0006EFBF File Offset: 0x0006D1BF
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06004066 RID: 16486 RVA: 0x0006EFC7 File Offset: 0x0006D1C7
			internal static AxieBirdPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Mouth mouth = new AxieBirdPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06004067 RID: 16487 RVA: 0x0006EFD8 File Offset: 0x0006D1D8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004068 RID: 16488 RVA: 0x0006EFF8 File Offset: 0x0006D1F8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004069 RID: 16489 RVA: 0x0006F005 File Offset: 0x0006D205
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdMouth>(0U, AxieBirdMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600406A RID: 16490 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600406B RID: 16491 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600406C RID: 16492 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600406D RID: 16493 RVA: 0x0006F040 File Offset: 0x0006D240
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000511 RID: 1297
		public sealed class Horn : IState
		{
			// Token: 0x17000CEF RID: 3311
			// (get) Token: 0x0600406E RID: 16494 RVA: 0x0006F069 File Offset: 0x0006D269
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CF0 RID: 3312
			// (get) Token: 0x0600406F RID: 16495 RVA: 0x0006F071 File Offset: 0x0006D271
			// (set) Token: 0x06004070 RID: 16496 RVA: 0x0006F079 File Offset: 0x0006D279
			public AxieBirdHorn F0 { get; set; }

			// Token: 0x06004071 RID: 16497 RVA: 0x0006F082 File Offset: 0x0006D282
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdHorn(this.Path.GetNested(0U));
			}

			// Token: 0x14000272 RID: 626
			// (add) Token: 0x06004072 RID: 16498 RVA: 0x0006F0B4 File Offset: 0x0006D2B4
			// (remove) Token: 0x06004073 RID: 16499 RVA: 0x0006F0E8 File Offset: 0x0006D2E8
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdHorn, AxieBirdPart.Horn>> OnF0Update;

			// Token: 0x06004074 RID: 16500 RVA: 0x0006F11B File Offset: 0x0006D31B
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004075 RID: 16501 RVA: 0x0006F11B File Offset: 0x0006D31B
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Horn.OnF0Update = null;
			}

			// Token: 0x06004076 RID: 16502 RVA: 0x0006F123 File Offset: 0x0006D323
			internal static AxieBirdPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Horn horn = new AxieBirdPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06004077 RID: 16503 RVA: 0x0006F134 File Offset: 0x0006D334
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004078 RID: 16504 RVA: 0x0006F154 File Offset: 0x0006D354
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004079 RID: 16505 RVA: 0x0006F161 File Offset: 0x0006D361
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdHorn>(0U, AxieBirdHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600407A RID: 16506 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600407B RID: 16507 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600407C RID: 16508 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600407D RID: 16509 RVA: 0x0006F19C File Offset: 0x0006D39C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000512 RID: 1298
		public sealed class Back : IState
		{
			// Token: 0x17000CF1 RID: 3313
			// (get) Token: 0x0600407E RID: 16510 RVA: 0x0006F1C5 File Offset: 0x0006D3C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CF2 RID: 3314
			// (get) Token: 0x0600407F RID: 16511 RVA: 0x0006F1CD File Offset: 0x0006D3CD
			// (set) Token: 0x06004080 RID: 16512 RVA: 0x0006F1D5 File Offset: 0x0006D3D5
			public AxieBirdBack F0 { get; set; }

			// Token: 0x06004081 RID: 16513 RVA: 0x0006F1DE File Offset: 0x0006D3DE
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdBack(this.Path.GetNested(0U));
			}

			// Token: 0x14000273 RID: 627
			// (add) Token: 0x06004082 RID: 16514 RVA: 0x0006F210 File Offset: 0x0006D410
			// (remove) Token: 0x06004083 RID: 16515 RVA: 0x0006F244 File Offset: 0x0006D444
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdBack, AxieBirdPart.Back>> OnF0Update;

			// Token: 0x06004084 RID: 16516 RVA: 0x0006F277 File Offset: 0x0006D477
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Back.OnF0Update = null;
			}

			// Token: 0x06004085 RID: 16517 RVA: 0x0006F277 File Offset: 0x0006D477
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Back.OnF0Update = null;
			}

			// Token: 0x06004086 RID: 16518 RVA: 0x0006F27F File Offset: 0x0006D47F
			internal static AxieBirdPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Back back = new AxieBirdPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06004087 RID: 16519 RVA: 0x0006F290 File Offset: 0x0006D490
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004088 RID: 16520 RVA: 0x0006F2B0 File Offset: 0x0006D4B0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004089 RID: 16521 RVA: 0x0006F2BD File Offset: 0x0006D4BD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdBack>(0U, AxieBirdBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600408A RID: 16522 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600408B RID: 16523 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600408C RID: 16524 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600408D RID: 16525 RVA: 0x0006F2F8 File Offset: 0x0006D4F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Back> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000513 RID: 1299
		public sealed class Tail : IState
		{
			// Token: 0x17000CF3 RID: 3315
			// (get) Token: 0x0600408E RID: 16526 RVA: 0x0006F321 File Offset: 0x0006D521
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000CF4 RID: 3316
			// (get) Token: 0x0600408F RID: 16527 RVA: 0x0006F329 File Offset: 0x0006D529
			// (set) Token: 0x06004090 RID: 16528 RVA: 0x0006F331 File Offset: 0x0006D531
			public AxieBirdTail F0 { get; set; }

			// Token: 0x06004091 RID: 16529 RVA: 0x0006F33A File Offset: 0x0006D53A
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBirdTail(this.Path.GetNested(0U));
			}

			// Token: 0x14000274 RID: 628
			// (add) Token: 0x06004092 RID: 16530 RVA: 0x0006F36C File Offset: 0x0006D56C
			// (remove) Token: 0x06004093 RID: 16531 RVA: 0x0006F3A0 File Offset: 0x0006D5A0
			public static event EventHandler<FieldUpdateEventArgs<AxieBirdTail, AxieBirdPart.Tail>> OnF0Update;

			// Token: 0x06004094 RID: 16532 RVA: 0x0006F3D3 File Offset: 0x0006D5D3
			public static void ClearF0UpdateHandlers()
			{
				AxieBirdPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004095 RID: 16533 RVA: 0x0006F3D3 File Offset: 0x0006D5D3
			public static void ClearUpdateHandlers()
			{
				AxieBirdPart.Tail.OnF0Update = null;
			}

			// Token: 0x06004096 RID: 16534 RVA: 0x0006F3DB File Offset: 0x0006D5DB
			internal static AxieBirdPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieBirdPart.Tail tail = new AxieBirdPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06004097 RID: 16535 RVA: 0x0006F3EC File Offset: 0x0006D5EC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004098 RID: 16536 RVA: 0x0006F40C File Offset: 0x0006D60C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004099 RID: 16537 RVA: 0x0006F419 File Offset: 0x0006D619
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBirdTail>(0U, AxieBirdTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBirdPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x0600409A RID: 16538 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600409B RID: 16539 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600409C RID: 16540 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600409D RID: 16541 RVA: 0x0006F454 File Offset: 0x0006D654
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieBirdPart.Tail>(tag, newValue, oldValue, this);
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
