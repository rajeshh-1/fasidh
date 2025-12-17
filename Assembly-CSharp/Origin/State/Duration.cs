using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000278 RID: 632
	public sealed class Duration : IEnumState, IState
	{
		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x0003F93D File Offset: 0x0003DB3D
		public bool IsZero
		{
			get
			{
				if (this.InfinityVariant != null)
				{
					return false;
				}
				if (this.TurnsVariant != null)
				{
					return this.TurnsVariant.NumTurn == 0;
				}
				return this.UsesVariant == null || this.UsesVariant.NumUse == 0;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0003F978 File Offset: 0x0003DB78
		public int Value
		{
			get
			{
				if (this.InfinityVariant != null)
				{
					return int.MaxValue;
				}
				if (this.TurnsVariant != null)
				{
					return (int)this.TurnsVariant.NumTurn;
				}
				if (this.UsesVariant != null)
				{
					return (int)this.UsesVariant.NumUse;
				}
				return 0;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x0003F9B1 File Offset: 0x0003DBB1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0003F9B9 File Offset: 0x0003DBB9
		// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0003F9C1 File Offset: 0x0003DBC1
		public uint Tag { get; set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x0003F9CA File Offset: 0x0003DBCA
		// (set) Token: 0x06001A4B RID: 6731 RVA: 0x0003F9D2 File Offset: 0x0003DBD2
		public IState Variant { get; set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x0003F9DB File Offset: 0x0003DBDB
		[JsonIgnore]
		public Duration.Infinity InfinityVariant
		{
			get
			{
				return this.Variant as Duration.Infinity;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x0003F9E8 File Offset: 0x0003DBE8
		[JsonIgnore]
		public Duration.Turns TurnsVariant
		{
			get
			{
				return this.Variant as Duration.Turns;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x0003F9F5 File Offset: 0x0003DBF5
		[JsonIgnore]
		public Duration.Uses UsesVariant
		{
			get
			{
				return this.Variant as Duration.Uses;
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0003FA02 File Offset: 0x0003DC02
		public Duration(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x0003FA0C File Offset: 0x0003DC0C
		public Duration(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new Duration.Infinity(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new Duration.Turns(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new Duration.Uses(this.Path.GetNested(2U));
				return;
			default:
				this.Variant = new Duration.Infinity(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0003FAA9 File Offset: 0x0003DCA9
		public static Duration NewInfinity(Path path = null)
		{
			return new Duration(path, 0U);
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0003FAB2 File Offset: 0x0003DCB2
		public static Duration NewTurns(Path path = null)
		{
			return new Duration(path, 1U);
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x0003FABB File Offset: 0x0003DCBB
		public static Duration NewUses(Path path = null)
		{
			return new Duration(path, 2U);
		}

		// Token: 0x1400018C RID: 396
		// (add) Token: 0x06001A54 RID: 6740 RVA: 0x0003FAC4 File Offset: 0x0003DCC4
		// (remove) Token: 0x06001A55 RID: 6741 RVA: 0x0003FAF8 File Offset: 0x0003DCF8
		public static event EventHandler<VariantUpdateEventArgs<Duration>> OnUpdate;

		// Token: 0x06001A56 RID: 6742 RVA: 0x0003FB2B File Offset: 0x0003DD2B
		public static void ClearUpdateHandlers()
		{
			Duration.OnUpdate = null;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x0003FB33 File Offset: 0x0003DD33
		public static Duration Deserialize(IReader reader, Path path = null)
		{
			Duration duration = new Duration(path);
			duration.Replace(reader, false);
			return duration;
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x0003FB44 File Offset: 0x0003DD44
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
			default:
				return null;
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x0003FB83 File Offset: 0x0003DD83
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0003FB98 File Offset: 0x0003DD98
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, Duration.Infinity.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, Duration.Turns.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, Duration.Uses.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0003FC14 File Offset: 0x0003DE14
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Duration> e = new VariantUpdateEventArgs<Duration>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Duration>> onUpdate = Duration.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04000B9B RID: 2971
		public const uint InfinityTag = 0U;

		// Token: 0x04000B9C RID: 2972
		public const uint TurnsTag = 1U;

		// Token: 0x04000B9D RID: 2973
		public const uint UsesTag = 2U;

		// Token: 0x02000279 RID: 633
		public sealed class Infinity : IState
		{
			// Token: 0x170006ED RID: 1773
			// (get) Token: 0x06001A5F RID: 6751 RVA: 0x0003FC59 File Offset: 0x0003DE59
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06001A60 RID: 6752 RVA: 0x0003FC61 File Offset: 0x0003DE61
			internal Infinity(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06001A61 RID: 6753 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06001A62 RID: 6754 RVA: 0x0003FC79 File Offset: 0x0003DE79
			internal static Duration.Infinity Deserialize(IReader reader, Path path = null)
			{
				Duration.Infinity infinity = new Duration.Infinity(path);
				infinity.Replace(reader, false);
				return infinity;
			}

			// Token: 0x06001A63 RID: 6755 RVA: 0x0003FC8C File Offset: 0x0003DE8C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06001A64 RID: 6756 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A65 RID: 6757 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06001A66 RID: 6758 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A67 RID: 6759 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A68 RID: 6760 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A69 RID: 6761 RVA: 0x0003FCA4 File Offset: 0x0003DEA4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Duration.Infinity>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Duration.Infinity> e = new FieldUpdateEventArgs<TValue, Duration.Infinity>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200027A RID: 634
		public sealed class Turns : IState
		{
			// Token: 0x170006EE RID: 1774
			// (get) Token: 0x06001A6A RID: 6762 RVA: 0x0003FCCD File Offset: 0x0003DECD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006EF RID: 1775
			// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0003FCD5 File Offset: 0x0003DED5
			// (set) Token: 0x06001A6C RID: 6764 RVA: 0x0003FCDD File Offset: 0x0003DEDD
			public ushort NumTurn { get; set; }

			// Token: 0x06001A6D RID: 6765 RVA: 0x0003FCE6 File Offset: 0x0003DEE6
			internal Turns(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400018D RID: 397
			// (add) Token: 0x06001A6E RID: 6766 RVA: 0x0003FD00 File Offset: 0x0003DF00
			// (remove) Token: 0x06001A6F RID: 6767 RVA: 0x0003FD34 File Offset: 0x0003DF34
			public static event EventHandler<FieldUpdateEventArgs<ushort, Duration.Turns>> OnNumTurnUpdate;

			// Token: 0x06001A70 RID: 6768 RVA: 0x0003FD67 File Offset: 0x0003DF67
			public static void ClearNumTurnUpdateHandlers()
			{
				Duration.Turns.OnNumTurnUpdate = null;
			}

			// Token: 0x06001A71 RID: 6769 RVA: 0x0003FD67 File Offset: 0x0003DF67
			public static void ClearUpdateHandlers()
			{
				Duration.Turns.OnNumTurnUpdate = null;
			}

			// Token: 0x06001A72 RID: 6770 RVA: 0x0003FD6F File Offset: 0x0003DF6F
			internal static Duration.Turns Deserialize(IReader reader, Path path = null)
			{
				Duration.Turns turns = new Duration.Turns(path);
				turns.Replace(reader, false);
				return turns;
			}

			// Token: 0x06001A73 RID: 6771 RVA: 0x0003FD80 File Offset: 0x0003DF80
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A74 RID: 6772 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A75 RID: 6773 RVA: 0x0003FDA0 File Offset: 0x0003DFA0
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.NumTurn = this.MaybeNotify<ushort>(0U, reader.ReadUInt16(), this.NumTurn, Duration.Turns.OnNumTurnUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A76 RID: 6774 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A77 RID: 6775 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A78 RID: 6776 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A79 RID: 6777 RVA: 0x0003FDD0 File Offset: 0x0003DFD0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Duration.Turns>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Duration.Turns> e = new FieldUpdateEventArgs<TValue, Duration.Turns>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200027B RID: 635
		public sealed class Uses : IState
		{
			// Token: 0x170006F0 RID: 1776
			// (get) Token: 0x06001A7A RID: 6778 RVA: 0x0003FDF9 File Offset: 0x0003DFF9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x170006F1 RID: 1777
			// (get) Token: 0x06001A7B RID: 6779 RVA: 0x0003FE01 File Offset: 0x0003E001
			// (set) Token: 0x06001A7C RID: 6780 RVA: 0x0003FE09 File Offset: 0x0003E009
			public ushort NumUse { get; set; }

			// Token: 0x06001A7D RID: 6781 RVA: 0x0003FE12 File Offset: 0x0003E012
			internal Uses(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x1400018E RID: 398
			// (add) Token: 0x06001A7E RID: 6782 RVA: 0x0003FE2C File Offset: 0x0003E02C
			// (remove) Token: 0x06001A7F RID: 6783 RVA: 0x0003FE60 File Offset: 0x0003E060
			public static event EventHandler<FieldUpdateEventArgs<ushort, Duration.Uses>> OnNumUseUpdate;

			// Token: 0x06001A80 RID: 6784 RVA: 0x0003FE93 File Offset: 0x0003E093
			public static void ClearNumUseUpdateHandlers()
			{
				Duration.Uses.OnNumUseUpdate = null;
			}

			// Token: 0x06001A81 RID: 6785 RVA: 0x0003FE93 File Offset: 0x0003E093
			public static void ClearUpdateHandlers()
			{
				Duration.Uses.OnNumUseUpdate = null;
			}

			// Token: 0x06001A82 RID: 6786 RVA: 0x0003FE9B File Offset: 0x0003E09B
			internal static Duration.Uses Deserialize(IReader reader, Path path = null)
			{
				Duration.Uses uses = new Duration.Uses(path);
				uses.Replace(reader, false);
				return uses;
			}

			// Token: 0x06001A83 RID: 6787 RVA: 0x0003FEAC File Offset: 0x0003E0AC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Varint);
				}
				return null;
			}

			// Token: 0x06001A84 RID: 6788 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06001A85 RID: 6789 RVA: 0x0003FECC File Offset: 0x0003E0CC
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.NumUse = this.MaybeNotify<ushort>(0U, reader.ReadUInt16(), this.NumUse, Duration.Uses.OnNumUseUpdate, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06001A86 RID: 6790 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A87 RID: 6791 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A88 RID: 6792 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001A89 RID: 6793 RVA: 0x0003FEFC File Offset: 0x0003E0FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Duration.Uses>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Duration.Uses> e = new FieldUpdateEventArgs<TValue, Duration.Uses>(tag, newValue, oldValue, this);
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
