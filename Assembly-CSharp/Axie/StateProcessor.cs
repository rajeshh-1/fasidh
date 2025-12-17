using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Origin.State;
using Steit.Collections;
using Steit.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200077A RID: 1914
	public class StateProcessor<T> : BaseStateProcessor where T : IAction, IState
	{
		// Token: 0x06005A05 RID: 23045 RVA: 0x000A2811 File Offset: 0x000A0A11
		public virtual void Setup(BattleController _controller, Origin.State.Action _action = null)
		{
			this.controller = _controller;
			this.theAction = _action;
		}

		// Token: 0x06005A06 RID: 23046 RVA: 0x000A2821 File Offset: 0x000A0A21
		public virtual void Process(T _state, Action<T> _onComplete)
		{
			this.startedTime = Time.realtimeSinceStartup;
			this.state = _state;
			this.onComplete = _onComplete;
		}

		// Token: 0x06005A07 RID: 23047 RVA: 0x000A283C File Offset: 0x000A0A3C
		protected virtual void Finish()
		{
			if (this.delayFinish < 0.001f)
			{
				this.<Finish>g__run|4_0();
				return;
			}
			Runner.RunAfterSeconds(this.delayFinish, new System.Action(this.<Finish>g__run|4_0), null);
		}

		// Token: 0x06005A08 RID: 23048 RVA: 0x000A286C File Offset: 0x000A0A6C
		protected FighterFigure GetFighterViewByIndex(uint fighterIndex)
		{
			FighterState fighterState = this.controller.battleState.Fighters[(int)fighterIndex];
			return this.controller.GetFighterView(fighterState.FighterId);
		}

		// Token: 0x06005A09 RID: 23049 RVA: 0x000A28A4 File Offset: 0x000A0AA4
		public static void ProcessRaw(IState root, Vector<LogEntry> Entries)
		{
			foreach (LogEntry entry in Entries)
			{
				try
				{
					StateReplayer.Replay<IState>(ref root, entry);
				}
				catch (Exception message)
				{
					Debug.LogError(message);
				}
			}
		}

		// Token: 0x06005A0A RID: 23050 RVA: 0x000A2908 File Offset: 0x000A0B08
		public static void ProcessRaw(BattleState bs, Origin.State.Action.Raw raw)
		{
			StateProcessor<T>.ProcessRaw(bs, raw.Entries);
		}

		// Token: 0x06005A0B RID: 23051 RVA: 0x000A2916 File Offset: 0x000A0B16
		public static void ProcessRaw(BattleState bs, Origin.State.Action.PlayerSecretRaw raw)
		{
			StateProcessor<T>.ProcessRaw(bs.PlayerSecrets[(int)raw.PlayerIndex], raw.Entries);
		}

		// Token: 0x06005A0C RID: 23052 RVA: 0x000A2934 File Offset: 0x000A0B34
		public void ProcessActionsSequence(IList<Origin.State.Action> list, Origin.State.Action current, System.Action onFinish)
		{
			if (list == null || list.Count == 0)
			{
				System.Action onFinish2 = onFinish;
				if (onFinish2 == null)
				{
					return;
				}
				onFinish2();
				return;
			}
			else
			{
				T t = this.state;
				Origin.State.Action action = t as Origin.State.Action;
				if (action != null)
				{
					list.ForEach(delegate(Origin.State.Action x)
					{
						x.VariantAction.parent = action.VariantAction;
						x.ActionIndex = action.ActionIndex;
						x.MessageIndex = action.MessageIndex;
					});
				}
				else
				{
					list.ForEach(delegate(Origin.State.Action x)
					{
						x.VariantAction.parent = this.state;
						x.ActionIndex = this.state.ActionIndex;
						x.MessageIndex = this.state.MessageIndex;
					});
				}
				int num = list.IndexOf(current);
				if (num < list.Count - 1)
				{
					num++;
					ActionProcessor processor = this.CreateMono<ActionProcessor>();
					processor.siblings = list;
					processor.Setup(this.controller, null);
					processor.Process(list[num], delegate(Origin.State.Action item)
					{
						this.delayFinish = Mathf.Max(this.delayFinish, processor.delayFinishParent);
						this.ProcessActionsSequence(list, item, onFinish);
					});
					return;
				}
				System.Action onFinish3 = onFinish;
				if (onFinish3 == null)
				{
					return;
				}
				onFinish3();
				return;
			}
		}

		// Token: 0x06005A0E RID: 23054 RVA: 0x000A2A78 File Offset: 0x000A0C78
		[CompilerGenerated]
		private void <Finish>g__run|4_0()
		{
			if (this.completed)
			{
				return;
			}
			this.finishedTime = Time.realtimeSinceStartup;
			Action<T> action = this.onComplete;
			if (action != null)
			{
				action(this.state);
			}
			this.completed = true;
			if (this.autoDestroy)
			{
				UnityEngine.Object.Destroy(this, 0.1f);
			}
		}

		// Token: 0x04001ABA RID: 6842
		public T state;

		// Token: 0x04001ABB RID: 6843
		public Action<T> onComplete;
	}
}
