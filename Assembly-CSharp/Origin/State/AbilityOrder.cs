using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020003D6 RID: 982
	public sealed class AbilityOrder : IEnumState, IState
	{
		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x0005837D File Offset: 0x0005657D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x00058385 File Offset: 0x00056585
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x0005838D File Offset: 0x0005658D
		public uint Tag { get; set; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x00058396 File Offset: 0x00056596
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x0005839E File Offset: 0x0005659E
		public IState Variant { get; set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000583A7 File Offset: 0x000565A7
		[JsonIgnore]
		public AbilityOrder.Normal NormalVariant
		{
			get
			{
				return this.Variant as AbilityOrder.Normal;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x000583B4 File Offset: 0x000565B4
		[JsonIgnore]
		public AbilityOrder.Random RandomVariant
		{
			get
			{
				return this.Variant as AbilityOrder.Random;
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000583C1 File Offset: 0x000565C1
		public AbilityOrder(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000583CC File Offset: 0x000565CC
		public AbilityOrder(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new AbilityOrder.Normal(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new AbilityOrder.Normal(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new AbilityOrder.Random(this.Path.GetNested(1U));
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x00058446 File Offset: 0x00056646
		public static AbilityOrder NewNormal(Path path = null)
		{
			return new AbilityOrder(path, 0U);
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x0005844F File Offset: 0x0005664F
		public static AbilityOrder NewRandom(Path path = null)
		{
			return new AbilityOrder(path, 1U);
		}

		// Token: 0x140001FC RID: 508
		// (add) Token: 0x06002DFF RID: 11775 RVA: 0x00058458 File Offset: 0x00056658
		// (remove) Token: 0x06002E00 RID: 11776 RVA: 0x0005848C File Offset: 0x0005668C
		public static event EventHandler<VariantUpdateEventArgs<AbilityOrder>> OnUpdate;

		// Token: 0x06002E01 RID: 11777 RVA: 0x000584BF File Offset: 0x000566BF
		public static void ClearUpdateHandlers()
		{
			AbilityOrder.OnUpdate = null;
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000584C7 File Offset: 0x000566C7
		public static AbilityOrder Deserialize(IReader reader, Path path = null)
		{
			AbilityOrder abilityOrder = new AbilityOrder(path);
			abilityOrder.Replace(reader, false);
			return abilityOrder;
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x000584D8 File Offset: 0x000566D8
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x00058505 File Offset: 0x00056705
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x00058518 File Offset: 0x00056718
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, AbilityOrder.Normal.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, AbilityOrder.Random.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E07 RID: 11783 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E08 RID: 11784 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0005856C File Offset: 0x0005676C
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AbilityOrder> e = new VariantUpdateEventArgs<AbilityOrder>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AbilityOrder>> onUpdate = AbilityOrder.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001048 RID: 4168
		public const uint NormalTag = 0U;

		// Token: 0x04001049 RID: 4169
		public const uint RandomTag = 1U;

		// Token: 0x020003D7 RID: 983
		public sealed class Normal : IState
		{
			// Token: 0x17000A11 RID: 2577
			// (get) Token: 0x06002E0A RID: 11786 RVA: 0x000585B1 File Offset: 0x000567B1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002E0B RID: 11787 RVA: 0x000585B9 File Offset: 0x000567B9
			internal Normal(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002E0C RID: 11788 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002E0D RID: 11789 RVA: 0x000585D1 File Offset: 0x000567D1
			internal static AbilityOrder.Normal Deserialize(IReader reader, Path path = null)
			{
				AbilityOrder.Normal normal = new AbilityOrder.Normal(path);
				normal.Replace(reader, false);
				return normal;
			}

			// Token: 0x06002E0E RID: 11790 RVA: 0x000585E4 File Offset: 0x000567E4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002E0F RID: 11791 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002E10 RID: 11792 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002E11 RID: 11793 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E12 RID: 11794 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E13 RID: 11795 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E14 RID: 11796 RVA: 0x000585FC File Offset: 0x000567FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityOrder.Normal>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityOrder.Normal> e = new FieldUpdateEventArgs<TValue, AbilityOrder.Normal>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020003D8 RID: 984
		public sealed class Random : IState
		{
			// Token: 0x17000A12 RID: 2578
			// (get) Token: 0x06002E15 RID: 11797 RVA: 0x00058625 File Offset: 0x00056825
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06002E16 RID: 11798 RVA: 0x0005862D File Offset: 0x0005682D
			internal Random(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06002E17 RID: 11799 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06002E18 RID: 11800 RVA: 0x00058645 File Offset: 0x00056845
			internal static AbilityOrder.Random Deserialize(IReader reader, Path path = null)
			{
				AbilityOrder.Random random = new AbilityOrder.Random(path);
				random.Replace(reader, false);
				return random;
			}

			// Token: 0x06002E19 RID: 11801 RVA: 0x00058658 File Offset: 0x00056858
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06002E1A RID: 11802 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06002E1B RID: 11803 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06002E1C RID: 11804 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E1D RID: 11805 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E1E RID: 11806 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06002E1F RID: 11807 RVA: 0x00058670 File Offset: 0x00056870
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AbilityOrder.Random>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AbilityOrder.Random> e = new FieldUpdateEventArgs<TValue, AbilityOrder.Random>(tag, newValue, oldValue, this);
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
