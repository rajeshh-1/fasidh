using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005E4 RID: 1508
	public sealed class AxiePlantHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x0007EC21 File Offset: 0x0007CE21
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06004D0D RID: 19725 RVA: 0x0007EC29 File Offset: 0x0007CE29
		// (set) Token: 0x06004D0E RID: 19726 RVA: 0x0007EC31 File Offset: 0x0007CE31
		public uint Tag { get; set; }

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06004D0F RID: 19727 RVA: 0x0007EC3A File Offset: 0x0007CE3A
		// (set) Token: 0x06004D10 RID: 19728 RVA: 0x0007EC42 File Offset: 0x0007CE42
		public IState Variant { get; set; }

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06004D11 RID: 19729 RVA: 0x0007EC4B File Offset: 0x0007CE4B
		[JsonIgnore]
		public AxiePlantHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Unknown;
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x0007EC58 File Offset: 0x0007CE58
		[JsonIgnore]
		public AxiePlantHorn.BambooShoot BambooShootVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.BambooShoot;
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06004D13 RID: 19731 RVA: 0x0007EC65 File Offset: 0x0007CE65
		[JsonIgnore]
		public AxiePlantHorn.Beech BeechVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Beech;
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x0007EC72 File Offset: 0x0007CE72
		[JsonIgnore]
		public AxiePlantHorn.RoseBud RoseBudVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.RoseBud;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06004D15 RID: 19733 RVA: 0x0007EC7F File Offset: 0x0007CE7F
		[JsonIgnore]
		public AxiePlantHorn.StrawberryShortcake StrawberryShortcakeVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.StrawberryShortcake;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x0007EC8C File Offset: 0x0007CE8C
		[JsonIgnore]
		public AxiePlantHorn.Cactus CactusVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Cactus;
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06004D17 RID: 19735 RVA: 0x0007EC99 File Offset: 0x0007CE99
		[JsonIgnore]
		public AxiePlantHorn.Watermelon WatermelonVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Watermelon;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x0007ECA6 File Offset: 0x0007CEA6
		[JsonIgnore]
		public AxiePlantHorn.Persimmon PersimmonVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Persimmon;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06004D19 RID: 19737 RVA: 0x0007ECB3 File Offset: 0x0007CEB3
		[JsonIgnore]
		public AxiePlantHorn.Mandarine MandarineVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Mandarine;
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x0007ECC0 File Offset: 0x0007CEC0
		[JsonIgnore]
		public AxiePlantHorn.BalladOfTheShore BalladOfTheShoreVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.BalladOfTheShore;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06004D1B RID: 19739 RVA: 0x0007ECCD File Offset: 0x0007CECD
		[JsonIgnore]
		public AxiePlantHorn.NutRadar NutRadarVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.NutRadar;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x0007ECDA File Offset: 0x0007CEDA
		[JsonIgnore]
		public AxiePlantHorn.Lotus LotusVariant
		{
			get
			{
				return this.Variant as AxiePlantHorn.Lotus;
			}
		}

		// Token: 0x06004D1D RID: 19741 RVA: 0x0007ECE7 File Offset: 0x0007CEE7
		public AxiePlantHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004D1E RID: 19742 RVA: 0x0007ECF4 File Offset: 0x0007CEF4
		public AxiePlantHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantHorn.Persimmon(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantHorn.BambooShoot(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxiePlantHorn.Mandarine(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxiePlantHorn.Beech(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxiePlantHorn.BalladOfTheShore(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxiePlantHorn.RoseBud(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new AxiePlantHorn.NutRadar(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new AxiePlantHorn.StrawberryShortcake(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new AxiePlantHorn.Lotus(this.Path.GetNested(9U));
				return;
			case 10U:
				this.Variant = new AxiePlantHorn.Cactus(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxiePlantHorn.Watermelon(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxiePlantHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004D1F RID: 19743 RVA: 0x0007EE97 File Offset: 0x0007D097
		public static AxiePlantHorn NewUnknown(Path path = null)
		{
			return new AxiePlantHorn(path, 0U);
		}

		// Token: 0x06004D20 RID: 19744 RVA: 0x0007EEA0 File Offset: 0x0007D0A0
		public static AxiePlantHorn NewBambooShoot(Path path = null)
		{
			return new AxiePlantHorn(path, 2U);
		}

		// Token: 0x06004D21 RID: 19745 RVA: 0x0007EEA9 File Offset: 0x0007D0A9
		public static AxiePlantHorn NewBeech(Path path = null)
		{
			return new AxiePlantHorn(path, 4U);
		}

		// Token: 0x06004D22 RID: 19746 RVA: 0x0007EEB2 File Offset: 0x0007D0B2
		public static AxiePlantHorn NewRoseBud(Path path = null)
		{
			return new AxiePlantHorn(path, 6U);
		}

		// Token: 0x06004D23 RID: 19747 RVA: 0x0007EEBB File Offset: 0x0007D0BB
		public static AxiePlantHorn NewStrawberryShortcake(Path path = null)
		{
			return new AxiePlantHorn(path, 8U);
		}

		// Token: 0x06004D24 RID: 19748 RVA: 0x0007EEC4 File Offset: 0x0007D0C4
		public static AxiePlantHorn NewCactus(Path path = null)
		{
			return new AxiePlantHorn(path, 10U);
		}

		// Token: 0x06004D25 RID: 19749 RVA: 0x0007EECE File Offset: 0x0007D0CE
		public static AxiePlantHorn NewWatermelon(Path path = null)
		{
			return new AxiePlantHorn(path, 12U);
		}

		// Token: 0x06004D26 RID: 19750 RVA: 0x0007EED8 File Offset: 0x0007D0D8
		public static AxiePlantHorn NewPersimmon(Path path = null)
		{
			return new AxiePlantHorn(path, 1U);
		}

		// Token: 0x06004D27 RID: 19751 RVA: 0x0007EEE1 File Offset: 0x0007D0E1
		public static AxiePlantHorn NewMandarine(Path path = null)
		{
			return new AxiePlantHorn(path, 3U);
		}

		// Token: 0x06004D28 RID: 19752 RVA: 0x0007EEEA File Offset: 0x0007D0EA
		public static AxiePlantHorn NewBalladOfTheShore(Path path = null)
		{
			return new AxiePlantHorn(path, 5U);
		}

		// Token: 0x06004D29 RID: 19753 RVA: 0x0007EEF3 File Offset: 0x0007D0F3
		public static AxiePlantHorn NewNutRadar(Path path = null)
		{
			return new AxiePlantHorn(path, 7U);
		}

		// Token: 0x06004D2A RID: 19754 RVA: 0x0007EEFC File Offset: 0x0007D0FC
		public static AxiePlantHorn NewLotus(Path path = null)
		{
			return new AxiePlantHorn(path, 9U);
		}

		// Token: 0x140002C3 RID: 707
		// (add) Token: 0x06004D2B RID: 19755 RVA: 0x0007EF08 File Offset: 0x0007D108
		// (remove) Token: 0x06004D2C RID: 19756 RVA: 0x0007EF3C File Offset: 0x0007D13C
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantHorn>> OnUpdate;

		// Token: 0x06004D2D RID: 19757 RVA: 0x0007EF6F File Offset: 0x0007D16F
		public static void ClearUpdateHandlers()
		{
			AxiePlantHorn.OnUpdate = null;
		}

		// Token: 0x06004D2E RID: 19758 RVA: 0x0007EF77 File Offset: 0x0007D177
		public static AxiePlantHorn Deserialize(IReader reader, Path path = null)
		{
			AxiePlantHorn axiePlantHorn = new AxiePlantHorn(path);
			axiePlantHorn.Replace(reader, false);
			return axiePlantHorn;
		}

		// Token: 0x06004D2F RID: 19759 RVA: 0x0007EF88 File Offset: 0x0007D188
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

		// Token: 0x06004D30 RID: 19760 RVA: 0x0007F02E File Offset: 0x0007D22E
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004D31 RID: 19761 RVA: 0x0007F044 File Offset: 0x0007D244
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantHorn.Persimmon.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantHorn.BambooShoot.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxiePlantHorn.Mandarine.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantHorn.Beech.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxiePlantHorn.BalladOfTheShore.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxiePlantHorn.RoseBud.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, AxiePlantHorn.NutRadar.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantHorn.StrawberryShortcake.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, AxiePlantHorn.Lotus.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantHorn.Cactus.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxiePlantHorn.Watermelon.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004D32 RID: 19762 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D33 RID: 19763 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D34 RID: 19764 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004D35 RID: 19765 RVA: 0x0007F1EC File Offset: 0x0007D3EC
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantHorn> e = new VariantUpdateEventArgs<AxiePlantHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantHorn>> onUpdate = AxiePlantHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004D36 RID: 19766 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06004D38 RID: 19768 RVA: 0x0007F231 File Offset: 0x0007D431
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040015E3 RID: 5603
		public const uint UnknownTag = 0U;

		// Token: 0x040015E4 RID: 5604
		public const uint BambooShootTag = 2U;

		// Token: 0x040015E5 RID: 5605
		public const uint BeechTag = 4U;

		// Token: 0x040015E6 RID: 5606
		public const uint RoseBudTag = 6U;

		// Token: 0x040015E7 RID: 5607
		public const uint StrawberryShortcakeTag = 8U;

		// Token: 0x040015E8 RID: 5608
		public const uint CactusTag = 10U;

		// Token: 0x040015E9 RID: 5609
		public const uint WatermelonTag = 12U;

		// Token: 0x040015EA RID: 5610
		public const uint PersimmonTag = 1U;

		// Token: 0x040015EB RID: 5611
		public const uint MandarineTag = 3U;

		// Token: 0x040015EC RID: 5612
		public const uint BalladOfTheShoreTag = 5U;

		// Token: 0x040015ED RID: 5613
		public const uint NutRadarTag = 7U;

		// Token: 0x040015EE RID: 5614
		public const uint LotusTag = 9U;

		// Token: 0x020005E5 RID: 1509
		public sealed class Unknown : IState
		{
			// Token: 0x17000EEE RID: 3822
			// (get) Token: 0x06004D39 RID: 19769 RVA: 0x0007F239 File Offset: 0x0007D439
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D3A RID: 19770 RVA: 0x0007F241 File Offset: 0x0007D441
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D3B RID: 19771 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D3C RID: 19772 RVA: 0x0007F259 File Offset: 0x0007D459
			internal static AxiePlantHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Unknown unknown = new AxiePlantHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004D3D RID: 19773 RVA: 0x0007F26C File Offset: 0x0007D46C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D3E RID: 19774 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D3F RID: 19775 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D40 RID: 19776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D41 RID: 19777 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D42 RID: 19778 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D43 RID: 19779 RVA: 0x0007F284 File Offset: 0x0007D484
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E6 RID: 1510
		public sealed class BambooShoot : IState
		{
			// Token: 0x17000EEF RID: 3823
			// (get) Token: 0x06004D44 RID: 19780 RVA: 0x0007F2AD File Offset: 0x0007D4AD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D45 RID: 19781 RVA: 0x0007F2B5 File Offset: 0x0007D4B5
			internal BambooShoot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D46 RID: 19782 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D47 RID: 19783 RVA: 0x0007F2CD File Offset: 0x0007D4CD
			internal static AxiePlantHorn.BambooShoot Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.BambooShoot bambooShoot = new AxiePlantHorn.BambooShoot(path);
				bambooShoot.Replace(reader, false);
				return bambooShoot;
			}

			// Token: 0x06004D48 RID: 19784 RVA: 0x0007F2E0 File Offset: 0x0007D4E0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D49 RID: 19785 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D4A RID: 19786 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D4B RID: 19787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D4C RID: 19788 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D4D RID: 19789 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D4E RID: 19790 RVA: 0x0007F2F8 File Offset: 0x0007D4F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.BambooShoot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.BambooShoot> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.BambooShoot>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E7 RID: 1511
		public sealed class Beech : IState
		{
			// Token: 0x17000EF0 RID: 3824
			// (get) Token: 0x06004D4F RID: 19791 RVA: 0x0007F321 File Offset: 0x0007D521
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D50 RID: 19792 RVA: 0x0007F329 File Offset: 0x0007D529
			internal Beech(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D51 RID: 19793 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D52 RID: 19794 RVA: 0x0007F341 File Offset: 0x0007D541
			internal static AxiePlantHorn.Beech Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Beech beech = new AxiePlantHorn.Beech(path);
				beech.Replace(reader, false);
				return beech;
			}

			// Token: 0x06004D53 RID: 19795 RVA: 0x0007F354 File Offset: 0x0007D554
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D54 RID: 19796 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D55 RID: 19797 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D56 RID: 19798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D57 RID: 19799 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D58 RID: 19800 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D59 RID: 19801 RVA: 0x0007F36C File Offset: 0x0007D56C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Beech>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Beech> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Beech>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E8 RID: 1512
		public sealed class RoseBud : IState
		{
			// Token: 0x17000EF1 RID: 3825
			// (get) Token: 0x06004D5A RID: 19802 RVA: 0x0007F395 File Offset: 0x0007D595
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D5B RID: 19803 RVA: 0x0007F39D File Offset: 0x0007D59D
			internal RoseBud(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D5C RID: 19804 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D5D RID: 19805 RVA: 0x0007F3B5 File Offset: 0x0007D5B5
			internal static AxiePlantHorn.RoseBud Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.RoseBud roseBud = new AxiePlantHorn.RoseBud(path);
				roseBud.Replace(reader, false);
				return roseBud;
			}

			// Token: 0x06004D5E RID: 19806 RVA: 0x0007F3C8 File Offset: 0x0007D5C8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D5F RID: 19807 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D60 RID: 19808 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D61 RID: 19809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D62 RID: 19810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D63 RID: 19811 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D64 RID: 19812 RVA: 0x0007F3E0 File Offset: 0x0007D5E0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.RoseBud>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.RoseBud> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.RoseBud>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E9 RID: 1513
		public sealed class StrawberryShortcake : IState
		{
			// Token: 0x17000EF2 RID: 3826
			// (get) Token: 0x06004D65 RID: 19813 RVA: 0x0007F409 File Offset: 0x0007D609
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D66 RID: 19814 RVA: 0x0007F411 File Offset: 0x0007D611
			internal StrawberryShortcake(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D67 RID: 19815 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D68 RID: 19816 RVA: 0x0007F429 File Offset: 0x0007D629
			internal static AxiePlantHorn.StrawberryShortcake Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.StrawberryShortcake strawberryShortcake = new AxiePlantHorn.StrawberryShortcake(path);
				strawberryShortcake.Replace(reader, false);
				return strawberryShortcake;
			}

			// Token: 0x06004D69 RID: 19817 RVA: 0x0007F43C File Offset: 0x0007D63C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D6A RID: 19818 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D6B RID: 19819 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D6C RID: 19820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D6D RID: 19821 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D6E RID: 19822 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D6F RID: 19823 RVA: 0x0007F454 File Offset: 0x0007D654
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.StrawberryShortcake>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.StrawberryShortcake> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.StrawberryShortcake>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005EA RID: 1514
		public sealed class Cactus : IState
		{
			// Token: 0x17000EF3 RID: 3827
			// (get) Token: 0x06004D70 RID: 19824 RVA: 0x0007F47D File Offset: 0x0007D67D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D71 RID: 19825 RVA: 0x0007F485 File Offset: 0x0007D685
			internal Cactus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D72 RID: 19826 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D73 RID: 19827 RVA: 0x0007F49D File Offset: 0x0007D69D
			internal static AxiePlantHorn.Cactus Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Cactus cactus = new AxiePlantHorn.Cactus(path);
				cactus.Replace(reader, false);
				return cactus;
			}

			// Token: 0x06004D74 RID: 19828 RVA: 0x0007F4B0 File Offset: 0x0007D6B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D75 RID: 19829 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D76 RID: 19830 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D77 RID: 19831 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D78 RID: 19832 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D79 RID: 19833 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D7A RID: 19834 RVA: 0x0007F4C8 File Offset: 0x0007D6C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Cactus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Cactus> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Cactus>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005EB RID: 1515
		public sealed class Watermelon : IState
		{
			// Token: 0x17000EF4 RID: 3828
			// (get) Token: 0x06004D7B RID: 19835 RVA: 0x0007F4F1 File Offset: 0x0007D6F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D7C RID: 19836 RVA: 0x0007F4F9 File Offset: 0x0007D6F9
			internal Watermelon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D7D RID: 19837 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D7E RID: 19838 RVA: 0x0007F511 File Offset: 0x0007D711
			internal static AxiePlantHorn.Watermelon Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Watermelon watermelon = new AxiePlantHorn.Watermelon(path);
				watermelon.Replace(reader, false);
				return watermelon;
			}

			// Token: 0x06004D7F RID: 19839 RVA: 0x0007F524 File Offset: 0x0007D724
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D80 RID: 19840 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D81 RID: 19841 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D82 RID: 19842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D83 RID: 19843 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D84 RID: 19844 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D85 RID: 19845 RVA: 0x0007F53C File Offset: 0x0007D73C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Watermelon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Watermelon> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Watermelon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005EC RID: 1516
		public sealed class Persimmon : IState
		{
			// Token: 0x17000EF5 RID: 3829
			// (get) Token: 0x06004D86 RID: 19846 RVA: 0x0007F565 File Offset: 0x0007D765
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D87 RID: 19847 RVA: 0x0007F56D File Offset: 0x0007D76D
			internal Persimmon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D88 RID: 19848 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D89 RID: 19849 RVA: 0x0007F585 File Offset: 0x0007D785
			internal static AxiePlantHorn.Persimmon Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Persimmon persimmon = new AxiePlantHorn.Persimmon(path);
				persimmon.Replace(reader, false);
				return persimmon;
			}

			// Token: 0x06004D8A RID: 19850 RVA: 0x0007F598 File Offset: 0x0007D798
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D8B RID: 19851 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D8C RID: 19852 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D8D RID: 19853 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D8E RID: 19854 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D8F RID: 19855 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D90 RID: 19856 RVA: 0x0007F5B0 File Offset: 0x0007D7B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Persimmon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Persimmon> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Persimmon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005ED RID: 1517
		public sealed class Mandarine : IState
		{
			// Token: 0x17000EF6 RID: 3830
			// (get) Token: 0x06004D91 RID: 19857 RVA: 0x0007F5D9 File Offset: 0x0007D7D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D92 RID: 19858 RVA: 0x0007F5E1 File Offset: 0x0007D7E1
			internal Mandarine(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D93 RID: 19859 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D94 RID: 19860 RVA: 0x0007F5F9 File Offset: 0x0007D7F9
			internal static AxiePlantHorn.Mandarine Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Mandarine mandarine = new AxiePlantHorn.Mandarine(path);
				mandarine.Replace(reader, false);
				return mandarine;
			}

			// Token: 0x06004D95 RID: 19861 RVA: 0x0007F60C File Offset: 0x0007D80C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D96 RID: 19862 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D97 RID: 19863 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D98 RID: 19864 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D99 RID: 19865 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D9A RID: 19866 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D9B RID: 19867 RVA: 0x0007F624 File Offset: 0x0007D824
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Mandarine>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Mandarine> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Mandarine>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005EE RID: 1518
		public sealed class BalladOfTheShore : IState
		{
			// Token: 0x17000EF7 RID: 3831
			// (get) Token: 0x06004D9C RID: 19868 RVA: 0x0007F64D File Offset: 0x0007D84D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D9D RID: 19869 RVA: 0x0007F655 File Offset: 0x0007D855
			internal BalladOfTheShore(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D9E RID: 19870 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D9F RID: 19871 RVA: 0x0007F66D File Offset: 0x0007D86D
			internal static AxiePlantHorn.BalladOfTheShore Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.BalladOfTheShore balladOfTheShore = new AxiePlantHorn.BalladOfTheShore(path);
				balladOfTheShore.Replace(reader, false);
				return balladOfTheShore;
			}

			// Token: 0x06004DA0 RID: 19872 RVA: 0x0007F680 File Offset: 0x0007D880
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DA1 RID: 19873 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DA2 RID: 19874 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DA3 RID: 19875 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DA4 RID: 19876 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DA5 RID: 19877 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DA6 RID: 19878 RVA: 0x0007F698 File Offset: 0x0007D898
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.BalladOfTheShore>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.BalladOfTheShore> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.BalladOfTheShore>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005EF RID: 1519
		public sealed class NutRadar : IState
		{
			// Token: 0x17000EF8 RID: 3832
			// (get) Token: 0x06004DA7 RID: 19879 RVA: 0x0007F6C1 File Offset: 0x0007D8C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004DA8 RID: 19880 RVA: 0x0007F6C9 File Offset: 0x0007D8C9
			internal NutRadar(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004DA9 RID: 19881 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004DAA RID: 19882 RVA: 0x0007F6E1 File Offset: 0x0007D8E1
			internal static AxiePlantHorn.NutRadar Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.NutRadar nutRadar = new AxiePlantHorn.NutRadar(path);
				nutRadar.Replace(reader, false);
				return nutRadar;
			}

			// Token: 0x06004DAB RID: 19883 RVA: 0x0007F6F4 File Offset: 0x0007D8F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DAC RID: 19884 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DAD RID: 19885 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DAE RID: 19886 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DAF RID: 19887 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DB0 RID: 19888 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DB1 RID: 19889 RVA: 0x0007F70C File Offset: 0x0007D90C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.NutRadar>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.NutRadar> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.NutRadar>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005F0 RID: 1520
		public sealed class Lotus : IState
		{
			// Token: 0x17000EF9 RID: 3833
			// (get) Token: 0x06004DB2 RID: 19890 RVA: 0x0007F735 File Offset: 0x0007D935
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004DB3 RID: 19891 RVA: 0x0007F73D File Offset: 0x0007D93D
			internal Lotus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004DB4 RID: 19892 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004DB5 RID: 19893 RVA: 0x0007F755 File Offset: 0x0007D955
			internal static AxiePlantHorn.Lotus Deserialize(IReader reader, Path path = null)
			{
				AxiePlantHorn.Lotus lotus = new AxiePlantHorn.Lotus(path);
				lotus.Replace(reader, false);
				return lotus;
			}

			// Token: 0x06004DB6 RID: 19894 RVA: 0x0007F768 File Offset: 0x0007D968
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004DB7 RID: 19895 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004DB8 RID: 19896 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004DB9 RID: 19897 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DBA RID: 19898 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DBB RID: 19899 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004DBC RID: 19900 RVA: 0x0007F780 File Offset: 0x0007D980
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantHorn.Lotus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantHorn.Lotus> e = new FieldUpdateEventArgs<TValue, AxiePlantHorn.Lotus>(tag, newValue, oldValue, this);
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
