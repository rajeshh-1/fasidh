using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020004CF RID: 1231
	public sealed class AxieBeastPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x0006A521 File Offset: 0x00068721
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06003CA0 RID: 15520 RVA: 0x0006A529 File Offset: 0x00068729
		// (set) Token: 0x06003CA1 RID: 15521 RVA: 0x0006A531 File Offset: 0x00068731
		public uint Tag { get; set; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06003CA2 RID: 15522 RVA: 0x0006A53A File Offset: 0x0006873A
		// (set) Token: 0x06003CA3 RID: 15523 RVA: 0x0006A542 File Offset: 0x00068742
		public IState Variant { get; set; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x0006A54B File Offset: 0x0006874B
		[JsonIgnore]
		public AxieBeastPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Eyes;
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x0006A558 File Offset: 0x00068758
		[JsonIgnore]
		public AxieBeastPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Ears;
			}
		}

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x0006A565 File Offset: 0x00068765
		[JsonIgnore]
		public AxieBeastPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Mouth;
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x0006A572 File Offset: 0x00068772
		[JsonIgnore]
		public AxieBeastPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Horn;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x0006A57F File Offset: 0x0006877F
		[JsonIgnore]
		public AxieBeastPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Back;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x0006A58C File Offset: 0x0006878C
		[JsonIgnore]
		public AxieBeastPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieBeastPart.Tail;
			}
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x0006A599 File Offset: 0x00068799
		public AxieBeastPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x0006A5A4 File Offset: 0x000687A4
		public AxieBeastPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBeastPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBeastPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBeastPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieBeastPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x0006A698 File Offset: 0x00068898
		public static AxieBeastPart NewEyes(Path path = null)
		{
			return new AxieBeastPart(path, 0U);
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x0006A6A1 File Offset: 0x000688A1
		public static AxieBeastPart NewEars(Path path = null)
		{
			return new AxieBeastPart(path, 1U);
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x0006A6AA File Offset: 0x000688AA
		public static AxieBeastPart NewMouth(Path path = null)
		{
			return new AxieBeastPart(path, 2U);
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x0006A6B3 File Offset: 0x000688B3
		public static AxieBeastPart NewHorn(Path path = null)
		{
			return new AxieBeastPart(path, 3U);
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x0006A6BC File Offset: 0x000688BC
		public static AxieBeastPart NewBack(Path path = null)
		{
			return new AxieBeastPart(path, 4U);
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x0006A6C5 File Offset: 0x000688C5
		public static AxieBeastPart NewTail(Path path = null)
		{
			return new AxieBeastPart(path, 5U);
		}

		// Token: 0x14000261 RID: 609
		// (add) Token: 0x06003CB2 RID: 15538 RVA: 0x0006A6D0 File Offset: 0x000688D0
		// (remove) Token: 0x06003CB3 RID: 15539 RVA: 0x0006A704 File Offset: 0x00068904
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastPart>> OnUpdate;

		// Token: 0x06003CB4 RID: 15540 RVA: 0x0006A737 File Offset: 0x00068937
		public static void ClearUpdateHandlers()
		{
			AxieBeastPart.OnUpdate = null;
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x0006A73F File Offset: 0x0006893F
		public static AxieBeastPart Deserialize(IReader reader, Path path = null)
		{
			AxieBeastPart axieBeastPart = new AxieBeastPart(path);
			axieBeastPart.Replace(reader, false);
			return axieBeastPart;
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x0006A750 File Offset: 0x00068950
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

		// Token: 0x06003CB7 RID: 15543 RVA: 0x0006A7B0 File Offset: 0x000689B0
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x0006A7C4 File Offset: 0x000689C4
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBeastPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBeastPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x0006A8A4 File Offset: 0x00068AA4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastPart> e = new VariantUpdateEventArgs<AxieBeastPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastPart>> onUpdate = AxieBeastPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x0006A8EC File Offset: 0x00068AEC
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

		// Token: 0x06003CBF RID: 15551 RVA: 0x0006A954 File Offset: 0x00068B54
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBeastPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieBeastPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieBeastPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieBeastPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieBeastPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieBeastPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x0006AA1C File Offset: 0x00068C1C
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBeastPart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxieBeastPart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxieBeastPart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxieBeastPart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxieBeastPart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxieBeastPart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x040012F8 RID: 4856
		public const uint EyesTag = 0U;

		// Token: 0x040012F9 RID: 4857
		public const uint EarsTag = 1U;

		// Token: 0x040012FA RID: 4858
		public const uint MouthTag = 2U;

		// Token: 0x040012FB RID: 4859
		public const uint HornTag = 3U;

		// Token: 0x040012FC RID: 4860
		public const uint BackTag = 4U;

		// Token: 0x040012FD RID: 4861
		public const uint TailTag = 5U;

		// Token: 0x020004D0 RID: 1232
		public sealed class Eyes : IState
		{
			// Token: 0x17000C60 RID: 3168
			// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x0006AB18 File Offset: 0x00068D18
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C61 RID: 3169
			// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x0006AB20 File Offset: 0x00068D20
			// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x0006AB28 File Offset: 0x00068D28
			public AxieBeastEyes F0 { get; set; }

			// Token: 0x06003CC4 RID: 15556 RVA: 0x0006AB31 File Offset: 0x00068D31
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastEyes(this.Path.GetNested(0U));
			}

			// Token: 0x14000262 RID: 610
			// (add) Token: 0x06003CC5 RID: 15557 RVA: 0x0006AB60 File Offset: 0x00068D60
			// (remove) Token: 0x06003CC6 RID: 15558 RVA: 0x0006AB94 File Offset: 0x00068D94
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastEyes, AxieBeastPart.Eyes>> OnF0Update;

			// Token: 0x06003CC7 RID: 15559 RVA: 0x0006ABC7 File Offset: 0x00068DC7
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06003CC8 RID: 15560 RVA: 0x0006ABC7 File Offset: 0x00068DC7
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Eyes.OnF0Update = null;
			}

			// Token: 0x06003CC9 RID: 15561 RVA: 0x0006ABCF File Offset: 0x00068DCF
			internal static AxieBeastPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Eyes eyes = new AxieBeastPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x06003CCA RID: 15562 RVA: 0x0006ABE0 File Offset: 0x00068DE0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003CCB RID: 15563 RVA: 0x0006AC00 File Offset: 0x00068E00
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003CCC RID: 15564 RVA: 0x0006AC0D File Offset: 0x00068E0D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastEyes>(0U, AxieBeastEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003CCD RID: 15565 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CCE RID: 15566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CCF RID: 15567 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CD0 RID: 15568 RVA: 0x0006AC48 File Offset: 0x00068E48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D1 RID: 1233
		public sealed class Ears : IState
		{
			// Token: 0x17000C62 RID: 3170
			// (get) Token: 0x06003CD1 RID: 15569 RVA: 0x0006AC71 File Offset: 0x00068E71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C63 RID: 3171
			// (get) Token: 0x06003CD2 RID: 15570 RVA: 0x0006AC79 File Offset: 0x00068E79
			// (set) Token: 0x06003CD3 RID: 15571 RVA: 0x0006AC81 File Offset: 0x00068E81
			public AxieBeastEars F0 { get; set; }

			// Token: 0x06003CD4 RID: 15572 RVA: 0x0006AC8A File Offset: 0x00068E8A
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastEars(this.Path.GetNested(0U));
			}

			// Token: 0x14000263 RID: 611
			// (add) Token: 0x06003CD5 RID: 15573 RVA: 0x0006ACBC File Offset: 0x00068EBC
			// (remove) Token: 0x06003CD6 RID: 15574 RVA: 0x0006ACF0 File Offset: 0x00068EF0
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastEars, AxieBeastPart.Ears>> OnF0Update;

			// Token: 0x06003CD7 RID: 15575 RVA: 0x0006AD23 File Offset: 0x00068F23
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Ears.OnF0Update = null;
			}

			// Token: 0x06003CD8 RID: 15576 RVA: 0x0006AD23 File Offset: 0x00068F23
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Ears.OnF0Update = null;
			}

			// Token: 0x06003CD9 RID: 15577 RVA: 0x0006AD2B File Offset: 0x00068F2B
			internal static AxieBeastPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Ears ears = new AxieBeastPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x06003CDA RID: 15578 RVA: 0x0006AD3C File Offset: 0x00068F3C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003CDB RID: 15579 RVA: 0x0006AD5C File Offset: 0x00068F5C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003CDC RID: 15580 RVA: 0x0006AD69 File Offset: 0x00068F69
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastEars>(0U, AxieBeastEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003CDD RID: 15581 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CDE RID: 15582 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CDF RID: 15583 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CE0 RID: 15584 RVA: 0x0006ADA4 File Offset: 0x00068FA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D2 RID: 1234
		public sealed class Mouth : IState
		{
			// Token: 0x17000C64 RID: 3172
			// (get) Token: 0x06003CE1 RID: 15585 RVA: 0x0006ADCD File Offset: 0x00068FCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C65 RID: 3173
			// (get) Token: 0x06003CE2 RID: 15586 RVA: 0x0006ADD5 File Offset: 0x00068FD5
			// (set) Token: 0x06003CE3 RID: 15587 RVA: 0x0006ADDD File Offset: 0x00068FDD
			public AxieBeastMouth F0 { get; set; }

			// Token: 0x06003CE4 RID: 15588 RVA: 0x0006ADE6 File Offset: 0x00068FE6
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastMouth(this.Path.GetNested(0U));
			}

			// Token: 0x14000264 RID: 612
			// (add) Token: 0x06003CE5 RID: 15589 RVA: 0x0006AE18 File Offset: 0x00069018
			// (remove) Token: 0x06003CE6 RID: 15590 RVA: 0x0006AE4C File Offset: 0x0006904C
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastMouth, AxieBeastPart.Mouth>> OnF0Update;

			// Token: 0x06003CE7 RID: 15591 RVA: 0x0006AE7F File Offset: 0x0006907F
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06003CE8 RID: 15592 RVA: 0x0006AE7F File Offset: 0x0006907F
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Mouth.OnF0Update = null;
			}

			// Token: 0x06003CE9 RID: 15593 RVA: 0x0006AE87 File Offset: 0x00069087
			internal static AxieBeastPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Mouth mouth = new AxieBeastPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x06003CEA RID: 15594 RVA: 0x0006AE98 File Offset: 0x00069098
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003CEB RID: 15595 RVA: 0x0006AEB8 File Offset: 0x000690B8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003CEC RID: 15596 RVA: 0x0006AEC5 File Offset: 0x000690C5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastMouth>(0U, AxieBeastMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003CED RID: 15597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CEE RID: 15598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CEF RID: 15599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CF0 RID: 15600 RVA: 0x0006AF00 File Offset: 0x00069100
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D3 RID: 1235
		public sealed class Horn : IState
		{
			// Token: 0x17000C66 RID: 3174
			// (get) Token: 0x06003CF1 RID: 15601 RVA: 0x0006AF29 File Offset: 0x00069129
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C67 RID: 3175
			// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x0006AF31 File Offset: 0x00069131
			// (set) Token: 0x06003CF3 RID: 15603 RVA: 0x0006AF39 File Offset: 0x00069139
			public AxieBeastHorn F0 { get; set; }

			// Token: 0x06003CF4 RID: 15604 RVA: 0x0006AF42 File Offset: 0x00069142
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastHorn(this.Path.GetNested(0U));
			}

			// Token: 0x14000265 RID: 613
			// (add) Token: 0x06003CF5 RID: 15605 RVA: 0x0006AF74 File Offset: 0x00069174
			// (remove) Token: 0x06003CF6 RID: 15606 RVA: 0x0006AFA8 File Offset: 0x000691A8
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastHorn, AxieBeastPart.Horn>> OnF0Update;

			// Token: 0x06003CF7 RID: 15607 RVA: 0x0006AFDB File Offset: 0x000691DB
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Horn.OnF0Update = null;
			}

			// Token: 0x06003CF8 RID: 15608 RVA: 0x0006AFDB File Offset: 0x000691DB
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Horn.OnF0Update = null;
			}

			// Token: 0x06003CF9 RID: 15609 RVA: 0x0006AFE3 File Offset: 0x000691E3
			internal static AxieBeastPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Horn horn = new AxieBeastPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06003CFA RID: 15610 RVA: 0x0006AFF4 File Offset: 0x000691F4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003CFB RID: 15611 RVA: 0x0006B014 File Offset: 0x00069214
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003CFC RID: 15612 RVA: 0x0006B021 File Offset: 0x00069221
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastHorn>(0U, AxieBeastHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003CFD RID: 15613 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CFE RID: 15614 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003CFF RID: 15615 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D00 RID: 15616 RVA: 0x0006B05C File Offset: 0x0006925C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D4 RID: 1236
		public sealed class Back : IState
		{
			// Token: 0x17000C68 RID: 3176
			// (get) Token: 0x06003D01 RID: 15617 RVA: 0x0006B085 File Offset: 0x00069285
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C69 RID: 3177
			// (get) Token: 0x06003D02 RID: 15618 RVA: 0x0006B08D File Offset: 0x0006928D
			// (set) Token: 0x06003D03 RID: 15619 RVA: 0x0006B095 File Offset: 0x00069295
			public AxieBeastBack F0 { get; set; }

			// Token: 0x06003D04 RID: 15620 RVA: 0x0006B09E File Offset: 0x0006929E
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastBack(this.Path.GetNested(0U));
			}

			// Token: 0x14000266 RID: 614
			// (add) Token: 0x06003D05 RID: 15621 RVA: 0x0006B0D0 File Offset: 0x000692D0
			// (remove) Token: 0x06003D06 RID: 15622 RVA: 0x0006B104 File Offset: 0x00069304
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastBack, AxieBeastPart.Back>> OnF0Update;

			// Token: 0x06003D07 RID: 15623 RVA: 0x0006B137 File Offset: 0x00069337
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Back.OnF0Update = null;
			}

			// Token: 0x06003D08 RID: 15624 RVA: 0x0006B137 File Offset: 0x00069337
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Back.OnF0Update = null;
			}

			// Token: 0x06003D09 RID: 15625 RVA: 0x0006B13F File Offset: 0x0006933F
			internal static AxieBeastPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Back back = new AxieBeastPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06003D0A RID: 15626 RVA: 0x0006B150 File Offset: 0x00069350
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003D0B RID: 15627 RVA: 0x0006B170 File Offset: 0x00069370
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003D0C RID: 15628 RVA: 0x0006B17D File Offset: 0x0006937D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastBack>(0U, AxieBeastBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003D0D RID: 15629 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D0E RID: 15630 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D0F RID: 15631 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D10 RID: 15632 RVA: 0x0006B1B8 File Offset: 0x000693B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Back> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020004D5 RID: 1237
		public sealed class Tail : IState
		{
			// Token: 0x17000C6A RID: 3178
			// (get) Token: 0x06003D11 RID: 15633 RVA: 0x0006B1E1 File Offset: 0x000693E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000C6B RID: 3179
			// (get) Token: 0x06003D12 RID: 15634 RVA: 0x0006B1E9 File Offset: 0x000693E9
			// (set) Token: 0x06003D13 RID: 15635 RVA: 0x0006B1F1 File Offset: 0x000693F1
			public AxieBeastTail F0 { get; set; }

			// Token: 0x06003D14 RID: 15636 RVA: 0x0006B1FA File Offset: 0x000693FA
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBeastTail(this.Path.GetNested(0U));
			}

			// Token: 0x14000267 RID: 615
			// (add) Token: 0x06003D15 RID: 15637 RVA: 0x0006B22C File Offset: 0x0006942C
			// (remove) Token: 0x06003D16 RID: 15638 RVA: 0x0006B260 File Offset: 0x00069460
			public static event EventHandler<FieldUpdateEventArgs<AxieBeastTail, AxieBeastPart.Tail>> OnF0Update;

			// Token: 0x06003D17 RID: 15639 RVA: 0x0006B293 File Offset: 0x00069493
			public static void ClearF0UpdateHandlers()
			{
				AxieBeastPart.Tail.OnF0Update = null;
			}

			// Token: 0x06003D18 RID: 15640 RVA: 0x0006B293 File Offset: 0x00069493
			public static void ClearUpdateHandlers()
			{
				AxieBeastPart.Tail.OnF0Update = null;
			}

			// Token: 0x06003D19 RID: 15641 RVA: 0x0006B29B File Offset: 0x0006949B
			internal static AxieBeastPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieBeastPart.Tail tail = new AxieBeastPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06003D1A RID: 15642 RVA: 0x0006B2AC File Offset: 0x000694AC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003D1B RID: 15643 RVA: 0x0006B2CC File Offset: 0x000694CC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003D1C RID: 15644 RVA: 0x0006B2D9 File Offset: 0x000694D9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBeastTail>(0U, AxieBeastTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBeastPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003D1D RID: 15645 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D1E RID: 15646 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D1F RID: 15647 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003D20 RID: 15648 RVA: 0x0006B314 File Offset: 0x00069514
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieBeastPart.Tail>(tag, newValue, oldValue, this);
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
