using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000485 RID: 1157
	public sealed class AxieAquaticPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06003886 RID: 14470 RVA: 0x00065A55 File Offset: 0x00063C55
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06003887 RID: 14471 RVA: 0x00065A5D File Offset: 0x00063C5D
		// (set) Token: 0x06003888 RID: 14472 RVA: 0x00065A65 File Offset: 0x00063C65
		public uint Tag { get; set; }

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06003889 RID: 14473 RVA: 0x00065A6E File Offset: 0x00063C6E
		// (set) Token: 0x0600388A RID: 14474 RVA: 0x00065A76 File Offset: 0x00063C76
		public IState Variant { get; set; }

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x00065A7F File Offset: 0x00063C7F
		[JsonIgnore]
		public AxieAquaticPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Eyes;
			}
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x00065A8C File Offset: 0x00063C8C
		[JsonIgnore]
		public AxieAquaticPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Ears;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x00065A99 File Offset: 0x00063C99
		[JsonIgnore]
		public AxieAquaticPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Mouth;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x00065AA6 File Offset: 0x00063CA6
		[JsonIgnore]
		public AxieAquaticPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Horn;
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x0600388F RID: 14479 RVA: 0x00065AB3 File Offset: 0x00063CB3
		[JsonIgnore]
		public AxieAquaticPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Back;
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x00065AC0 File Offset: 0x00063CC0
		[JsonIgnore]
		public AxieAquaticPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieAquaticPart.Tail;
			}
		}

		// Token: 0x06003891 RID: 14481 RVA: 0x00065ACD File Offset: 0x00063CCD
		public AxieAquaticPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003892 RID: 14482 RVA: 0x00065AD8 File Offset: 0x00063CD8
		public AxieAquaticPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieAquaticPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieAquaticPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieAquaticPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieAquaticPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieAquaticPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieAquaticPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieAquaticPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x00065BCC File Offset: 0x00063DCC
		public static AxieAquaticPart NewEyes(Path path = null)
		{
			return new AxieAquaticPart(path, 0U);
		}

		// Token: 0x06003894 RID: 14484 RVA: 0x00065BD5 File Offset: 0x00063DD5
		public static AxieAquaticPart NewEars(Path path = null)
		{
			return new AxieAquaticPart(path, 1U);
		}

		// Token: 0x06003895 RID: 14485 RVA: 0x00065BDE File Offset: 0x00063DDE
		public static AxieAquaticPart NewMouth(Path path = null)
		{
			return new AxieAquaticPart(path, 2U);
		}

		// Token: 0x06003896 RID: 14486 RVA: 0x00065BE7 File Offset: 0x00063DE7
		public static AxieAquaticPart NewHorn(Path path = null)
		{
			return new AxieAquaticPart(path, 3U);
		}

		// Token: 0x06003897 RID: 14487 RVA: 0x00065BF0 File Offset: 0x00063DF0
		public static AxieAquaticPart NewBack(Path path = null)
		{
			return new AxieAquaticPart(path, 4U);
		}

		// Token: 0x06003898 RID: 14488 RVA: 0x00065BF9 File Offset: 0x00063DF9
		public static AxieAquaticPart NewTail(Path path = null)
		{
			return new AxieAquaticPart(path, 5U);
		}

		// Token: 0x14000254 RID: 596
		// (add) Token: 0x06003899 RID: 14489 RVA: 0x00065C04 File Offset: 0x00063E04
		// (remove) Token: 0x0600389A RID: 14490 RVA: 0x00065C38 File Offset: 0x00063E38
		public static event EventHandler<VariantUpdateEventArgs<AxieAquaticPart>> OnUpdate;

		// Token: 0x0600389B RID: 14491 RVA: 0x00065C6B File Offset: 0x00063E6B
		public static void ClearUpdateHandlers()
		{
			AxieAquaticPart.OnUpdate = null;
		}

		// Token: 0x0600389C RID: 14492 RVA: 0x00065C73 File Offset: 0x00063E73
		public static AxieAquaticPart Deserialize(IReader reader, Path path = null)
		{
			AxieAquaticPart axieAquaticPart = new AxieAquaticPart(path);
			axieAquaticPart.Replace(reader, false);
			return axieAquaticPart;
		}

		// Token: 0x0600389D RID: 14493 RVA: 0x00065C84 File Offset: 0x00063E84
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

		// Token: 0x0600389E RID: 14494 RVA: 0x00065CE4 File Offset: 0x00063EE4
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600389F RID: 14495 RVA: 0x00065CF8 File Offset: 0x00063EF8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieAquaticPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieAquaticPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieAquaticPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieAquaticPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieAquaticPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieAquaticPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060038A0 RID: 14496 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060038A1 RID: 14497 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060038A2 RID: 14498 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060038A3 RID: 14499 RVA: 0x00065DD8 File Offset: 0x00063FD8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieAquaticPart> e = new VariantUpdateEventArgs<AxieAquaticPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieAquaticPart>> onUpdate = AxieAquaticPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x00063635 File Offset: 0x00061835
		public CharacterClass PartClass()
		{
			return CharacterClass.NewAquatic(null);
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00065E20 File Offset: 0x00064020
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

		// Token: 0x060038A6 RID: 14502 RVA: 0x00065E88 File Offset: 0x00064088
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieAquaticPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieAquaticPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieAquaticPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieAquaticPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieAquaticPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieAquaticPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x060038A7 RID: 14503 RVA: 0x00065F50 File Offset: 0x00064150
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieAquaticPart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxieAquaticPart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxieAquaticPart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxieAquaticPart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxieAquaticPart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxieAquaticPart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x0400124A RID: 4682
		public const uint EyesTag = 0U;

		// Token: 0x0400124B RID: 4683
		public const uint EarsTag = 1U;

		// Token: 0x0400124C RID: 4684
		public const uint MouthTag = 2U;

		// Token: 0x0400124D RID: 4685
		public const uint HornTag = 3U;

		// Token: 0x0400124E RID: 4686
		public const uint BackTag = 4U;

		// Token: 0x0400124F RID: 4687
		public const uint TailTag = 5U;

		// Token: 0x02000486 RID: 1158
		public sealed class Eyes : IState
		{
			// Token: 0x17000BBF RID: 3007
			// (get) Token: 0x060038A8 RID: 14504 RVA: 0x0006604C File Offset: 0x0006424C
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BC0 RID: 3008
			// (get) Token: 0x060038A9 RID: 14505 RVA: 0x00066054 File Offset: 0x00064254
			// (set) Token: 0x060038AA RID: 14506 RVA: 0x0006605C File Offset: 0x0006425C
			public AxieAquaticEyes F0 { get; set; }

			// Token: 0x060038AB RID: 14507 RVA: 0x00066065 File Offset: 0x00064265
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticEyes(this.Path.GetNested(0U));
			}

			// Token: 0x14000255 RID: 597
			// (add) Token: 0x060038AC RID: 14508 RVA: 0x00066094 File Offset: 0x00064294
			// (remove) Token: 0x060038AD RID: 14509 RVA: 0x000660C8 File Offset: 0x000642C8
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticEyes, AxieAquaticPart.Eyes>> OnF0Update;

			// Token: 0x060038AE RID: 14510 RVA: 0x000660FB File Offset: 0x000642FB
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060038AF RID: 14511 RVA: 0x000660FB File Offset: 0x000642FB
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060038B0 RID: 14512 RVA: 0x00066103 File Offset: 0x00064303
			internal static AxieAquaticPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Eyes eyes = new AxieAquaticPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x060038B1 RID: 14513 RVA: 0x00066114 File Offset: 0x00064314
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060038B2 RID: 14514 RVA: 0x00066134 File Offset: 0x00064334
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060038B3 RID: 14515 RVA: 0x00066141 File Offset: 0x00064341
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticEyes>(0U, AxieAquaticEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060038B4 RID: 14516 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038B5 RID: 14517 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038B6 RID: 14518 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038B7 RID: 14519 RVA: 0x0006617C File Offset: 0x0006437C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000487 RID: 1159
		public sealed class Ears : IState
		{
			// Token: 0x17000BC1 RID: 3009
			// (get) Token: 0x060038B8 RID: 14520 RVA: 0x000661A5 File Offset: 0x000643A5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BC2 RID: 3010
			// (get) Token: 0x060038B9 RID: 14521 RVA: 0x000661AD File Offset: 0x000643AD
			// (set) Token: 0x060038BA RID: 14522 RVA: 0x000661B5 File Offset: 0x000643B5
			public AxieAquaticEars F0 { get; set; }

			// Token: 0x060038BB RID: 14523 RVA: 0x000661BE File Offset: 0x000643BE
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticEars(this.Path.GetNested(0U));
			}

			// Token: 0x14000256 RID: 598
			// (add) Token: 0x060038BC RID: 14524 RVA: 0x000661F0 File Offset: 0x000643F0
			// (remove) Token: 0x060038BD RID: 14525 RVA: 0x00066224 File Offset: 0x00064424
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticEars, AxieAquaticPart.Ears>> OnF0Update;

			// Token: 0x060038BE RID: 14526 RVA: 0x00066257 File Offset: 0x00064457
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Ears.OnF0Update = null;
			}

			// Token: 0x060038BF RID: 14527 RVA: 0x00066257 File Offset: 0x00064457
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Ears.OnF0Update = null;
			}

			// Token: 0x060038C0 RID: 14528 RVA: 0x0006625F File Offset: 0x0006445F
			internal static AxieAquaticPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Ears ears = new AxieAquaticPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x060038C1 RID: 14529 RVA: 0x00066270 File Offset: 0x00064470
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060038C2 RID: 14530 RVA: 0x00066290 File Offset: 0x00064490
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060038C3 RID: 14531 RVA: 0x0006629D File Offset: 0x0006449D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticEars>(0U, AxieAquaticEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060038C4 RID: 14532 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038C5 RID: 14533 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038C6 RID: 14534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038C7 RID: 14535 RVA: 0x000662D8 File Offset: 0x000644D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000488 RID: 1160
		public sealed class Mouth : IState
		{
			// Token: 0x17000BC3 RID: 3011
			// (get) Token: 0x060038C8 RID: 14536 RVA: 0x00066301 File Offset: 0x00064501
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BC4 RID: 3012
			// (get) Token: 0x060038C9 RID: 14537 RVA: 0x00066309 File Offset: 0x00064509
			// (set) Token: 0x060038CA RID: 14538 RVA: 0x00066311 File Offset: 0x00064511
			public AxieAquaticMouth F0 { get; set; }

			// Token: 0x060038CB RID: 14539 RVA: 0x0006631A File Offset: 0x0006451A
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticMouth(this.Path.GetNested(0U));
			}

			// Token: 0x14000257 RID: 599
			// (add) Token: 0x060038CC RID: 14540 RVA: 0x0006634C File Offset: 0x0006454C
			// (remove) Token: 0x060038CD RID: 14541 RVA: 0x00066380 File Offset: 0x00064580
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticMouth, AxieAquaticPart.Mouth>> OnF0Update;

			// Token: 0x060038CE RID: 14542 RVA: 0x000663B3 File Offset: 0x000645B3
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060038CF RID: 14543 RVA: 0x000663B3 File Offset: 0x000645B3
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060038D0 RID: 14544 RVA: 0x000663BB File Offset: 0x000645BB
			internal static AxieAquaticPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Mouth mouth = new AxieAquaticPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x060038D1 RID: 14545 RVA: 0x000663CC File Offset: 0x000645CC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060038D2 RID: 14546 RVA: 0x000663EC File Offset: 0x000645EC
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060038D3 RID: 14547 RVA: 0x000663F9 File Offset: 0x000645F9
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticMouth>(0U, AxieAquaticMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060038D4 RID: 14548 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038D5 RID: 14549 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038D6 RID: 14550 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038D7 RID: 14551 RVA: 0x00066434 File Offset: 0x00064634
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000489 RID: 1161
		public sealed class Horn : IState
		{
			// Token: 0x17000BC5 RID: 3013
			// (get) Token: 0x060038D8 RID: 14552 RVA: 0x0006645D File Offset: 0x0006465D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BC6 RID: 3014
			// (get) Token: 0x060038D9 RID: 14553 RVA: 0x00066465 File Offset: 0x00064665
			// (set) Token: 0x060038DA RID: 14554 RVA: 0x0006646D File Offset: 0x0006466D
			public AxieAquaticHorn F0 { get; set; }

			// Token: 0x060038DB RID: 14555 RVA: 0x00066476 File Offset: 0x00064676
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticHorn(this.Path.GetNested(0U));
			}

			// Token: 0x14000258 RID: 600
			// (add) Token: 0x060038DC RID: 14556 RVA: 0x000664A8 File Offset: 0x000646A8
			// (remove) Token: 0x060038DD RID: 14557 RVA: 0x000664DC File Offset: 0x000646DC
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticHorn, AxieAquaticPart.Horn>> OnF0Update;

			// Token: 0x060038DE RID: 14558 RVA: 0x0006650F File Offset: 0x0006470F
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Horn.OnF0Update = null;
			}

			// Token: 0x060038DF RID: 14559 RVA: 0x0006650F File Offset: 0x0006470F
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Horn.OnF0Update = null;
			}

			// Token: 0x060038E0 RID: 14560 RVA: 0x00066517 File Offset: 0x00064717
			internal static AxieAquaticPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Horn horn = new AxieAquaticPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x060038E1 RID: 14561 RVA: 0x00066528 File Offset: 0x00064728
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060038E2 RID: 14562 RVA: 0x00066548 File Offset: 0x00064748
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060038E3 RID: 14563 RVA: 0x00066555 File Offset: 0x00064755
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticHorn>(0U, AxieAquaticHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060038E4 RID: 14564 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038E5 RID: 14565 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038E6 RID: 14566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038E7 RID: 14567 RVA: 0x00066590 File Offset: 0x00064790
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200048A RID: 1162
		public sealed class Back : IState
		{
			// Token: 0x17000BC7 RID: 3015
			// (get) Token: 0x060038E8 RID: 14568 RVA: 0x000665B9 File Offset: 0x000647B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BC8 RID: 3016
			// (get) Token: 0x060038E9 RID: 14569 RVA: 0x000665C1 File Offset: 0x000647C1
			// (set) Token: 0x060038EA RID: 14570 RVA: 0x000665C9 File Offset: 0x000647C9
			public AxieAquaticBack F0 { get; set; }

			// Token: 0x060038EB RID: 14571 RVA: 0x000665D2 File Offset: 0x000647D2
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticBack(this.Path.GetNested(0U));
			}

			// Token: 0x14000259 RID: 601
			// (add) Token: 0x060038EC RID: 14572 RVA: 0x00066604 File Offset: 0x00064804
			// (remove) Token: 0x060038ED RID: 14573 RVA: 0x00066638 File Offset: 0x00064838
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticBack, AxieAquaticPart.Back>> OnF0Update;

			// Token: 0x060038EE RID: 14574 RVA: 0x0006666B File Offset: 0x0006486B
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Back.OnF0Update = null;
			}

			// Token: 0x060038EF RID: 14575 RVA: 0x0006666B File Offset: 0x0006486B
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Back.OnF0Update = null;
			}

			// Token: 0x060038F0 RID: 14576 RVA: 0x00066673 File Offset: 0x00064873
			internal static AxieAquaticPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Back back = new AxieAquaticPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x060038F1 RID: 14577 RVA: 0x00066684 File Offset: 0x00064884
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060038F2 RID: 14578 RVA: 0x000666A4 File Offset: 0x000648A4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060038F3 RID: 14579 RVA: 0x000666B1 File Offset: 0x000648B1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticBack>(0U, AxieAquaticBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060038F4 RID: 14580 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038F5 RID: 14581 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038F6 RID: 14582 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060038F7 RID: 14583 RVA: 0x000666EC File Offset: 0x000648EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Back> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200048B RID: 1163
		public sealed class Tail : IState
		{
			// Token: 0x17000BC9 RID: 3017
			// (get) Token: 0x060038F8 RID: 14584 RVA: 0x00066715 File Offset: 0x00064915
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000BCA RID: 3018
			// (get) Token: 0x060038F9 RID: 14585 RVA: 0x0006671D File Offset: 0x0006491D
			// (set) Token: 0x060038FA RID: 14586 RVA: 0x00066725 File Offset: 0x00064925
			public AxieAquaticTail F0 { get; set; }

			// Token: 0x060038FB RID: 14587 RVA: 0x0006672E File Offset: 0x0006492E
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieAquaticTail(this.Path.GetNested(0U));
			}

			// Token: 0x1400025A RID: 602
			// (add) Token: 0x060038FC RID: 14588 RVA: 0x00066760 File Offset: 0x00064960
			// (remove) Token: 0x060038FD RID: 14589 RVA: 0x00066794 File Offset: 0x00064994
			public static event EventHandler<FieldUpdateEventArgs<AxieAquaticTail, AxieAquaticPart.Tail>> OnF0Update;

			// Token: 0x060038FE RID: 14590 RVA: 0x000667C7 File Offset: 0x000649C7
			public static void ClearF0UpdateHandlers()
			{
				AxieAquaticPart.Tail.OnF0Update = null;
			}

			// Token: 0x060038FF RID: 14591 RVA: 0x000667C7 File Offset: 0x000649C7
			public static void ClearUpdateHandlers()
			{
				AxieAquaticPart.Tail.OnF0Update = null;
			}

			// Token: 0x06003900 RID: 14592 RVA: 0x000667CF File Offset: 0x000649CF
			internal static AxieAquaticPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieAquaticPart.Tail tail = new AxieAquaticPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06003901 RID: 14593 RVA: 0x000667E0 File Offset: 0x000649E0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003902 RID: 14594 RVA: 0x00066800 File Offset: 0x00064A00
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003903 RID: 14595 RVA: 0x0006680D File Offset: 0x00064A0D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieAquaticTail>(0U, AxieAquaticTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieAquaticPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003904 RID: 14596 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003905 RID: 14597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003906 RID: 14598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003907 RID: 14599 RVA: 0x00066848 File Offset: 0x00064A48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieAquaticPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieAquaticPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieAquaticPart.Tail>(tag, newValue, oldValue, this);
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
