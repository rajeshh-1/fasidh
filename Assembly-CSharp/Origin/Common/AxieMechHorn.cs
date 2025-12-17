using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005A2 RID: 1442
	public sealed class AxieMechHorn : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06004912 RID: 18706 RVA: 0x0007998D File Offset: 0x00077B8D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06004913 RID: 18707 RVA: 0x00079995 File Offset: 0x00077B95
		// (set) Token: 0x06004914 RID: 18708 RVA: 0x0007999D File Offset: 0x00077B9D
		public uint Tag { get; set; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06004915 RID: 18709 RVA: 0x000799A6 File Offset: 0x00077BA6
		// (set) Token: 0x06004916 RID: 18710 RVA: 0x000799AE File Offset: 0x00077BAE
		public IState Variant { get; set; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06004917 RID: 18711 RVA: 0x000799B7 File Offset: 0x00077BB7
		[JsonIgnore]
		public AxieMechHorn.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieMechHorn.Unknown;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06004918 RID: 18712 RVA: 0x000799C4 File Offset: 0x00077BC4
		[JsonIgnore]
		public AxieMechHorn.Shocker ShockerVariant
		{
			get
			{
				return this.Variant as AxieMechHorn.Shocker;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06004919 RID: 18713 RVA: 0x000799D1 File Offset: 0x00077BD1
		[JsonIgnore]
		public AxieMechHorn.RustyHelm RustyHelmVariant
		{
			get
			{
				return this.Variant as AxieMechHorn.RustyHelm;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600491A RID: 18714 RVA: 0x000799DE File Offset: 0x00077BDE
		[JsonIgnore]
		public AxieMechHorn.AbortedDream AbortedDreamVariant
		{
			get
			{
				return this.Variant as AxieMechHorn.AbortedDream;
			}
		}

		// Token: 0x0600491B RID: 18715 RVA: 0x000799EB File Offset: 0x00077BEB
		public AxieMechHorn(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600491C RID: 18716 RVA: 0x000799F8 File Offset: 0x00077BF8
		public AxieMechHorn(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieMechHorn.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieMechHorn.Shocker(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieMechHorn.RustyHelm(this.Path.GetNested(3U));
				return;
			case 5U:
				this.Variant = new AxieMechHorn.AbortedDream(this.Path.GetNested(5U));
				return;
			}
			this.Variant = new AxieMechHorn.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x0600491D RID: 18717 RVA: 0x00079AB9 File Offset: 0x00077CB9
		public static AxieMechHorn NewUnknown(Path path = null)
		{
			return new AxieMechHorn(path, 0U);
		}

		// Token: 0x0600491E RID: 18718 RVA: 0x00079AC2 File Offset: 0x00077CC2
		public static AxieMechHorn NewShocker(Path path = null)
		{
			return new AxieMechHorn(path, 1U);
		}

		// Token: 0x0600491F RID: 18719 RVA: 0x00079ACB File Offset: 0x00077CCB
		public static AxieMechHorn NewRustyHelm(Path path = null)
		{
			return new AxieMechHorn(path, 3U);
		}

		// Token: 0x06004920 RID: 18720 RVA: 0x00079AD4 File Offset: 0x00077CD4
		public static AxieMechHorn NewAbortedDream(Path path = null)
		{
			return new AxieMechHorn(path, 5U);
		}

		// Token: 0x140002A8 RID: 680
		// (add) Token: 0x06004921 RID: 18721 RVA: 0x00079AE0 File Offset: 0x00077CE0
		// (remove) Token: 0x06004922 RID: 18722 RVA: 0x00079B14 File Offset: 0x00077D14
		public static event EventHandler<VariantUpdateEventArgs<AxieMechHorn>> OnUpdate;

		// Token: 0x06004923 RID: 18723 RVA: 0x00079B47 File Offset: 0x00077D47
		public static void ClearUpdateHandlers()
		{
			AxieMechHorn.OnUpdate = null;
		}

		// Token: 0x06004924 RID: 18724 RVA: 0x00079B4F File Offset: 0x00077D4F
		public static AxieMechHorn Deserialize(IReader reader, Path path = null)
		{
			AxieMechHorn axieMechHorn = new AxieMechHorn(path);
			axieMechHorn.Replace(reader, false);
			return axieMechHorn;
		}

		// Token: 0x06004925 RID: 18725 RVA: 0x00079B60 File Offset: 0x00077D60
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
			case 5U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06004926 RID: 18726 RVA: 0x00079BB2 File Offset: 0x00077DB2
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004927 RID: 18727 RVA: 0x00079BC8 File Offset: 0x00077DC8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieMechHorn.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieMechHorn.Shocker.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieMechHorn.RustyHelm.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieMechHorn.AbortedDream.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x06004928 RID: 18728 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004929 RID: 18729 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600492A RID: 18730 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600492B RID: 18731 RVA: 0x00079C6C File Offset: 0x00077E6C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechHorn> e = new VariantUpdateEventArgs<AxieMechHorn>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechHorn>> onUpdate = AxieMechHorn.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600492C RID: 18732 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x0600492D RID: 18733 RVA: 0x00064F65 File Offset: 0x00063165
		public AxiePartType PartType()
		{
			return AxiePartType.NewHorn(null);
		}

		// Token: 0x0600492E RID: 18734 RVA: 0x00079CB1 File Offset: 0x00077EB1
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x0400152A RID: 5418
		public const uint UnknownTag = 0U;

		// Token: 0x0400152B RID: 5419
		public const uint ShockerTag = 1U;

		// Token: 0x0400152C RID: 5420
		public const uint RustyHelmTag = 3U;

		// Token: 0x0400152D RID: 5421
		public const uint AbortedDreamTag = 5U;

		// Token: 0x020005A3 RID: 1443
		public sealed class Unknown : IState
		{
			// Token: 0x17000E47 RID: 3655
			// (get) Token: 0x0600492F RID: 18735 RVA: 0x00079CB9 File Offset: 0x00077EB9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004930 RID: 18736 RVA: 0x00079CC1 File Offset: 0x00077EC1
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004931 RID: 18737 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004932 RID: 18738 RVA: 0x00079CD9 File Offset: 0x00077ED9
			internal static AxieMechHorn.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieMechHorn.Unknown unknown = new AxieMechHorn.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x06004933 RID: 18739 RVA: 0x00079CEC File Offset: 0x00077EEC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004934 RID: 18740 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004935 RID: 18741 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004936 RID: 18742 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004937 RID: 18743 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004938 RID: 18744 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004939 RID: 18745 RVA: 0x00079D04 File Offset: 0x00077F04
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechHorn.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechHorn.Unknown> e = new FieldUpdateEventArgs<TValue, AxieMechHorn.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005A4 RID: 1444
		public sealed class Shocker : IState
		{
			// Token: 0x17000E48 RID: 3656
			// (get) Token: 0x0600493A RID: 18746 RVA: 0x00079D2D File Offset: 0x00077F2D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x0600493B RID: 18747 RVA: 0x00079D35 File Offset: 0x00077F35
			internal Shocker(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600493C RID: 18748 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600493D RID: 18749 RVA: 0x00079D4D File Offset: 0x00077F4D
			internal static AxieMechHorn.Shocker Deserialize(IReader reader, Path path = null)
			{
				AxieMechHorn.Shocker shocker = new AxieMechHorn.Shocker(path);
				shocker.Replace(reader, false);
				return shocker;
			}

			// Token: 0x0600493E RID: 18750 RVA: 0x00079D60 File Offset: 0x00077F60
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600493F RID: 18751 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004940 RID: 18752 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004941 RID: 18753 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004942 RID: 18754 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004943 RID: 18755 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004944 RID: 18756 RVA: 0x00079D78 File Offset: 0x00077F78
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechHorn.Shocker>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechHorn.Shocker> e = new FieldUpdateEventArgs<TValue, AxieMechHorn.Shocker>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005A5 RID: 1445
		public sealed class RustyHelm : IState
		{
			// Token: 0x17000E49 RID: 3657
			// (get) Token: 0x06004945 RID: 18757 RVA: 0x00079DA1 File Offset: 0x00077FA1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004946 RID: 18758 RVA: 0x00079DA9 File Offset: 0x00077FA9
			internal RustyHelm(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004947 RID: 18759 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004948 RID: 18760 RVA: 0x00079DC1 File Offset: 0x00077FC1
			internal static AxieMechHorn.RustyHelm Deserialize(IReader reader, Path path = null)
			{
				AxieMechHorn.RustyHelm rustyHelm = new AxieMechHorn.RustyHelm(path);
				rustyHelm.Replace(reader, false);
				return rustyHelm;
			}

			// Token: 0x06004949 RID: 18761 RVA: 0x00079DD4 File Offset: 0x00077FD4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600494A RID: 18762 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600494B RID: 18763 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600494C RID: 18764 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600494D RID: 18765 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600494E RID: 18766 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600494F RID: 18767 RVA: 0x00079DEC File Offset: 0x00077FEC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechHorn.RustyHelm>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechHorn.RustyHelm> e = new FieldUpdateEventArgs<TValue, AxieMechHorn.RustyHelm>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005A6 RID: 1446
		public sealed class AbortedDream : IState
		{
			// Token: 0x17000E4A RID: 3658
			// (get) Token: 0x06004950 RID: 18768 RVA: 0x00079E15 File Offset: 0x00078015
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004951 RID: 18769 RVA: 0x00079E1D File Offset: 0x0007801D
			internal AbortedDream(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004952 RID: 18770 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004953 RID: 18771 RVA: 0x00079E35 File Offset: 0x00078035
			internal static AxieMechHorn.AbortedDream Deserialize(IReader reader, Path path = null)
			{
				AxieMechHorn.AbortedDream abortedDream = new AxieMechHorn.AbortedDream(path);
				abortedDream.Replace(reader, false);
				return abortedDream;
			}

			// Token: 0x06004954 RID: 18772 RVA: 0x00079E48 File Offset: 0x00078048
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004955 RID: 18773 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004956 RID: 18774 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004957 RID: 18775 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004958 RID: 18776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004959 RID: 18777 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600495A RID: 18778 RVA: 0x00079E60 File Offset: 0x00078060
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechHorn.AbortedDream>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechHorn.AbortedDream> e = new FieldUpdateEventArgs<TValue, AxieMechHorn.AbortedDream>(tag, newValue, oldValue, this);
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
