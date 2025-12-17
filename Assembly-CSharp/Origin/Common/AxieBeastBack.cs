using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000496 RID: 1174
	public sealed class AxieBeastBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06003992 RID: 14738 RVA: 0x000671AD File Offset: 0x000653AD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06003993 RID: 14739 RVA: 0x000671B5 File Offset: 0x000653B5
		// (set) Token: 0x06003994 RID: 14740 RVA: 0x000671BD File Offset: 0x000653BD
		public uint Tag { get; set; }

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x06003995 RID: 14741 RVA: 0x000671C6 File Offset: 0x000653C6
		// (set) Token: 0x06003996 RID: 14742 RVA: 0x000671CE File Offset: 0x000653CE
		public IState Variant { get; set; }

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x06003997 RID: 14743 RVA: 0x000671D7 File Offset: 0x000653D7
		[JsonIgnore]
		public AxieBeastBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Unknown;
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x06003998 RID: 14744 RVA: 0x000671E4 File Offset: 0x000653E4
		[JsonIgnore]
		public AxieBeastBack.Ronin RoninVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Ronin;
			}
		}

		// Token: 0x17000BE5 RID: 3045
		// (get) Token: 0x06003999 RID: 14745 RVA: 0x000671F1 File Offset: 0x000653F1
		[JsonIgnore]
		public AxieBeastBack.Hero HeroVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Hero;
			}
		}

		// Token: 0x17000BE6 RID: 3046
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x000671FE File Offset: 0x000653FE
		[JsonIgnore]
		public AxieBeastBack.Jaguar JaguarVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Jaguar;
			}
		}

		// Token: 0x17000BE7 RID: 3047
		// (get) Token: 0x0600399B RID: 14747 RVA: 0x0006720B File Offset: 0x0006540B
		[JsonIgnore]
		public AxieBeastBack.RiskyBeast RiskyBeastVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.RiskyBeast;
			}
		}

		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x0600399C RID: 14748 RVA: 0x00067218 File Offset: 0x00065418
		[JsonIgnore]
		public AxieBeastBack.Timber TimberVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Timber;
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x0600399D RID: 14749 RVA: 0x00067225 File Offset: 0x00065425
		[JsonIgnore]
		public AxieBeastBack.Furball FurballVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.Furball;
			}
		}

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x0600399E RID: 14750 RVA: 0x00067232 File Offset: 0x00065432
		[JsonIgnore]
		public AxieBeastBack.PangolinSlayer PangolinSlayerVariant
		{
			get
			{
				return this.Variant as AxieBeastBack.PangolinSlayer;
			}
		}

		// Token: 0x0600399F RID: 14751 RVA: 0x0006723F File Offset: 0x0006543F
		public AxieBeastBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x0006724C File Offset: 0x0006544C
		public AxieBeastBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBeastBack.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBeastBack.PangolinSlayer(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBeastBack.Ronin(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBeastBack.Hero(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBeastBack.Jaguar(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBeastBack.RiskyBeast(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBeastBack.Timber(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBeastBack.Furball(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBeastBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x0006738E File Offset: 0x0006558E
		public static AxieBeastBack NewUnknown(Path path = null)
		{
			return new AxieBeastBack(path, 0U);
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x00067397 File Offset: 0x00065597
		public static AxieBeastBack NewRonin(Path path = null)
		{
			return new AxieBeastBack(path, 2U);
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x000673A0 File Offset: 0x000655A0
		public static AxieBeastBack NewHero(Path path = null)
		{
			return new AxieBeastBack(path, 4U);
		}

		// Token: 0x060039A4 RID: 14756 RVA: 0x000673A9 File Offset: 0x000655A9
		public static AxieBeastBack NewJaguar(Path path = null)
		{
			return new AxieBeastBack(path, 6U);
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x000673B2 File Offset: 0x000655B2
		public static AxieBeastBack NewRiskyBeast(Path path = null)
		{
			return new AxieBeastBack(path, 8U);
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x000673BB File Offset: 0x000655BB
		public static AxieBeastBack NewTimber(Path path = null)
		{
			return new AxieBeastBack(path, 10U);
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x000673C5 File Offset: 0x000655C5
		public static AxieBeastBack NewFurball(Path path = null)
		{
			return new AxieBeastBack(path, 12U);
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x000673CF File Offset: 0x000655CF
		public static AxieBeastBack NewPangolinSlayer(Path path = null)
		{
			return new AxieBeastBack(path, 1U);
		}

		// Token: 0x1400025C RID: 604
		// (add) Token: 0x060039A9 RID: 14761 RVA: 0x000673D8 File Offset: 0x000655D8
		// (remove) Token: 0x060039AA RID: 14762 RVA: 0x0006740C File Offset: 0x0006560C
		public static event EventHandler<VariantUpdateEventArgs<AxieBeastBack>> OnUpdate;

		// Token: 0x060039AB RID: 14763 RVA: 0x0006743F File Offset: 0x0006563F
		public static void ClearUpdateHandlers()
		{
			AxieBeastBack.OnUpdate = null;
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x00067447 File Offset: 0x00065647
		public static AxieBeastBack Deserialize(IReader reader, Path path = null)
		{
			AxieBeastBack axieBeastBack = new AxieBeastBack(path);
			axieBeastBack.Replace(reader, false);
			return axieBeastBack;
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x00067458 File Offset: 0x00065658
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
			case 4U:
				return new WireType?(WireType.Sized);
			case 6U:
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

		// Token: 0x060039AE RID: 14766 RVA: 0x000674E2 File Offset: 0x000656E2
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x000674F8 File Offset: 0x000656F8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBeastBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBeastBack.PangolinSlayer.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBeastBack.Ronin.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBeastBack.Hero.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBeastBack.Jaguar.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBeastBack.RiskyBeast.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBeastBack.Timber.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBeastBack.Furball.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x00067630 File Offset: 0x00065830
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBeastBack> e = new VariantUpdateEventArgs<AxieBeastBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBeastBack>> onUpdate = AxieBeastBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x00067675 File Offset: 0x00065875
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBeast(null);
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x0006767D File Offset: 0x0006587D
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400127C RID: 4732
		public const uint UnknownTag = 0U;

		// Token: 0x0400127D RID: 4733
		public const uint RoninTag = 2U;

		// Token: 0x0400127E RID: 4734
		public const uint HeroTag = 4U;

		// Token: 0x0400127F RID: 4735
		public const uint JaguarTag = 6U;

		// Token: 0x04001280 RID: 4736
		public const uint RiskyBeastTag = 8U;

		// Token: 0x04001281 RID: 4737
		public const uint TimberTag = 10U;

		// Token: 0x04001282 RID: 4738
		public const uint FurballTag = 12U;

		// Token: 0x04001283 RID: 4739
		public const uint PangolinSlayerTag = 1U;

		// Token: 0x02000497 RID: 1175
		public sealed class Unknown : IState
		{
			// Token: 0x17000BEB RID: 3051
			// (get) Token: 0x060039B7 RID: 14775 RVA: 0x00067685 File Offset: 0x00065885
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039B8 RID: 14776 RVA: 0x0006768D File Offset: 0x0006588D
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039B9 RID: 14777 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039BA RID: 14778 RVA: 0x000676A5 File Offset: 0x000658A5
			internal static AxieBeastBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Unknown unknown = new AxieBeastBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060039BB RID: 14779 RVA: 0x000676B8 File Offset: 0x000658B8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039BC RID: 14780 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039BD RID: 14781 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039BE RID: 14782 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039BF RID: 14783 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039C0 RID: 14784 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039C1 RID: 14785 RVA: 0x000676D0 File Offset: 0x000658D0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000498 RID: 1176
		public sealed class Ronin : IState
		{
			// Token: 0x17000BEC RID: 3052
			// (get) Token: 0x060039C2 RID: 14786 RVA: 0x000676F9 File Offset: 0x000658F9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039C3 RID: 14787 RVA: 0x00067701 File Offset: 0x00065901
			internal Ronin(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039C4 RID: 14788 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039C5 RID: 14789 RVA: 0x00067719 File Offset: 0x00065919
			internal static AxieBeastBack.Ronin Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Ronin ronin = new AxieBeastBack.Ronin(path);
				ronin.Replace(reader, false);
				return ronin;
			}

			// Token: 0x060039C6 RID: 14790 RVA: 0x0006772C File Offset: 0x0006592C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039C7 RID: 14791 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039C8 RID: 14792 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039C9 RID: 14793 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039CA RID: 14794 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039CB RID: 14795 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039CC RID: 14796 RVA: 0x00067744 File Offset: 0x00065944
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Ronin>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Ronin> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Ronin>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000499 RID: 1177
		public sealed class Hero : IState
		{
			// Token: 0x17000BED RID: 3053
			// (get) Token: 0x060039CD RID: 14797 RVA: 0x0006776D File Offset: 0x0006596D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039CE RID: 14798 RVA: 0x00067775 File Offset: 0x00065975
			internal Hero(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039CF RID: 14799 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039D0 RID: 14800 RVA: 0x0006778D File Offset: 0x0006598D
			internal static AxieBeastBack.Hero Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Hero hero = new AxieBeastBack.Hero(path);
				hero.Replace(reader, false);
				return hero;
			}

			// Token: 0x060039D1 RID: 14801 RVA: 0x000677A0 File Offset: 0x000659A0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039D2 RID: 14802 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039D3 RID: 14803 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039D4 RID: 14804 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039D5 RID: 14805 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039D6 RID: 14806 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039D7 RID: 14807 RVA: 0x000677B8 File Offset: 0x000659B8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Hero>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Hero> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Hero>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200049A RID: 1178
		public sealed class Jaguar : IState
		{
			// Token: 0x17000BEE RID: 3054
			// (get) Token: 0x060039D8 RID: 14808 RVA: 0x000677E1 File Offset: 0x000659E1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039D9 RID: 14809 RVA: 0x000677E9 File Offset: 0x000659E9
			internal Jaguar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039DA RID: 14810 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039DB RID: 14811 RVA: 0x00067801 File Offset: 0x00065A01
			internal static AxieBeastBack.Jaguar Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Jaguar jaguar = new AxieBeastBack.Jaguar(path);
				jaguar.Replace(reader, false);
				return jaguar;
			}

			// Token: 0x060039DC RID: 14812 RVA: 0x00067814 File Offset: 0x00065A14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039DD RID: 14813 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039DE RID: 14814 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039DF RID: 14815 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039E0 RID: 14816 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039E1 RID: 14817 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039E2 RID: 14818 RVA: 0x0006782C File Offset: 0x00065A2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Jaguar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Jaguar> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Jaguar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200049B RID: 1179
		public sealed class RiskyBeast : IState
		{
			// Token: 0x17000BEF RID: 3055
			// (get) Token: 0x060039E3 RID: 14819 RVA: 0x00067855 File Offset: 0x00065A55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039E4 RID: 14820 RVA: 0x0006785D File Offset: 0x00065A5D
			internal RiskyBeast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039E5 RID: 14821 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039E6 RID: 14822 RVA: 0x00067875 File Offset: 0x00065A75
			internal static AxieBeastBack.RiskyBeast Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.RiskyBeast riskyBeast = new AxieBeastBack.RiskyBeast(path);
				riskyBeast.Replace(reader, false);
				return riskyBeast;
			}

			// Token: 0x060039E7 RID: 14823 RVA: 0x00067888 File Offset: 0x00065A88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039E8 RID: 14824 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039E9 RID: 14825 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039EA RID: 14826 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039EB RID: 14827 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039EC RID: 14828 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039ED RID: 14829 RVA: 0x000678A0 File Offset: 0x00065AA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.RiskyBeast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.RiskyBeast> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.RiskyBeast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200049C RID: 1180
		public sealed class Timber : IState
		{
			// Token: 0x17000BF0 RID: 3056
			// (get) Token: 0x060039EE RID: 14830 RVA: 0x000678C9 File Offset: 0x00065AC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039EF RID: 14831 RVA: 0x000678D1 File Offset: 0x00065AD1
			internal Timber(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039F0 RID: 14832 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039F1 RID: 14833 RVA: 0x000678E9 File Offset: 0x00065AE9
			internal static AxieBeastBack.Timber Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Timber timber = new AxieBeastBack.Timber(path);
				timber.Replace(reader, false);
				return timber;
			}

			// Token: 0x060039F2 RID: 14834 RVA: 0x000678FC File Offset: 0x00065AFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039F3 RID: 14835 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039F4 RID: 14836 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060039F5 RID: 14837 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039F6 RID: 14838 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039F7 RID: 14839 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060039F8 RID: 14840 RVA: 0x00067914 File Offset: 0x00065B14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Timber>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Timber> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Timber>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200049D RID: 1181
		public sealed class Furball : IState
		{
			// Token: 0x17000BF1 RID: 3057
			// (get) Token: 0x060039F9 RID: 14841 RVA: 0x0006793D File Offset: 0x00065B3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060039FA RID: 14842 RVA: 0x00067945 File Offset: 0x00065B45
			internal Furball(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060039FB RID: 14843 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060039FC RID: 14844 RVA: 0x0006795D File Offset: 0x00065B5D
			internal static AxieBeastBack.Furball Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.Furball furball = new AxieBeastBack.Furball(path);
				furball.Replace(reader, false);
				return furball;
			}

			// Token: 0x060039FD RID: 14845 RVA: 0x00067970 File Offset: 0x00065B70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060039FE RID: 14846 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060039FF RID: 14847 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A00 RID: 14848 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A01 RID: 14849 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A02 RID: 14850 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A03 RID: 14851 RVA: 0x00067988 File Offset: 0x00065B88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.Furball>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.Furball> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.Furball>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200049E RID: 1182
		public sealed class PangolinSlayer : IState
		{
			// Token: 0x17000BF2 RID: 3058
			// (get) Token: 0x06003A04 RID: 14852 RVA: 0x000679B1 File Offset: 0x00065BB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003A05 RID: 14853 RVA: 0x000679B9 File Offset: 0x00065BB9
			internal PangolinSlayer(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003A06 RID: 14854 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003A07 RID: 14855 RVA: 0x000679D1 File Offset: 0x00065BD1
			internal static AxieBeastBack.PangolinSlayer Deserialize(IReader reader, Path path = null)
			{
				AxieBeastBack.PangolinSlayer pangolinSlayer = new AxieBeastBack.PangolinSlayer(path);
				pangolinSlayer.Replace(reader, false);
				return pangolinSlayer;
			}

			// Token: 0x06003A08 RID: 14856 RVA: 0x000679E4 File Offset: 0x00065BE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003A09 RID: 14857 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003A0A RID: 14858 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003A0B RID: 14859 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A0C RID: 14860 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A0D RID: 14861 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003A0E RID: 14862 RVA: 0x000679FC File Offset: 0x00065BFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBeastBack.PangolinSlayer>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBeastBack.PangolinSlayer> e = new FieldUpdateEventArgs<TValue, AxieBeastBack.PangolinSlayer>(tag, newValue, oldValue, this);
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
