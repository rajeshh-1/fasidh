using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200062A RID: 1578
	public sealed class AxieReptileHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x060050F1 RID: 20721 RVA: 0x0008339D File Offset: 0x0008159D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x060050F2 RID: 20722 RVA: 0x000833A5 File Offset: 0x000815A5
		// (set) Token: 0x060050F3 RID: 20723 RVA: 0x000833AD File Offset: 0x000815AD
		public uint Tag { get; set; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x060050F4 RID: 20724 RVA: 0x000833B6 File Offset: 0x000815B6
		// (set) Token: 0x060050F5 RID: 20725 RVA: 0x000833BE File Offset: 0x000815BE
		public IState Variant { get; set; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x060050F6 RID: 20726 RVA: 0x000833C7 File Offset: 0x000815C7
		[JsonIgnore]
		public AxieReptileHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.Unknown;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x060050F7 RID: 20727 RVA: 0x000833D4 File Offset: 0x000815D4
		[JsonIgnore]
		public AxieReptileHorn.Unko UnkoVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.Unko;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x060050F8 RID: 20728 RVA: 0x000833E1 File Offset: 0x000815E1
		[JsonIgnore]
		public AxieReptileHorn.ScalySpear ScalySpearVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.ScalySpear;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x000833EE File Offset: 0x000815EE
		[JsonIgnore]
		public AxieReptileHorn.Cerastes CerastesVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.Cerastes;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x060050FA RID: 20730 RVA: 0x000833FB File Offset: 0x000815FB
		[JsonIgnore]
		public AxieReptileHorn.ScalySpoon ScalySpoonVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.ScalySpoon;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x060050FB RID: 20731 RVA: 0x00083408 File Offset: 0x00081608
		[JsonIgnore]
		public AxieReptileHorn.Incisor IncisorVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.Incisor;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x060050FC RID: 20732 RVA: 0x00083415 File Offset: 0x00081615
		[JsonIgnore]
		public AxieReptileHorn.Bumpy BumpyVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.Bumpy;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x00083422 File Offset: 0x00081622
		[JsonIgnore]
		public AxieReptileHorn.PoisonTube PoisonTubeVariant
		{
			get
			{
				return this.Variant as AxieReptileHorn.PoisonTube;
			}
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x0008342F File Offset: 0x0008162F
		public AxieReptileHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x0008343C File Offset: 0x0008163C
		public AxieReptileHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieReptileHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieReptileHorn.PoisonTube(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieReptileHorn.Unko(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieReptileHorn.ScalySpear(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieReptileHorn.Cerastes(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieReptileHorn.ScalySpoon(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieReptileHorn.Incisor(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieReptileHorn.Bumpy(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieReptileHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x0008357E File Offset: 0x0008177E
		public static AxieReptileHorn NewUnknown(Path path = null)
		{
			return new AxieReptileHorn(path, 0U);
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x00083587 File Offset: 0x00081787
		public static AxieReptileHorn NewUnko(Path path = null)
		{
			return new AxieReptileHorn(path, 2U);
		}

		// Token: 0x06005102 RID: 20738 RVA: 0x00083590 File Offset: 0x00081790
		public static AxieReptileHorn NewScalySpear(Path path = null)
		{
			return new AxieReptileHorn(path, 4U);
		}

		// Token: 0x06005103 RID: 20739 RVA: 0x00083599 File Offset: 0x00081799
		public static AxieReptileHorn NewCerastes(Path path = null)
		{
			return new AxieReptileHorn(path, 6U);
		}

		// Token: 0x06005104 RID: 20740 RVA: 0x000835A2 File Offset: 0x000817A2
		public static AxieReptileHorn NewScalySpoon(Path path = null)
		{
			return new AxieReptileHorn(path, 8U);
		}

		// Token: 0x06005105 RID: 20741 RVA: 0x000835AB File Offset: 0x000817AB
		public static AxieReptileHorn NewIncisor(Path path = null)
		{
			return new AxieReptileHorn(path, 10U);
		}

		// Token: 0x06005106 RID: 20742 RVA: 0x000835B5 File Offset: 0x000817B5
		public static AxieReptileHorn NewBumpy(Path path = null)
		{
			return new AxieReptileHorn(path, 12U);
		}

		// Token: 0x06005107 RID: 20743 RVA: 0x000835BF File Offset: 0x000817BF
		public static AxieReptileHorn NewPoisonTube(Path path = null)
		{
			return new AxieReptileHorn(path, 1U);
		}

		// Token: 0x140002D0 RID: 720
		// (add) Token: 0x06005108 RID: 20744 RVA: 0x000835C8 File Offset: 0x000817C8
		// (remove) Token: 0x06005109 RID: 20745 RVA: 0x000835FC File Offset: 0x000817FC
		public static event EventHandler<VariantUpdateEventArgs<AxieReptileHorn>> OnUpdate;

		// Token: 0x0600510A RID: 20746 RVA: 0x0008362F File Offset: 0x0008182F
		public static void ClearUpdateHandlers()
		{
			AxieReptileHorn.OnUpdate = null;
		}

		// Token: 0x0600510B RID: 20747 RVA: 0x00083637 File Offset: 0x00081837
		public static AxieReptileHorn Deserialize(IReader reader, Path path = null)
		{
			AxieReptileHorn axieReptileHorn = new AxieReptileHorn(path);
			axieReptileHorn.Replace(reader, false);
			return axieReptileHorn;
		}

		// Token: 0x0600510C RID: 20748 RVA: 0x00083648 File Offset: 0x00081848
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

		// Token: 0x0600510D RID: 20749 RVA: 0x000836D2 File Offset: 0x000818D2
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x0600510E RID: 20750 RVA: 0x000836E8 File Offset: 0x000818E8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieReptileHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieReptileHorn.PoisonTube.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieReptileHorn.Unko.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieReptileHorn.ScalySpear.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieReptileHorn.Cerastes.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieReptileHorn.ScalySpoon.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieReptileHorn.Incisor.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieReptileHorn.Bumpy.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x0600510F RID: 20751 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005110 RID: 20752 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005111 RID: 20753 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005112 RID: 20754 RVA: 0x00083820 File Offset: 0x00081A20
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieReptileHorn> e = new VariantUpdateEventArgs<AxieReptileHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieReptileHorn>> onUpdate = AxieReptileHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x06005113 RID: 20755 RVA: 0x00081EB9 File Offset: 0x000800B9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewReptile(null);
		}

		// Token: 0x06005114 RID: 20756 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x06005115 RID: 20757 RVA: 0x00083865 File Offset: 0x00081A65
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001689 RID: 5769
		public const uint UnknownTag = 0U;

		// Token: 0x0400168A RID: 5770
		public const uint UnkoTag = 2U;

		// Token: 0x0400168B RID: 5771
		public const uint ScalySpearTag = 4U;

		// Token: 0x0400168C RID: 5772
		public const uint CerastesTag = 6U;

		// Token: 0x0400168D RID: 5773
		public const uint ScalySpoonTag = 8U;

		// Token: 0x0400168E RID: 5774
		public const uint IncisorTag = 10U;

		// Token: 0x0400168F RID: 5775
		public const uint BumpyTag = 12U;

		// Token: 0x04001690 RID: 5776
		public const uint PoisonTubeTag = 1U;

		// Token: 0x0200062B RID: 1579
		public sealed class Unknown : IState
		{
			// Token: 0x17000F83 RID: 3971
			// (get) Token: 0x06005116 RID: 20758 RVA: 0x0008386D File Offset: 0x00081A6D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005117 RID: 20759 RVA: 0x00083875 File Offset: 0x00081A75
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005118 RID: 20760 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005119 RID: 20761 RVA: 0x0008388D File Offset: 0x00081A8D
			internal static AxieReptileHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.Unknown unknown = new AxieReptileHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x0600511A RID: 20762 RVA: 0x000838A0 File Offset: 0x00081AA0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600511B RID: 20763 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600511C RID: 20764 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600511D RID: 20765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600511E RID: 20766 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600511F RID: 20767 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005120 RID: 20768 RVA: 0x000838B8 File Offset: 0x00081AB8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200062C RID: 1580
		public sealed class Unko : IState
		{
			// Token: 0x17000F84 RID: 3972
			// (get) Token: 0x06005121 RID: 20769 RVA: 0x000838E1 File Offset: 0x00081AE1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005122 RID: 20770 RVA: 0x000838E9 File Offset: 0x00081AE9
			internal Unko(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005123 RID: 20771 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005124 RID: 20772 RVA: 0x00083901 File Offset: 0x00081B01
			internal static AxieReptileHorn.Unko Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.Unko unko = new AxieReptileHorn.Unko(path);
				unko.Replace(reader, false);
				return unko;
			}

			// Token: 0x06005125 RID: 20773 RVA: 0x00083914 File Offset: 0x00081B14
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005126 RID: 20774 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005127 RID: 20775 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005128 RID: 20776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005129 RID: 20777 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600512A RID: 20778 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600512B RID: 20779 RVA: 0x0008392C File Offset: 0x00081B2C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.Unko>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.Unko> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.Unko>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200062D RID: 1581
		public sealed class ScalySpear : IState
		{
			// Token: 0x17000F85 RID: 3973
			// (get) Token: 0x0600512C RID: 20780 RVA: 0x00083955 File Offset: 0x00081B55
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600512D RID: 20781 RVA: 0x0008395D File Offset: 0x00081B5D
			internal ScalySpear(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600512E RID: 20782 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600512F RID: 20783 RVA: 0x00083975 File Offset: 0x00081B75
			internal static AxieReptileHorn.ScalySpear Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.ScalySpear scalySpear = new AxieReptileHorn.ScalySpear(path);
				scalySpear.Replace(reader, false);
				return scalySpear;
			}

			// Token: 0x06005130 RID: 20784 RVA: 0x00083988 File Offset: 0x00081B88
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005131 RID: 20785 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005132 RID: 20786 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005133 RID: 20787 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005134 RID: 20788 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005135 RID: 20789 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005136 RID: 20790 RVA: 0x000839A0 File Offset: 0x00081BA0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpear>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpear> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpear>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200062E RID: 1582
		public sealed class Cerastes : IState
		{
			// Token: 0x17000F86 RID: 3974
			// (get) Token: 0x06005137 RID: 20791 RVA: 0x000839C9 File Offset: 0x00081BC9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005138 RID: 20792 RVA: 0x000839D1 File Offset: 0x00081BD1
			internal Cerastes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005139 RID: 20793 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600513A RID: 20794 RVA: 0x000839E9 File Offset: 0x00081BE9
			internal static AxieReptileHorn.Cerastes Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.Cerastes cerastes = new AxieReptileHorn.Cerastes(path);
				cerastes.Replace(reader, false);
				return cerastes;
			}

			// Token: 0x0600513B RID: 20795 RVA: 0x000839FC File Offset: 0x00081BFC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600513C RID: 20796 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600513D RID: 20797 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600513E RID: 20798 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600513F RID: 20799 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005140 RID: 20800 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005141 RID: 20801 RVA: 0x00083A14 File Offset: 0x00081C14
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.Cerastes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.Cerastes> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.Cerastes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200062F RID: 1583
		public sealed class ScalySpoon : IState
		{
			// Token: 0x17000F87 RID: 3975
			// (get) Token: 0x06005142 RID: 20802 RVA: 0x00083A3D File Offset: 0x00081C3D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005143 RID: 20803 RVA: 0x00083A45 File Offset: 0x00081C45
			internal ScalySpoon(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005144 RID: 20804 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005145 RID: 20805 RVA: 0x00083A5D File Offset: 0x00081C5D
			internal static AxieReptileHorn.ScalySpoon Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.ScalySpoon scalySpoon = new AxieReptileHorn.ScalySpoon(path);
				scalySpoon.Replace(reader, false);
				return scalySpoon;
			}

			// Token: 0x06005146 RID: 20806 RVA: 0x00083A70 File Offset: 0x00081C70
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005147 RID: 20807 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005148 RID: 20808 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005149 RID: 20809 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600514A RID: 20810 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600514B RID: 20811 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600514C RID: 20812 RVA: 0x00083A88 File Offset: 0x00081C88
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpoon>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpoon> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.ScalySpoon>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000630 RID: 1584
		public sealed class Incisor : IState
		{
			// Token: 0x17000F88 RID: 3976
			// (get) Token: 0x0600514D RID: 20813 RVA: 0x00083AB1 File Offset: 0x00081CB1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600514E RID: 20814 RVA: 0x00083AB9 File Offset: 0x00081CB9
			internal Incisor(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600514F RID: 20815 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005150 RID: 20816 RVA: 0x00083AD1 File Offset: 0x00081CD1
			internal static AxieReptileHorn.Incisor Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.Incisor incisor = new AxieReptileHorn.Incisor(path);
				incisor.Replace(reader, false);
				return incisor;
			}

			// Token: 0x06005151 RID: 20817 RVA: 0x00083AE4 File Offset: 0x00081CE4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005152 RID: 20818 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005153 RID: 20819 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06005154 RID: 20820 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005155 RID: 20821 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005156 RID: 20822 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005157 RID: 20823 RVA: 0x00083AFC File Offset: 0x00081CFC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.Incisor>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.Incisor> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.Incisor>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000631 RID: 1585
		public sealed class Bumpy : IState
		{
			// Token: 0x17000F89 RID: 3977
			// (get) Token: 0x06005158 RID: 20824 RVA: 0x00083B25 File Offset: 0x00081D25
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005159 RID: 20825 RVA: 0x00083B2D File Offset: 0x00081D2D
			internal Bumpy(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600515A RID: 20826 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600515B RID: 20827 RVA: 0x00083B45 File Offset: 0x00081D45
			internal static AxieReptileHorn.Bumpy Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.Bumpy bumpy = new AxieReptileHorn.Bumpy(path);
				bumpy.Replace(reader, false);
				return bumpy;
			}

			// Token: 0x0600515C RID: 20828 RVA: 0x00083B58 File Offset: 0x00081D58
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600515D RID: 20829 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600515E RID: 20830 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600515F RID: 20831 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005160 RID: 20832 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005161 RID: 20833 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06005162 RID: 20834 RVA: 0x00083B70 File Offset: 0x00081D70
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.Bumpy>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.Bumpy> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.Bumpy>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000632 RID: 1586
		public sealed class PoisonTube : IState
		{
			// Token: 0x17000F8A RID: 3978
			// (get) Token: 0x06005163 RID: 20835 RVA: 0x00083B99 File Offset: 0x00081D99
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06005164 RID: 20836 RVA: 0x00083BA1 File Offset: 0x00081DA1
			internal PoisonTube(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06005165 RID: 20837 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06005166 RID: 20838 RVA: 0x00083BB9 File Offset: 0x00081DB9
			internal static AxieReptileHorn.PoisonTube Deserialize(IReader reader, Path path = null)
			{
				AxieReptileHorn.PoisonTube poisonTube = new AxieReptileHorn.PoisonTube(path);
				poisonTube.Replace(reader, false);
				return poisonTube;
			}

			// Token: 0x06005167 RID: 20839 RVA: 0x00083BCC File Offset: 0x00081DCC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06005168 RID: 20840 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06005169 RID: 20841 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600516A RID: 20842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600516B RID: 20843 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600516C RID: 20844 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600516D RID: 20845 RVA: 0x00083BE4 File Offset: 0x00081DE4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieReptileHorn.PoisonTube>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieReptileHorn.PoisonTube> e = new FieldUpdateEventArgs<TValue, AxieReptileHorn.PoisonTube>(tag, newValue, oldValue, this);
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
