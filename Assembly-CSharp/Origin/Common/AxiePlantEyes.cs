using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005DD RID: 1501
	public sealed class AxiePlantEyes : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06004CA9 RID: 19625 RVA: 0x0007E55D File Offset: 0x0007C75D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06004CAA RID: 19626 RVA: 0x0007E565 File Offset: 0x0007C765
		// (set) Token: 0x06004CAB RID: 19627 RVA: 0x0007E56D File Offset: 0x0007C76D
		public uint Tag { get; set; }

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06004CAC RID: 19628 RVA: 0x0007E576 File Offset: 0x0007C776
		// (set) Token: 0x06004CAD RID: 19629 RVA: 0x0007E57E File Offset: 0x0007C77E
		public IState Variant { get; set; }

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06004CAE RID: 19630 RVA: 0x0007E587 File Offset: 0x0007C787
		[JsonIgnore]
		public AxiePlantEyes.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.Unknown;
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06004CAF RID: 19631 RVA: 0x0007E594 File Offset: 0x0007C794
		[JsonIgnore]
		public AxiePlantEyes.Papi PapiVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.Papi;
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06004CB0 RID: 19632 RVA: 0x0007E5A1 File Offset: 0x0007C7A1
		[JsonIgnore]
		public AxiePlantEyes.Confused ConfusedVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.Confused;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06004CB1 RID: 19633 RVA: 0x0007E5AE File Offset: 0x0007C7AE
		[JsonIgnore]
		public AxiePlantEyes.CucumberSlice CucumberSliceVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.CucumberSlice;
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x0007E5BB File Offset: 0x0007C7BB
		[JsonIgnore]
		public AxiePlantEyes.Blossom BlossomVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.Blossom;
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06004CB3 RID: 19635 RVA: 0x0007E5C8 File Offset: 0x0007C7C8
		[JsonIgnore]
		public AxiePlantEyes.RiskyTrunk RiskyTrunkVariant
		{
			get
			{
				return this.Variant as AxiePlantEyes.RiskyTrunk;
			}
		}

		// Token: 0x06004CB4 RID: 19636 RVA: 0x0007E5D5 File Offset: 0x0007C7D5
		public AxiePlantEyes(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x0007E5E0 File Offset: 0x0007C7E0
		public AxiePlantEyes(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxiePlantEyes.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxiePlantEyes.RiskyTrunk(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxiePlantEyes.Papi(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxiePlantEyes.Confused(this.Path.GetNested(4U));
				return;
			case 8U:
				this.Variant = new AxiePlantEyes.CucumberSlice(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxiePlantEyes.Blossom(this.Path.GetNested(10U));
				return;
			}
			this.Variant = new AxiePlantEyes.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x0007E6E9 File Offset: 0x0007C8E9
		public static AxiePlantEyes NewUnknown(Path path = null)
		{
			return new AxiePlantEyes(path, 0U);
		}

		// Token: 0x06004CB7 RID: 19639 RVA: 0x0007E6F2 File Offset: 0x0007C8F2
		public static AxiePlantEyes NewPapi(Path path = null)
		{
			return new AxiePlantEyes(path, 2U);
		}

		// Token: 0x06004CB8 RID: 19640 RVA: 0x0007E6FB File Offset: 0x0007C8FB
		public static AxiePlantEyes NewConfused(Path path = null)
		{
			return new AxiePlantEyes(path, 4U);
		}

		// Token: 0x06004CB9 RID: 19641 RVA: 0x0007E704 File Offset: 0x0007C904
		public static AxiePlantEyes NewCucumberSlice(Path path = null)
		{
			return new AxiePlantEyes(path, 8U);
		}

		// Token: 0x06004CBA RID: 19642 RVA: 0x0007E70D File Offset: 0x0007C90D
		public static AxiePlantEyes NewBlossom(Path path = null)
		{
			return new AxiePlantEyes(path, 10U);
		}

		// Token: 0x06004CBB RID: 19643 RVA: 0x0007E717 File Offset: 0x0007C917
		public static AxiePlantEyes NewRiskyTrunk(Path path = null)
		{
			return new AxiePlantEyes(path, 1U);
		}

		// Token: 0x140002C2 RID: 706
		// (add) Token: 0x06004CBC RID: 19644 RVA: 0x0007E720 File Offset: 0x0007C920
		// (remove) Token: 0x06004CBD RID: 19645 RVA: 0x0007E754 File Offset: 0x0007C954
		public static event EventHandler<VariantUpdateEventArgs<AxiePlantEyes>> OnUpdate;

		// Token: 0x06004CBE RID: 19646 RVA: 0x0007E787 File Offset: 0x0007C987
		public static void ClearUpdateHandlers()
		{
			AxiePlantEyes.OnUpdate = null;
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x0007E78F File Offset: 0x0007C98F
		public static AxiePlantEyes Deserialize(IReader reader, Path path = null)
		{
			AxiePlantEyes axiePlantEyes = new AxiePlantEyes(path);
			axiePlantEyes.Replace(reader, false);
			return axiePlantEyes;
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x0007E7A0 File Offset: 0x0007C9A0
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
			case 8U:
				return new WireType?(WireType.Sized);
			case 10U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x0007E814 File Offset: 0x0007CA14
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004CC2 RID: 19650 RVA: 0x0007E828 File Offset: 0x0007CA28
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxiePlantEyes.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxiePlantEyes.RiskyTrunk.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxiePlantEyes.Papi.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxiePlantEyes.Confused.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxiePlantEyes.CucumberSlice.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxiePlantEyes.Blossom.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CC5 RID: 19653 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004CC6 RID: 19654 RVA: 0x0007E91C File Offset: 0x0007CB1C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxiePlantEyes> e = new VariantUpdateEventArgs<AxiePlantEyes>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxiePlantEyes>> onUpdate = AxiePlantEyes.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x0007D6A9 File Offset: 0x0007B8A9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewPlant(null);
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x0006469D File Offset: 0x0006289D
		public AxiePartType PartType()
		{
			return AxiePartType.NewEyes(null);
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x0007E961 File Offset: 0x0007CB61
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040015D3 RID: 5587
		public const uint UnknownTag = 0U;

		// Token: 0x040015D4 RID: 5588
		public const uint PapiTag = 2U;

		// Token: 0x040015D5 RID: 5589
		public const uint ConfusedTag = 4U;

		// Token: 0x040015D6 RID: 5590
		public const uint CucumberSliceTag = 8U;

		// Token: 0x040015D7 RID: 5591
		public const uint BlossomTag = 10U;

		// Token: 0x040015D8 RID: 5592
		public const uint RiskyTrunkTag = 1U;

		// Token: 0x020005DE RID: 1502
		public sealed class Unknown : IState
		{
			// Token: 0x17000ED9 RID: 3801
			// (get) Token: 0x06004CCA RID: 19658 RVA: 0x0007E969 File Offset: 0x0007CB69
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004CCB RID: 19659 RVA: 0x0007E971 File Offset: 0x0007CB71
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CCC RID: 19660 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CCD RID: 19661 RVA: 0x0007E989 File Offset: 0x0007CB89
			internal static AxiePlantEyes.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.Unknown unknown = new AxiePlantEyes.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004CCE RID: 19662 RVA: 0x0007E99C File Offset: 0x0007CB9C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CCF RID: 19663 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CD0 RID: 19664 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CD1 RID: 19665 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CD2 RID: 19666 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CD3 RID: 19667 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CD4 RID: 19668 RVA: 0x0007E9B4 File Offset: 0x0007CBB4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.Unknown> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005DF RID: 1503
		public sealed class Papi : IState
		{
			// Token: 0x17000EDA RID: 3802
			// (get) Token: 0x06004CD5 RID: 19669 RVA: 0x0007E9DD File Offset: 0x0007CBDD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004CD6 RID: 19670 RVA: 0x0007E9E5 File Offset: 0x0007CBE5
			internal Papi(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CD7 RID: 19671 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CD8 RID: 19672 RVA: 0x0007E9FD File Offset: 0x0007CBFD
			internal static AxiePlantEyes.Papi Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.Papi papi = new AxiePlantEyes.Papi(path);
				papi.Replace(reader, false);
				return papi;
			}

			// Token: 0x06004CD9 RID: 19673 RVA: 0x0007EA10 File Offset: 0x0007CC10
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CDA RID: 19674 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CDB RID: 19675 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CDC RID: 19676 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CDD RID: 19677 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CDE RID: 19678 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CDF RID: 19679 RVA: 0x0007EA28 File Offset: 0x0007CC28
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.Papi>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.Papi> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.Papi>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E0 RID: 1504
		public sealed class Confused : IState
		{
			// Token: 0x17000EDB RID: 3803
			// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x0007EA51 File Offset: 0x0007CC51
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004CE1 RID: 19681 RVA: 0x0007EA59 File Offset: 0x0007CC59
			internal Confused(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CE2 RID: 19682 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CE3 RID: 19683 RVA: 0x0007EA71 File Offset: 0x0007CC71
			internal static AxiePlantEyes.Confused Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.Confused confused = new AxiePlantEyes.Confused(path);
				confused.Replace(reader, false);
				return confused;
			}

			// Token: 0x06004CE4 RID: 19684 RVA: 0x0007EA84 File Offset: 0x0007CC84
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CE5 RID: 19685 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CE6 RID: 19686 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CE7 RID: 19687 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CE8 RID: 19688 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CE9 RID: 19689 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CEA RID: 19690 RVA: 0x0007EA9C File Offset: 0x0007CC9C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.Confused>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.Confused> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.Confused>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E1 RID: 1505
		public sealed class CucumberSlice : IState
		{
			// Token: 0x17000EDC RID: 3804
			// (get) Token: 0x06004CEB RID: 19691 RVA: 0x0007EAC5 File Offset: 0x0007CCC5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004CEC RID: 19692 RVA: 0x0007EACD File Offset: 0x0007CCCD
			internal CucumberSlice(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CED RID: 19693 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CEE RID: 19694 RVA: 0x0007EAE5 File Offset: 0x0007CCE5
			internal static AxiePlantEyes.CucumberSlice Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.CucumberSlice cucumberSlice = new AxiePlantEyes.CucumberSlice(path);
				cucumberSlice.Replace(reader, false);
				return cucumberSlice;
			}

			// Token: 0x06004CEF RID: 19695 RVA: 0x0007EAF8 File Offset: 0x0007CCF8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CF0 RID: 19696 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CF1 RID: 19697 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CF2 RID: 19698 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CF3 RID: 19699 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CF4 RID: 19700 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CF5 RID: 19701 RVA: 0x0007EB10 File Offset: 0x0007CD10
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.CucumberSlice>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.CucumberSlice> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.CucumberSlice>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E2 RID: 1506
		public sealed class Blossom : IState
		{
			// Token: 0x17000EDD RID: 3805
			// (get) Token: 0x06004CF6 RID: 19702 RVA: 0x0007EB39 File Offset: 0x0007CD39
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004CF7 RID: 19703 RVA: 0x0007EB41 File Offset: 0x0007CD41
			internal Blossom(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004CF8 RID: 19704 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004CF9 RID: 19705 RVA: 0x0007EB59 File Offset: 0x0007CD59
			internal static AxiePlantEyes.Blossom Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.Blossom blossom = new AxiePlantEyes.Blossom(path);
				blossom.Replace(reader, false);
				return blossom;
			}

			// Token: 0x06004CFA RID: 19706 RVA: 0x0007EB6C File Offset: 0x0007CD6C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004CFB RID: 19707 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004CFC RID: 19708 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004CFD RID: 19709 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CFE RID: 19710 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004CFF RID: 19711 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D00 RID: 19712 RVA: 0x0007EB84 File Offset: 0x0007CD84
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.Blossom>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.Blossom> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.Blossom>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005E3 RID: 1507
		public sealed class RiskyTrunk : IState
		{
			// Token: 0x17000EDE RID: 3806
			// (get) Token: 0x06004D01 RID: 19713 RVA: 0x0007EBAD File Offset: 0x0007CDAD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004D02 RID: 19714 RVA: 0x0007EBB5 File Offset: 0x0007CDB5
			internal RiskyTrunk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004D03 RID: 19715 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004D04 RID: 19716 RVA: 0x0007EBCD File Offset: 0x0007CDCD
			internal static AxiePlantEyes.RiskyTrunk Deserialize(IReader reader, Path path = null)
			{
				AxiePlantEyes.RiskyTrunk riskyTrunk = new AxiePlantEyes.RiskyTrunk(path);
				riskyTrunk.Replace(reader, false);
				return riskyTrunk;
			}

			// Token: 0x06004D05 RID: 19717 RVA: 0x0007EBE0 File Offset: 0x0007CDE0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004D06 RID: 19718 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004D07 RID: 19719 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004D08 RID: 19720 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D09 RID: 19721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D0A RID: 19722 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004D0B RID: 19723 RVA: 0x0007EBF8 File Offset: 0x0007CDF8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxiePlantEyes.RiskyTrunk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxiePlantEyes.RiskyTrunk> e = new FieldUpdateEventArgs<TValue, AxiePlantEyes.RiskyTrunk>(tag, newValue, oldValue, this);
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
