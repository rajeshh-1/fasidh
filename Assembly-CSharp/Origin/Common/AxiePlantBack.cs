using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005C6 RID: 1478
	public sealed class AxiePlantBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06004B6E RID: 19310 RVA: 0x0007D099 File Offset: 0x0007B299
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06004B6F RID: 19311 RVA: 0x0007D0A1 File Offset: 0x0007B2A1
		// (set) Token: 0x06004B70 RID: 19312 RVA: 0x0007D0A9 File Offset: 0x0007B2A9
		public uint Tag { get; set; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06004B71 RID: 19313 RVA: 0x0007D0B2 File Offset: 0x0007B2B2
		// (set) Token: 0x06004B72 RID: 19314 RVA: 0x0007D0BA File Offset: 0x0007B2BA
		public IState Variant { get; set; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06004B73 RID: 19315 RVA: 0x0007D0C3 File Offset: 0x0007B2C3
		[JsonIgnore]
		public AxiePlantBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Unknown;
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06004B74 RID: 19316 RVA: 0x0007D0D0 File Offset: 0x0007B2D0
		[JsonIgnore]
		public AxiePlantBack.Turnip TurnipVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Turnip;
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06004B75 RID: 19317 RVA: 0x0007D0DD File Offset: 0x0007B2DD
		[JsonIgnore]
		public AxiePlantBack.Shiitake ShiitakeVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Shiitake;
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06004B76 RID: 19318 RVA: 0x0007D0EA File Offset: 0x0007B2EA
		[JsonIgnore]
		public AxiePlantBack.Bidens BidensVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Bidens;
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004B77 RID: 19319 RVA: 0x0007D0F7 File Offset: 0x0007B2F7
		[JsonIgnore]
		public AxiePlantBack.WateringCan WateringCanVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.WateringCan;
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06004B78 RID: 19320 RVA: 0x0007D104 File Offset: 0x0007B304
		[JsonIgnore]
		public AxiePlantBack.Mint MintVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Mint;
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06004B79 RID: 19321 RVA: 0x0007D111 File Offset: 0x0007B311
		[JsonIgnore]
		public AxiePlantBack.Pumpkin PumpkinVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Pumpkin;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06004B7A RID: 19322 RVA: 0x0007D11E File Offset: 0x0007B31E
		[JsonIgnore]
		public AxiePlantBack.Succulent SucculentVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.Succulent;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06004B7B RID: 19323 RVA: 0x0007D12B File Offset: 0x0007B32B
		[JsonIgnore]
		public AxiePlantBack.ForestHero ForestHeroVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.ForestHero;
			}
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06004B7C RID: 19324 RVA: 0x0007D138 File Offset: 0x0007B338
		[JsonIgnore]
		public AxiePlantBack.DeathShroom DeathShroomVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.DeathShroom;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06004B7D RID: 19325 RVA: 0x0007D145 File Offset: 0x0007B345
		[JsonIgnore]
		public AxiePlantBack.ConeShell ConeShellVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.ConeShell;
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06004B7E RID: 19326 RVA: 0x0007D152 File Offset: 0x0007B352
		[JsonIgnore]
		public AxiePlantBack.MeadowBlanket MeadowBlanketVariant
		{
			get
			{
				return this.Variant as AxiePlantBack.MeadowBlanket;
			}
		}

		// Token: 0x06004B7F RID: 19327 RVA: 0x0007D15F File Offset: 0x0007B35F
		public AxiePlantBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004B80 RID: 19328 RVA: 0x0007D16C File Offset: 0x0007B36C
		public AxiePlantBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantBack.Succulent(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantBack.Turnip(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantBack.ForestHero(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantBack.Shiitake(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePlantBack.DeathShroom(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxiePlantBack.Bidens(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxiePlantBack.ConeShell(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxiePlantBack.WateringCan(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxiePlantBack.MeadowBlanket(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxiePlantBack.Mint(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxiePlantBack.Pumpkin(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxiePlantBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004B81 RID: 19329 RVA: 0x0007D30F File Offset: 0x0007B50F
		public static AxiePlantBack NewUnknown(Path path = null)
		{
			return new AxiePlantBack(path, 0U);
		}

		// Token: 0x06004B82 RID: 19330 RVA: 0x0007D318 File Offset: 0x0007B518
		public static AxiePlantBack NewTurnip(Path path = null)
		{
			return new AxiePlantBack(path, 2U);
		}

		// Token: 0x06004B83 RID: 19331 RVA: 0x0007D321 File Offset: 0x0007B521
		public static AxiePlantBack NewShiitake(Path path = null)
		{
			return new AxiePlantBack(path, 4U);
		}

		// Token: 0x06004B84 RID: 19332 RVA: 0x0007D32A File Offset: 0x0007B52A
		public static AxiePlantBack NewBidens(Path path = null)
		{
			return new AxiePlantBack(path, 6U);
		}

		// Token: 0x06004B85 RID: 19333 RVA: 0x0007D333 File Offset: 0x0007B533
		public static AxiePlantBack NewWateringCan(Path path = null)
		{
			return new AxiePlantBack(path, 8U);
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x0007D33C File Offset: 0x0007B53C
		public static AxiePlantBack NewMint(Path path = null)
		{
			return new AxiePlantBack(path, 10U);
		}

		// Token: 0x06004B87 RID: 19335 RVA: 0x0007D346 File Offset: 0x0007B546
		public static AxiePlantBack NewPumpkin(Path path = null)
		{
			return new AxiePlantBack(path, 12U);
		}

		// Token: 0x06004B88 RID: 19336 RVA: 0x0007D350 File Offset: 0x0007B550
		public static AxiePlantBack NewSucculent(Path path = null)
		{
			return new AxiePlantBack(path, 1U);
		}

		// Token: 0x06004B89 RID: 19337 RVA: 0x0007D359 File Offset: 0x0007B559
		public static AxiePlantBack NewForestHero(Path path = null)
		{
			return new AxiePlantBack(path, 3U);
		}

		// Token: 0x06004B8A RID: 19338 RVA: 0x0007D362 File Offset: 0x0007B562
		public static AxiePlantBack NewDeathShroom(Path path = null)
		{
			return new AxiePlantBack(path, 5U);
		}

		// Token: 0x06004B8B RID: 19339 RVA: 0x0007D36B File Offset: 0x0007B56B
		public static AxiePlantBack NewConeShell(Path path = null)
		{
			return new AxiePlantBack(path, 7U);
		}

		// Token: 0x06004B8C RID: 19340 RVA: 0x0007D374 File Offset: 0x0007B574
		public static AxiePlantBack NewMeadowBlanket(Path path = null)
		{
			return new AxiePlantBack(path, 9U);
		}

		// Token: 0x140002C0 RID: 704
		// (add) Token: 0x06004B8D RID: 19341 RVA: 0x0007D380 File Offset: 0x0007B580
		// (remove) Token: 0x06004B8E RID: 19342 RVA: 0x0007D3B4 File Offset: 0x0007B5B4
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantBack>> OnUpdate;

		// Token: 0x06004B8F RID: 19343 RVA: 0x0007D3E7 File Offset: 0x0007B5E7
		public static void ClearUpdateHandlers()
		{
			AxiePlantBack.OnUpdate = null;
		}

		// Token: 0x06004B90 RID: 19344 RVA: 0x0007D3EF File Offset: 0x0007B5EF
		public static AxiePlantBack Deserialize(IReader reader, Path path = null)
		{
			AxiePlantBack axiePlantBack = new AxiePlantBack(path);
			axiePlantBack.Replace(reader, false);
			return axiePlantBack;
		}

		// Token: 0x06004B91 RID: 19345 RVA: 0x0007D400 File Offset: 0x0007B600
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
			case 9U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004B92 RID: 19346 RVA: 0x0007D4A6 File Offset: 0x0007B6A6
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004B93 RID: 19347 RVA: 0x0007D4BC File Offset: 0x0007B6BC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantBack.Succulent.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantBack.Turnip.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantBack.ForestHero.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantBack.Shiitake.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePlantBack.DeathShroom.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxiePlantBack.Bidens.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxiePlantBack.ConeShell.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantBack.WateringCan.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxiePlantBack.MeadowBlanket.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantBack.Mint.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxiePlantBack.Pumpkin.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x0007D664 File Offset: 0x0007B864
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantBack> e = new VariantUpdateEventArgs<AxiePlantBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantBack>> onUpdate = AxiePlantBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x06004B9A RID: 19354 RVA: 0x0007D6B1 File Offset: 0x0007B8B1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040015A1 RID: 5537
		public const uint UnknownTag = 0U;

		// Token: 0x040015A2 RID: 5538
		public const uint TurnipTag = 2U;

		// Token: 0x040015A3 RID: 5539
		public const uint ShiitakeTag = 4U;

		// Token: 0x040015A4 RID: 5540
		public const uint BidensTag = 6U;

		// Token: 0x040015A5 RID: 5541
		public const uint WateringCanTag = 8U;

		// Token: 0x040015A6 RID: 5542
		public const uint MintTag = 10U;

		// Token: 0x040015A7 RID: 5543
		public const uint PumpkinTag = 12U;

		// Token: 0x040015A8 RID: 5544
		public const uint SucculentTag = 1U;

		// Token: 0x040015A9 RID: 5545
		public const uint ForestHeroTag = 3U;

		// Token: 0x040015AA RID: 5546
		public const uint DeathShroomTag = 5U;

		// Token: 0x040015AB RID: 5547
		public const uint ConeShellTag = 7U;

		// Token: 0x040015AC RID: 5548
		public const uint MeadowBlanketTag = 9U;

		// Token: 0x020005C7 RID: 1479
		public sealed class Unknown : IState
		{
			// Token: 0x17000EAF RID: 3759
			// (get) Token: 0x06004B9B RID: 19355 RVA: 0x0007D6B9 File Offset: 0x0007B8B9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004B9C RID: 19356 RVA: 0x0007D6C1 File Offset: 0x0007B8C1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004B9D RID: 19357 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004B9E RID: 19358 RVA: 0x0007D6D9 File Offset: 0x0007B8D9
			internal static AxiePlantBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Unknown unknown = new AxiePlantBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004B9F RID: 19359 RVA: 0x0007D6EC File Offset: 0x0007B8EC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BA0 RID: 19360 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BA1 RID: 19361 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BA2 RID: 19362 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BA3 RID: 19363 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BA4 RID: 19364 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BA5 RID: 19365 RVA: 0x0007D704 File Offset: 0x0007B904
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C8 RID: 1480
		public sealed class Turnip : IState
		{
			// Token: 0x17000EB0 RID: 3760
			// (get) Token: 0x06004BA6 RID: 19366 RVA: 0x0007D72D File Offset: 0x0007B92D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BA7 RID: 19367 RVA: 0x0007D735 File Offset: 0x0007B935
			internal Turnip(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BA8 RID: 19368 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BA9 RID: 19369 RVA: 0x0007D74D File Offset: 0x0007B94D
			internal static AxiePlantBack.Turnip Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Turnip turnip = new AxiePlantBack.Turnip(path);
				turnip.Replace(reader, false);
				return turnip;
			}

			// Token: 0x06004BAA RID: 19370 RVA: 0x0007D760 File Offset: 0x0007B960
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BAB RID: 19371 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BAC RID: 19372 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BAD RID: 19373 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BAE RID: 19374 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BAF RID: 19375 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BB0 RID: 19376 RVA: 0x0007D778 File Offset: 0x0007B978
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Turnip>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Turnip> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Turnip>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005C9 RID: 1481
		public sealed class Shiitake : IState
		{
			// Token: 0x17000EB1 RID: 3761
			// (get) Token: 0x06004BB1 RID: 19377 RVA: 0x0007D7A1 File Offset: 0x0007B9A1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BB2 RID: 19378 RVA: 0x0007D7A9 File Offset: 0x0007B9A9
			internal Shiitake(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BB3 RID: 19379 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BB4 RID: 19380 RVA: 0x0007D7C1 File Offset: 0x0007B9C1
			internal static AxiePlantBack.Shiitake Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Shiitake shiitake = new AxiePlantBack.Shiitake(path);
				shiitake.Replace(reader, false);
				return shiitake;
			}

			// Token: 0x06004BB5 RID: 19381 RVA: 0x0007D7D4 File Offset: 0x0007B9D4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BB6 RID: 19382 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BB7 RID: 19383 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BB8 RID: 19384 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BB9 RID: 19385 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BBA RID: 19386 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BBB RID: 19387 RVA: 0x0007D7EC File Offset: 0x0007B9EC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Shiitake>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Shiitake> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Shiitake>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CA RID: 1482
		public sealed class Bidens : IState
		{
			// Token: 0x17000EB2 RID: 3762
			// (get) Token: 0x06004BBC RID: 19388 RVA: 0x0007D815 File Offset: 0x0007BA15
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BBD RID: 19389 RVA: 0x0007D81D File Offset: 0x0007BA1D
			internal Bidens(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BBE RID: 19390 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BBF RID: 19391 RVA: 0x0007D835 File Offset: 0x0007BA35
			internal static AxiePlantBack.Bidens Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Bidens bidens = new AxiePlantBack.Bidens(path);
				bidens.Replace(reader, false);
				return bidens;
			}

			// Token: 0x06004BC0 RID: 19392 RVA: 0x0007D848 File Offset: 0x0007BA48
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BC1 RID: 19393 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BC2 RID: 19394 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BC3 RID: 19395 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BC4 RID: 19396 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BC5 RID: 19397 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BC6 RID: 19398 RVA: 0x0007D860 File Offset: 0x0007BA60
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Bidens>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Bidens> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Bidens>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CB RID: 1483
		public sealed class WateringCan : IState
		{
			// Token: 0x17000EB3 RID: 3763
			// (get) Token: 0x06004BC7 RID: 19399 RVA: 0x0007D889 File Offset: 0x0007BA89
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BC8 RID: 19400 RVA: 0x0007D891 File Offset: 0x0007BA91
			internal WateringCan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BC9 RID: 19401 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BCA RID: 19402 RVA: 0x0007D8A9 File Offset: 0x0007BAA9
			internal static AxiePlantBack.WateringCan Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.WateringCan wateringCan = new AxiePlantBack.WateringCan(path);
				wateringCan.Replace(reader, false);
				return wateringCan;
			}

			// Token: 0x06004BCB RID: 19403 RVA: 0x0007D8BC File Offset: 0x0007BABC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BCC RID: 19404 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BCD RID: 19405 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BCE RID: 19406 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BCF RID: 19407 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BD0 RID: 19408 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BD1 RID: 19409 RVA: 0x0007D8D4 File Offset: 0x0007BAD4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.WateringCan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.WateringCan> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.WateringCan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CC RID: 1484
		public sealed class Mint : IState
		{
			// Token: 0x17000EB4 RID: 3764
			// (get) Token: 0x06004BD2 RID: 19410 RVA: 0x0007D8FD File Offset: 0x0007BAFD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BD3 RID: 19411 RVA: 0x0007D905 File Offset: 0x0007BB05
			internal Mint(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BD4 RID: 19412 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BD5 RID: 19413 RVA: 0x0007D91D File Offset: 0x0007BB1D
			internal static AxiePlantBack.Mint Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Mint mint = new AxiePlantBack.Mint(path);
				mint.Replace(reader, false);
				return mint;
			}

			// Token: 0x06004BD6 RID: 19414 RVA: 0x0007D930 File Offset: 0x0007BB30
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BD7 RID: 19415 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BD8 RID: 19416 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BD9 RID: 19417 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BDA RID: 19418 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BDB RID: 19419 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BDC RID: 19420 RVA: 0x0007D948 File Offset: 0x0007BB48
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Mint>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Mint> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Mint>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CD RID: 1485
		public sealed class Pumpkin : IState
		{
			// Token: 0x17000EB5 RID: 3765
			// (get) Token: 0x06004BDD RID: 19421 RVA: 0x0007D971 File Offset: 0x0007BB71
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BDE RID: 19422 RVA: 0x0007D979 File Offset: 0x0007BB79
			internal Pumpkin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BDF RID: 19423 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BE0 RID: 19424 RVA: 0x0007D991 File Offset: 0x0007BB91
			internal static AxiePlantBack.Pumpkin Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Pumpkin pumpkin = new AxiePlantBack.Pumpkin(path);
				pumpkin.Replace(reader, false);
				return pumpkin;
			}

			// Token: 0x06004BE1 RID: 19425 RVA: 0x0007D9A4 File Offset: 0x0007BBA4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BE2 RID: 19426 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BE3 RID: 19427 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BE4 RID: 19428 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BE5 RID: 19429 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BE6 RID: 19430 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BE7 RID: 19431 RVA: 0x0007D9BC File Offset: 0x0007BBBC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Pumpkin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Pumpkin> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Pumpkin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CE RID: 1486
		public sealed class Succulent : IState
		{
			// Token: 0x17000EB6 RID: 3766
			// (get) Token: 0x06004BE8 RID: 19432 RVA: 0x0007D9E5 File Offset: 0x0007BBE5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BE9 RID: 19433 RVA: 0x0007D9ED File Offset: 0x0007BBED
			internal Succulent(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BEA RID: 19434 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BEB RID: 19435 RVA: 0x0007DA05 File Offset: 0x0007BC05
			internal static AxiePlantBack.Succulent Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.Succulent succulent = new AxiePlantBack.Succulent(path);
				succulent.Replace(reader, false);
				return succulent;
			}

			// Token: 0x06004BEC RID: 19436 RVA: 0x0007DA18 File Offset: 0x0007BC18
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BED RID: 19437 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BEE RID: 19438 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BEF RID: 19439 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BF0 RID: 19440 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BF1 RID: 19441 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BF2 RID: 19442 RVA: 0x0007DA30 File Offset: 0x0007BC30
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.Succulent>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.Succulent> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.Succulent>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005CF RID: 1487
		public sealed class ForestHero : IState
		{
			// Token: 0x17000EB7 RID: 3767
			// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x0007DA59 File Offset: 0x0007BC59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BF4 RID: 19444 RVA: 0x0007DA61 File Offset: 0x0007BC61
			internal ForestHero(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004BF5 RID: 19445 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004BF6 RID: 19446 RVA: 0x0007DA79 File Offset: 0x0007BC79
			internal static AxiePlantBack.ForestHero Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.ForestHero forestHero = new AxiePlantBack.ForestHero(path);
				forestHero.Replace(reader, false);
				return forestHero;
			}

			// Token: 0x06004BF7 RID: 19447 RVA: 0x0007DA8C File Offset: 0x0007BC8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004BF8 RID: 19448 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004BF9 RID: 19449 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004BFA RID: 19450 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BFB RID: 19451 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BFC RID: 19452 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004BFD RID: 19453 RVA: 0x0007DAA4 File Offset: 0x0007BCA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.ForestHero>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.ForestHero> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.ForestHero>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D0 RID: 1488
		public sealed class DeathShroom : IState
		{
			// Token: 0x17000EB8 RID: 3768
			// (get) Token: 0x06004BFE RID: 19454 RVA: 0x0007DACD File Offset: 0x0007BCCD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004BFF RID: 19455 RVA: 0x0007DAD5 File Offset: 0x0007BCD5
			internal DeathShroom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C00 RID: 19456 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C01 RID: 19457 RVA: 0x0007DAED File Offset: 0x0007BCED
			internal static AxiePlantBack.DeathShroom Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.DeathShroom deathShroom = new AxiePlantBack.DeathShroom(path);
				deathShroom.Replace(reader, false);
				return deathShroom;
			}

			// Token: 0x06004C02 RID: 19458 RVA: 0x0007DB00 File Offset: 0x0007BD00
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C03 RID: 19459 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C04 RID: 19460 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C05 RID: 19461 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C06 RID: 19462 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C07 RID: 19463 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C08 RID: 19464 RVA: 0x0007DB18 File Offset: 0x0007BD18
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.DeathShroom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.DeathShroom> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.DeathShroom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D1 RID: 1489
		public sealed class ConeShell : IState
		{
			// Token: 0x17000EB9 RID: 3769
			// (get) Token: 0x06004C09 RID: 19465 RVA: 0x0007DB41 File Offset: 0x0007BD41
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C0A RID: 19466 RVA: 0x0007DB49 File Offset: 0x0007BD49
			internal ConeShell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C0B RID: 19467 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C0C RID: 19468 RVA: 0x0007DB61 File Offset: 0x0007BD61
			internal static AxiePlantBack.ConeShell Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.ConeShell coneShell = new AxiePlantBack.ConeShell(path);
				coneShell.Replace(reader, false);
				return coneShell;
			}

			// Token: 0x06004C0D RID: 19469 RVA: 0x0007DB74 File Offset: 0x0007BD74
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C0E RID: 19470 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C0F RID: 19471 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C10 RID: 19472 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C11 RID: 19473 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C12 RID: 19474 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C13 RID: 19475 RVA: 0x0007DB8C File Offset: 0x0007BD8C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.ConeShell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.ConeShell> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.ConeShell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005D2 RID: 1490
		public sealed class MeadowBlanket : IState
		{
			// Token: 0x17000EBA RID: 3770
			// (get) Token: 0x06004C14 RID: 19476 RVA: 0x0007DBB5 File Offset: 0x0007BDB5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004C15 RID: 19477 RVA: 0x0007DBBD File Offset: 0x0007BDBD
			internal MeadowBlanket(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004C16 RID: 19478 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004C17 RID: 19479 RVA: 0x0007DBD5 File Offset: 0x0007BDD5
			internal static AxiePlantBack.MeadowBlanket Deserialize(IReader reader, Path path = null)
			{
				AxiePlantBack.MeadowBlanket meadowBlanket = new AxiePlantBack.MeadowBlanket(path);
				meadowBlanket.Replace(reader, false);
				return meadowBlanket;
			}

			// Token: 0x06004C18 RID: 19480 RVA: 0x0007DBE8 File Offset: 0x0007BDE8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004C19 RID: 19481 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004C1A RID: 19482 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004C1B RID: 19483 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C1C RID: 19484 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C1D RID: 19485 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004C1E RID: 19486 RVA: 0x0007DC00 File Offset: 0x0007BE00
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantBack.MeadowBlanket>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantBack.MeadowBlanket> e = new FieldUpdateEventArgs<TValue, AxiePlantBack.MeadowBlanket>(tag, newValue, oldValue, this);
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
