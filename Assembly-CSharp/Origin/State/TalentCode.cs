using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200044D RID: 1101
	public sealed class TalentCode : IEnumState, IState
	{
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06003535 RID: 13621 RVA: 0x000618D1 File Offset: 0x0005FAD1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x000618D9 File Offset: 0x0005FAD9
		// (set) Token: 0x06003537 RID: 13623 RVA: 0x000618E1 File Offset: 0x0005FAE1
		public uint Tag { get; set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x000618EA File Offset: 0x0005FAEA
		// (set) Token: 0x06003539 RID: 13625 RVA: 0x000618F2 File Offset: 0x0005FAF2
		public IState Variant { get; set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x000618FB File Offset: 0x0005FAFB
		[JsonIgnore]
		public TalentCode.Beast BeastVariant
		{
			get
			{
				return this.Variant as TalentCode.Beast;
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600353B RID: 13627 RVA: 0x00061908 File Offset: 0x0005FB08
		[JsonIgnore]
		public TalentCode.Plant PlantVariant
		{
			get
			{
				return this.Variant as TalentCode.Plant;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x00061915 File Offset: 0x0005FB15
		[JsonIgnore]
		public TalentCode.Aquatic AquaticVariant
		{
			get
			{
				return this.Variant as TalentCode.Aquatic;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x0600353D RID: 13629 RVA: 0x00061922 File Offset: 0x0005FB22
		[JsonIgnore]
		public TalentCode.Bug BugVariant
		{
			get
			{
				return this.Variant as TalentCode.Bug;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x0006192F File Offset: 0x0005FB2F
		[JsonIgnore]
		public TalentCode.Reptile ReptileVariant
		{
			get
			{
				return this.Variant as TalentCode.Reptile;
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x0600353F RID: 13631 RVA: 0x0006193C File Offset: 0x0005FB3C
		[JsonIgnore]
		public TalentCode.Bird BirdVariant
		{
			get
			{
				return this.Variant as TalentCode.Bird;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x00061949 File Offset: 0x0005FB49
		[JsonIgnore]
		public TalentCode.Mech MechVariant
		{
			get
			{
				return this.Variant as TalentCode.Mech;
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06003541 RID: 13633 RVA: 0x00061956 File Offset: 0x0005FB56
		[JsonIgnore]
		public TalentCode.Dawn DawnVariant
		{
			get
			{
				return this.Variant as TalentCode.Dawn;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x00061963 File Offset: 0x0005FB63
		[JsonIgnore]
		public TalentCode.Dusk DuskVariant
		{
			get
			{
				return this.Variant as TalentCode.Dusk;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06003543 RID: 13635 RVA: 0x00061970 File Offset: 0x0005FB70
		[JsonIgnore]
		public TalentCode.Utility UtilityVariant
		{
			get
			{
				return this.Variant as TalentCode.Utility;
			}
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x0006197D File Offset: 0x0005FB7D
		public TalentCode(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x00061988 File Offset: 0x0005FB88
		public TalentCode(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			switch (tag)
			{
			case 0U:
				this.Variant = new TalentCode.Beast(this.Path.GetNested(0U));
				return;
			case 1U:
				this.Variant = new TalentCode.Plant(this.Path.GetNested(1U));
				return;
			case 2U:
				this.Variant = new TalentCode.Aquatic(this.Path.GetNested(2U));
				return;
			case 3U:
				this.Variant = new TalentCode.Bug(this.Path.GetNested(3U));
				return;
			case 4U:
				this.Variant = new TalentCode.Reptile(this.Path.GetNested(4U));
				return;
			case 5U:
				this.Variant = new TalentCode.Bird(this.Path.GetNested(5U));
				return;
			case 6U:
				this.Variant = new TalentCode.Mech(this.Path.GetNested(6U));
				return;
			case 7U:
				this.Variant = new TalentCode.Dawn(this.Path.GetNested(7U));
				return;
			case 8U:
				this.Variant = new TalentCode.Dusk(this.Path.GetNested(8U));
				return;
			case 9U:
				this.Variant = new TalentCode.Utility(this.Path.GetNested(9U));
				return;
			default:
				this.Variant = new TalentCode.Beast(this.Path.GetNested(0U));
				return;
			}
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x00061AED File Offset: 0x0005FCED
		public static TalentCode NewBeast(Path path = null)
		{
			return new TalentCode(path, 0U);
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x00061AF6 File Offset: 0x0005FCF6
		public static TalentCode NewPlant(Path path = null)
		{
			return new TalentCode(path, 1U);
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x00061AFF File Offset: 0x0005FCFF
		public static TalentCode NewAquatic(Path path = null)
		{
			return new TalentCode(path, 2U);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x00061B08 File Offset: 0x0005FD08
		public static TalentCode NewBug(Path path = null)
		{
			return new TalentCode(path, 3U);
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00061B11 File Offset: 0x0005FD11
		public static TalentCode NewReptile(Path path = null)
		{
			return new TalentCode(path, 4U);
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x00061B1A File Offset: 0x0005FD1A
		public static TalentCode NewBird(Path path = null)
		{
			return new TalentCode(path, 5U);
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x00061B23 File Offset: 0x0005FD23
		public static TalentCode NewMech(Path path = null)
		{
			return new TalentCode(path, 6U);
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x00061B2C File Offset: 0x0005FD2C
		public static TalentCode NewDawn(Path path = null)
		{
			return new TalentCode(path, 7U);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x00061B35 File Offset: 0x0005FD35
		public static TalentCode NewDusk(Path path = null)
		{
			return new TalentCode(path, 8U);
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x00061B3E File Offset: 0x0005FD3E
		public static TalentCode NewUtility(Path path = null)
		{
			return new TalentCode(path, 9U);
		}

		// Token: 0x1400023E RID: 574
		// (add) Token: 0x06003550 RID: 13648 RVA: 0x00061B48 File Offset: 0x0005FD48
		// (remove) Token: 0x06003551 RID: 13649 RVA: 0x00061B7C File Offset: 0x0005FD7C
		public static event EventHandler<VariantUpdateEventArgs<TalentCode>> OnUpdate;

		// Token: 0x06003552 RID: 13650 RVA: 0x00061BAF File Offset: 0x0005FDAF
		public static void ClearUpdateHandlers()
		{
			TalentCode.OnUpdate = null;
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x00061BB7 File Offset: 0x0005FDB7
		public static TalentCode Deserialize(IReader reader, Path path = null)
		{
			TalentCode talentCode = new TalentCode(path);
			talentCode.Replace(reader, false);
			return talentCode;
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x00061BC8 File Offset: 0x0005FDC8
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
			case 7U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x00061C54 File Offset: 0x0005FE54
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x00061C68 File Offset: 0x0005FE68
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.UpdateAndNotify(0U, TalentCode.Beast.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			case 1U:
				this.UpdateAndNotify(1U, TalentCode.Plant.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
				return;
			case 2U:
				this.UpdateAndNotify(2U, TalentCode.Aquatic.Deserialize(reader, this.Path.GetNested(2U)), shouldNotify);
				return;
			case 3U:
				this.UpdateAndNotify(3U, TalentCode.Bug.Deserialize(reader, this.Path.GetNested(3U)), shouldNotify);
				return;
			case 4U:
				this.UpdateAndNotify(4U, TalentCode.Reptile.Deserialize(reader, this.Path.GetNested(4U)), shouldNotify);
				return;
			case 5U:
				this.UpdateAndNotify(5U, TalentCode.Bird.Deserialize(reader, this.Path.GetNested(5U)), shouldNotify);
				return;
			case 6U:
				this.UpdateAndNotify(6U, TalentCode.Mech.Deserialize(reader, this.Path.GetNested(6U)), shouldNotify);
				return;
			case 7U:
				this.UpdateAndNotify(7U, TalentCode.Dawn.Deserialize(reader, this.Path.GetNested(7U)), shouldNotify);
				return;
			case 8U:
				this.UpdateAndNotify(8U, TalentCode.Dusk.Deserialize(reader, this.Path.GetNested(8U)), shouldNotify);
				return;
			case 9U:
				this.UpdateAndNotify(9U, TalentCode.Utility.Deserialize(reader, this.Path.GetNested(9U)), shouldNotify);
				return;
			default:
				reader.SkipToEnd();
				return;
			}
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x00061DC8 File Offset: 0x0005FFC8
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<TalentCode> e = new VariantUpdateEventArgs<TalentCode>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<TalentCode>> onUpdate = TalentCode.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x040011B0 RID: 4528
		public const uint BeastTag = 0U;

		// Token: 0x040011B1 RID: 4529
		public const uint PlantTag = 1U;

		// Token: 0x040011B2 RID: 4530
		public const uint AquaticTag = 2U;

		// Token: 0x040011B3 RID: 4531
		public const uint BugTag = 3U;

		// Token: 0x040011B4 RID: 4532
		public const uint ReptileTag = 4U;

		// Token: 0x040011B5 RID: 4533
		public const uint BirdTag = 5U;

		// Token: 0x040011B6 RID: 4534
		public const uint MechTag = 6U;

		// Token: 0x040011B7 RID: 4535
		public const uint DawnTag = 7U;

		// Token: 0x040011B8 RID: 4536
		public const uint DuskTag = 8U;

		// Token: 0x040011B9 RID: 4537
		public const uint UtilityTag = 9U;

		// Token: 0x0200044E RID: 1102
		public sealed class Beast : IState
		{
			// Token: 0x17000B3F RID: 2879
			// (get) Token: 0x0600355B RID: 13659 RVA: 0x00061E0D File Offset: 0x0006000D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B40 RID: 2880
			// (get) Token: 0x0600355C RID: 13660 RVA: 0x00061E15 File Offset: 0x00060015
			// (set) Token: 0x0600355D RID: 13661 RVA: 0x00061E1D File Offset: 0x0006001D
			public TalentPoint F0 { get; set; }

			// Token: 0x0600355E RID: 13662 RVA: 0x00061E26 File Offset: 0x00060026
			internal Beast(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x1400023F RID: 575
			// (add) Token: 0x0600355F RID: 13663 RVA: 0x00061E58 File Offset: 0x00060058
			// (remove) Token: 0x06003560 RID: 13664 RVA: 0x00061E8C File Offset: 0x0006008C
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Beast>> OnF0Update;

			// Token: 0x06003561 RID: 13665 RVA: 0x00061EBF File Offset: 0x000600BF
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Beast.OnF0Update = null;
			}

			// Token: 0x06003562 RID: 13666 RVA: 0x00061EBF File Offset: 0x000600BF
			public static void ClearUpdateHandlers()
			{
				TalentCode.Beast.OnF0Update = null;
			}

			// Token: 0x06003563 RID: 13667 RVA: 0x00061EC7 File Offset: 0x000600C7
			internal static TalentCode.Beast Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Beast beast = new TalentCode.Beast(path);
				beast.Replace(reader, false);
				return beast;
			}

			// Token: 0x06003564 RID: 13668 RVA: 0x00061ED8 File Offset: 0x000600D8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003565 RID: 13669 RVA: 0x00061EF8 File Offset: 0x000600F8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003566 RID: 13670 RVA: 0x00061F05 File Offset: 0x00060105
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Beast.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003567 RID: 13671 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003568 RID: 13672 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003569 RID: 13673 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600356A RID: 13674 RVA: 0x00061F40 File Offset: 0x00060140
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Beast>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Beast> e = new FieldUpdateEventArgs<TValue, TalentCode.Beast>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200044F RID: 1103
		public sealed class Plant : IState
		{
			// Token: 0x17000B41 RID: 2881
			// (get) Token: 0x0600356B RID: 13675 RVA: 0x00061F69 File Offset: 0x00060169
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B42 RID: 2882
			// (get) Token: 0x0600356C RID: 13676 RVA: 0x00061F71 File Offset: 0x00060171
			// (set) Token: 0x0600356D RID: 13677 RVA: 0x00061F79 File Offset: 0x00060179
			public TalentPoint F0 { get; set; }

			// Token: 0x0600356E RID: 13678 RVA: 0x00061F82 File Offset: 0x00060182
			internal Plant(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000240 RID: 576
			// (add) Token: 0x0600356F RID: 13679 RVA: 0x00061FB4 File Offset: 0x000601B4
			// (remove) Token: 0x06003570 RID: 13680 RVA: 0x00061FE8 File Offset: 0x000601E8
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Plant>> OnF0Update;

			// Token: 0x06003571 RID: 13681 RVA: 0x0006201B File Offset: 0x0006021B
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Plant.OnF0Update = null;
			}

			// Token: 0x06003572 RID: 13682 RVA: 0x0006201B File Offset: 0x0006021B
			public static void ClearUpdateHandlers()
			{
				TalentCode.Plant.OnF0Update = null;
			}

			// Token: 0x06003573 RID: 13683 RVA: 0x00062023 File Offset: 0x00060223
			internal static TalentCode.Plant Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Plant plant = new TalentCode.Plant(path);
				plant.Replace(reader, false);
				return plant;
			}

			// Token: 0x06003574 RID: 13684 RVA: 0x00062034 File Offset: 0x00060234
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003575 RID: 13685 RVA: 0x00062054 File Offset: 0x00060254
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003576 RID: 13686 RVA: 0x00062061 File Offset: 0x00060261
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Plant.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003577 RID: 13687 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003578 RID: 13688 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003579 RID: 13689 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600357A RID: 13690 RVA: 0x0006209C File Offset: 0x0006029C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Plant>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Plant> e = new FieldUpdateEventArgs<TValue, TalentCode.Plant>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000450 RID: 1104
		public sealed class Aquatic : IState
		{
			// Token: 0x17000B43 RID: 2883
			// (get) Token: 0x0600357B RID: 13691 RVA: 0x000620C5 File Offset: 0x000602C5
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B44 RID: 2884
			// (get) Token: 0x0600357C RID: 13692 RVA: 0x000620CD File Offset: 0x000602CD
			// (set) Token: 0x0600357D RID: 13693 RVA: 0x000620D5 File Offset: 0x000602D5
			public TalentPoint F0 { get; set; }

			// Token: 0x0600357E RID: 13694 RVA: 0x000620DE File Offset: 0x000602DE
			internal Aquatic(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000241 RID: 577
			// (add) Token: 0x0600357F RID: 13695 RVA: 0x00062110 File Offset: 0x00060310
			// (remove) Token: 0x06003580 RID: 13696 RVA: 0x00062144 File Offset: 0x00060344
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Aquatic>> OnF0Update;

			// Token: 0x06003581 RID: 13697 RVA: 0x00062177 File Offset: 0x00060377
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Aquatic.OnF0Update = null;
			}

			// Token: 0x06003582 RID: 13698 RVA: 0x00062177 File Offset: 0x00060377
			public static void ClearUpdateHandlers()
			{
				TalentCode.Aquatic.OnF0Update = null;
			}

			// Token: 0x06003583 RID: 13699 RVA: 0x0006217F File Offset: 0x0006037F
			internal static TalentCode.Aquatic Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Aquatic aquatic = new TalentCode.Aquatic(path);
				aquatic.Replace(reader, false);
				return aquatic;
			}

			// Token: 0x06003584 RID: 13700 RVA: 0x00062190 File Offset: 0x00060390
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003585 RID: 13701 RVA: 0x000621B0 File Offset: 0x000603B0
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003586 RID: 13702 RVA: 0x000621BD File Offset: 0x000603BD
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Aquatic.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003587 RID: 13703 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003588 RID: 13704 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003589 RID: 13705 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600358A RID: 13706 RVA: 0x000621F8 File Offset: 0x000603F8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Aquatic>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Aquatic> e = new FieldUpdateEventArgs<TValue, TalentCode.Aquatic>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000451 RID: 1105
		public sealed class Bug : IState
		{
			// Token: 0x17000B45 RID: 2885
			// (get) Token: 0x0600358B RID: 13707 RVA: 0x00062221 File Offset: 0x00060421
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B46 RID: 2886
			// (get) Token: 0x0600358C RID: 13708 RVA: 0x00062229 File Offset: 0x00060429
			// (set) Token: 0x0600358D RID: 13709 RVA: 0x00062231 File Offset: 0x00060431
			public TalentPoint F0 { get; set; }

			// Token: 0x0600358E RID: 13710 RVA: 0x0006223A File Offset: 0x0006043A
			internal Bug(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000242 RID: 578
			// (add) Token: 0x0600358F RID: 13711 RVA: 0x0006226C File Offset: 0x0006046C
			// (remove) Token: 0x06003590 RID: 13712 RVA: 0x000622A0 File Offset: 0x000604A0
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Bug>> OnF0Update;

			// Token: 0x06003591 RID: 13713 RVA: 0x000622D3 File Offset: 0x000604D3
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Bug.OnF0Update = null;
			}

			// Token: 0x06003592 RID: 13714 RVA: 0x000622D3 File Offset: 0x000604D3
			public static void ClearUpdateHandlers()
			{
				TalentCode.Bug.OnF0Update = null;
			}

			// Token: 0x06003593 RID: 13715 RVA: 0x000622DB File Offset: 0x000604DB
			internal static TalentCode.Bug Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Bug bug = new TalentCode.Bug(path);
				bug.Replace(reader, false);
				return bug;
			}

			// Token: 0x06003594 RID: 13716 RVA: 0x000622EC File Offset: 0x000604EC
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x06003595 RID: 13717 RVA: 0x0006230C File Offset: 0x0006050C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x06003596 RID: 13718 RVA: 0x00062319 File Offset: 0x00060519
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Bug.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x06003597 RID: 13719 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003598 RID: 13720 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003599 RID: 13721 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600359A RID: 13722 RVA: 0x00062354 File Offset: 0x00060554
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Bug>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Bug> e = new FieldUpdateEventArgs<TValue, TalentCode.Bug>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000452 RID: 1106
		public sealed class Reptile : IState
		{
			// Token: 0x17000B47 RID: 2887
			// (get) Token: 0x0600359B RID: 13723 RVA: 0x0006237D File Offset: 0x0006057D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B48 RID: 2888
			// (get) Token: 0x0600359C RID: 13724 RVA: 0x00062385 File Offset: 0x00060585
			// (set) Token: 0x0600359D RID: 13725 RVA: 0x0006238D File Offset: 0x0006058D
			public TalentPoint F0 { get; set; }

			// Token: 0x0600359E RID: 13726 RVA: 0x00062396 File Offset: 0x00060596
			internal Reptile(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000243 RID: 579
			// (add) Token: 0x0600359F RID: 13727 RVA: 0x000623C8 File Offset: 0x000605C8
			// (remove) Token: 0x060035A0 RID: 13728 RVA: 0x000623FC File Offset: 0x000605FC
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Reptile>> OnF0Update;

			// Token: 0x060035A1 RID: 13729 RVA: 0x0006242F File Offset: 0x0006062F
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Reptile.OnF0Update = null;
			}

			// Token: 0x060035A2 RID: 13730 RVA: 0x0006242F File Offset: 0x0006062F
			public static void ClearUpdateHandlers()
			{
				TalentCode.Reptile.OnF0Update = null;
			}

			// Token: 0x060035A3 RID: 13731 RVA: 0x00062437 File Offset: 0x00060637
			internal static TalentCode.Reptile Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Reptile reptile = new TalentCode.Reptile(path);
				reptile.Replace(reader, false);
				return reptile;
			}

			// Token: 0x060035A4 RID: 13732 RVA: 0x00062448 File Offset: 0x00060648
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035A5 RID: 13733 RVA: 0x00062468 File Offset: 0x00060668
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035A6 RID: 13734 RVA: 0x00062475 File Offset: 0x00060675
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Reptile.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035A7 RID: 13735 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035A8 RID: 13736 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035A9 RID: 13737 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035AA RID: 13738 RVA: 0x000624B0 File Offset: 0x000606B0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Reptile>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Reptile> e = new FieldUpdateEventArgs<TValue, TalentCode.Reptile>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000453 RID: 1107
		public sealed class Bird : IState
		{
			// Token: 0x17000B49 RID: 2889
			// (get) Token: 0x060035AB RID: 13739 RVA: 0x000624D9 File Offset: 0x000606D9
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B4A RID: 2890
			// (get) Token: 0x060035AC RID: 13740 RVA: 0x000624E1 File Offset: 0x000606E1
			// (set) Token: 0x060035AD RID: 13741 RVA: 0x000624E9 File Offset: 0x000606E9
			public TalentPoint F0 { get; set; }

			// Token: 0x060035AE RID: 13742 RVA: 0x000624F2 File Offset: 0x000606F2
			internal Bird(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000244 RID: 580
			// (add) Token: 0x060035AF RID: 13743 RVA: 0x00062524 File Offset: 0x00060724
			// (remove) Token: 0x060035B0 RID: 13744 RVA: 0x00062558 File Offset: 0x00060758
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Bird>> OnF0Update;

			// Token: 0x060035B1 RID: 13745 RVA: 0x0006258B File Offset: 0x0006078B
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Bird.OnF0Update = null;
			}

			// Token: 0x060035B2 RID: 13746 RVA: 0x0006258B File Offset: 0x0006078B
			public static void ClearUpdateHandlers()
			{
				TalentCode.Bird.OnF0Update = null;
			}

			// Token: 0x060035B3 RID: 13747 RVA: 0x00062593 File Offset: 0x00060793
			internal static TalentCode.Bird Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Bird bird = new TalentCode.Bird(path);
				bird.Replace(reader, false);
				return bird;
			}

			// Token: 0x060035B4 RID: 13748 RVA: 0x000625A4 File Offset: 0x000607A4
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035B5 RID: 13749 RVA: 0x000625C4 File Offset: 0x000607C4
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035B6 RID: 13750 RVA: 0x000625D1 File Offset: 0x000607D1
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Bird.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035B7 RID: 13751 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035B8 RID: 13752 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035B9 RID: 13753 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035BA RID: 13754 RVA: 0x0006260C File Offset: 0x0006080C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Bird>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Bird> e = new FieldUpdateEventArgs<TValue, TalentCode.Bird>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000454 RID: 1108
		public sealed class Mech : IState
		{
			// Token: 0x17000B4B RID: 2891
			// (get) Token: 0x060035BB RID: 13755 RVA: 0x00062635 File Offset: 0x00060835
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B4C RID: 2892
			// (get) Token: 0x060035BC RID: 13756 RVA: 0x0006263D File Offset: 0x0006083D
			// (set) Token: 0x060035BD RID: 13757 RVA: 0x00062645 File Offset: 0x00060845
			public TalentPoint F0 { get; set; }

			// Token: 0x060035BE RID: 13758 RVA: 0x0006264E File Offset: 0x0006084E
			internal Mech(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000245 RID: 581
			// (add) Token: 0x060035BF RID: 13759 RVA: 0x00062680 File Offset: 0x00060880
			// (remove) Token: 0x060035C0 RID: 13760 RVA: 0x000626B4 File Offset: 0x000608B4
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Mech>> OnF0Update;

			// Token: 0x060035C1 RID: 13761 RVA: 0x000626E7 File Offset: 0x000608E7
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Mech.OnF0Update = null;
			}

			// Token: 0x060035C2 RID: 13762 RVA: 0x000626E7 File Offset: 0x000608E7
			public static void ClearUpdateHandlers()
			{
				TalentCode.Mech.OnF0Update = null;
			}

			// Token: 0x060035C3 RID: 13763 RVA: 0x000626EF File Offset: 0x000608EF
			internal static TalentCode.Mech Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Mech mech = new TalentCode.Mech(path);
				mech.Replace(reader, false);
				return mech;
			}

			// Token: 0x060035C4 RID: 13764 RVA: 0x00062700 File Offset: 0x00060900
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035C5 RID: 13765 RVA: 0x00062720 File Offset: 0x00060920
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035C6 RID: 13766 RVA: 0x0006272D File Offset: 0x0006092D
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Mech.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035C7 RID: 13767 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035C8 RID: 13768 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035C9 RID: 13769 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035CA RID: 13770 RVA: 0x00062768 File Offset: 0x00060968
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Mech>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Mech> e = new FieldUpdateEventArgs<TValue, TalentCode.Mech>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000455 RID: 1109
		public sealed class Dawn : IState
		{
			// Token: 0x17000B4D RID: 2893
			// (get) Token: 0x060035CB RID: 13771 RVA: 0x00062791 File Offset: 0x00060991
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B4E RID: 2894
			// (get) Token: 0x060035CC RID: 13772 RVA: 0x00062799 File Offset: 0x00060999
			// (set) Token: 0x060035CD RID: 13773 RVA: 0x000627A1 File Offset: 0x000609A1
			public TalentPoint F0 { get; set; }

			// Token: 0x060035CE RID: 13774 RVA: 0x000627AA File Offset: 0x000609AA
			internal Dawn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000246 RID: 582
			// (add) Token: 0x060035CF RID: 13775 RVA: 0x000627DC File Offset: 0x000609DC
			// (remove) Token: 0x060035D0 RID: 13776 RVA: 0x00062810 File Offset: 0x00060A10
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Dawn>> OnF0Update;

			// Token: 0x060035D1 RID: 13777 RVA: 0x00062843 File Offset: 0x00060A43
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Dawn.OnF0Update = null;
			}

			// Token: 0x060035D2 RID: 13778 RVA: 0x00062843 File Offset: 0x00060A43
			public static void ClearUpdateHandlers()
			{
				TalentCode.Dawn.OnF0Update = null;
			}

			// Token: 0x060035D3 RID: 13779 RVA: 0x0006284B File Offset: 0x00060A4B
			internal static TalentCode.Dawn Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Dawn dawn = new TalentCode.Dawn(path);
				dawn.Replace(reader, false);
				return dawn;
			}

			// Token: 0x060035D4 RID: 13780 RVA: 0x0006285C File Offset: 0x00060A5C
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035D5 RID: 13781 RVA: 0x0006287C File Offset: 0x00060A7C
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035D6 RID: 13782 RVA: 0x00062889 File Offset: 0x00060A89
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Dawn.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035D7 RID: 13783 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035D8 RID: 13784 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035D9 RID: 13785 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035DA RID: 13786 RVA: 0x000628C4 File Offset: 0x00060AC4
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Dawn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Dawn> e = new FieldUpdateEventArgs<TValue, TalentCode.Dawn>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000456 RID: 1110
		public sealed class Dusk : IState
		{
			// Token: 0x17000B4F RID: 2895
			// (get) Token: 0x060035DB RID: 13787 RVA: 0x000628ED File Offset: 0x00060AED
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B50 RID: 2896
			// (get) Token: 0x060035DC RID: 13788 RVA: 0x000628F5 File Offset: 0x00060AF5
			// (set) Token: 0x060035DD RID: 13789 RVA: 0x000628FD File Offset: 0x00060AFD
			public TalentPoint F0 { get; set; }

			// Token: 0x060035DE RID: 13790 RVA: 0x00062906 File Offset: 0x00060B06
			internal Dusk(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000247 RID: 583
			// (add) Token: 0x060035DF RID: 13791 RVA: 0x00062938 File Offset: 0x00060B38
			// (remove) Token: 0x060035E0 RID: 13792 RVA: 0x0006296C File Offset: 0x00060B6C
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Dusk>> OnF0Update;

			// Token: 0x060035E1 RID: 13793 RVA: 0x0006299F File Offset: 0x00060B9F
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Dusk.OnF0Update = null;
			}

			// Token: 0x060035E2 RID: 13794 RVA: 0x0006299F File Offset: 0x00060B9F
			public static void ClearUpdateHandlers()
			{
				TalentCode.Dusk.OnF0Update = null;
			}

			// Token: 0x060035E3 RID: 13795 RVA: 0x000629A7 File Offset: 0x00060BA7
			internal static TalentCode.Dusk Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Dusk dusk = new TalentCode.Dusk(path);
				dusk.Replace(reader, false);
				return dusk;
			}

			// Token: 0x060035E4 RID: 13796 RVA: 0x000629B8 File Offset: 0x00060BB8
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035E5 RID: 13797 RVA: 0x000629D8 File Offset: 0x00060BD8
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035E6 RID: 13798 RVA: 0x000629E5 File Offset: 0x00060BE5
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Dusk.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035E7 RID: 13799 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035E8 RID: 13800 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035E9 RID: 13801 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035EA RID: 13802 RVA: 0x00062A20 File Offset: 0x00060C20
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Dusk>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Dusk> e = new FieldUpdateEventArgs<TValue, TalentCode.Dusk>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000457 RID: 1111
		public sealed class Utility : IState
		{
			// Token: 0x17000B51 RID: 2897
			// (get) Token: 0x060035EB RID: 13803 RVA: 0x00062A49 File Offset: 0x00060C49
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x17000B52 RID: 2898
			// (get) Token: 0x060035EC RID: 13804 RVA: 0x00062A51 File Offset: 0x00060C51
			// (set) Token: 0x060035ED RID: 13805 RVA: 0x00062A59 File Offset: 0x00060C59
			public TalentPoint F0 { get; set; }

			// Token: 0x060035EE RID: 13806 RVA: 0x00062A62 File Offset: 0x00060C62
			internal Utility(Path path = null)
			{
				this.Path = (path ?? Path.Root);
				this.F0 = new TalentPoint(this.Path.GetNested(0U));
			}

			// Token: 0x14000248 RID: 584
			// (add) Token: 0x060035EF RID: 13807 RVA: 0x00062A94 File Offset: 0x00060C94
			// (remove) Token: 0x060035F0 RID: 13808 RVA: 0x00062AC8 File Offset: 0x00060CC8
			public static event EventHandler<FieldUpdateEventArgs<TalentPoint, TalentCode.Utility>> OnF0Update;

			// Token: 0x060035F1 RID: 13809 RVA: 0x00062AFB File Offset: 0x00060CFB
			public static void ClearF0UpdateHandlers()
			{
				TalentCode.Utility.OnF0Update = null;
			}

			// Token: 0x060035F2 RID: 13810 RVA: 0x00062AFB File Offset: 0x00060CFB
			public static void ClearUpdateHandlers()
			{
				TalentCode.Utility.OnF0Update = null;
			}

			// Token: 0x060035F3 RID: 13811 RVA: 0x00062B03 File Offset: 0x00060D03
			internal static TalentCode.Utility Deserialize(IReader reader, Path path = null)
			{
				TalentCode.Utility utility = new TalentCode.Utility(path);
				utility.Replace(reader, false);
				return utility;
			}

			// Token: 0x060035F4 RID: 13812 RVA: 0x00062B14 File Offset: 0x00060D14
			public WireType? GetWireType(uint tag)
			{
				if (tag == 0U)
				{
					return new WireType?(WireType.Sized);
				}
				return null;
			}

			// Token: 0x060035F5 RID: 13813 RVA: 0x00062B34 File Offset: 0x00060D34
			public IState GetNested(uint tag)
			{
				if (tag == 0U)
				{
					return this.F0;
				}
				return null;
			}

			// Token: 0x060035F6 RID: 13814 RVA: 0x00062B41 File Offset: 0x00060D41
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				if (tag == 0U)
				{
					this.F0 = this.MaybeNotify<TalentPoint>(0U, TalentPoint.Deserialize(reader, this.Path.GetNested(0U)), this.F0, TalentCode.Utility.OnF0Update, shouldNotify);
					return;
				}
				reader.SkipField(wireType);
			}

			// Token: 0x060035F7 RID: 13815 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035F8 RID: 13816 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035F9 RID: 13817 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x060035FA RID: 13818 RVA: 0x00062B7C File Offset: 0x00060D7C
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TalentCode.Utility>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, TalentCode.Utility> e = new FieldUpdateEventArgs<TValue, TalentCode.Utility>(tag, newValue, oldValue, this);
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
