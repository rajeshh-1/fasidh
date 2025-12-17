using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000549 RID: 1353
	public sealed class AxieBugPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x00072B89 File Offset: 0x00070D89
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06004393 RID: 17299 RVA: 0x00072B91 File Offset: 0x00070D91
		// (set) Token: 0x06004394 RID: 17300 RVA: 0x00072B99 File Offset: 0x00070D99
		public uint Tag { get; set; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06004395 RID: 17301 RVA: 0x00072BA2 File Offset: 0x00070DA2
		// (set) Token: 0x06004396 RID: 17302 RVA: 0x00072BAA File Offset: 0x00070DAA
		public IState Variant { get; set; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06004397 RID: 17303 RVA: 0x00072BB3 File Offset: 0x00070DB3
		[JsonIgnore]
		public AxieBugPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Eyes;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x00072BC0 File Offset: 0x00070DC0
		[JsonIgnore]
		public AxieBugPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Ears;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06004399 RID: 17305 RVA: 0x00072BCD File Offset: 0x00070DCD
		[JsonIgnore]
		public AxieBugPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Mouth;
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x00072BDA File Offset: 0x00070DDA
		[JsonIgnore]
		public AxieBugPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Horn;
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x0600439B RID: 17307 RVA: 0x00072BE7 File Offset: 0x00070DE7
		[JsonIgnore]
		public AxieBugPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Back;
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x00072BF4 File Offset: 0x00070DF4
		[JsonIgnore]
		public AxieBugPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieBugPart.Tail;
			}
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x00072C01 File Offset: 0x00070E01
		public AxieBugPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x00072C0C File Offset: 0x00070E0C
		public AxieBugPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBugPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBugPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBugPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBugPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBugPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieBugPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x00072D00 File Offset: 0x00070F00
		public static AxieBugPart NewEyes(Path path = null)
		{
			return new AxieBugPart(path, 0U);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x00072D09 File Offset: 0x00070F09
		public static AxieBugPart NewEars(Path path = null)
		{
			return new AxieBugPart(path, 1U);
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x00072D12 File Offset: 0x00070F12
		public static AxieBugPart NewMouth(Path path = null)
		{
			return new AxieBugPart(path, 2U);
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x00072D1B File Offset: 0x00070F1B
		public static AxieBugPart NewHorn(Path path = null)
		{
			return new AxieBugPart(path, 3U);
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x00072D24 File Offset: 0x00070F24
		public static AxieBugPart NewBack(Path path = null)
		{
			return new AxieBugPart(path, 4U);
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x00072D2D File Offset: 0x00070F2D
		public static AxieBugPart NewTail(Path path = null)
		{
			return new AxieBugPart(path, 5U);
		}

		// Token: 0x14000281 RID: 641
		// (add) Token: 0x060043A5 RID: 17317 RVA: 0x00072D38 File Offset: 0x00070F38
		// (remove) Token: 0x060043A6 RID: 17318 RVA: 0x00072D6C File Offset: 0x00070F6C
		public static event EventHandler<VariantUpdateEventArgs<AxieBugPart>> OnUpdate;

		// Token: 0x060043A7 RID: 17319 RVA: 0x00072D9F File Offset: 0x00070F9F
		public static void ClearUpdateHandlers()
		{
			AxieBugPart.OnUpdate = null;
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x00072DA7 File Offset: 0x00070FA7
		public static AxieBugPart Deserialize(IReader reader, Path path = null)
		{
			AxieBugPart axieBugPart = new AxieBugPart(path);
			axieBugPart.Replace(reader, false);
			return axieBugPart;
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x00072DB8 File Offset: 0x00070FB8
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

		// Token: 0x060043AA RID: 17322 RVA: 0x00072E18 File Offset: 0x00071018
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x00072E2C File Offset: 0x0007102C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBugPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBugPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBugPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060043AF RID: 17327 RVA: 0x00072F0C File Offset: 0x0007110C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugPart> e = new VariantUpdateEventArgs<AxieBugPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugPart>> onUpdate = AxieBugPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060043B0 RID: 17328 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x060043B1 RID: 17329 RVA: 0x00072F54 File Offset: 0x00071154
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

		// Token: 0x060043B2 RID: 17330 RVA: 0x00072FBC File Offset: 0x000711BC
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBugPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieBugPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieBugPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieBugPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieBugPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieBugPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x060043B3 RID: 17331 RVA: 0x00073084 File Offset: 0x00071284
		public string PartName()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieBugPart.Eyes).F0.Variant.GetType().Name;
			case 1U:
				return (this.Variant as AxieBugPart.Ears).F0.Variant.GetType().Name;
			case 2U:
				return (this.Variant as AxieBugPart.Mouth).F0.Variant.GetType().Name;
			case 3U:
				return (this.Variant as AxieBugPart.Horn).F0.Variant.GetType().Name;
			case 4U:
				return (this.Variant as AxieBugPart.Back).F0.Variant.GetType().Name;
			case 5U:
				return (this.Variant as AxieBugPart.Tail).F0.Variant.GetType().Name;
			default:
				return "Unknown";
			}
		}

		// Token: 0x0400142B RID: 5163
		public const uint EyesTag = 0U;

		// Token: 0x0400142C RID: 5164
		public const uint EarsTag = 1U;

		// Token: 0x0400142D RID: 5165
		public const uint MouthTag = 2U;

		// Token: 0x0400142E RID: 5166
		public const uint HornTag = 3U;

		// Token: 0x0400142F RID: 5167
		public const uint BackTag = 4U;

		// Token: 0x04001430 RID: 5168
		public const uint TailTag = 5U;

		// Token: 0x0200054A RID: 1354
		public sealed class Eyes : IState
		{
			// Token: 0x17000D71 RID: 3441
			// (get) Token: 0x060043B4 RID: 17332 RVA: 0x00073180 File Offset: 0x00071380
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D72 RID: 3442
			// (get) Token: 0x060043B5 RID: 17333 RVA: 0x00073188 File Offset: 0x00071388
			// (set) Token: 0x060043B6 RID: 17334 RVA: 0x00073190 File Offset: 0x00071390
			public AxieBugEyes F0 { get; set; }

			// Token: 0x060043B7 RID: 17335 RVA: 0x00073199 File Offset: 0x00071399
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugEyes(this.Path.GetNested(0U));
			}

			// Token: 0x14000282 RID: 642
			// (add) Token: 0x060043B8 RID: 17336 RVA: 0x000731C8 File Offset: 0x000713C8
			// (remove) Token: 0x060043B9 RID: 17337 RVA: 0x000731FC File Offset: 0x000713FC
			public static event EventHandler<FieldUpdateEventArgs<AxieBugEyes, AxieBugPart.Eyes>> OnF0Update;

			// Token: 0x060043BA RID: 17338 RVA: 0x0007322F File Offset: 0x0007142F
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060043BB RID: 17339 RVA: 0x0007322F File Offset: 0x0007142F
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060043BC RID: 17340 RVA: 0x00073237 File Offset: 0x00071437
			internal static AxieBugPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Eyes eyes = new AxieBugPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x060043BD RID: 17341 RVA: 0x00073248 File Offset: 0x00071448
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060043BE RID: 17342 RVA: 0x00073268 File Offset: 0x00071468
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060043BF RID: 17343 RVA: 0x00073275 File Offset: 0x00071475
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugEyes>(0U, AxieBugEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060043C0 RID: 17344 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043C1 RID: 17345 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043C2 RID: 17346 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043C3 RID: 17347 RVA: 0x000732B0 File Offset: 0x000714B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200054B RID: 1355
		public sealed class Ears : IState
		{
			// Token: 0x17000D73 RID: 3443
			// (get) Token: 0x060043C4 RID: 17348 RVA: 0x000732D9 File Offset: 0x000714D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D74 RID: 3444
			// (get) Token: 0x060043C5 RID: 17349 RVA: 0x000732E1 File Offset: 0x000714E1
			// (set) Token: 0x060043C6 RID: 17350 RVA: 0x000732E9 File Offset: 0x000714E9
			public AxieBugEars F0 { get; set; }

			// Token: 0x060043C7 RID: 17351 RVA: 0x000732F2 File Offset: 0x000714F2
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugEars(this.Path.GetNested(0U));
			}

			// Token: 0x14000283 RID: 643
			// (add) Token: 0x060043C8 RID: 17352 RVA: 0x00073324 File Offset: 0x00071524
			// (remove) Token: 0x060043C9 RID: 17353 RVA: 0x00073358 File Offset: 0x00071558
			public static event EventHandler<FieldUpdateEventArgs<AxieBugEars, AxieBugPart.Ears>> OnF0Update;

			// Token: 0x060043CA RID: 17354 RVA: 0x0007338B File Offset: 0x0007158B
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Ears.OnF0Update = null;
			}

			// Token: 0x060043CB RID: 17355 RVA: 0x0007338B File Offset: 0x0007158B
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Ears.OnF0Update = null;
			}

			// Token: 0x060043CC RID: 17356 RVA: 0x00073393 File Offset: 0x00071593
			internal static AxieBugPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Ears ears = new AxieBugPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x060043CD RID: 17357 RVA: 0x000733A4 File Offset: 0x000715A4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060043CE RID: 17358 RVA: 0x000733C4 File Offset: 0x000715C4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060043CF RID: 17359 RVA: 0x000733D1 File Offset: 0x000715D1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugEars>(0U, AxieBugEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060043D0 RID: 17360 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043D1 RID: 17361 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043D2 RID: 17362 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043D3 RID: 17363 RVA: 0x0007340C File Offset: 0x0007160C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200054C RID: 1356
		public sealed class Mouth : IState
		{
			// Token: 0x17000D75 RID: 3445
			// (get) Token: 0x060043D4 RID: 17364 RVA: 0x00073435 File Offset: 0x00071635
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D76 RID: 3446
			// (get) Token: 0x060043D5 RID: 17365 RVA: 0x0007343D File Offset: 0x0007163D
			// (set) Token: 0x060043D6 RID: 17366 RVA: 0x00073445 File Offset: 0x00071645
			public AxieBugMouth F0 { get; set; }

			// Token: 0x060043D7 RID: 17367 RVA: 0x0007344E File Offset: 0x0007164E
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugMouth(this.Path.GetNested(0U));
			}

			// Token: 0x14000284 RID: 644
			// (add) Token: 0x060043D8 RID: 17368 RVA: 0x00073480 File Offset: 0x00071680
			// (remove) Token: 0x060043D9 RID: 17369 RVA: 0x000734B4 File Offset: 0x000716B4
			public static event EventHandler<FieldUpdateEventArgs<AxieBugMouth, AxieBugPart.Mouth>> OnF0Update;

			// Token: 0x060043DA RID: 17370 RVA: 0x000734E7 File Offset: 0x000716E7
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060043DB RID: 17371 RVA: 0x000734E7 File Offset: 0x000716E7
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060043DC RID: 17372 RVA: 0x000734EF File Offset: 0x000716EF
			internal static AxieBugPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Mouth mouth = new AxieBugPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x060043DD RID: 17373 RVA: 0x00073500 File Offset: 0x00071700
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060043DE RID: 17374 RVA: 0x00073520 File Offset: 0x00071720
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060043DF RID: 17375 RVA: 0x0007352D File Offset: 0x0007172D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugMouth>(0U, AxieBugMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060043E0 RID: 17376 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043E1 RID: 17377 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043E2 RID: 17378 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043E3 RID: 17379 RVA: 0x00073568 File Offset: 0x00071768
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200054D RID: 1357
		public sealed class Horn : IState
		{
			// Token: 0x17000D77 RID: 3447
			// (get) Token: 0x060043E4 RID: 17380 RVA: 0x00073591 File Offset: 0x00071791
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D78 RID: 3448
			// (get) Token: 0x060043E5 RID: 17381 RVA: 0x00073599 File Offset: 0x00071799
			// (set) Token: 0x060043E6 RID: 17382 RVA: 0x000735A1 File Offset: 0x000717A1
			public AxieBugHorn F0 { get; set; }

			// Token: 0x060043E7 RID: 17383 RVA: 0x000735AA File Offset: 0x000717AA
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugHorn(this.Path.GetNested(0U));
			}

			// Token: 0x14000285 RID: 645
			// (add) Token: 0x060043E8 RID: 17384 RVA: 0x000735DC File Offset: 0x000717DC
			// (remove) Token: 0x060043E9 RID: 17385 RVA: 0x00073610 File Offset: 0x00071810
			public static event EventHandler<FieldUpdateEventArgs<AxieBugHorn, AxieBugPart.Horn>> OnF0Update;

			// Token: 0x060043EA RID: 17386 RVA: 0x00073643 File Offset: 0x00071843
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Horn.OnF0Update = null;
			}

			// Token: 0x060043EB RID: 17387 RVA: 0x00073643 File Offset: 0x00071843
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Horn.OnF0Update = null;
			}

			// Token: 0x060043EC RID: 17388 RVA: 0x0007364B File Offset: 0x0007184B
			internal static AxieBugPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Horn horn = new AxieBugPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x060043ED RID: 17389 RVA: 0x0007365C File Offset: 0x0007185C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060043EE RID: 17390 RVA: 0x0007367C File Offset: 0x0007187C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060043EF RID: 17391 RVA: 0x00073689 File Offset: 0x00071889
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugHorn>(0U, AxieBugHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060043F0 RID: 17392 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043F1 RID: 17393 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043F2 RID: 17394 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060043F3 RID: 17395 RVA: 0x000736C4 File Offset: 0x000718C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200054E RID: 1358
		public sealed class Back : IState
		{
			// Token: 0x17000D79 RID: 3449
			// (get) Token: 0x060043F4 RID: 17396 RVA: 0x000736ED File Offset: 0x000718ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D7A RID: 3450
			// (get) Token: 0x060043F5 RID: 17397 RVA: 0x000736F5 File Offset: 0x000718F5
			// (set) Token: 0x060043F6 RID: 17398 RVA: 0x000736FD File Offset: 0x000718FD
			public AxieBugBack F0 { get; set; }

			// Token: 0x060043F7 RID: 17399 RVA: 0x00073706 File Offset: 0x00071906
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugBack(this.Path.GetNested(0U));
			}

			// Token: 0x14000286 RID: 646
			// (add) Token: 0x060043F8 RID: 17400 RVA: 0x00073738 File Offset: 0x00071938
			// (remove) Token: 0x060043F9 RID: 17401 RVA: 0x0007376C File Offset: 0x0007196C
			public static event EventHandler<FieldUpdateEventArgs<AxieBugBack, AxieBugPart.Back>> OnF0Update;

			// Token: 0x060043FA RID: 17402 RVA: 0x0007379F File Offset: 0x0007199F
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Back.OnF0Update = null;
			}

			// Token: 0x060043FB RID: 17403 RVA: 0x0007379F File Offset: 0x0007199F
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Back.OnF0Update = null;
			}

			// Token: 0x060043FC RID: 17404 RVA: 0x000737A7 File Offset: 0x000719A7
			internal static AxieBugPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Back back = new AxieBugPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x060043FD RID: 17405 RVA: 0x000737B8 File Offset: 0x000719B8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060043FE RID: 17406 RVA: 0x000737D8 File Offset: 0x000719D8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060043FF RID: 17407 RVA: 0x000737E5 File Offset: 0x000719E5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugBack>(0U, AxieBugBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004400 RID: 17408 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004401 RID: 17409 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004402 RID: 17410 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004403 RID: 17411 RVA: 0x00073820 File Offset: 0x00071A20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Back> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200054F RID: 1359
		public sealed class Tail : IState
		{
			// Token: 0x17000D7B RID: 3451
			// (get) Token: 0x06004404 RID: 17412 RVA: 0x00073849 File Offset: 0x00071A49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000D7C RID: 3452
			// (get) Token: 0x06004405 RID: 17413 RVA: 0x00073851 File Offset: 0x00071A51
			// (set) Token: 0x06004406 RID: 17414 RVA: 0x00073859 File Offset: 0x00071A59
			public AxieBugTail F0 { get; set; }

			// Token: 0x06004407 RID: 17415 RVA: 0x00073862 File Offset: 0x00071A62
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieBugTail(this.Path.GetNested(0U));
			}

			// Token: 0x14000287 RID: 647
			// (add) Token: 0x06004408 RID: 17416 RVA: 0x00073894 File Offset: 0x00071A94
			// (remove) Token: 0x06004409 RID: 17417 RVA: 0x000738C8 File Offset: 0x00071AC8
			public static event EventHandler<FieldUpdateEventArgs<AxieBugTail, AxieBugPart.Tail>> OnF0Update;

			// Token: 0x0600440A RID: 17418 RVA: 0x000738FB File Offset: 0x00071AFB
			public static void ClearF0UpdateHandlers()
			{
				AxieBugPart.Tail.OnF0Update = null;
			}

			// Token: 0x0600440B RID: 17419 RVA: 0x000738FB File Offset: 0x00071AFB
			public static void ClearUpdateHandlers()
			{
				AxieBugPart.Tail.OnF0Update = null;
			}

			// Token: 0x0600440C RID: 17420 RVA: 0x00073903 File Offset: 0x00071B03
			internal static AxieBugPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieBugPart.Tail tail = new AxieBugPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x0600440D RID: 17421 RVA: 0x00073914 File Offset: 0x00071B14
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x0600440E RID: 17422 RVA: 0x00073934 File Offset: 0x00071B34
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x0600440F RID: 17423 RVA: 0x00073941 File Offset: 0x00071B41
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieBugTail>(0U, AxieBugTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieBugPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004410 RID: 17424 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004411 RID: 17425 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004412 RID: 17426 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004413 RID: 17427 RVA: 0x0007397C File Offset: 0x00071B7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieBugPart.Tail>(tag, newValue, oldValue, this);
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
