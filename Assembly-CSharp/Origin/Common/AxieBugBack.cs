using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200051F RID: 1311
	public sealed class AxieBugBack : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06004148 RID: 16712 RVA: 0x000703E8 File Offset: 0x0006E5E8
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06004149 RID: 16713 RVA: 0x000703F0 File Offset: 0x0006E5F0
		// (set) Token: 0x0600414A RID: 16714 RVA: 0x000703F8 File Offset: 0x0006E5F8
		public uint Tag { get; set; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x0600414B RID: 16715 RVA: 0x00070401 File Offset: 0x0006E601
		// (set) Token: 0x0600414C RID: 16716 RVA: 0x00070409 File Offset: 0x0006E609
		public IState Variant { get; set; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x0600414D RID: 16717 RVA: 0x00070412 File Offset: 0x0006E612
		[JsonIgnore]
		public AxieBugBack.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugBack.Unknown;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x0600414E RID: 16718 RVA: 0x0007041F File Offset: 0x0006E61F
		[JsonIgnore]
		public AxieBugBack.SnailShell SnailShellVariant
		{
			get
			{
				return this.Variant as AxieBugBack.SnailShell;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x0007042C File Offset: 0x0006E62C
		[JsonIgnore]
		public AxieBugBack.GarishWorm GarishWormVariant
		{
			get
			{
				return this.Variant as AxieBugBack.GarishWorm;
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06004150 RID: 16720 RVA: 0x00070439 File Offset: 0x0006E639
		[JsonIgnore]
		public AxieBugBack.BuzzBuzz BuzzBuzzVariant
		{
			get
			{
				return this.Variant as AxieBugBack.BuzzBuzz;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x00070446 File Offset: 0x0006E646
		[JsonIgnore]
		public AxieBugBack.Sandal SandalVariant
		{
			get
			{
				return this.Variant as AxieBugBack.Sandal;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06004152 RID: 16722 RVA: 0x00070453 File Offset: 0x0006E653
		[JsonIgnore]
		public AxieBugBack.Scarab ScarabVariant
		{
			get
			{
				return this.Variant as AxieBugBack.Scarab;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06004153 RID: 16723 RVA: 0x00070460 File Offset: 0x0006E660
		[JsonIgnore]
		public AxieBugBack.SpikyWing SpikyWingVariant
		{
			get
			{
				return this.Variant as AxieBugBack.SpikyWing;
			}
		}

		// Token: 0x06004154 RID: 16724 RVA: 0x0007046D File Offset: 0x0006E66D
		public AxieBugBack(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x00070478 File Offset: 0x0006E678
		public AxieBugBack(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugBack.Unknown(this.Path.GetNested(0U));
				return;
			case 2U:
				this.Variant = new AxieBugBack.SnailShell(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBugBack.GarishWorm(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBugBack.BuzzBuzz(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBugBack.Sandal(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugBack.Scarab(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBugBack.SpikyWing(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBugBack.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x000705A2 File Offset: 0x0006E7A2
		public static AxieBugBack NewUnknown(Path path = null)
		{
			return new AxieBugBack(path, 0U);
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x000705AB File Offset: 0x0006E7AB
		public static AxieBugBack NewSnailShell(Path path = null)
		{
			return new AxieBugBack(path, 2U);
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x000705B4 File Offset: 0x0006E7B4
		public static AxieBugBack NewGarishWorm(Path path = null)
		{
			return new AxieBugBack(path, 4U);
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x000705BD File Offset: 0x0006E7BD
		public static AxieBugBack NewBuzzBuzz(Path path = null)
		{
			return new AxieBugBack(path, 6U);
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x000705C6 File Offset: 0x0006E7C6
		public static AxieBugBack NewSandal(Path path = null)
		{
			return new AxieBugBack(path, 8U);
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x000705CF File Offset: 0x0006E7CF
		public static AxieBugBack NewScarab(Path path = null)
		{
			return new AxieBugBack(path, 10U);
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x000705D9 File Offset: 0x0006E7D9
		public static AxieBugBack NewSpikyWing(Path path = null)
		{
			return new AxieBugBack(path, 12U);
		}

		// Token: 0x1400027C RID: 636
		// (add) Token: 0x0600415D RID: 16733 RVA: 0x000705E4 File Offset: 0x0006E7E4
		// (remove) Token: 0x0600415E RID: 16734 RVA: 0x00070618 File Offset: 0x0006E818
		public static event EventHandler<VariantUpdateEventArgs<AxieBugBack>> OnUpdate;

		// Token: 0x0600415F RID: 16735 RVA: 0x0007064B File Offset: 0x0006E84B
		public static void ClearUpdateHandlers()
		{
			AxieBugBack.OnUpdate = null;
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x00070653 File Offset: 0x0006E853
		public static AxieBugBack Deserialize(IReader reader, Path path = null)
		{
			AxieBugBack axieBugBack = new AxieBugBack(path);
			axieBugBack.Replace(reader, false);
			return axieBugBack;
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x00070664 File Offset: 0x0006E864
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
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

		// Token: 0x06004162 RID: 16738 RVA: 0x000706E7 File Offset: 0x0006E8E7
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x000706FC File Offset: 0x0006E8FC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugBack.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugBack.SnailShell.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugBack.GarishWorm.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBugBack.BuzzBuzz.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugBack.Sandal.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugBack.Scarab.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBugBack.SpikyWing.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x00070818 File Offset: 0x0006EA18
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugBack> e = new VariantUpdateEventArgs<AxieBugBack>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugBack>> onUpdate = AxieBugBack.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x0006363D File Offset: 0x0006183D
		public AxiePartType PartType()
		{
			return AxiePartType.NewBack(null);
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x00070865 File Offset: 0x0006EA65
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040013CD RID: 5069
		public const uint UnknownTag = 0U;

		// Token: 0x040013CE RID: 5070
		public const uint SnailShellTag = 2U;

		// Token: 0x040013CF RID: 5071
		public const uint GarishWormTag = 4U;

		// Token: 0x040013D0 RID: 5072
		public const uint BuzzBuzzTag = 6U;

		// Token: 0x040013D1 RID: 5073
		public const uint SandalTag = 8U;

		// Token: 0x040013D2 RID: 5074
		public const uint ScarabTag = 10U;

		// Token: 0x040013D3 RID: 5075
		public const uint SpikyWingTag = 12U;

		// Token: 0x02000520 RID: 1312
		public sealed class Unknown : IState
		{
			// Token: 0x17000D19 RID: 3353
			// (get) Token: 0x0600416B RID: 16747 RVA: 0x0007086D File Offset: 0x0006EA6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600416C RID: 16748 RVA: 0x00070875 File Offset: 0x0006EA75
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600416D RID: 16749 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600416E RID: 16750 RVA: 0x0007088D File Offset: 0x0006EA8D
			internal static AxieBugBack.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.Unknown unknown = new AxieBugBack.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600416F RID: 16751 RVA: 0x000708A0 File Offset: 0x0006EAA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004170 RID: 16752 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004171 RID: 16753 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004172 RID: 16754 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004173 RID: 16755 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004174 RID: 16756 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004175 RID: 16757 RVA: 0x000708B8 File Offset: 0x0006EAB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugBack.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000521 RID: 1313
		public sealed class SnailShell : IState
		{
			// Token: 0x17000D1A RID: 3354
			// (get) Token: 0x06004176 RID: 16758 RVA: 0x000708E1 File Offset: 0x0006EAE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004177 RID: 16759 RVA: 0x000708E9 File Offset: 0x0006EAE9
			internal SnailShell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004178 RID: 16760 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004179 RID: 16761 RVA: 0x00070901 File Offset: 0x0006EB01
			internal static AxieBugBack.SnailShell Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.SnailShell snailShell = new AxieBugBack.SnailShell(path);
				snailShell.Replace(reader, false);
				return snailShell;
			}

			// Token: 0x0600417A RID: 16762 RVA: 0x00070914 File Offset: 0x0006EB14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600417B RID: 16763 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600417C RID: 16764 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600417D RID: 16765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600417E RID: 16766 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600417F RID: 16767 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004180 RID: 16768 RVA: 0x0007092C File Offset: 0x0006EB2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.SnailShell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.SnailShell> e = new FieldUpdateEventArgs<TValue, AxieBugBack.SnailShell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000522 RID: 1314
		public sealed class GarishWorm : IState
		{
			// Token: 0x17000D1B RID: 3355
			// (get) Token: 0x06004181 RID: 16769 RVA: 0x00070955 File Offset: 0x0006EB55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004182 RID: 16770 RVA: 0x0007095D File Offset: 0x0006EB5D
			internal GarishWorm(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004183 RID: 16771 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004184 RID: 16772 RVA: 0x00070975 File Offset: 0x0006EB75
			internal static AxieBugBack.GarishWorm Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.GarishWorm garishWorm = new AxieBugBack.GarishWorm(path);
				garishWorm.Replace(reader, false);
				return garishWorm;
			}

			// Token: 0x06004185 RID: 16773 RVA: 0x00070988 File Offset: 0x0006EB88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004186 RID: 16774 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004187 RID: 16775 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004188 RID: 16776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004189 RID: 16777 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600418A RID: 16778 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600418B RID: 16779 RVA: 0x000709A0 File Offset: 0x0006EBA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.GarishWorm>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.GarishWorm> e = new FieldUpdateEventArgs<TValue, AxieBugBack.GarishWorm>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000523 RID: 1315
		public sealed class BuzzBuzz : IState
		{
			// Token: 0x17000D1C RID: 3356
			// (get) Token: 0x0600418C RID: 16780 RVA: 0x000709C9 File Offset: 0x0006EBC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600418D RID: 16781 RVA: 0x000709D1 File Offset: 0x0006EBD1
			internal BuzzBuzz(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600418E RID: 16782 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600418F RID: 16783 RVA: 0x000709E9 File Offset: 0x0006EBE9
			internal static AxieBugBack.BuzzBuzz Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.BuzzBuzz buzzBuzz = new AxieBugBack.BuzzBuzz(path);
				buzzBuzz.Replace(reader, false);
				return buzzBuzz;
			}

			// Token: 0x06004190 RID: 16784 RVA: 0x000709FC File Offset: 0x0006EBFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004191 RID: 16785 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004192 RID: 16786 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004193 RID: 16787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004194 RID: 16788 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004195 RID: 16789 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004196 RID: 16790 RVA: 0x00070A14 File Offset: 0x0006EC14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.BuzzBuzz>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.BuzzBuzz> e = new FieldUpdateEventArgs<TValue, AxieBugBack.BuzzBuzz>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000524 RID: 1316
		public sealed class Sandal : IState
		{
			// Token: 0x17000D1D RID: 3357
			// (get) Token: 0x06004197 RID: 16791 RVA: 0x00070A3D File Offset: 0x0006EC3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004198 RID: 16792 RVA: 0x00070A45 File Offset: 0x0006EC45
			internal Sandal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004199 RID: 16793 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600419A RID: 16794 RVA: 0x00070A5D File Offset: 0x0006EC5D
			internal static AxieBugBack.Sandal Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.Sandal sandal = new AxieBugBack.Sandal(path);
				sandal.Replace(reader, false);
				return sandal;
			}

			// Token: 0x0600419B RID: 16795 RVA: 0x00070A70 File Offset: 0x0006EC70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600419C RID: 16796 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600419D RID: 16797 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600419E RID: 16798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600419F RID: 16799 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041A0 RID: 16800 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041A1 RID: 16801 RVA: 0x00070A88 File Offset: 0x0006EC88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.Sandal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.Sandal> e = new FieldUpdateEventArgs<TValue, AxieBugBack.Sandal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000525 RID: 1317
		public sealed class Scarab : IState
		{
			// Token: 0x17000D1E RID: 3358
			// (get) Token: 0x060041A2 RID: 16802 RVA: 0x00070AB1 File Offset: 0x0006ECB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060041A3 RID: 16803 RVA: 0x00070AB9 File Offset: 0x0006ECB9
			internal Scarab(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060041A4 RID: 16804 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060041A5 RID: 16805 RVA: 0x00070AD1 File Offset: 0x0006ECD1
			internal static AxieBugBack.Scarab Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.Scarab scarab = new AxieBugBack.Scarab(path);
				scarab.Replace(reader, false);
				return scarab;
			}

			// Token: 0x060041A6 RID: 16806 RVA: 0x00070AE4 File Offset: 0x0006ECE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060041A7 RID: 16807 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060041A8 RID: 16808 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060041A9 RID: 16809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041AA RID: 16810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041AB RID: 16811 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041AC RID: 16812 RVA: 0x00070AFC File Offset: 0x0006ECFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.Scarab>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.Scarab> e = new FieldUpdateEventArgs<TValue, AxieBugBack.Scarab>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000526 RID: 1318
		public sealed class SpikyWing : IState
		{
			// Token: 0x17000D1F RID: 3359
			// (get) Token: 0x060041AD RID: 16813 RVA: 0x00070B25 File Offset: 0x0006ED25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060041AE RID: 16814 RVA: 0x00070B2D File Offset: 0x0006ED2D
			internal SpikyWing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060041AF RID: 16815 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060041B0 RID: 16816 RVA: 0x00070B45 File Offset: 0x0006ED45
			internal static AxieBugBack.SpikyWing Deserialize(IReader reader, Path path = null)
			{
				AxieBugBack.SpikyWing spikyWing = new AxieBugBack.SpikyWing(path);
				spikyWing.Replace(reader, false);
				return spikyWing;
			}

			// Token: 0x060041B1 RID: 16817 RVA: 0x00070B58 File Offset: 0x0006ED58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060041B2 RID: 16818 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060041B3 RID: 16819 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060041B4 RID: 16820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041B5 RID: 16821 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041B6 RID: 16822 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041B7 RID: 16823 RVA: 0x00070B70 File Offset: 0x0006ED70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugBack.SpikyWing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugBack.SpikyWing> e = new FieldUpdateEventArgs<TValue, AxieBugBack.SpikyWing>(tag, newValue, oldValue, this);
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
