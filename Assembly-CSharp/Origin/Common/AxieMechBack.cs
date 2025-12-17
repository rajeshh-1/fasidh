using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000598 RID: 1432
	public sealed class AxieMechBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06004878 RID: 18552 RVA: 0x00078F25 File Offset: 0x00077125
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06004879 RID: 18553 RVA: 0x00078F2D File Offset: 0x0007712D
		// (set) Token: 0x0600487A RID: 18554 RVA: 0x00078F35 File Offset: 0x00077135
		public uint Tag { get; set; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x0600487B RID: 18555 RVA: 0x00078F3E File Offset: 0x0007713E
		// (set) Token: 0x0600487C RID: 18556 RVA: 0x00078F46 File Offset: 0x00077146
		public IState Variant { get; set; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x0600487D RID: 18557 RVA: 0x00078F4F File Offset: 0x0007714F
		[JsonIgnore]
		public AxieMechBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechBack.Unknown;
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x0600487E RID: 18558 RVA: 0x00078F5C File Offset: 0x0007715C
		[JsonIgnore]
		public AxieMechBack.MechNewBack1 MechNewBack1Variant
		{
			get
			{
				return this.Variant as AxieMechBack.MechNewBack1;
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600487F RID: 18559 RVA: 0x00078F69 File Offset: 0x00077169
		[JsonIgnore]
		public AxieMechBack.VillageHero VillageHeroVariant
		{
			get
			{
				return this.Variant as AxieMechBack.VillageHero;
			}
		}

		// Token: 0x06004880 RID: 18560 RVA: 0x00078F76 File Offset: 0x00077176
		public AxieMechBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004881 RID: 18561 RVA: 0x00078F80 File Offset: 0x00077180
		public AxieMechBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieMechBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieMechBack.MechNewBack1(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieMechBack.VillageHero(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieMechBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004882 RID: 18562 RVA: 0x00079021 File Offset: 0x00077221
		public static AxieMechBack NewUnknown(Path path = null)
		{
			return new AxieMechBack(path, 0U);
		}

		// Token: 0x06004883 RID: 18563 RVA: 0x0007902A File Offset: 0x0007722A
		public static AxieMechBack NewMechNewBack1(Path path = null)
		{
			return new AxieMechBack(path, 1U);
		}

		// Token: 0x06004884 RID: 18564 RVA: 0x00079033 File Offset: 0x00077233
		public static AxieMechBack NewVillageHero(Path path = null)
		{
			return new AxieMechBack(path, 3U);
		}

		// Token: 0x140002A5 RID: 677
		// (add) Token: 0x06004885 RID: 18565 RVA: 0x0007903C File Offset: 0x0007723C
		// (remove) Token: 0x06004886 RID: 18566 RVA: 0x00079070 File Offset: 0x00077270
		public static event EventHandler<VariantUpdateEventArgs<AxieMechBack>> OnUpdate;

		// Token: 0x06004887 RID: 18567 RVA: 0x000790A3 File Offset: 0x000772A3
		public static void ClearUpdateHandlers()
		{
			AxieMechBack.OnUpdate = null;
		}

		// Token: 0x06004888 RID: 18568 RVA: 0x000790AB File Offset: 0x000772AB
		public static AxieMechBack Deserialize(IReader reader, Path path = null)
		{
			AxieMechBack axieMechBack = new AxieMechBack(path);
			axieMechBack.Replace(reader, false);
			return axieMechBack;
		}

		// Token: 0x06004889 RID: 18569 RVA: 0x000790BC File Offset: 0x000772BC
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x0600488A RID: 18570 RVA: 0x000790FF File Offset: 0x000772FF
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600488B RID: 18571 RVA: 0x00079114 File Offset: 0x00077314
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieMechBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieMechBack.MechNewBack1.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieMechBack.VillageHero.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600488C RID: 18572 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600488D RID: 18573 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600488E RID: 18574 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600488F RID: 18575 RVA: 0x00079194 File Offset: 0x00077394
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechBack> e = new VariantUpdateEventArgs<AxieMechBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechBack>> onUpdate = AxieMechBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004890 RID: 18576 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x06004891 RID: 18577 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x06004892 RID: 18578 RVA: 0x000791E1 File Offset: 0x000773E1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001510 RID: 5392
		public const uint UnknownTag = 0U;

		// Token: 0x04001511 RID: 5393
		public const uint MechNewBack1Tag = 1U;

		// Token: 0x04001512 RID: 5394
		public const uint VillageHeroTag = 3U;

		// Token: 0x02000599 RID: 1433
		public sealed class Unknown : IState
		{
			// Token: 0x17000E2F RID: 3631
			// (get) Token: 0x06004893 RID: 18579 RVA: 0x000791E9 File Offset: 0x000773E9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004894 RID: 18580 RVA: 0x000791F1 File Offset: 0x000773F1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004895 RID: 18581 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004896 RID: 18582 RVA: 0x00079209 File Offset: 0x00077409
			internal static AxieMechBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechBack.Unknown unknown = new AxieMechBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004897 RID: 18583 RVA: 0x0007921C File Offset: 0x0007741C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004898 RID: 18584 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004899 RID: 18585 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600489A RID: 18586 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600489B RID: 18587 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600489C RID: 18588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600489D RID: 18589 RVA: 0x00079234 File Offset: 0x00077434
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200059A RID: 1434
		public sealed class MechNewBack1 : IState
		{
			// Token: 0x17000E30 RID: 3632
			// (get) Token: 0x0600489E RID: 18590 RVA: 0x0007925D File Offset: 0x0007745D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600489F RID: 18591 RVA: 0x00079265 File Offset: 0x00077465
			internal MechNewBack1(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060048A0 RID: 18592 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060048A1 RID: 18593 RVA: 0x0007927D File Offset: 0x0007747D
			internal static AxieMechBack.MechNewBack1 Deserialize(IReader reader, Path path = null)
			{
				AxieMechBack.MechNewBack1 mechNewBack = new AxieMechBack.MechNewBack1(path);
				mechNewBack.Replace(reader, false);
				return mechNewBack;
			}

			// Token: 0x060048A2 RID: 18594 RVA: 0x00079290 File Offset: 0x00077490
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060048A3 RID: 18595 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060048A4 RID: 18596 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060048A5 RID: 18597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048A6 RID: 18598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048A7 RID: 18599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048A8 RID: 18600 RVA: 0x000792A8 File Offset: 0x000774A8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechBack.MechNewBack1>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechBack.MechNewBack1> e = new FieldUpdateEventArgs<TValue, AxieMechBack.MechNewBack1>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200059B RID: 1435
		public sealed class VillageHero : IState
		{
			// Token: 0x17000E31 RID: 3633
			// (get) Token: 0x060048A9 RID: 18601 RVA: 0x000792D1 File Offset: 0x000774D1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060048AA RID: 18602 RVA: 0x000792D9 File Offset: 0x000774D9
			internal VillageHero(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060048AB RID: 18603 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060048AC RID: 18604 RVA: 0x000792F1 File Offset: 0x000774F1
			internal static AxieMechBack.VillageHero Deserialize(IReader reader, Path path = null)
			{
				AxieMechBack.VillageHero villageHero = new AxieMechBack.VillageHero(path);
				villageHero.Replace(reader, false);
				return villageHero;
			}

			// Token: 0x060048AD RID: 18605 RVA: 0x00079304 File Offset: 0x00077504
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060048AE RID: 18606 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060048AF RID: 18607 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060048B0 RID: 18608 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048B1 RID: 18609 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048B2 RID: 18610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060048B3 RID: 18611 RVA: 0x0007931C File Offset: 0x0007751C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechBack.VillageHero>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechBack.VillageHero> e = new FieldUpdateEventArgs<TValue, AxieMechBack.VillageHero>(tag, newValue, oldValue, this);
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
