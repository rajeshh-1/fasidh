using System;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x020002A8 RID: 680
	public sealed class Replay : IState
	{
		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x00046834 File Offset: 0x00044A34
		public Path Path { get; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001DF8 RID: 7672 RVA: 0x0004683C File Offset: 0x00044A3C
		// (set) Token: 0x06001DF9 RID: 7673 RVA: 0x00046844 File Offset: 0x00044A44
		public BattleState InitiateState { get; private set; }

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001DFA RID: 7674 RVA: 0x0004684D File Offset: 0x00044A4D
		// (set) Token: 0x06001DFB RID: 7675 RVA: 0x00046855 File Offset: 0x00044A55
		public Vector<Action> Actions { get; private set; }

		// Token: 0x06001DFC RID: 7676 RVA: 0x00046860 File Offset: 0x00044A60
		public Replay(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.InitiateState = new BattleState(this.Path.GetNested(0U));
			this.Actions = new Vector<Action>(this.Path.GetNested(1U), null);
		}

		// Token: 0x140001DB RID: 475
		// (add) Token: 0x06001DFD RID: 7677 RVA: 0x000468B4 File Offset: 0x00044AB4
		// (remove) Token: 0x06001DFE RID: 7678 RVA: 0x000468E8 File Offset: 0x00044AE8
		public static event EventHandler<FieldUpdateEventArgs<BattleState, Replay>> OnInitiateStateUpdate;

		// Token: 0x140001DC RID: 476
		// (add) Token: 0x06001DFF RID: 7679 RVA: 0x0004691C File Offset: 0x00044B1C
		// (remove) Token: 0x06001E00 RID: 7680 RVA: 0x00046950 File Offset: 0x00044B50
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Replay>> OnActionsUpdate;

		// Token: 0x06001E01 RID: 7681 RVA: 0x00046983 File Offset: 0x00044B83
		public static void ClearInitiateStateUpdateHandlers()
		{
			Replay.OnInitiateStateUpdate = null;
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x0004698B File Offset: 0x00044B8B
		public static void ClearActionsUpdateHandlers()
		{
			Replay.OnActionsUpdate = null;
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00046993 File Offset: 0x00044B93
		public static void ClearUpdateHandlers()
		{
			Replay.OnInitiateStateUpdate = null;
			Replay.OnActionsUpdate = null;
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x000469A1 File Offset: 0x00044BA1
		public static Replay Deserialize(IReader reader, Path path = null)
		{
			Replay replay = new Replay(path);
			replay.Replace(reader, true);
			return replay;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x000469B4 File Offset: 0x00044BB4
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

		// Token: 0x06001E06 RID: 7686 RVA: 0x000469E1 File Offset: 0x00044BE1
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.InitiateState;
			}
			if (tag != 1U)
			{
				return null;
			}
			return this.Actions;
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x000469FC File Offset: 0x00044BFC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.InitiateState = this.MaybeNotify<BattleState>(0U, BattleState.Deserialize(reader, this.Path.GetNested(0U)), this.InitiateState, Replay.OnInitiateStateUpdate, shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.Actions = this.MaybeNotify<Vector<Action>>(1U, Vector<Action>.Deserialize(reader, this.Path.GetNested(1U)), this.Actions, Replay.OnActionsUpdate, shouldNotify);
		}

		// Token: 0x06001E08 RID: 7688 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x00046A74 File Offset: 0x00044C74
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Replay>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, Replay> e = new FieldUpdateEventArgs<TValue, Replay>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
