using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000527 RID: 1319
	public sealed class AxieBugEars : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x060041B8 RID: 16824 RVA: 0x00070B99 File Offset: 0x0006ED99
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x00070BA1 File Offset: 0x0006EDA1
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x00070BA9 File Offset: 0x0006EDA9
		public uint Tag { get; set; }

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x00070BB2 File Offset: 0x0006EDB2
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x00070BBA File Offset: 0x0006EDBA
		public IState Variant { get; set; }

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x00070BC3 File Offset: 0x0006EDC3
		[JsonIgnore]
		public AxieBugEars.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Unknown;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x060041BE RID: 16830 RVA: 0x00070BD0 File Offset: 0x0006EDD0
		[JsonIgnore]
		public AxieBugEars.Larva LarvaVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Larva;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x060041BF RID: 16831 RVA: 0x00070BDD File Offset: 0x0006EDDD
		[JsonIgnore]
		public AxieBugEars.BeetleSpike BeetleSpikeVariant
		{
			get
			{
				return this.Variant as AxieBugEars.BeetleSpike;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x00070BEA File Offset: 0x0006EDEA
		[JsonIgnore]
		public AxieBugEars.EarBreathing EarBreathingVariant
		{
			get
			{
				return this.Variant as AxieBugEars.EarBreathing;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x060041C1 RID: 16833 RVA: 0x00070BF7 File Offset: 0x0006EDF7
		[JsonIgnore]
		public AxieBugEars.LeafBug LeafBugVariant
		{
			get
			{
				return this.Variant as AxieBugEars.LeafBug;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x00070C04 File Offset: 0x0006EE04
		[JsonIgnore]
		public AxieBugEars.Tassels TasselsVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Tassels;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x060041C3 RID: 16835 RVA: 0x00070C11 File Offset: 0x0006EE11
		[JsonIgnore]
		public AxieBugEars.Earwing EarwingVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Earwing;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x060041C4 RID: 16836 RVA: 0x00070C1E File Offset: 0x0006EE1E
		[JsonIgnore]
		public AxieBugEars.Termites TermitesVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Termites;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x00070C2B File Offset: 0x0006EE2B
		[JsonIgnore]
		public AxieBugEars.Brimstone BrimstoneVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Brimstone;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x060041C6 RID: 16838 RVA: 0x00070C38 File Offset: 0x0006EE38
		[JsonIgnore]
		public AxieBugEars.Maggot MaggotVariant
		{
			get
			{
				return this.Variant as AxieBugEars.Maggot;
			}
		}

		// Token: 0x060041C7 RID: 16839 RVA: 0x00070C45 File Offset: 0x0006EE45
		public AxieBugEars(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060041C8 RID: 16840 RVA: 0x00070C50 File Offset: 0x0006EE50
		public AxieBugEars(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBugEars.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBugEars.Termites(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBugEars.Larva(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieBugEars.Brimstone(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieBugEars.BeetleSpike(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieBugEars.Maggot(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new AxieBugEars.EarBreathing(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBugEars.LeafBug(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBugEars.Tassels(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBugEars.Earwing(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBugEars.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x00070DC2 File Offset: 0x0006EFC2
		public static AxieBugEars NewUnknown(Path path = null)
		{
			return new AxieBugEars(path, 0U);
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x00070DCB File Offset: 0x0006EFCB
		public static AxieBugEars NewLarva(Path path = null)
		{
			return new AxieBugEars(path, 2U);
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x00070DD4 File Offset: 0x0006EFD4
		public static AxieBugEars NewBeetleSpike(Path path = null)
		{
			return new AxieBugEars(path, 4U);
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x00070DDD File Offset: 0x0006EFDD
		public static AxieBugEars NewEarBreathing(Path path = null)
		{
			return new AxieBugEars(path, 6U);
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x00070DE6 File Offset: 0x0006EFE6
		public static AxieBugEars NewLeafBug(Path path = null)
		{
			return new AxieBugEars(path, 8U);
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x00070DEF File Offset: 0x0006EFEF
		public static AxieBugEars NewTassels(Path path = null)
		{
			return new AxieBugEars(path, 10U);
		}

		// Token: 0x060041CF RID: 16847 RVA: 0x00070DF9 File Offset: 0x0006EFF9
		public static AxieBugEars NewEarwing(Path path = null)
		{
			return new AxieBugEars(path, 12U);
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x00070E03 File Offset: 0x0006F003
		public static AxieBugEars NewTermites(Path path = null)
		{
			return new AxieBugEars(path, 1U);
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x00070E0C File Offset: 0x0006F00C
		public static AxieBugEars NewBrimstone(Path path = null)
		{
			return new AxieBugEars(path, 3U);
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x00070E15 File Offset: 0x0006F015
		public static AxieBugEars NewMaggot(Path path = null)
		{
			return new AxieBugEars(path, 5U);
		}

		// Token: 0x1400027D RID: 637
		// (add) Token: 0x060041D3 RID: 16851 RVA: 0x00070E20 File Offset: 0x0006F020
		// (remove) Token: 0x060041D4 RID: 16852 RVA: 0x00070E54 File Offset: 0x0006F054
		public static event EventHandler<VariantUpdateEventArgs<AxieBugEars>> OnUpdate;

		// Token: 0x060041D5 RID: 16853 RVA: 0x00070E87 File Offset: 0x0006F087
		public static void ClearUpdateHandlers()
		{
			AxieBugEars.OnUpdate = null;
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x00070E8F File Offset: 0x0006F08F
		public static AxieBugEars Deserialize(IReader reader, Path path = null)
		{
			AxieBugEars axieBugEars = new AxieBugEars(path);
			axieBugEars.Replace(reader, false);
			return axieBugEars;
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x00070EA0 File Offset: 0x0006F0A0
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			case 12U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x00070F38 File Offset: 0x0006F138
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x00070F4C File Offset: 0x0006F14C
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBugEars.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBugEars.Termites.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBugEars.Larva.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieBugEars.Brimstone.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBugEars.BeetleSpike.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieBugEars.Maggot.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBugEars.EarBreathing.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBugEars.LeafBug.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBugEars.Tassels.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBugEars.Earwing.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x000710BC File Offset: 0x0006F2BC
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBugEars> e = new VariantUpdateEventArgs<AxieBugEars>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBugEars>> onUpdate = AxieBugEars.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x0007085D File Offset: 0x0006EA5D
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBug(null);
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x00063E41 File Offset: 0x00062041
		public AxiePartType PartType()
		{
			return AxiePartType.NewEars(null);
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x00071101 File Offset: 0x0006F301
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040013DF RID: 5087
		public const uint UnknownTag = 0U;

		// Token: 0x040013E0 RID: 5088
		public const uint LarvaTag = 2U;

		// Token: 0x040013E1 RID: 5089
		public const uint BeetleSpikeTag = 4U;

		// Token: 0x040013E2 RID: 5090
		public const uint EarBreathingTag = 6U;

		// Token: 0x040013E3 RID: 5091
		public const uint LeafBugTag = 8U;

		// Token: 0x040013E4 RID: 5092
		public const uint TasselsTag = 10U;

		// Token: 0x040013E5 RID: 5093
		public const uint EarwingTag = 12U;

		// Token: 0x040013E6 RID: 5094
		public const uint TermitesTag = 1U;

		// Token: 0x040013E7 RID: 5095
		public const uint BrimstoneTag = 3U;

		// Token: 0x040013E8 RID: 5096
		public const uint MaggotTag = 5U;

		// Token: 0x02000528 RID: 1320
		public sealed class Unknown : IState
		{
			// Token: 0x17000D2D RID: 3373
			// (get) Token: 0x060041E1 RID: 16865 RVA: 0x00071109 File Offset: 0x0006F309
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060041E2 RID: 16866 RVA: 0x00071111 File Offset: 0x0006F311
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060041E3 RID: 16867 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060041E4 RID: 16868 RVA: 0x00071129 File Offset: 0x0006F329
			internal static AxieBugEars.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Unknown unknown = new AxieBugEars.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060041E5 RID: 16869 RVA: 0x0007113C File Offset: 0x0006F33C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060041E6 RID: 16870 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060041E7 RID: 16871 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060041E8 RID: 16872 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041E9 RID: 16873 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041EA RID: 16874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041EB RID: 16875 RVA: 0x00071154 File Offset: 0x0006F354
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000529 RID: 1321
		public sealed class Larva : IState
		{
			// Token: 0x17000D2E RID: 3374
			// (get) Token: 0x060041EC RID: 16876 RVA: 0x0007117D File Offset: 0x0006F37D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060041ED RID: 16877 RVA: 0x00071185 File Offset: 0x0006F385
			internal Larva(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060041EE RID: 16878 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060041EF RID: 16879 RVA: 0x0007119D File Offset: 0x0006F39D
			internal static AxieBugEars.Larva Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Larva larva = new AxieBugEars.Larva(path);
				larva.Replace(reader, false);
				return larva;
			}

			// Token: 0x060041F0 RID: 16880 RVA: 0x000711B0 File Offset: 0x0006F3B0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060041F1 RID: 16881 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060041F2 RID: 16882 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060041F3 RID: 16883 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041F4 RID: 16884 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041F5 RID: 16885 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041F6 RID: 16886 RVA: 0x000711C8 File Offset: 0x0006F3C8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Larva>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Larva> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Larva>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052A RID: 1322
		public sealed class BeetleSpike : IState
		{
			// Token: 0x17000D2F RID: 3375
			// (get) Token: 0x060041F7 RID: 16887 RVA: 0x000711F1 File Offset: 0x0006F3F1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060041F8 RID: 16888 RVA: 0x000711F9 File Offset: 0x0006F3F9
			internal BeetleSpike(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060041F9 RID: 16889 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060041FA RID: 16890 RVA: 0x00071211 File Offset: 0x0006F411
			internal static AxieBugEars.BeetleSpike Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.BeetleSpike beetleSpike = new AxieBugEars.BeetleSpike(path);
				beetleSpike.Replace(reader, false);
				return beetleSpike;
			}

			// Token: 0x060041FB RID: 16891 RVA: 0x00071224 File Offset: 0x0006F424
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060041FC RID: 16892 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060041FD RID: 16893 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060041FE RID: 16894 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060041FF RID: 16895 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004200 RID: 16896 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004201 RID: 16897 RVA: 0x0007123C File Offset: 0x0006F43C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.BeetleSpike>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.BeetleSpike> e = new FieldUpdateEventArgs<TValue, AxieBugEars.BeetleSpike>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052B RID: 1323
		public sealed class EarBreathing : IState
		{
			// Token: 0x17000D30 RID: 3376
			// (get) Token: 0x06004202 RID: 16898 RVA: 0x00071265 File Offset: 0x0006F465
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004203 RID: 16899 RVA: 0x0007126D File Offset: 0x0006F46D
			internal EarBreathing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004204 RID: 16900 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004205 RID: 16901 RVA: 0x00071285 File Offset: 0x0006F485
			internal static AxieBugEars.EarBreathing Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.EarBreathing earBreathing = new AxieBugEars.EarBreathing(path);
				earBreathing.Replace(reader, false);
				return earBreathing;
			}

			// Token: 0x06004206 RID: 16902 RVA: 0x00071298 File Offset: 0x0006F498
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004207 RID: 16903 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004208 RID: 16904 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004209 RID: 16905 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600420A RID: 16906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600420B RID: 16907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600420C RID: 16908 RVA: 0x000712B0 File Offset: 0x0006F4B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.EarBreathing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.EarBreathing> e = new FieldUpdateEventArgs<TValue, AxieBugEars.EarBreathing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052C RID: 1324
		public sealed class LeafBug : IState
		{
			// Token: 0x17000D31 RID: 3377
			// (get) Token: 0x0600420D RID: 16909 RVA: 0x000712D9 File Offset: 0x0006F4D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600420E RID: 16910 RVA: 0x000712E1 File Offset: 0x0006F4E1
			internal LeafBug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600420F RID: 16911 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004210 RID: 16912 RVA: 0x000712F9 File Offset: 0x0006F4F9
			internal static AxieBugEars.LeafBug Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.LeafBug leafBug = new AxieBugEars.LeafBug(path);
				leafBug.Replace(reader, false);
				return leafBug;
			}

			// Token: 0x06004211 RID: 16913 RVA: 0x0007130C File Offset: 0x0006F50C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004212 RID: 16914 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004213 RID: 16915 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004214 RID: 16916 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004215 RID: 16917 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004216 RID: 16918 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004217 RID: 16919 RVA: 0x00071324 File Offset: 0x0006F524
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.LeafBug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.LeafBug> e = new FieldUpdateEventArgs<TValue, AxieBugEars.LeafBug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052D RID: 1325
		public sealed class Tassels : IState
		{
			// Token: 0x17000D32 RID: 3378
			// (get) Token: 0x06004218 RID: 16920 RVA: 0x0007134D File Offset: 0x0006F54D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004219 RID: 16921 RVA: 0x00071355 File Offset: 0x0006F555
			internal Tassels(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600421A RID: 16922 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600421B RID: 16923 RVA: 0x0007136D File Offset: 0x0006F56D
			internal static AxieBugEars.Tassels Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Tassels tassels = new AxieBugEars.Tassels(path);
				tassels.Replace(reader, false);
				return tassels;
			}

			// Token: 0x0600421C RID: 16924 RVA: 0x00071380 File Offset: 0x0006F580
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600421D RID: 16925 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600421E RID: 16926 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600421F RID: 16927 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004220 RID: 16928 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004221 RID: 16929 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004222 RID: 16930 RVA: 0x00071398 File Offset: 0x0006F598
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Tassels>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Tassels> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Tassels>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052E RID: 1326
		public sealed class Earwing : IState
		{
			// Token: 0x17000D33 RID: 3379
			// (get) Token: 0x06004223 RID: 16931 RVA: 0x000713C1 File Offset: 0x0006F5C1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004224 RID: 16932 RVA: 0x000713C9 File Offset: 0x0006F5C9
			internal Earwing(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004225 RID: 16933 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004226 RID: 16934 RVA: 0x000713E1 File Offset: 0x0006F5E1
			internal static AxieBugEars.Earwing Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Earwing earwing = new AxieBugEars.Earwing(path);
				earwing.Replace(reader, false);
				return earwing;
			}

			// Token: 0x06004227 RID: 16935 RVA: 0x000713F4 File Offset: 0x0006F5F4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004228 RID: 16936 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004229 RID: 16937 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600422A RID: 16938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600422B RID: 16939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600422C RID: 16940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600422D RID: 16941 RVA: 0x0007140C File Offset: 0x0006F60C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Earwing>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Earwing> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Earwing>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200052F RID: 1327
		public sealed class Termites : IState
		{
			// Token: 0x17000D34 RID: 3380
			// (get) Token: 0x0600422E RID: 16942 RVA: 0x00071435 File Offset: 0x0006F635
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600422F RID: 16943 RVA: 0x0007143D File Offset: 0x0006F63D
			internal Termites(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004230 RID: 16944 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004231 RID: 16945 RVA: 0x00071455 File Offset: 0x0006F655
			internal static AxieBugEars.Termites Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Termites termites = new AxieBugEars.Termites(path);
				termites.Replace(reader, false);
				return termites;
			}

			// Token: 0x06004232 RID: 16946 RVA: 0x00071468 File Offset: 0x0006F668
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004233 RID: 16947 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004234 RID: 16948 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004235 RID: 16949 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004236 RID: 16950 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004237 RID: 16951 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004238 RID: 16952 RVA: 0x00071480 File Offset: 0x0006F680
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Termites>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Termites> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Termites>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000530 RID: 1328
		public sealed class Brimstone : IState
		{
			// Token: 0x17000D35 RID: 3381
			// (get) Token: 0x06004239 RID: 16953 RVA: 0x000714A9 File Offset: 0x0006F6A9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600423A RID: 16954 RVA: 0x000714B1 File Offset: 0x0006F6B1
			internal Brimstone(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600423B RID: 16955 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600423C RID: 16956 RVA: 0x000714C9 File Offset: 0x0006F6C9
			internal static AxieBugEars.Brimstone Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Brimstone brimstone = new AxieBugEars.Brimstone(path);
				brimstone.Replace(reader, false);
				return brimstone;
			}

			// Token: 0x0600423D RID: 16957 RVA: 0x000714DC File Offset: 0x0006F6DC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600423E RID: 16958 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600423F RID: 16959 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004240 RID: 16960 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004241 RID: 16961 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004242 RID: 16962 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004243 RID: 16963 RVA: 0x000714F4 File Offset: 0x0006F6F4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Brimstone>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Brimstone> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Brimstone>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000531 RID: 1329
		public sealed class Maggot : IState
		{
			// Token: 0x17000D36 RID: 3382
			// (get) Token: 0x06004244 RID: 16964 RVA: 0x0007151D File Offset: 0x0006F71D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004245 RID: 16965 RVA: 0x00071525 File Offset: 0x0006F725
			internal Maggot(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004246 RID: 16966 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004247 RID: 16967 RVA: 0x0007153D File Offset: 0x0006F73D
			internal static AxieBugEars.Maggot Deserialize(IReader reader, Path path = null)
			{
				AxieBugEars.Maggot maggot = new AxieBugEars.Maggot(path);
				maggot.Replace(reader, false);
				return maggot;
			}

			// Token: 0x06004248 RID: 16968 RVA: 0x00071550 File Offset: 0x0006F750
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004249 RID: 16969 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600424A RID: 16970 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600424B RID: 16971 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600424C RID: 16972 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600424D RID: 16973 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600424E RID: 16974 RVA: 0x00071568 File Offset: 0x0006F768
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBugEars.Maggot>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBugEars.Maggot> e = new FieldUpdateEventArgs<TValue, AxieBugEars.Maggot>(tag, newValue, oldValue, this);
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
