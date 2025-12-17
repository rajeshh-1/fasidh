using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200040E RID: 1038
	public sealed class BehaviorState : IState
	{
		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060030FF RID: 12543 RVA: 0x0005BA0D File Offset: 0x00059C0D
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x0005BA15 File Offset: 0x00059C15
		// (set) Token: 0x06003101 RID: 12545 RVA: 0x0005BA1D File Offset: 0x00059C1D
		public uint BehaviorIndex { get; set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x0005BA26 File Offset: 0x00059C26
		// (set) Token: 0x06003103 RID: 12547 RVA: 0x0005BA2E File Offset: 0x00059C2E
		public uint FighterIndex { get; set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06003104 RID: 12548 RVA: 0x0005BA37 File Offset: 0x00059C37
		// (set) Token: 0x06003105 RID: 12549 RVA: 0x0005BA3F File Offset: 0x00059C3F
		public Vector<ChimeraAbility> AbilityPool { get; set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06003106 RID: 12550 RVA: 0x0005BA48 File Offset: 0x00059C48
		// (set) Token: 0x06003107 RID: 12551 RVA: 0x0005BA50 File Offset: 0x00059C50
		public Priority Priority { get; set; }

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x0005BA59 File Offset: 0x00059C59
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x0005BA61 File Offset: 0x00059C61
		public int ActionPerTurn { get; set; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600310A RID: 12554 RVA: 0x0005BA6A File Offset: 0x00059C6A
		// (set) Token: 0x0600310B RID: 12555 RVA: 0x0005BA72 File Offset: 0x00059C72
		public AbilityOrder AbilityOrder { get; set; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600310C RID: 12556 RVA: 0x0005BA7B File Offset: 0x00059C7B
		// (set) Token: 0x0600310D RID: 12557 RVA: 0x0005BA83 File Offset: 0x00059C83
		public Duration Duration { get; set; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x0005BA8C File Offset: 0x00059C8C
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x0005BA94 File Offset: 0x00059C94
		public Condition Condition { get; set; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x0005BA9D File Offset: 0x00059C9D
		// (set) Token: 0x06003111 RID: 12561 RVA: 0x0005BAA5 File Offset: 0x00059CA5
		public Maybe<uint> ActiveLimit { get; set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x0005BAAE File Offset: 0x00059CAE
		// (set) Token: 0x06003113 RID: 12563 RVA: 0x0005BAB6 File Offset: 0x00059CB6
		public Duration BaseDuration { get; set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x0005BABF File Offset: 0x00059CBF
		// (set) Token: 0x06003115 RID: 12565 RVA: 0x0005BAC7 File Offset: 0x00059CC7
		public bool IsActivated { get; set; }

		// Token: 0x06003116 RID: 12566 RVA: 0x0005BAD0 File Offset: 0x00059CD0
		public BehaviorState(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.AbilityPool = new Vector<ChimeraAbility>(this.Path.GetNested(1U), null);
			this.Priority = new Priority(this.Path.GetNested(2U));
			this.AbilityOrder = new AbilityOrder(this.Path.GetNested(4U));
			this.Duration = new Duration(this.Path.GetNested(5U));
			this.Condition = new Condition(this.Path.GetNested(6U));
			this.ActiveLimit = new Maybe<uint>(this.Path.GetNested(7U));
			this.BaseDuration = new Duration(this.Path.GetNested(8U));
		}

		// Token: 0x14000207 RID: 519
		// (add) Token: 0x06003117 RID: 12567 RVA: 0x0005BB98 File Offset: 0x00059D98
		// (remove) Token: 0x06003118 RID: 12568 RVA: 0x0005BBCC File Offset: 0x00059DCC
		public static event EventHandler<FieldUpdateEventArgs<uint, BehaviorState>> OnBehaviorIndexUpdate;

		// Token: 0x14000208 RID: 520
		// (add) Token: 0x06003119 RID: 12569 RVA: 0x0005BC00 File Offset: 0x00059E00
		// (remove) Token: 0x0600311A RID: 12570 RVA: 0x0005BC34 File Offset: 0x00059E34
		public static event EventHandler<FieldUpdateEventArgs<uint, BehaviorState>> OnFighterIndexUpdate;

		// Token: 0x14000209 RID: 521
		// (add) Token: 0x0600311B RID: 12571 RVA: 0x0005BC68 File Offset: 0x00059E68
		// (remove) Token: 0x0600311C RID: 12572 RVA: 0x0005BC9C File Offset: 0x00059E9C
		public static event EventHandler<FieldUpdateEventArgs<Vector<ChimeraAbility>, BehaviorState>> OnAbilityPoolUpdate;

		// Token: 0x1400020A RID: 522
		// (add) Token: 0x0600311D RID: 12573 RVA: 0x0005BCD0 File Offset: 0x00059ED0
		// (remove) Token: 0x0600311E RID: 12574 RVA: 0x0005BD04 File Offset: 0x00059F04
		public static event EventHandler<FieldUpdateEventArgs<Priority, BehaviorState>> OnPriorityUpdate;

		// Token: 0x1400020B RID: 523
		// (add) Token: 0x0600311F RID: 12575 RVA: 0x0005BD38 File Offset: 0x00059F38
		// (remove) Token: 0x06003120 RID: 12576 RVA: 0x0005BD6C File Offset: 0x00059F6C
		public static event EventHandler<FieldUpdateEventArgs<int, BehaviorState>> OnActionPerTurnUpdate;

		// Token: 0x1400020C RID: 524
		// (add) Token: 0x06003121 RID: 12577 RVA: 0x0005BDA0 File Offset: 0x00059FA0
		// (remove) Token: 0x06003122 RID: 12578 RVA: 0x0005BDD4 File Offset: 0x00059FD4
		public static event EventHandler<FieldUpdateEventArgs<AbilityOrder, BehaviorState>> OnAbilityOrderUpdate;

		// Token: 0x1400020D RID: 525
		// (add) Token: 0x06003123 RID: 12579 RVA: 0x0005BE08 File Offset: 0x0005A008
		// (remove) Token: 0x06003124 RID: 12580 RVA: 0x0005BE3C File Offset: 0x0005A03C
		public static event EventHandler<FieldUpdateEventArgs<Duration, BehaviorState>> OnDurationUpdate;

		// Token: 0x1400020E RID: 526
		// (add) Token: 0x06003125 RID: 12581 RVA: 0x0005BE70 File Offset: 0x0005A070
		// (remove) Token: 0x06003126 RID: 12582 RVA: 0x0005BEA4 File Offset: 0x0005A0A4
		public static event EventHandler<FieldUpdateEventArgs<Condition, BehaviorState>> OnConditionUpdate;

		// Token: 0x1400020F RID: 527
		// (add) Token: 0x06003127 RID: 12583 RVA: 0x0005BED8 File Offset: 0x0005A0D8
		// (remove) Token: 0x06003128 RID: 12584 RVA: 0x0005BF0C File Offset: 0x0005A10C
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, BehaviorState>> OnActiveLimitUpdate;

		// Token: 0x14000210 RID: 528
		// (add) Token: 0x06003129 RID: 12585 RVA: 0x0005BF40 File Offset: 0x0005A140
		// (remove) Token: 0x0600312A RID: 12586 RVA: 0x0005BF74 File Offset: 0x0005A174
		public static event EventHandler<FieldUpdateEventArgs<Duration, BehaviorState>> OnBaseDurationUpdate;

		// Token: 0x14000211 RID: 529
		// (add) Token: 0x0600312B RID: 12587 RVA: 0x0005BFA8 File Offset: 0x0005A1A8
		// (remove) Token: 0x0600312C RID: 12588 RVA: 0x0005BFDC File Offset: 0x0005A1DC
		public static event EventHandler<FieldUpdateEventArgs<bool, BehaviorState>> OnIsActivatedUpdate;

		// Token: 0x0600312D RID: 12589 RVA: 0x0005C00F File Offset: 0x0005A20F
		public static void ClearBehaviorIndexUpdateHandlers()
		{
			BehaviorState.OnBehaviorIndexUpdate = null;
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x0005C017 File Offset: 0x0005A217
		public static void ClearFighterIndexUpdateHandlers()
		{
			BehaviorState.OnFighterIndexUpdate = null;
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x0005C01F File Offset: 0x0005A21F
		public static void ClearAbilityPoolUpdateHandlers()
		{
			BehaviorState.OnAbilityPoolUpdate = null;
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x0005C027 File Offset: 0x0005A227
		public static void ClearPriorityUpdateHandlers()
		{
			BehaviorState.OnPriorityUpdate = null;
		}

		// Token: 0x06003131 RID: 12593 RVA: 0x0005C02F File Offset: 0x0005A22F
		public static void ClearActionPerTurnUpdateHandlers()
		{
			BehaviorState.OnActionPerTurnUpdate = null;
		}

		// Token: 0x06003132 RID: 12594 RVA: 0x0005C037 File Offset: 0x0005A237
		public static void ClearAbilityOrderUpdateHandlers()
		{
			BehaviorState.OnAbilityOrderUpdate = null;
		}

		// Token: 0x06003133 RID: 12595 RVA: 0x0005C03F File Offset: 0x0005A23F
		public static void ClearDurationUpdateHandlers()
		{
			BehaviorState.OnDurationUpdate = null;
		}

		// Token: 0x06003134 RID: 12596 RVA: 0x0005C047 File Offset: 0x0005A247
		public static void ClearConditionUpdateHandlers()
		{
			BehaviorState.OnConditionUpdate = null;
		}

		// Token: 0x06003135 RID: 12597 RVA: 0x0005C04F File Offset: 0x0005A24F
		public static void ClearActiveLimitUpdateHandlers()
		{
			BehaviorState.OnActiveLimitUpdate = null;
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x0005C057 File Offset: 0x0005A257
		public static void ClearBaseDurationUpdateHandlers()
		{
			BehaviorState.OnBaseDurationUpdate = null;
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x0005C05F File Offset: 0x0005A25F
		public static void ClearIsActivatedUpdateHandlers()
		{
			BehaviorState.OnIsActivatedUpdate = null;
		}

		// Token: 0x06003138 RID: 12600 RVA: 0x0005C068 File Offset: 0x0005A268
		public static void ClearUpdateHandlers()
		{
			BehaviorState.OnBehaviorIndexUpdate = null;
			BehaviorState.OnFighterIndexUpdate = null;
			BehaviorState.OnAbilityPoolUpdate = null;
			BehaviorState.OnPriorityUpdate = null;
			BehaviorState.OnActionPerTurnUpdate = null;
			BehaviorState.OnAbilityOrderUpdate = null;
			BehaviorState.OnDurationUpdate = null;
			BehaviorState.OnConditionUpdate = null;
			BehaviorState.OnActiveLimitUpdate = null;
			BehaviorState.OnBaseDurationUpdate = null;
			BehaviorState.OnIsActivatedUpdate = null;
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x0005C0B7 File Offset: 0x0005A2B7
		public static BehaviorState Deserialize(IReader reader, Path path = null)
		{
			BehaviorState behaviorState = new BehaviorState(path);
			behaviorState.Replace(reader, false);
			return behaviorState;
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x0005C0C8 File Offset: 0x0005A2C8
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Varint);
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
				return new WireType?(WireType.Varint);
			case 10U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x0005C160 File Offset: 0x0005A360
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return this.AbilityPool;
			case 2U:
				return this.Priority;
			case 4U:
				return this.AbilityOrder;
			case 5U:
				return this.Duration;
			case 6U:
				return this.Condition;
			case 7U:
				return this.ActiveLimit;
			case 8U:
				return this.BaseDuration;
			}
			return null;
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x0005C1CC File Offset: 0x0005A3CC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.FighterIndex = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.FighterIndex, BehaviorState.OnFighterIndexUpdate, shouldNotify);
				return;
			case 1U:
				this.AbilityPool = this.MaybeNotify<Vector<ChimeraAbility>>(1U, Vector<ChimeraAbility>.Deserialize(reader, this.Path.GetNested(1U)), this.AbilityPool, BehaviorState.OnAbilityPoolUpdate, shouldNotify);
				return;
			case 2U:
				this.Priority = this.MaybeNotify<Priority>(2U, Priority.Deserialize(reader, this.Path.GetNested(2U)), this.Priority, BehaviorState.OnPriorityUpdate, shouldNotify);
				return;
			case 3U:
				this.ActionPerTurn = this.MaybeNotify<int>(3U, reader.ReadInt32(), this.ActionPerTurn, BehaviorState.OnActionPerTurnUpdate, shouldNotify);
				return;
			case 4U:
				this.AbilityOrder = this.MaybeNotify<AbilityOrder>(4U, AbilityOrder.Deserialize(reader, this.Path.GetNested(4U)), this.AbilityOrder, BehaviorState.OnAbilityOrderUpdate, shouldNotify);
				return;
			case 5U:
				this.Duration = this.MaybeNotify<Duration>(5U, Duration.Deserialize(reader, this.Path.GetNested(5U)), this.Duration, BehaviorState.OnDurationUpdate, shouldNotify);
				return;
			case 6U:
				this.Condition = this.MaybeNotify<Condition>(6U, Condition.Deserialize(reader, this.Path.GetNested(6U)), this.Condition, BehaviorState.OnConditionUpdate, shouldNotify);
				return;
			case 7U:
				this.ActiveLimit = this.MaybeNotify<Maybe<uint>>(7U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(7U)), this.ActiveLimit, BehaviorState.OnActiveLimitUpdate, shouldNotify);
				return;
			case 8U:
				this.BaseDuration = this.MaybeNotify<Duration>(8U, Duration.Deserialize(reader, this.Path.GetNested(8U)), this.BaseDuration, BehaviorState.OnBaseDurationUpdate, shouldNotify);
				return;
			case 9U:
				this.IsActivated = this.MaybeNotify<bool>(9U, reader.ReadBoolean(), this.IsActivated, BehaviorState.OnIsActivatedUpdate, shouldNotify);
				return;
			case 10U:
				this.BehaviorIndex = this.MaybeNotify<uint>(10U, reader.ReadUInt32(), this.BehaviorIndex, BehaviorState.OnBehaviorIndexUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003140 RID: 12608 RVA: 0x0005C3D8 File Offset: 0x0005A5D8
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, BehaviorState>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, BehaviorState> e = new FieldUpdateEventArgs<TValue, BehaviorState>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
