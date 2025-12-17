using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x020005A9 RID: 1449
	public sealed class AxieMechPart : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x0600497D RID: 18813 RVA: 0x0007A0D1 File Offset: 0x000782D1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x0600497E RID: 18814 RVA: 0x0007A0D9 File Offset: 0x000782D9
		// (set) Token: 0x0600497F RID: 18815 RVA: 0x0007A0E1 File Offset: 0x000782E1
		public uint Tag { get; set; }

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06004980 RID: 18816 RVA: 0x0007A0EA File Offset: 0x000782EA
		// (set) Token: 0x06004981 RID: 18817 RVA: 0x0007A0F2 File Offset: 0x000782F2
		public IState Variant { get; set; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06004982 RID: 18818 RVA: 0x0007A0FB File Offset: 0x000782FB
		[JsonIgnore]
		public AxieMechPart.Eyes EyesVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Eyes;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06004983 RID: 18819 RVA: 0x0007A108 File Offset: 0x00078308
		[JsonIgnore]
		public AxieMechPart.Ears EarsVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Ears;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06004984 RID: 18820 RVA: 0x0007A115 File Offset: 0x00078315
		[JsonIgnore]
		public AxieMechPart.Mouth MouthVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Mouth;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06004985 RID: 18821 RVA: 0x0007A122 File Offset: 0x00078322
		[JsonIgnore]
		public AxieMechPart.Horn HornVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Horn;
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06004986 RID: 18822 RVA: 0x0007A12F File Offset: 0x0007832F
		[JsonIgnore]
		public AxieMechPart.Back BackVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Back;
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06004987 RID: 18823 RVA: 0x0007A13C File Offset: 0x0007833C
		[JsonIgnore]
		public AxieMechPart.Tail TailVariant
		{
			get
			{
				return this.Variant as AxieMechPart.Tail;
			}
		}

		// Token: 0x06004988 RID: 18824 RVA: 0x0007A149 File Offset: 0x00078349
		public AxieMechPart(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x0007A154 File Offset: 0x00078354
		public AxieMechPart(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieMechPart.Eyes(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieMechPart.Ears(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieMechPart.Mouth(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new AxieMechPart.Horn(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new AxieMechPart.Back(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new AxieMechPart.Tail(this.Path.GetNested(5U));
				return;
			default:
				this.Variant = new AxieMechPart.Eyes(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x0600498A RID: 18826 RVA: 0x0007A248 File Offset: 0x00078448
		public static AxieMechPart NewEyes(Path path = null)
		{
			return new AxieMechPart(path, 0U);
		}

		// Token: 0x0600498B RID: 18827 RVA: 0x0007A251 File Offset: 0x00078451
		public static AxieMechPart NewEars(Path path = null)
		{
			return new AxieMechPart(path, 1U);
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x0007A25A File Offset: 0x0007845A
		public static AxieMechPart NewMouth(Path path = null)
		{
			return new AxieMechPart(path, 2U);
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x0007A263 File Offset: 0x00078463
		public static AxieMechPart NewHorn(Path path = null)
		{
			return new AxieMechPart(path, 3U);
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x0007A26C File Offset: 0x0007846C
		public static AxieMechPart NewBack(Path path = null)
		{
			return new AxieMechPart(path, 4U);
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x0007A275 File Offset: 0x00078475
		public static AxieMechPart NewTail(Path path = null)
		{
			return new AxieMechPart(path, 5U);
		}

		// Token: 0x140002AA RID: 682
		// (add) Token: 0x06004990 RID: 18832 RVA: 0x0007A280 File Offset: 0x00078480
		// (remove) Token: 0x06004991 RID: 18833 RVA: 0x0007A2B4 File Offset: 0x000784B4
		public static event EventHandler<VariantUpdateEventArgs<AxieMechPart>> OnUpdate;

		// Token: 0x06004992 RID: 18834 RVA: 0x0007A2E7 File Offset: 0x000784E7
		public static void ClearUpdateHandlers()
		{
			AxieMechPart.OnUpdate = null;
		}

		// Token: 0x06004993 RID: 18835 RVA: 0x0007A2EF File Offset: 0x000784EF
		public static AxieMechPart Deserialize(IReader reader, Path path = null)
		{
			AxieMechPart axieMechPart = new AxieMechPart(path);
			axieMechPart.Replace(reader, false);
			return axieMechPart;
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x0007A300 File Offset: 0x00078500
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
			default:
				return null;
			}
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x0007A360 File Offset: 0x00078560
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x0007A374 File Offset: 0x00078574
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieMechPart.Eyes.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieMechPart.Ears.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieMechPart.Mouth.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, AxieMechPart.Horn.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieMechPart.Back.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, AxieMechPart.Tail.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x0007A454 File Offset: 0x00078654
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieMechPart> e = new VariantUpdateEventArgs<AxieMechPart>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieMechPart>> onUpdate = AxieMechPart.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x0600499B RID: 18843 RVA: 0x000791D9 File Offset: 0x000773D9
		public CharacterClass PartClass()
		{
			return CharacterClass.NewMech(null);
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x0007A49C File Offset: 0x0007869C
		public AxiePartType PartType()
		{
			switch (this.Tag)
			{
			case 0U:
				return AxiePartType.NewEyes(null);
			case 1U:
				return AxiePartType.NewEars(null);
			case 2U:
				return AxiePartType.NewMouth(null);
			case 3U:
				return AxiePartType.NewHorn(null);
			case 4U:
				return AxiePartType.NewBack(null);
			case 5U:
				return AxiePartType.NewTail(null);
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x0007A504 File Offset: 0x00078704
		public uint PartValue()
		{
			switch (this.Tag)
			{
			case 0U:
				return (this.Variant as AxieMechPart.Eyes).F0.PartValue();
			case 1U:
				return (this.Variant as AxieMechPart.Ears).F0.PartValue();
			case 2U:
				return (this.Variant as AxieMechPart.Mouth).F0.PartValue();
			case 3U:
				return (this.Variant as AxieMechPart.Horn).F0.PartValue();
			case 4U:
				return (this.Variant as AxieMechPart.Back).F0.PartValue();
			case 5U:
				return (this.Variant as AxieMechPart.Tail).F0.PartValue();
			default:
				throw new InvalidOperationException("Unknown part type.");
			}
		}

		// Token: 0x0400153C RID: 5436
		public const uint EyesTag = 0U;

		// Token: 0x0400153D RID: 5437
		public const uint EarsTag = 1U;

		// Token: 0x0400153E RID: 5438
		public const uint MouthTag = 2U;

		// Token: 0x0400153F RID: 5439
		public const uint HornTag = 3U;

		// Token: 0x04001540 RID: 5440
		public const uint BackTag = 4U;

		// Token: 0x04001541 RID: 5441
		public const uint TailTag = 5U;

		// Token: 0x020005AA RID: 1450
		public sealed class Eyes : IState
		{
			// Token: 0x17000E59 RID: 3673
			// (get) Token: 0x0600499E RID: 18846 RVA: 0x0007A5C9 File Offset: 0x000787C9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E5A RID: 3674
			// (get) Token: 0x0600499F RID: 18847 RVA: 0x0007A5D1 File Offset: 0x000787D1
			// (set) Token: 0x060049A0 RID: 18848 RVA: 0x0007A5D9 File Offset: 0x000787D9
			public AxieMechEyes F0 { get; set; }

			// Token: 0x060049A1 RID: 18849 RVA: 0x0007A5E2 File Offset: 0x000787E2
			internal Eyes(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechEyes(this.Path.GetNested(0U));
			}

			// Token: 0x140002AB RID: 683
			// (add) Token: 0x060049A2 RID: 18850 RVA: 0x0007A614 File Offset: 0x00078814
			// (remove) Token: 0x060049A3 RID: 18851 RVA: 0x0007A648 File Offset: 0x00078848
			public static event EventHandler<FieldUpdateEventArgs<AxieMechEyes, AxieMechPart.Eyes>> OnF0Update;

			// Token: 0x060049A4 RID: 18852 RVA: 0x0007A67B File Offset: 0x0007887B
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060049A5 RID: 18853 RVA: 0x0007A67B File Offset: 0x0007887B
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Eyes.OnF0Update = null;
			}

			// Token: 0x060049A6 RID: 18854 RVA: 0x0007A683 File Offset: 0x00078883
			internal static AxieMechPart.Eyes Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Eyes eyes = new AxieMechPart.Eyes(path);
				eyes.Replace(reader, false);
				return eyes;
			}

			// Token: 0x060049A7 RID: 18855 RVA: 0x0007A694 File Offset: 0x00078894
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049A8 RID: 18856 RVA: 0x0007A6B4 File Offset: 0x000788B4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049A9 RID: 18857 RVA: 0x0007A6C1 File Offset: 0x000788C1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechEyes>(0U, AxieMechEyes.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Eyes.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049AA RID: 18858 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049AB RID: 18859 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049AC RID: 18860 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049AD RID: 18861 RVA: 0x0007A6FC File Offset: 0x000788FC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Eyes>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Eyes> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Eyes>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005AB RID: 1451
		public sealed class Ears : IState
		{
			// Token: 0x17000E5B RID: 3675
			// (get) Token: 0x060049AE RID: 18862 RVA: 0x0007A725 File Offset: 0x00078925
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E5C RID: 3676
			// (get) Token: 0x060049AF RID: 18863 RVA: 0x0007A72D File Offset: 0x0007892D
			// (set) Token: 0x060049B0 RID: 18864 RVA: 0x0007A735 File Offset: 0x00078935
			public AxieMechEars F0 { get; set; }

			// Token: 0x060049B1 RID: 18865 RVA: 0x0007A73E File Offset: 0x0007893E
			internal Ears(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechEars(this.Path.GetNested(0U));
			}

			// Token: 0x140002AC RID: 684
			// (add) Token: 0x060049B2 RID: 18866 RVA: 0x0007A770 File Offset: 0x00078970
			// (remove) Token: 0x060049B3 RID: 18867 RVA: 0x0007A7A4 File Offset: 0x000789A4
			public static event EventHandler<FieldUpdateEventArgs<AxieMechEars, AxieMechPart.Ears>> OnF0Update;

			// Token: 0x060049B4 RID: 18868 RVA: 0x0007A7D7 File Offset: 0x000789D7
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Ears.OnF0Update = null;
			}

			// Token: 0x060049B5 RID: 18869 RVA: 0x0007A7D7 File Offset: 0x000789D7
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Ears.OnF0Update = null;
			}

			// Token: 0x060049B6 RID: 18870 RVA: 0x0007A7DF File Offset: 0x000789DF
			internal static AxieMechPart.Ears Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Ears ears = new AxieMechPart.Ears(path);
				ears.Replace(reader, false);
				return ears;
			}

			// Token: 0x060049B7 RID: 18871 RVA: 0x0007A7F0 File Offset: 0x000789F0
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049B8 RID: 18872 RVA: 0x0007A810 File Offset: 0x00078A10
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049B9 RID: 18873 RVA: 0x0007A81D File Offset: 0x00078A1D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechEars>(0U, AxieMechEars.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Ears.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049BA RID: 18874 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049BB RID: 18875 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049BC RID: 18876 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049BD RID: 18877 RVA: 0x0007A858 File Offset: 0x00078A58
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Ears>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Ears> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Ears>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005AC RID: 1452
		public sealed class Mouth : IState
		{
			// Token: 0x17000E5D RID: 3677
			// (get) Token: 0x060049BE RID: 18878 RVA: 0x0007A881 File Offset: 0x00078A81
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E5E RID: 3678
			// (get) Token: 0x060049BF RID: 18879 RVA: 0x0007A889 File Offset: 0x00078A89
			// (set) Token: 0x060049C0 RID: 18880 RVA: 0x0007A891 File Offset: 0x00078A91
			public AxieMechMouth F0 { get; set; }

			// Token: 0x060049C1 RID: 18881 RVA: 0x0007A89A File Offset: 0x00078A9A
			internal Mouth(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechMouth(this.Path.GetNested(0U));
			}

			// Token: 0x140002AD RID: 685
			// (add) Token: 0x060049C2 RID: 18882 RVA: 0x0007A8CC File Offset: 0x00078ACC
			// (remove) Token: 0x060049C3 RID: 18883 RVA: 0x0007A900 File Offset: 0x00078B00
			public static event EventHandler<FieldUpdateEventArgs<AxieMechMouth, AxieMechPart.Mouth>> OnF0Update;

			// Token: 0x060049C4 RID: 18884 RVA: 0x0007A933 File Offset: 0x00078B33
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060049C5 RID: 18885 RVA: 0x0007A933 File Offset: 0x00078B33
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Mouth.OnF0Update = null;
			}

			// Token: 0x060049C6 RID: 18886 RVA: 0x0007A93B File Offset: 0x00078B3B
			internal static AxieMechPart.Mouth Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Mouth mouth = new AxieMechPart.Mouth(path);
				mouth.Replace(reader, false);
				return mouth;
			}

			// Token: 0x060049C7 RID: 18887 RVA: 0x0007A94C File Offset: 0x00078B4C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049C8 RID: 18888 RVA: 0x0007A96C File Offset: 0x00078B6C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049C9 RID: 18889 RVA: 0x0007A979 File Offset: 0x00078B79
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechMouth>(0U, AxieMechMouth.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Mouth.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049CA RID: 18890 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049CB RID: 18891 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049CC RID: 18892 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049CD RID: 18893 RVA: 0x0007A9B4 File Offset: 0x00078BB4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Mouth>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Mouth> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Mouth>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005AD RID: 1453
		public sealed class Horn : IState
		{
			// Token: 0x17000E5F RID: 3679
			// (get) Token: 0x060049CE RID: 18894 RVA: 0x0007A9DD File Offset: 0x00078BDD
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E60 RID: 3680
			// (get) Token: 0x060049CF RID: 18895 RVA: 0x0007A9E5 File Offset: 0x00078BE5
			// (set) Token: 0x060049D0 RID: 18896 RVA: 0x0007A9ED File Offset: 0x00078BED
			public AxieMechHorn F0 { get; set; }

			// Token: 0x060049D1 RID: 18897 RVA: 0x0007A9F6 File Offset: 0x00078BF6
			internal Horn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechHorn(this.Path.GetNested(0U));
			}

			// Token: 0x140002AE RID: 686
			// (add) Token: 0x060049D2 RID: 18898 RVA: 0x0007AA28 File Offset: 0x00078C28
			// (remove) Token: 0x060049D3 RID: 18899 RVA: 0x0007AA5C File Offset: 0x00078C5C
			public static event EventHandler<FieldUpdateEventArgs<AxieMechHorn, AxieMechPart.Horn>> OnF0Update;

			// Token: 0x060049D4 RID: 18900 RVA: 0x0007AA8F File Offset: 0x00078C8F
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Horn.OnF0Update = null;
			}

			// Token: 0x060049D5 RID: 18901 RVA: 0x0007AA8F File Offset: 0x00078C8F
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Horn.OnF0Update = null;
			}

			// Token: 0x060049D6 RID: 18902 RVA: 0x0007AA97 File Offset: 0x00078C97
			internal static AxieMechPart.Horn Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Horn horn = new AxieMechPart.Horn(path);
				horn.Replace(reader, false);
				return horn;
			}

			// Token: 0x060049D7 RID: 18903 RVA: 0x0007AAA8 File Offset: 0x00078CA8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049D8 RID: 18904 RVA: 0x0007AAC8 File Offset: 0x00078CC8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049D9 RID: 18905 RVA: 0x0007AAD5 File Offset: 0x00078CD5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechHorn>(0U, AxieMechHorn.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Horn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049DA RID: 18906 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049DB RID: 18907 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049DC RID: 18908 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049DD RID: 18909 RVA: 0x0007AB10 File Offset: 0x00078D10
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Horn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Horn> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Horn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005AE RID: 1454
		public sealed class Back : IState
		{
			// Token: 0x17000E61 RID: 3681
			// (get) Token: 0x060049DE RID: 18910 RVA: 0x0007AB39 File Offset: 0x00078D39
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E62 RID: 3682
			// (get) Token: 0x060049DF RID: 18911 RVA: 0x0007AB41 File Offset: 0x00078D41
			// (set) Token: 0x060049E0 RID: 18912 RVA: 0x0007AB49 File Offset: 0x00078D49
			public AxieMechBack F0 { get; set; }

			// Token: 0x060049E1 RID: 18913 RVA: 0x0007AB52 File Offset: 0x00078D52
			internal Back(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechBack(this.Path.GetNested(0U));
			}

			// Token: 0x140002AF RID: 687
			// (add) Token: 0x060049E2 RID: 18914 RVA: 0x0007AB84 File Offset: 0x00078D84
			// (remove) Token: 0x060049E3 RID: 18915 RVA: 0x0007ABB8 File Offset: 0x00078DB8
			public static event EventHandler<FieldUpdateEventArgs<AxieMechBack, AxieMechPart.Back>> OnF0Update;

			// Token: 0x060049E4 RID: 18916 RVA: 0x0007ABEB File Offset: 0x00078DEB
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Back.OnF0Update = null;
			}

			// Token: 0x060049E5 RID: 18917 RVA: 0x0007ABEB File Offset: 0x00078DEB
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Back.OnF0Update = null;
			}

			// Token: 0x060049E6 RID: 18918 RVA: 0x0007ABF3 File Offset: 0x00078DF3
			internal static AxieMechPart.Back Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Back back = new AxieMechPart.Back(path);
				back.Replace(reader, false);
				return back;
			}

			// Token: 0x060049E7 RID: 18919 RVA: 0x0007AC04 File Offset: 0x00078E04
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049E8 RID: 18920 RVA: 0x0007AC24 File Offset: 0x00078E24
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049E9 RID: 18921 RVA: 0x0007AC31 File Offset: 0x00078E31
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechBack>(0U, AxieMechBack.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Back.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049EA RID: 18922 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049EB RID: 18923 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049EC RID: 18924 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049ED RID: 18925 RVA: 0x0007AC6C File Offset: 0x00078E6C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Back>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Back> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Back>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x020005AF RID: 1455
		public sealed class Tail : IState
		{
			// Token: 0x17000E63 RID: 3683
			// (get) Token: 0x060049EE RID: 18926 RVA: 0x0007AC95 File Offset: 0x00078E95
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000E64 RID: 3684
			// (get) Token: 0x060049EF RID: 18927 RVA: 0x0007AC9D File Offset: 0x00078E9D
			// (set) Token: 0x060049F0 RID: 18928 RVA: 0x0007ACA5 File Offset: 0x00078EA5
			public AxieMechTail F0 { get; set; }

			// Token: 0x060049F1 RID: 18929 RVA: 0x0007ACAE File Offset: 0x00078EAE
			internal Tail(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new AxieMechTail(this.Path.GetNested(0U));
			}

			// Token: 0x140002B0 RID: 688
			// (add) Token: 0x060049F2 RID: 18930 RVA: 0x0007ACE0 File Offset: 0x00078EE0
			// (remove) Token: 0x060049F3 RID: 18931 RVA: 0x0007AD14 File Offset: 0x00078F14
			public static event EventHandler<FieldUpdateEventArgs<AxieMechTail, AxieMechPart.Tail>> OnF0Update;

			// Token: 0x060049F4 RID: 18932 RVA: 0x0007AD47 File Offset: 0x00078F47
			public static void ClearF0UpdateHandlers()
			{
				AxieMechPart.Tail.OnF0Update = null;
			}

			// Token: 0x060049F5 RID: 18933 RVA: 0x0007AD47 File Offset: 0x00078F47
			public static void ClearUpdateHandlers()
			{
				AxieMechPart.Tail.OnF0Update = null;
			}

			// Token: 0x060049F6 RID: 18934 RVA: 0x0007AD4F File Offset: 0x00078F4F
			internal static AxieMechPart.Tail Deserialize(IReader reader, Path path = null)
			{
				AxieMechPart.Tail tail = new AxieMechPart.Tail(path);
				tail.Replace(reader, false);
				return tail;
			}

			// Token: 0x060049F7 RID: 18935 RVA: 0x0007AD60 File Offset: 0x00078F60
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060049F8 RID: 18936 RVA: 0x0007AD80 File Offset: 0x00078F80
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060049F9 RID: 18937 RVA: 0x0007AD8D File Offset: 0x00078F8D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<AxieMechTail>(0U, AxieMechTail.Deserialize(reader, this.Path.GetNested(0U)), this.F0, AxieMechPart.Tail.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060049FA RID: 18938 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049FB RID: 18939 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049FC RID: 18940 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060049FD RID: 18941 RVA: 0x0007ADC8 File Offset: 0x00078FC8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieMechPart.Tail>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieMechPart.Tail> e = new FieldUpdateEventArgs<TValue, AxieMechPart.Tail>(tag, newValue, oldValue, this);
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
