using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200056A RID: 1386
	public sealed class AxieDawnMouth : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x000752D1 File Offset: 0x000734D1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x0600458F RID: 17807 RVA: 0x000752D9 File Offset: 0x000734D9
		// (set) Token: 0x06004590 RID: 17808 RVA: 0x000752E1 File Offset: 0x000734E1
		public uint Tag { get; set; }

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06004591 RID: 17809 RVA: 0x000752EA File Offset: 0x000734EA
		// (set) Token: 0x06004592 RID: 17810 RVA: 0x000752F2 File Offset: 0x000734F2
		public IState Variant { get; set; }

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06004593 RID: 17811 RVA: 0x000752FB File Offset: 0x000734FB
		[JsonIgnore]
		public AxieDawnMouth.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieDawnMouth.Unknown;
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06004594 RID: 17812 RVA: 0x00075308 File Offset: 0x00073508
		[JsonIgnore]
		public AxieDawnMouth.MinionBell MinionBellVariant
		{
			get
			{
				return this.Variant as AxieDawnMouth.MinionBell;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06004595 RID: 17813 RVA: 0x00075315 File Offset: 0x00073515
		[JsonIgnore]
		public AxieDawnMouth.BuddyChorus BuddyChorusVariant
		{
			get
			{
				return this.Variant as AxieDawnMouth.BuddyChorus;
			}
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x00075322 File Offset: 0x00073522
		public AxieDawnMouth(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x0007532C File Offset: 0x0007352C
		public AxieDawnMouth(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieDawnMouth.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieDawnMouth.MinionBell(this.Path.GetNested(1U));
				return;
			case 3U:
				this.Variant = new AxieDawnMouth.BuddyChorus(this.Path.GetNested(3U));
				return;
			}
			this.Variant = new AxieDawnMouth.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x000753CD File Offset: 0x000735CD
		public static AxieDawnMouth NewUnknown(Path path = null)
		{
			return new AxieDawnMouth(path, 0U);
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x000753D6 File Offset: 0x000735D6
		public static AxieDawnMouth NewMinionBell(Path path = null)
		{
			return new AxieDawnMouth(path, 1U);
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x000753DF File Offset: 0x000735DF
		public static AxieDawnMouth NewBuddyChorus(Path path = null)
		{
			return new AxieDawnMouth(path, 3U);
		}

		// Token: 0x1400028D RID: 653
		// (add) Token: 0x0600459B RID: 17819 RVA: 0x000753E8 File Offset: 0x000735E8
		// (remove) Token: 0x0600459C RID: 17820 RVA: 0x0007541C File Offset: 0x0007361C
		public static event EventHandler<VariantUpdateEventArgs<AxieDawnMouth>> OnUpdate;

		// Token: 0x0600459D RID: 17821 RVA: 0x0007544F File Offset: 0x0007364F
		public static void ClearUpdateHandlers()
		{
			AxieDawnMouth.OnUpdate = null;
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x00075457 File Offset: 0x00073657
		public static AxieDawnMouth Deserialize(IReader reader, Path path = null)
		{
			AxieDawnMouth axieDawnMouth = new AxieDawnMouth(path);
			axieDawnMouth.Replace(reader, false);
			return axieDawnMouth;
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x00075468 File Offset: 0x00073668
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

		// Token: 0x060045A0 RID: 17824 RVA: 0x000754AB File Offset: 0x000736AB
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x000754C0 File Offset: 0x000736C0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieDawnMouth.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieDawnMouth.MinionBell.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieDawnMouth.BuddyChorus.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x00075540 File Offset: 0x00073740
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieDawnMouth> e = new VariantUpdateEventArgs<AxieDawnMouth>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieDawnMouth>> onUpdate = AxieDawnMouth.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x00074785 File Offset: 0x00072985
		public CharacterClass PartClass()
		{
			return CharacterClass.NewDawn(null);
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x0006578D File Offset: 0x0006398D
		public AxiePartType PartType()
		{
			return AxiePartType.NewMouth(null);
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x00075585 File Offset: 0x00073785
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x04001485 RID: 5253
		public const uint UnknownTag = 0U;

		// Token: 0x04001486 RID: 5254
		public const uint MinionBellTag = 1U;

		// Token: 0x04001487 RID: 5255
		public const uint BuddyChorusTag = 3U;

		// Token: 0x0200056B RID: 1387
		public sealed class Unknown : IState
		{
			// Token: 0x17000DBC RID: 3516
			// (get) Token: 0x060045A9 RID: 17833 RVA: 0x0007558D File Offset: 0x0007378D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060045AA RID: 17834 RVA: 0x00075595 File Offset: 0x00073795
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060045AB RID: 17835 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060045AC RID: 17836 RVA: 0x000755AD File Offset: 0x000737AD
			internal static AxieDawnMouth.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieDawnMouth.Unknown unknown = new AxieDawnMouth.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060045AD RID: 17837 RVA: 0x000755C0 File Offset: 0x000737C0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060045AE RID: 17838 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060045AF RID: 17839 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060045B0 RID: 17840 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045B1 RID: 17841 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045B2 RID: 17842 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045B3 RID: 17843 RVA: 0x000755D8 File Offset: 0x000737D8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnMouth.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnMouth.Unknown> e = new FieldUpdateEventArgs<TValue, AxieDawnMouth.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200056C RID: 1388
		public sealed class MinionBell : IState
		{
			// Token: 0x17000DBD RID: 3517
			// (get) Token: 0x060045B4 RID: 17844 RVA: 0x00075601 File Offset: 0x00073801
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060045B5 RID: 17845 RVA: 0x00075609 File Offset: 0x00073809
			internal MinionBell(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060045B6 RID: 17846 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060045B7 RID: 17847 RVA: 0x00075621 File Offset: 0x00073821
			internal static AxieDawnMouth.MinionBell Deserialize(IReader reader, Path path = null)
			{
				AxieDawnMouth.MinionBell minionBell = new AxieDawnMouth.MinionBell(path);
				minionBell.Replace(reader, false);
				return minionBell;
			}

			// Token: 0x060045B8 RID: 17848 RVA: 0x00075634 File Offset: 0x00073834
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060045B9 RID: 17849 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060045BA RID: 17850 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060045BB RID: 17851 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045BC RID: 17852 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045BD RID: 17853 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045BE RID: 17854 RVA: 0x0007564C File Offset: 0x0007384C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnMouth.MinionBell>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnMouth.MinionBell> e = new FieldUpdateEventArgs<TValue, AxieDawnMouth.MinionBell>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200056D RID: 1389
		public sealed class BuddyChorus : IState
		{
			// Token: 0x17000DBE RID: 3518
			// (get) Token: 0x060045BF RID: 17855 RVA: 0x00075675 File Offset: 0x00073875
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060045C0 RID: 17856 RVA: 0x0007567D File Offset: 0x0007387D
			internal BuddyChorus(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060045C1 RID: 17857 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060045C2 RID: 17858 RVA: 0x00075695 File Offset: 0x00073895
			internal static AxieDawnMouth.BuddyChorus Deserialize(IReader reader, Path path = null)
			{
				AxieDawnMouth.BuddyChorus buddyChorus = new AxieDawnMouth.BuddyChorus(path);
				buddyChorus.Replace(reader, false);
				return buddyChorus;
			}

			// Token: 0x060045C3 RID: 17859 RVA: 0x000756A8 File Offset: 0x000738A8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060045C4 RID: 17860 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060045C5 RID: 17861 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060045C6 RID: 17862 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045C7 RID: 17863 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045C8 RID: 17864 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060045C9 RID: 17865 RVA: 0x000756C0 File Offset: 0x000738C0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieDawnMouth.BuddyChorus>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieDawnMouth.BuddyChorus> e = new FieldUpdateEventArgs<TValue, AxieDawnMouth.BuddyChorus>(tag, newValue, oldValue, this);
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
