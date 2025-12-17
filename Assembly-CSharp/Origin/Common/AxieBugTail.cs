using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000550 RID: 1360
	public sealed class AxieBugTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x000739A5 File Offset: 0x00071BA5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06004415 RID: 17429 RVA: 0x000739AD File Offset: 0x00071BAD
		// (set) Token: 0x06004416 RID: 17430 RVA: 0x000739B5 File Offset: 0x00071BB5
		public uint Tag { get; set; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06004417 RID: 17431 RVA: 0x000739BE File Offset: 0x00071BBE
		// (set) Token: 0x06004418 RID: 17432 RVA: 0x000739C6 File Offset: 0x00071BC6
		public IState Variant { get; set; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06004419 RID: 17433 RVA: 0x000739CF File Offset: 0x00071BCF
		[JsonIgnore]
		public AxieBugTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugTail.Unknown;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x000739DC File Offset: 0x00071BDC
		[JsonIgnore]
		public AxieBugTail.Ant AntVariant
		{
			get
			{
				return this.Variant as AxieBugTail.Ant;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x0600441B RID: 17435 RVA: 0x000739E9 File Offset: 0x00071BE9
		[JsonIgnore]
		public AxieBugTail.TwinTail TwinTailVariant
		{
			get
			{
				return this.Variant as AxieBugTail.TwinTail;
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x0600441C RID: 17436 RVA: 0x000739F6 File Offset: 0x00071BF6
		[JsonIgnore]
		public AxieBugTail.FishSnack FishSnackVariant
		{
			get
			{
				return this.Variant as AxieBugTail.FishSnack;
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x0600441D RID: 17437 RVA: 0x00073A03 File Offset: 0x00071C03
		[JsonIgnore]
		public AxieBugTail.GravelAnt GravelAntVariant
		{
			get
			{
				return this.Variant as AxieBugTail.GravelAnt;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x00073A10 File Offset: 0x00071C10
		[JsonIgnore]
		public AxieBugTail.Pupae PupaeVariant
		{
			get
			{
				return this.Variant as AxieBugTail.Pupae;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600441F RID: 17439 RVA: 0x00073A1D File Offset: 0x00071C1D
		[JsonIgnore]
		public AxieBugTail.ThornyCaterpillar ThornyCaterpillarVariant
		{
			get
			{
				return this.Variant as AxieBugTail.ThornyCaterpillar;
			}
		}

		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x00073A2A File Offset: 0x00071C2A
		[JsonIgnore]
		public AxieBugTail.Centipede CentipedeVariant
		{
			get
			{
				return this.Variant as AxieBugTail.Centipede;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06004421 RID: 17441 RVA: 0x00073A37 File Offset: 0x00071C37
		[JsonIgnore]
		public AxieBugTail.ShieldCrusher ShieldCrusherVariant
		{
			get
			{
				return this.Variant as AxieBugTail.ShieldCrusher;
			}
		}

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x00073A44 File Offset: 0x00071C44
		[JsonIgnore]
		public AxieBugTail.LeafBug LeafBugVariant
		{
			get
			{
				return this.Variant as AxieBugTail.LeafBug;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06004423 RID: 17443 RVA: 0x00073A51 File Offset: 0x00071C51
		[JsonIgnore]
		public AxieBugTail.EyeWing EyeWingVariant
		{
			get
			{
				return this.Variant as AxieBugTail.EyeWing;
			}
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x00073A5E File Offset: 0x00071C5E
		public AxieBugTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x00073A68 File Offset: 0x00071C68
		public AxieBugTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBugTail.Centipede(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBugTail.Ant(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBugTail.ShieldCrusher(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBugTail.TwinTail(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBugTail.LeafBug(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxieBugTail.FishSnack(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxieBugTail.EyeWing(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxieBugTail.GravelAnt(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugTail.Pupae(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBugTail.ThornyCaterpillar(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBugTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x00073BF2 File Offset: 0x00071DF2
		public static AxieBugTail NewUnknown(Path path = null)
		{
			return new AxieBugTail(path, 0U);
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x00073BFB File Offset: 0x00071DFB
		public static AxieBugTail NewAnt(Path path = null)
		{
			return new AxieBugTail(path, 2U);
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x00073C04 File Offset: 0x00071E04
		public static AxieBugTail NewTwinTail(Path path = null)
		{
			return new AxieBugTail(path, 4U);
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x00073C0D File Offset: 0x00071E0D
		public static AxieBugTail NewFishSnack(Path path = null)
		{
			return new AxieBugTail(path, 6U);
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x00073C16 File Offset: 0x00071E16
		public static AxieBugTail NewGravelAnt(Path path = null)
		{
			return new AxieBugTail(path, 8U);
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x00073C1F File Offset: 0x00071E1F
		public static AxieBugTail NewPupae(Path path = null)
		{
			return new AxieBugTail(path, 10U);
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x00073C29 File Offset: 0x00071E29
		public static AxieBugTail NewThornyCaterpillar(Path path = null)
		{
			return new AxieBugTail(path, 12U);
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x00073C33 File Offset: 0x00071E33
		public static AxieBugTail NewCentipede(Path path = null)
		{
			return new AxieBugTail(path, 1U);
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x00073C3C File Offset: 0x00071E3C
		public static AxieBugTail NewShieldCrusher(Path path = null)
		{
			return new AxieBugTail(path, 3U);
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x00073C45 File Offset: 0x00071E45
		public static AxieBugTail NewLeafBug(Path path = null)
		{
			return new AxieBugTail(path, 5U);
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x00073C4E File Offset: 0x00071E4E
		public static AxieBugTail NewEyeWing(Path path = null)
		{
			return new AxieBugTail(path, 7U);
		}

		// Token: 0x14000288 RID: 648
		// (add) Token: 0x06004431 RID: 17457 RVA: 0x00073C58 File Offset: 0x00071E58
		// (remove) Token: 0x06004432 RID: 17458 RVA: 0x00073C8C File Offset: 0x00071E8C
		public static event EventHandler<VariantUpdateEventArgs<AxieBugTail>> OnUpdate;

		// Token: 0x06004433 RID: 17459 RVA: 0x00073CBF File Offset: 0x00071EBF
		public static void ClearUpdateHandlers()
		{
			AxieBugTail.OnUpdate = null;
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x00073CC7 File Offset: 0x00071EC7
		public static AxieBugTail Deserialize(IReader reader, Path path = null)
		{
			AxieBugTail axieBugTail = new AxieBugTail(path);
			axieBugTail.Replace(reader, false);
			return axieBugTail;
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x00073CD8 File Offset: 0x00071ED8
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
			case 6U:
				return new WireType?(WireType.Sized);
			case 7U:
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

		// Token: 0x06004436 RID: 17462 RVA: 0x00073D77 File Offset: 0x00071F77
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x00073D8C File Offset: 0x00071F8C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBugTail.Centipede.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugTail.Ant.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBugTail.ShieldCrusher.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugTail.TwinTail.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBugTail.LeafBug.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBugTail.FishSnack.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxieBugTail.EyeWing.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugTail.GravelAnt.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugTail.Pupae.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBugTail.ThornyCaterpillar.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x00073F18 File Offset: 0x00072118
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugTail> e = new VariantUpdateEventArgs<AxieBugTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugTail>> onUpdate = AxieBugTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x00073F5D File Offset: 0x0007215D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001447 RID: 5191
		public const uint UnknownTag = 0U;

		// Token: 0x04001448 RID: 5192
		public const uint AntTag = 2U;

		// Token: 0x04001449 RID: 5193
		public const uint TwinTailTag = 4U;

		// Token: 0x0400144A RID: 5194
		public const uint FishSnackTag = 6U;

		// Token: 0x0400144B RID: 5195
		public const uint GravelAntTag = 8U;

		// Token: 0x0400144C RID: 5196
		public const uint PupaeTag = 10U;

		// Token: 0x0400144D RID: 5197
		public const uint ThornyCaterpillarTag = 12U;

		// Token: 0x0400144E RID: 5198
		public const uint CentipedeTag = 1U;

		// Token: 0x0400144F RID: 5199
		public const uint ShieldCrusherTag = 3U;

		// Token: 0x04001450 RID: 5200
		public const uint LeafBugTag = 5U;

		// Token: 0x04001451 RID: 5201
		public const uint EyeWingTag = 7U;

		// Token: 0x02000551 RID: 1361
		public sealed class Unknown : IState
		{
			// Token: 0x17000D8B RID: 3467
			// (get) Token: 0x0600443F RID: 17471 RVA: 0x00073F65 File Offset: 0x00072165
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004440 RID: 17472 RVA: 0x00073F6D File Offset: 0x0007216D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004441 RID: 17473 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004442 RID: 17474 RVA: 0x00073F85 File Offset: 0x00072185
			internal static AxieBugTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.Unknown unknown = new AxieBugTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004443 RID: 17475 RVA: 0x00073F98 File Offset: 0x00072198
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004444 RID: 17476 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004445 RID: 17477 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004446 RID: 17478 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004447 RID: 17479 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004448 RID: 17480 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004449 RID: 17481 RVA: 0x00073FB0 File Offset: 0x000721B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000552 RID: 1362
		public sealed class Ant : IState
		{
			// Token: 0x17000D8C RID: 3468
			// (get) Token: 0x0600444A RID: 17482 RVA: 0x00073FD9 File Offset: 0x000721D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600444B RID: 17483 RVA: 0x00073FE1 File Offset: 0x000721E1
			internal Ant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600444C RID: 17484 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600444D RID: 17485 RVA: 0x00073FF9 File Offset: 0x000721F9
			internal static AxieBugTail.Ant Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.Ant ant = new AxieBugTail.Ant(path);
				ant.Replace(reader, false);
				return ant;
			}

			// Token: 0x0600444E RID: 17486 RVA: 0x0007400C File Offset: 0x0007220C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600444F RID: 17487 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004450 RID: 17488 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004451 RID: 17489 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004452 RID: 17490 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004453 RID: 17491 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004454 RID: 17492 RVA: 0x00074024 File Offset: 0x00072224
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.Ant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.Ant> e = new FieldUpdateEventArgs<TValue, AxieBugTail.Ant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000553 RID: 1363
		public sealed class TwinTail : IState
		{
			// Token: 0x17000D8D RID: 3469
			// (get) Token: 0x06004455 RID: 17493 RVA: 0x0007404D File Offset: 0x0007224D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004456 RID: 17494 RVA: 0x00074055 File Offset: 0x00072255
			internal TwinTail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004457 RID: 17495 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004458 RID: 17496 RVA: 0x0007406D File Offset: 0x0007226D
			internal static AxieBugTail.TwinTail Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.TwinTail twinTail = new AxieBugTail.TwinTail(path);
				twinTail.Replace(reader, false);
				return twinTail;
			}

			// Token: 0x06004459 RID: 17497 RVA: 0x00074080 File Offset: 0x00072280
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600445A RID: 17498 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600445B RID: 17499 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600445C RID: 17500 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600445D RID: 17501 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600445E RID: 17502 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600445F RID: 17503 RVA: 0x00074098 File Offset: 0x00072298
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.TwinTail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.TwinTail> e = new FieldUpdateEventArgs<TValue, AxieBugTail.TwinTail>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000554 RID: 1364
		public sealed class FishSnack : IState
		{
			// Token: 0x17000D8E RID: 3470
			// (get) Token: 0x06004460 RID: 17504 RVA: 0x000740C1 File Offset: 0x000722C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004461 RID: 17505 RVA: 0x000740C9 File Offset: 0x000722C9
			internal FishSnack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004462 RID: 17506 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004463 RID: 17507 RVA: 0x000740E1 File Offset: 0x000722E1
			internal static AxieBugTail.FishSnack Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.FishSnack fishSnack = new AxieBugTail.FishSnack(path);
				fishSnack.Replace(reader, false);
				return fishSnack;
			}

			// Token: 0x06004464 RID: 17508 RVA: 0x000740F4 File Offset: 0x000722F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004465 RID: 17509 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004466 RID: 17510 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004467 RID: 17511 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004468 RID: 17512 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004469 RID: 17513 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600446A RID: 17514 RVA: 0x0007410C File Offset: 0x0007230C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.FishSnack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.FishSnack> e = new FieldUpdateEventArgs<TValue, AxieBugTail.FishSnack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000555 RID: 1365
		public sealed class GravelAnt : IState
		{
			// Token: 0x17000D8F RID: 3471
			// (get) Token: 0x0600446B RID: 17515 RVA: 0x00074135 File Offset: 0x00072335
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600446C RID: 17516 RVA: 0x0007413D File Offset: 0x0007233D
			internal GravelAnt(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600446D RID: 17517 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600446E RID: 17518 RVA: 0x00074155 File Offset: 0x00072355
			internal static AxieBugTail.GravelAnt Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.GravelAnt gravelAnt = new AxieBugTail.GravelAnt(path);
				gravelAnt.Replace(reader, false);
				return gravelAnt;
			}

			// Token: 0x0600446F RID: 17519 RVA: 0x00074168 File Offset: 0x00072368
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004470 RID: 17520 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004471 RID: 17521 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004472 RID: 17522 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004473 RID: 17523 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004474 RID: 17524 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004475 RID: 17525 RVA: 0x00074180 File Offset: 0x00072380
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.GravelAnt>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.GravelAnt> e = new FieldUpdateEventArgs<TValue, AxieBugTail.GravelAnt>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000556 RID: 1366
		public sealed class Pupae : IState
		{
			// Token: 0x17000D90 RID: 3472
			// (get) Token: 0x06004476 RID: 17526 RVA: 0x000741A9 File Offset: 0x000723A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004477 RID: 17527 RVA: 0x000741B1 File Offset: 0x000723B1
			internal Pupae(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004478 RID: 17528 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004479 RID: 17529 RVA: 0x000741C9 File Offset: 0x000723C9
			internal static AxieBugTail.Pupae Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.Pupae pupae = new AxieBugTail.Pupae(path);
				pupae.Replace(reader, false);
				return pupae;
			}

			// Token: 0x0600447A RID: 17530 RVA: 0x000741DC File Offset: 0x000723DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600447B RID: 17531 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600447C RID: 17532 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600447D RID: 17533 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600447E RID: 17534 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600447F RID: 17535 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004480 RID: 17536 RVA: 0x000741F4 File Offset: 0x000723F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.Pupae>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.Pupae> e = new FieldUpdateEventArgs<TValue, AxieBugTail.Pupae>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000557 RID: 1367
		public sealed class ThornyCaterpillar : IState
		{
			// Token: 0x17000D91 RID: 3473
			// (get) Token: 0x06004481 RID: 17537 RVA: 0x0007421D File Offset: 0x0007241D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004482 RID: 17538 RVA: 0x00074225 File Offset: 0x00072425
			internal ThornyCaterpillar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004483 RID: 17539 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004484 RID: 17540 RVA: 0x0007423D File Offset: 0x0007243D
			internal static AxieBugTail.ThornyCaterpillar Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.ThornyCaterpillar thornyCaterpillar = new AxieBugTail.ThornyCaterpillar(path);
				thornyCaterpillar.Replace(reader, false);
				return thornyCaterpillar;
			}

			// Token: 0x06004485 RID: 17541 RVA: 0x00074250 File Offset: 0x00072450
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004486 RID: 17542 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004487 RID: 17543 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004488 RID: 17544 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004489 RID: 17545 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600448A RID: 17546 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600448B RID: 17547 RVA: 0x00074268 File Offset: 0x00072468
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.ThornyCaterpillar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.ThornyCaterpillar> e = new FieldUpdateEventArgs<TValue, AxieBugTail.ThornyCaterpillar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000558 RID: 1368
		public sealed class Centipede : IState
		{
			// Token: 0x17000D92 RID: 3474
			// (get) Token: 0x0600448C RID: 17548 RVA: 0x00074291 File Offset: 0x00072491
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600448D RID: 17549 RVA: 0x00074299 File Offset: 0x00072499
			internal Centipede(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600448E RID: 17550 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600448F RID: 17551 RVA: 0x000742B1 File Offset: 0x000724B1
			internal static AxieBugTail.Centipede Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.Centipede centipede = new AxieBugTail.Centipede(path);
				centipede.Replace(reader, false);
				return centipede;
			}

			// Token: 0x06004490 RID: 17552 RVA: 0x000742C4 File Offset: 0x000724C4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004491 RID: 17553 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004492 RID: 17554 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004493 RID: 17555 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004494 RID: 17556 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004495 RID: 17557 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004496 RID: 17558 RVA: 0x000742DC File Offset: 0x000724DC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.Centipede>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.Centipede> e = new FieldUpdateEventArgs<TValue, AxieBugTail.Centipede>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000559 RID: 1369
		public sealed class ShieldCrusher : IState
		{
			// Token: 0x17000D93 RID: 3475
			// (get) Token: 0x06004497 RID: 17559 RVA: 0x00074305 File Offset: 0x00072505
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004498 RID: 17560 RVA: 0x0007430D File Offset: 0x0007250D
			internal ShieldCrusher(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004499 RID: 17561 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600449A RID: 17562 RVA: 0x00074325 File Offset: 0x00072525
			internal static AxieBugTail.ShieldCrusher Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.ShieldCrusher shieldCrusher = new AxieBugTail.ShieldCrusher(path);
				shieldCrusher.Replace(reader, false);
				return shieldCrusher;
			}

			// Token: 0x0600449B RID: 17563 RVA: 0x00074338 File Offset: 0x00072538
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600449C RID: 17564 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600449D RID: 17565 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600449E RID: 17566 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600449F RID: 17567 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044A0 RID: 17568 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044A1 RID: 17569 RVA: 0x00074350 File Offset: 0x00072550
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.ShieldCrusher>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.ShieldCrusher> e = new FieldUpdateEventArgs<TValue, AxieBugTail.ShieldCrusher>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200055A RID: 1370
		public sealed class LeafBug : IState
		{
			// Token: 0x17000D94 RID: 3476
			// (get) Token: 0x060044A2 RID: 17570 RVA: 0x00074379 File Offset: 0x00072579
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044A3 RID: 17571 RVA: 0x00074381 File Offset: 0x00072581
			internal LeafBug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044A4 RID: 17572 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044A5 RID: 17573 RVA: 0x00074399 File Offset: 0x00072599
			internal static AxieBugTail.LeafBug Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.LeafBug leafBug = new AxieBugTail.LeafBug(path);
				leafBug.Replace(reader, false);
				return leafBug;
			}

			// Token: 0x060044A6 RID: 17574 RVA: 0x000743AC File Offset: 0x000725AC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044A7 RID: 17575 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044A8 RID: 17576 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044A9 RID: 17577 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044AA RID: 17578 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044AB RID: 17579 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044AC RID: 17580 RVA: 0x000743C4 File Offset: 0x000725C4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.LeafBug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.LeafBug> e = new FieldUpdateEventArgs<TValue, AxieBugTail.LeafBug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200055B RID: 1371
		public sealed class EyeWing : IState
		{
			// Token: 0x17000D95 RID: 3477
			// (get) Token: 0x060044AD RID: 17581 RVA: 0x000743ED File Offset: 0x000725ED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060044AE RID: 17582 RVA: 0x000743F5 File Offset: 0x000725F5
			internal EyeWing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060044AF RID: 17583 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060044B0 RID: 17584 RVA: 0x0007440D File Offset: 0x0007260D
			internal static AxieBugTail.EyeWing Deserialize(IReader reader, Path path = null)
			{
				AxieBugTail.EyeWing eyeWing = new AxieBugTail.EyeWing(path);
				eyeWing.Replace(reader, false);
				return eyeWing;
			}

			// Token: 0x060044B1 RID: 17585 RVA: 0x00074420 File Offset: 0x00072620
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060044B2 RID: 17586 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060044B3 RID: 17587 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060044B4 RID: 17588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044B5 RID: 17589 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044B6 RID: 17590 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060044B7 RID: 17591 RVA: 0x00074438 File Offset: 0x00072638
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugTail.EyeWing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugTail.EyeWing> e = new FieldUpdateEventArgs<TValue, AxieBugTail.EyeWing>(tag, newValue, oldValue, this);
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
