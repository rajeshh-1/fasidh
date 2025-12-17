using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200058C RID: 1420
	public sealed class AxieDuskPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x060047A6 RID: 18342 RVA: 0x00077B85 File Offset: 0x00075D85
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060047A7 RID: 18343 RVA: 0x00077B8D File Offset: 0x00075D8D
		// (set) Token: 0x060047A8 RID: 18344 RVA: 0x00077B95 File Offset: 0x00075D95
		public uint Tag { get; set; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060047A9 RID: 18345 RVA: 0x00077B9E File Offset: 0x00075D9E
		// (set) Token: 0x060047AA RID: 18346 RVA: 0x00077BA6 File Offset: 0x00075DA6
		public IState Variant { get; set; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x060047AB RID: 18347 RVA: 0x00077BAF File Offset: 0x00075DAF
		[JsonIgnore]
		public AxieDuskPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Eyes;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060047AC RID: 18348 RVA: 0x00077BBC File Offset: 0x00075DBC
		[JsonIgnore]
		public AxieDuskPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Ears;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060047AD RID: 18349 RVA: 0x00077BC9 File Offset: 0x00075DC9
		[JsonIgnore]
		public AxieDuskPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Mouth;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x060047AE RID: 18350 RVA: 0x00077BD6 File Offset: 0x00075DD6
		[JsonIgnore]
		public AxieDuskPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Horn;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060047AF RID: 18351 RVA: 0x00077BE3 File Offset: 0x00075DE3
		[JsonIgnore]
		public AxieDuskPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Back;
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060047B0 RID: 18352 RVA: 0x00077BF0 File Offset: 0x00075DF0
		[JsonIgnore]
		public AxieDuskPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieDuskPart.Tail;
			}
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x00077BFD File Offset: 0x00075DFD
		public AxieDuskPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060047B2 RID: 18354 RVA: 0x00077C08 File Offset: 0x00075E08
		public AxieDuskPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDuskPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDuskPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieDuskPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieDuskPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieDuskPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieDuskPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieDuskPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x060047B3 RID: 18355 RVA: 0x00077CFC File Offset: 0x00075EFC
		public static AxieDuskPart NewEyes(Path path = null)
		{
			return new AxieDuskPart(path, 0U);
		}

		// Token: 0x060047B4 RID: 18356 RVA: 0x00077D05 File Offset: 0x00075F05
		public static AxieDuskPart NewEars(Path path = null)
		{
			return new AxieDuskPart(path, 1U);
		}

		// Token: 0x060047B5 RID: 18357 RVA: 0x00077D0E File Offset: 0x00075F0E
		public static AxieDuskPart NewMouth(Path path = null)
		{
			return new AxieDuskPart(path, 2U);
		}

		// Token: 0x060047B6 RID: 18358 RVA: 0x00077D17 File Offset: 0x00075F17
		public static AxieDuskPart NewHorn(Path path = null)
		{
			return new AxieDuskPart(path, 3U);
		}

		// Token: 0x060047B7 RID: 18359 RVA: 0x00077D20 File Offset: 0x00075F20
		public static AxieDuskPart NewBack(Path path = null)
		{
			return new AxieDuskPart(path, 4U);
		}

		// Token: 0x060047B8 RID: 18360 RVA: 0x00077D29 File Offset: 0x00075F29
		public static AxieDuskPart NewTail(Path path = null)
		{
			return new AxieDuskPart(path, 5U);
		}

		// Token: 0x1400029B RID: 667
		// (add) Token: 0x060047B9 RID: 18361 RVA: 0x00077D34 File Offset: 0x00075F34
		// (remove) Token: 0x060047BA RID: 18362 RVA: 0x00077D68 File Offset: 0x00075F68
		public static event EventHandler<VariantUpdateEventArgs<AxieDuskPart>> OnUpdate;

		// Token: 0x060047BB RID: 18363 RVA: 0x00077D9B File Offset: 0x00075F9B
		public static void ClearUpdateHandlers()
		{
			AxieDuskPart.OnUpdate = null;
		}

		// Token: 0x060047BC RID: 18364 RVA: 0x00077DA3 File Offset: 0x00075FA3
		public static AxieDuskPart Deserialize(IReader reader, Path path = null)
		{
			AxieDuskPart axieDuskPart = new AxieDuskPart(path);
			axieDuskPart.Replace(reader, false);
			return axieDuskPart;
		}

		// Token: 0x060047BD RID: 18365 RVA: 0x00077DB4 File Offset: 0x00075FB4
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

		// Token: 0x060047BE RID: 18366 RVA: 0x00077E14 File Offset: 0x00076014
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060047BF RID: 18367 RVA: 0x00077E28 File Offset: 0x00076028
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDuskPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDuskPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieDuskPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDuskPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieDuskPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieDuskPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x060047C0 RID: 18368 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060047C1 RID: 18369 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060047C2 RID: 18370 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060047C3 RID: 18371 RVA: 0x00077F08 File Offset: 0x00076108
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDuskPart> e = new VariantUpdateEventArgs<AxieDuskPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDuskPart>> onUpdate = AxieDuskPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060047C4 RID: 18372 RVA: 0x00076A55 File Offset: 0x00074C55
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDusk(null);
		}

		// Token: 0x060047C5 RID: 18373 RVA: 0x00077F50 File Offset: 0x00076150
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

		// Token: 0x060047C6 RID: 18374 RVA: 0x00077FB8 File Offset: 0x000761B8
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieDuskPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieDuskPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieDuskPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieDuskPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieDuskPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieDuskPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x040014E5 RID: 5349
		public const uint EyesTag = 0U;

		// Token: 0x040014E6 RID: 5350
		public const uint EarsTag = 1U;

		// Token: 0x040014E7 RID: 5351
		public const uint MouthTag = 2U;

		// Token: 0x040014E8 RID: 5352
		public const uint HornTag = 3U;

		// Token: 0x040014E9 RID: 5353
		public const uint BackTag = 4U;

		// Token: 0x040014EA RID: 5354
		public const uint TailTag = 5U;

		// Token: 0x0200058D RID: 1421
		public sealed class Eyes : IState
		{
			// Token: 0x17000E11 RID: 3601
			// (get) Token: 0x060047C7 RID: 18375 RVA: 0x0007807D File Offset: 0x0007627D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E12 RID: 3602
			// (get) Token: 0x060047C8 RID: 18376 RVA: 0x00078085 File Offset: 0x00076285
			// (set) Token: 0x060047C9 RID: 18377 RVA: 0x0007808D File Offset: 0x0007628D
			public AxieDuskEyes F0 { get; set; }

			// Token: 0x060047CA RID: 18378 RVA: 0x00078096 File Offset: 0x00076296
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskEyes(this.Path.GetNested(0U));
			}

			// Token: 0x1400029C RID: 668
			// (add) Token: 0x060047CB RID: 18379 RVA: 0x000780C8 File Offset: 0x000762C8
			// (remove) Token: 0x060047CC RID: 18380 RVA: 0x000780FC File Offset: 0x000762FC
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskEyes, AxieDuskPart.Eyes>> OnF0Update;

			// Token: 0x060047CD RID: 18381 RVA: 0x0007812F File Offset: 0x0007632F
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060047CE RID: 18382 RVA: 0x0007812F File Offset: 0x0007632F
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060047CF RID: 18383 RVA: 0x00078137 File Offset: 0x00076337
			internal static AxieDuskPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Eyes eyes = new AxieDuskPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x060047D0 RID: 18384 RVA: 0x00078148 File Offset: 0x00076348
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060047D1 RID: 18385 RVA: 0x00078168 File Offset: 0x00076368
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060047D2 RID: 18386 RVA: 0x00078175 File Offset: 0x00076375
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskEyes>(0U, AxieDuskEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060047D3 RID: 18387 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047D4 RID: 18388 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047D5 RID: 18389 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047D6 RID: 18390 RVA: 0x000781B0 File Offset: 0x000763B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200058E RID: 1422
		public sealed class Ears : IState
		{
			// Token: 0x17000E13 RID: 3603
			// (get) Token: 0x060047D7 RID: 18391 RVA: 0x000781D9 File Offset: 0x000763D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E14 RID: 3604
			// (get) Token: 0x060047D8 RID: 18392 RVA: 0x000781E1 File Offset: 0x000763E1
			// (set) Token: 0x060047D9 RID: 18393 RVA: 0x000781E9 File Offset: 0x000763E9
			public AxieDuskEars F0 { get; set; }

			// Token: 0x060047DA RID: 18394 RVA: 0x000781F2 File Offset: 0x000763F2
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskEars(this.Path.GetNested(0U));
			}

			// Token: 0x1400029D RID: 669
			// (add) Token: 0x060047DB RID: 18395 RVA: 0x00078224 File Offset: 0x00076424
			// (remove) Token: 0x060047DC RID: 18396 RVA: 0x00078258 File Offset: 0x00076458
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskEars, AxieDuskPart.Ears>> OnF0Update;

			// Token: 0x060047DD RID: 18397 RVA: 0x0007828B File Offset: 0x0007648B
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Ears.OnF0Update = null;
			}

			// Token: 0x060047DE RID: 18398 RVA: 0x0007828B File Offset: 0x0007648B
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Ears.OnF0Update = null;
			}

			// Token: 0x060047DF RID: 18399 RVA: 0x00078293 File Offset: 0x00076493
			internal static AxieDuskPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Ears ears = new AxieDuskPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x060047E0 RID: 18400 RVA: 0x000782A4 File Offset: 0x000764A4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060047E1 RID: 18401 RVA: 0x000782C4 File Offset: 0x000764C4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060047E2 RID: 18402 RVA: 0x000782D1 File Offset: 0x000764D1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskEars>(0U, AxieDuskEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060047E3 RID: 18403 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047E4 RID: 18404 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047E5 RID: 18405 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047E6 RID: 18406 RVA: 0x0007830C File Offset: 0x0007650C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200058F RID: 1423
		public sealed class Mouth : IState
		{
			// Token: 0x17000E15 RID: 3605
			// (get) Token: 0x060047E7 RID: 18407 RVA: 0x00078335 File Offset: 0x00076535
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E16 RID: 3606
			// (get) Token: 0x060047E8 RID: 18408 RVA: 0x0007833D File Offset: 0x0007653D
			// (set) Token: 0x060047E9 RID: 18409 RVA: 0x00078345 File Offset: 0x00076545
			public AxieDuskMouth F0 { get; set; }

			// Token: 0x060047EA RID: 18410 RVA: 0x0007834E File Offset: 0x0007654E
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskMouth(this.Path.GetNested(0U));
			}

			// Token: 0x1400029E RID: 670
			// (add) Token: 0x060047EB RID: 18411 RVA: 0x00078380 File Offset: 0x00076580
			// (remove) Token: 0x060047EC RID: 18412 RVA: 0x000783B4 File Offset: 0x000765B4
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskMouth, AxieDuskPart.Mouth>> OnF0Update;

			// Token: 0x060047ED RID: 18413 RVA: 0x000783E7 File Offset: 0x000765E7
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060047EE RID: 18414 RVA: 0x000783E7 File Offset: 0x000765E7
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060047EF RID: 18415 RVA: 0x000783EF File Offset: 0x000765EF
			internal static AxieDuskPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Mouth mouth = new AxieDuskPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x060047F0 RID: 18416 RVA: 0x00078400 File Offset: 0x00076600
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060047F1 RID: 18417 RVA: 0x00078420 File Offset: 0x00076620
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060047F2 RID: 18418 RVA: 0x0007842D File Offset: 0x0007662D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskMouth>(0U, AxieDuskMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060047F3 RID: 18419 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047F4 RID: 18420 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047F5 RID: 18421 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060047F6 RID: 18422 RVA: 0x00078468 File Offset: 0x00076668
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000590 RID: 1424
		public sealed class Horn : IState
		{
			// Token: 0x17000E17 RID: 3607
			// (get) Token: 0x060047F7 RID: 18423 RVA: 0x00078491 File Offset: 0x00076691
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E18 RID: 3608
			// (get) Token: 0x060047F8 RID: 18424 RVA: 0x00078499 File Offset: 0x00076699
			// (set) Token: 0x060047F9 RID: 18425 RVA: 0x000784A1 File Offset: 0x000766A1
			public AxieDuskHorn F0 { get; set; }

			// Token: 0x060047FA RID: 18426 RVA: 0x000784AA File Offset: 0x000766AA
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskHorn(this.Path.GetNested(0U));
			}

			// Token: 0x1400029F RID: 671
			// (add) Token: 0x060047FB RID: 18427 RVA: 0x000784DC File Offset: 0x000766DC
			// (remove) Token: 0x060047FC RID: 18428 RVA: 0x00078510 File Offset: 0x00076710
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskHorn, AxieDuskPart.Horn>> OnF0Update;

			// Token: 0x060047FD RID: 18429 RVA: 0x00078543 File Offset: 0x00076743
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Horn.OnF0Update = null;
			}

			// Token: 0x060047FE RID: 18430 RVA: 0x00078543 File Offset: 0x00076743
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Horn.OnF0Update = null;
			}

			// Token: 0x060047FF RID: 18431 RVA: 0x0007854B File Offset: 0x0007674B
			internal static AxieDuskPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Horn horn = new AxieDuskPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x06004800 RID: 18432 RVA: 0x0007855C File Offset: 0x0007675C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004801 RID: 18433 RVA: 0x0007857C File Offset: 0x0007677C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004802 RID: 18434 RVA: 0x00078589 File Offset: 0x00076789
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskHorn>(0U, AxieDuskHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004803 RID: 18435 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004804 RID: 18436 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004805 RID: 18437 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004806 RID: 18438 RVA: 0x000785C4 File Offset: 0x000767C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000591 RID: 1425
		public sealed class Back : IState
		{
			// Token: 0x17000E19 RID: 3609
			// (get) Token: 0x06004807 RID: 18439 RVA: 0x000785ED File Offset: 0x000767ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E1A RID: 3610
			// (get) Token: 0x06004808 RID: 18440 RVA: 0x000785F5 File Offset: 0x000767F5
			// (set) Token: 0x06004809 RID: 18441 RVA: 0x000785FD File Offset: 0x000767FD
			public AxieDuskBack F0 { get; set; }

			// Token: 0x0600480A RID: 18442 RVA: 0x00078606 File Offset: 0x00076806
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskBack(this.Path.GetNested(0U));
			}

			// Token: 0x140002A0 RID: 672
			// (add) Token: 0x0600480B RID: 18443 RVA: 0x00078638 File Offset: 0x00076838
			// (remove) Token: 0x0600480C RID: 18444 RVA: 0x0007866C File Offset: 0x0007686C
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskBack, AxieDuskPart.Back>> OnF0Update;

			// Token: 0x0600480D RID: 18445 RVA: 0x0007869F File Offset: 0x0007689F
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Back.OnF0Update = null;
			}

			// Token: 0x0600480E RID: 18446 RVA: 0x0007869F File Offset: 0x0007689F
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Back.OnF0Update = null;
			}

			// Token: 0x0600480F RID: 18447 RVA: 0x000786A7 File Offset: 0x000768A7
			internal static AxieDuskPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Back back = new AxieDuskPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x06004810 RID: 18448 RVA: 0x000786B8 File Offset: 0x000768B8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004811 RID: 18449 RVA: 0x000786D8 File Offset: 0x000768D8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004812 RID: 18450 RVA: 0x000786E5 File Offset: 0x000768E5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskBack>(0U, AxieDuskBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004813 RID: 18451 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004814 RID: 18452 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004815 RID: 18453 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004816 RID: 18454 RVA: 0x00078720 File Offset: 0x00076920
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Back> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000592 RID: 1426
		public sealed class Tail : IState
		{
			// Token: 0x17000E1B RID: 3611
			// (get) Token: 0x06004817 RID: 18455 RVA: 0x00078749 File Offset: 0x00076949
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E1C RID: 3612
			// (get) Token: 0x06004818 RID: 18456 RVA: 0x00078751 File Offset: 0x00076951
			// (set) Token: 0x06004819 RID: 18457 RVA: 0x00078759 File Offset: 0x00076959
			public AxieDuskTail F0 { get; set; }

			// Token: 0x0600481A RID: 18458 RVA: 0x00078762 File Offset: 0x00076962
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieDuskTail(this.Path.GetNested(0U));
			}

			// Token: 0x140002A1 RID: 673
			// (add) Token: 0x0600481B RID: 18459 RVA: 0x00078794 File Offset: 0x00076994
			// (remove) Token: 0x0600481C RID: 18460 RVA: 0x000787C8 File Offset: 0x000769C8
			public static event EventHandler<FieldUpdateEventArgs<AxieDuskTail, AxieDuskPart.Tail>> OnF0Update;

			// Token: 0x0600481D RID: 18461 RVA: 0x000787FB File Offset: 0x000769FB
			public static void ClearF0UpdateHandlers()
			{
				AxieDuskPart.Tail.OnF0Update = null;
			}

			// Token: 0x0600481E RID: 18462 RVA: 0x000787FB File Offset: 0x000769FB
			public static void ClearUpdateHandlers()
			{
				AxieDuskPart.Tail.OnF0Update = null;
			}

			// Token: 0x0600481F RID: 18463 RVA: 0x00078803 File Offset: 0x00076A03
			internal static AxieDuskPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieDuskPart.Tail tail = new AxieDuskPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x06004820 RID: 18464 RVA: 0x00078814 File Offset: 0x00076A14
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06004821 RID: 18465 RVA: 0x00078834 File Offset: 0x00076A34
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06004822 RID: 18466 RVA: 0x00078841 File Offset: 0x00076A41
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieDuskTail>(0U, AxieDuskTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieDuskPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06004823 RID: 18467 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004824 RID: 18468 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004825 RID: 18469 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004826 RID: 18470 RVA: 0x0007887C File Offset: 0x00076A7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDuskPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDuskPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieDuskPart.Tail>(tag, newValue, oldValue, this);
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
