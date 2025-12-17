using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x02000514 RID: 1300
	public sealed class AxieBirdTail : IEnumState, IState, IAxiePart
	{
		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x0600409E RID: 16542 RVA: 0x0006F47D File Offset: 0x0006D67D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x0006F485 File Offset: 0x0006D685
		// (set) Token: 0x060040A0 RID: 16544 RVA: 0x0006F48D File Offset: 0x0006D68D
		public uint Tag { get; set; }

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x0006F496 File Offset: 0x0006D696
		// (set) Token: 0x060040A2 RID: 16546 RVA: 0x0006F49E File Offset: 0x0006D69E
		public IState Variant { get; set; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x0006F4A7 File Offset: 0x0006D6A7
		[JsonIgnore]
		public AxieBirdTail.Unknown UnknownVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.Unknown;
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x060040A4 RID: 16548 RVA: 0x0006F4B4 File Offset: 0x0006D6B4
		[JsonIgnore]
		public AxieBirdTail.Swallow SwallowVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.Swallow;
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060040A5 RID: 16549 RVA: 0x0006F4C1 File Offset: 0x0006D6C1
		[JsonIgnore]
		public AxieBirdTail.FeatherFan FeatherFanVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.FeatherFan;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060040A6 RID: 16550 RVA: 0x0006F4CE File Offset: 0x0006D6CE
		[JsonIgnore]
		public AxieBirdTail.TheLastOne TheLastOneVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.TheLastOne;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x0006F4DB File Offset: 0x0006D6DB
		[JsonIgnore]
		public AxieBirdTail.Cloud CloudVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.Cloud;
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060040A8 RID: 16552 RVA: 0x0006F4E8 File Offset: 0x0006D6E8
		[JsonIgnore]
		public AxieBirdTail.GranmasFan GranmasFanVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.GranmasFan;
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x0006F4F5 File Offset: 0x0006D6F5
		[JsonIgnore]
		public AxieBirdTail.PostFight PostFightVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.PostFight;
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060040AA RID: 16554 RVA: 0x0006F502 File Offset: 0x0006D702
		[JsonIgnore]
		public AxieBirdTail.DeathShower DeathShowerVariant
		{
			get
			{
				return this.Variant as AxieBirdTail.DeathShower;
			}
		}

		// Token: 0x060040AB RID: 16555 RVA: 0x0006F50F File Offset: 0x0006D70F
		public AxieBirdTail(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x0006F51C File Offset: 0x0006D71C
		public AxieBirdTail(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new AxieBirdTail.Unknown(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new AxieBirdTail.DeathShower(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new AxieBirdTail.Swallow(this.Path.GetNested(2U));
				return;
			case 4U:
				this.Variant = new AxieBirdTail.FeatherFan(this.Path.GetNested(4U));
				return;
			case 6U:
				this.Variant = new AxieBirdTail.TheLastOne(this.Path.GetNested(6U));
				return;
			case 8U:
				this.Variant = new AxieBirdTail.Cloud(this.Path.GetNested(8U));
				return;
			case 10U:
				this.Variant = new AxieBirdTail.GranmasFan(this.Path.GetNested(10U));
				return;
			case 12U:
				this.Variant = new AxieBirdTail.PostFight(this.Path.GetNested(12U));
				return;
			}
			this.Variant = new AxieBirdTail.Unknown(this.Path.GetNested(0U));
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x0006F65E File Offset: 0x0006D85E
		public static AxieBirdTail NewUnknown(Path path = null)
		{
			return new AxieBirdTail(path, 0U);
		}

		// Token: 0x060040AE RID: 16558 RVA: 0x0006F667 File Offset: 0x0006D867
		public static AxieBirdTail NewSwallow(Path path = null)
		{
			return new AxieBirdTail(path, 2U);
		}

		// Token: 0x060040AF RID: 16559 RVA: 0x0006F670 File Offset: 0x0006D870
		public static AxieBirdTail NewFeatherFan(Path path = null)
		{
			return new AxieBirdTail(path, 4U);
		}

		// Token: 0x060040B0 RID: 16560 RVA: 0x0006F679 File Offset: 0x0006D879
		public static AxieBirdTail NewTheLastOne(Path path = null)
		{
			return new AxieBirdTail(path, 6U);
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x0006F682 File Offset: 0x0006D882
		public static AxieBirdTail NewCloud(Path path = null)
		{
			return new AxieBirdTail(path, 8U);
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x0006F68B File Offset: 0x0006D88B
		public static AxieBirdTail NewGranmasFan(Path path = null)
		{
			return new AxieBirdTail(path, 10U);
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x0006F695 File Offset: 0x0006D895
		public static AxieBirdTail NewPostFight(Path path = null)
		{
			return new AxieBirdTail(path, 12U);
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x0006F69F File Offset: 0x0006D89F
		public static AxieBirdTail NewDeathShower(Path path = null)
		{
			return new AxieBirdTail(path, 1U);
		}

		// Token: 0x14000275 RID: 629
		// (add) Token: 0x060040B5 RID: 16565 RVA: 0x0006F6A8 File Offset: 0x0006D8A8
		// (remove) Token: 0x060040B6 RID: 16566 RVA: 0x0006F6DC File Offset: 0x0006D8DC
		public static event EventHandler<VariantUpdateEventArgs<AxieBirdTail>> OnUpdate;

		// Token: 0x060040B7 RID: 16567 RVA: 0x0006F70F File Offset: 0x0006D90F
		public static void ClearUpdateHandlers()
		{
			AxieBirdTail.OnUpdate = null;
		}

		// Token: 0x060040B8 RID: 16568 RVA: 0x0006F717 File Offset: 0x0006D917
		public static AxieBirdTail Deserialize(IReader reader, Path path = null)
		{
			AxieBirdTail axieBirdTail = new AxieBirdTail(path);
			axieBirdTail.Replace(reader, false);
			return axieBirdTail;
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x0006F728 File Offset: 0x0006D928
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

		// Token: 0x060040BA RID: 16570 RVA: 0x0006F7B2 File Offset: 0x0006D9B2
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060040BB RID: 16571 RVA: 0x0006F7C8 File Offset: 0x0006D9C8
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, AxieBirdTail.Unknown.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, AxieBirdTail.DeathShower.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, AxieBirdTail.Swallow.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, AxieBirdTail.FeatherFan.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, AxieBirdTail.TheLastOne.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, AxieBirdTail.Cloud.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 10U:
				this.UpdateAndNotify(10U, AxieBirdTail.GranmasFan.Deserialize(reader, this.Path.GetNested(10U)), shouldNotify);
				return;
			case 12U:
				this.UpdateAndNotify(12U, AxieBirdTail.PostFight.Deserialize(reader, this.Path.GetNested(12U)), shouldNotify);
				return;
			}
			reader.SkipToEnd();
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x0006F900 File Offset: 0x0006DB00
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<AxieBirdTail> e = new VariantUpdateEventArgs<AxieBirdTail>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<AxieBirdTail>> onUpdate = AxieBirdTail.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x0006C2ED File Offset: 0x0006A4ED
		public CharacterClass PartClass()
		{
			return CharacterClass.NewBird(null);
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x00066D89 File Offset: 0x00064F89
		public AxiePartType PartType()
		{
			return AxiePartType.NewTail(null);
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x0006F945 File Offset: 0x0006DB45
		public uint PartValue()
		{
			return this.Tag;
		}

		// Token: 0x040013AA RID: 5034
		public const uint UnknownTag = 0U;

		// Token: 0x040013AB RID: 5035
		public const uint SwallowTag = 2U;

		// Token: 0x040013AC RID: 5036
		public const uint FeatherFanTag = 4U;

		// Token: 0x040013AD RID: 5037
		public const uint TheLastOneTag = 6U;

		// Token: 0x040013AE RID: 5038
		public const uint CloudTag = 8U;

		// Token: 0x040013AF RID: 5039
		public const uint GranmasFanTag = 10U;

		// Token: 0x040013B0 RID: 5040
		public const uint PostFightTag = 12U;

		// Token: 0x040013B1 RID: 5041
		public const uint DeathShowerTag = 1U;

		// Token: 0x02000515 RID: 1301
		public sealed class Unknown : IState
		{
			// Token: 0x17000D00 RID: 3328
			// (get) Token: 0x060040C3 RID: 16579 RVA: 0x0006F94D File Offset: 0x0006DB4D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040C4 RID: 16580 RVA: 0x0006F955 File Offset: 0x0006DB55
			internal Unknown(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040C5 RID: 16581 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040C6 RID: 16582 RVA: 0x0006F96D File Offset: 0x0006DB6D
			internal static AxieBirdTail.Unknown Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.Unknown unknown = new AxieBirdTail.Unknown(path);
				unknown.Replace(reader, false);
				return unknown;
			}

			// Token: 0x060040C7 RID: 16583 RVA: 0x0006F980 File Offset: 0x0006DB80
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040C8 RID: 16584 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060040C9 RID: 16585 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060040CA RID: 16586 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040CB RID: 16587 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040CC RID: 16588 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040CD RID: 16589 RVA: 0x0006F998 File Offset: 0x0006DB98
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.Unknown>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.Unknown> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.Unknown>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000516 RID: 1302
		public sealed class Swallow : IState
		{
			// Token: 0x17000D01 RID: 3329
			// (get) Token: 0x060040CE RID: 16590 RVA: 0x0006F9C1 File Offset: 0x0006DBC1
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040CF RID: 16591 RVA: 0x0006F9C9 File Offset: 0x0006DBC9
			internal Swallow(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040D0 RID: 16592 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040D1 RID: 16593 RVA: 0x0006F9E1 File Offset: 0x0006DBE1
			internal static AxieBirdTail.Swallow Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.Swallow swallow = new AxieBirdTail.Swallow(path);
				swallow.Replace(reader, false);
				return swallow;
			}

			// Token: 0x060040D2 RID: 16594 RVA: 0x0006F9F4 File Offset: 0x0006DBF4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040D3 RID: 16595 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060040D4 RID: 16596 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060040D5 RID: 16597 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040D6 RID: 16598 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040D7 RID: 16599 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040D8 RID: 16600 RVA: 0x0006FA0C File Offset: 0x0006DC0C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.Swallow>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.Swallow> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.Swallow>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000517 RID: 1303
		public sealed class FeatherFan : IState
		{
			// Token: 0x17000D02 RID: 3330
			// (get) Token: 0x060040D9 RID: 16601 RVA: 0x0006FA35 File Offset: 0x0006DC35
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040DA RID: 16602 RVA: 0x0006FA3D File Offset: 0x0006DC3D
			internal FeatherFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040DB RID: 16603 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040DC RID: 16604 RVA: 0x0006FA55 File Offset: 0x0006DC55
			internal static AxieBirdTail.FeatherFan Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.FeatherFan featherFan = new AxieBirdTail.FeatherFan(path);
				featherFan.Replace(reader, false);
				return featherFan;
			}

			// Token: 0x060040DD RID: 16605 RVA: 0x0006FA68 File Offset: 0x0006DC68
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040DE RID: 16606 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060040DF RID: 16607 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060040E0 RID: 16608 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040E1 RID: 16609 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040E2 RID: 16610 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040E3 RID: 16611 RVA: 0x0006FA80 File Offset: 0x0006DC80
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.FeatherFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.FeatherFan> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.FeatherFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000518 RID: 1304
		public sealed class TheLastOne : IState
		{
			// Token: 0x17000D03 RID: 3331
			// (get) Token: 0x060040E4 RID: 16612 RVA: 0x0006FAA9 File Offset: 0x0006DCA9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040E5 RID: 16613 RVA: 0x0006FAB1 File Offset: 0x0006DCB1
			internal TheLastOne(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040E6 RID: 16614 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040E7 RID: 16615 RVA: 0x0006FAC9 File Offset: 0x0006DCC9
			internal static AxieBirdTail.TheLastOne Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.TheLastOne theLastOne = new AxieBirdTail.TheLastOne(path);
				theLastOne.Replace(reader, false);
				return theLastOne;
			}

			// Token: 0x060040E8 RID: 16616 RVA: 0x0006FADC File Offset: 0x0006DCDC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040E9 RID: 16617 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060040EA RID: 16618 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060040EB RID: 16619 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040EC RID: 16620 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040ED RID: 16621 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040EE RID: 16622 RVA: 0x0006FAF4 File Offset: 0x0006DCF4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.TheLastOne>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.TheLastOne> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.TheLastOne>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000519 RID: 1305
		public sealed class Cloud : IState
		{
			// Token: 0x17000D04 RID: 3332
			// (get) Token: 0x060040EF RID: 16623 RVA: 0x0006FB1D File Offset: 0x0006DD1D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040F0 RID: 16624 RVA: 0x0006FB25 File Offset: 0x0006DD25
			internal Cloud(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040F1 RID: 16625 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040F2 RID: 16626 RVA: 0x0006FB3D File Offset: 0x0006DD3D
			internal static AxieBirdTail.Cloud Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.Cloud cloud = new AxieBirdTail.Cloud(path);
				cloud.Replace(reader, false);
				return cloud;
			}

			// Token: 0x060040F3 RID: 16627 RVA: 0x0006FB50 File Offset: 0x0006DD50
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040F4 RID: 16628 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x060040F5 RID: 16629 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x060040F6 RID: 16630 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040F7 RID: 16631 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040F8 RID: 16632 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060040F9 RID: 16633 RVA: 0x0006FB68 File Offset: 0x0006DD68
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.Cloud>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.Cloud> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.Cloud>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200051A RID: 1306
		public sealed class GranmasFan : IState
		{
			// Token: 0x17000D05 RID: 3333
			// (get) Token: 0x060040FA RID: 16634 RVA: 0x0006FB91 File Offset: 0x0006DD91
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060040FB RID: 16635 RVA: 0x0006FB99 File Offset: 0x0006DD99
			internal GranmasFan(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060040FC RID: 16636 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060040FD RID: 16637 RVA: 0x0006FBB1 File Offset: 0x0006DDB1
			internal static AxieBirdTail.GranmasFan Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.GranmasFan granmasFan = new AxieBirdTail.GranmasFan(path);
				granmasFan.Replace(reader, false);
				return granmasFan;
			}

			// Token: 0x060040FE RID: 16638 RVA: 0x0006FBC4 File Offset: 0x0006DDC4
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x060040FF RID: 16639 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004100 RID: 16640 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004101 RID: 16641 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004102 RID: 16642 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004103 RID: 16643 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004104 RID: 16644 RVA: 0x0006FBDC File Offset: 0x0006DDDC
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.GranmasFan>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.GranmasFan> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.GranmasFan>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200051B RID: 1307
		public sealed class PostFight : IState
		{
			// Token: 0x17000D06 RID: 3334
			// (get) Token: 0x06004105 RID: 16645 RVA: 0x0006FC05 File Offset: 0x0006DE05
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004106 RID: 16646 RVA: 0x0006FC0D File Offset: 0x0006DE0D
			internal PostFight(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004107 RID: 16647 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004108 RID: 16648 RVA: 0x0006FC25 File Offset: 0x0006DE25
			internal static AxieBirdTail.PostFight Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.PostFight postFight = new AxieBirdTail.PostFight(path);
				postFight.Replace(reader, false);
				return postFight;
			}

			// Token: 0x06004109 RID: 16649 RVA: 0x0006FC38 File Offset: 0x0006DE38
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600410A RID: 16650 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600410B RID: 16651 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600410C RID: 16652 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600410D RID: 16653 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600410E RID: 16654 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600410F RID: 16655 RVA: 0x0006FC50 File Offset: 0x0006DE50
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.PostFight>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.PostFight> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.PostFight>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200051C RID: 1308
		public sealed class DeathShower : IState
		{
			// Token: 0x17000D07 RID: 3335
			// (get) Token: 0x06004110 RID: 16656 RVA: 0x0006FC79 File Offset: 0x0006DE79
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06004111 RID: 16657 RVA: 0x0006FC81 File Offset: 0x0006DE81
			internal DeathShower(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06004112 RID: 16658 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06004113 RID: 16659 RVA: 0x0006FC99 File Offset: 0x0006DE99
			internal static AxieBirdTail.DeathShower Deserialize(IReader reader, Path path = null)
			{
				AxieBirdTail.DeathShower deathShower = new AxieBirdTail.DeathShower(path);
				deathShower.Replace(reader, false);
				return deathShower;
			}

			// Token: 0x06004114 RID: 16660 RVA: 0x0006FCAC File Offset: 0x0006DEAC
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06004115 RID: 16661 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06004116 RID: 16662 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06004117 RID: 16663 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004118 RID: 16664 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004119 RID: 16665 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600411A RID: 16666 RVA: 0x0006FCC4 File Offset: 0x0006DEC4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, AxieBirdTail.DeathShower>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, AxieBirdTail.DeathShower> e = new FieldUpdateEventArgs<TValue, AxieBirdTail.DeathShower>(tag, newValue, oldValue, this);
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
