using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Origin.State;
using Steit.Builtins;
using Steit.Collections;
using Steit.State.Event;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200079B RID: 1947
	public class PlayerStatusesView : MonoBehaviour
	{
		// Token: 0x06005AB7 RID: 23223 RVA: 0x000A53E0 File Offset: 0x000A35E0
		public void Setup(BattleState battleState, uint indexPlayer)
		{
			if (this.inited)
			{
				return;
			}
			this.inited = true;
			this.playerIndex = indexPlayer;
			battleState.Statuses.OnPush += delegate(object sender, ListPushEventArgs<StatusState, StateList<StatusState>> e)
			{
				this.RunNextFrame(delegate
				{
					this.Statuses_OnPush(e);
				});
			};
			battleState.Statuses.OnPop += delegate(object sender, ListPopEventArgs<StatusState, StateList<StatusState>> e)
			{
				this.RunNextFrame(delegate
				{
					this.Statuses_OnPop(e);
				});
			};
			battleState.Statuses.OnUpdate += delegate(object sender, FieldUpdateEventArgs<StatusState, StateList<StatusState>> e)
			{
				this.RunNextFrame(delegate
				{
					this.Statuses_OnUpdate(e);
				});
			};
			StatusState.OnStacksUpdate += delegate(object sender, FieldUpdateEventArgs<uint, StatusState> e)
			{
				this.RunNextFrame(delegate
				{
					this.StatusState_OnUpdate(e.Container);
				});
			};
			StatusState.OnCountdownUpdate += delegate(object sender, FieldUpdateEventArgs<Maybe<Duration>, StatusState> e)
			{
				this.RunNextFrame(delegate
				{
					this.StatusState_OnUpdate(e.Container);
				});
			};
			StatusState.OnDurationUpdate += delegate(object sender, FieldUpdateEventArgs<Duration, StatusState> e)
			{
				this.RunNextFrame(delegate
				{
					this.StatusState_OnUpdate(e.Container);
				});
			};
			StatusState.OnDeactivatedUpdate += delegate(object sender, FieldUpdateEventArgs<uint, StatusState> e)
			{
				this.RunNextFrame(delegate
				{
					this.StatusState_OnUpdate(e.Container);
				});
			};
			foreach (StatusState status in battleState.Statuses)
			{
				this.StatusState_OnUpdate(status);
			}
		}

		// Token: 0x06005AB8 RID: 23224 RVA: 0x000A54D4 File Offset: 0x000A36D4
		private void StatusState_OnUpdate(StatusState status)
		{
			if (!status.AffectedPlayerIndices.Contains(this.playerIndex))
			{
				this.RemoveStatus(status);
				return;
			}
			if (status.IsActive)
			{
				this.AddOrUpdateStatus(status);
				return;
			}
			this.RemoveStatus(status);
		}

		// Token: 0x06005AB9 RID: 23225 RVA: 0x000A5508 File Offset: 0x000A3708
		private void Statuses_OnUpdate(FieldUpdateEventArgs<StatusState, StateList<StatusState>> e)
		{
			this.StatusState_OnUpdate(e.OldValue);
			this.StatusState_OnUpdate(e.NewValue);
		}

		// Token: 0x06005ABA RID: 23226 RVA: 0x000A5522 File Offset: 0x000A3722
		private void Statuses_OnPop(ListPopEventArgs<StatusState, StateList<StatusState>> e)
		{
			this.RemoveStatus(e.Item);
		}

		// Token: 0x06005ABB RID: 23227 RVA: 0x000A5530 File Offset: 0x000A3730
		private void Statuses_OnPush(ListPushEventArgs<StatusState, StateList<StatusState>> e)
		{
			this.StatusState_OnUpdate(e.Item);
		}

		// Token: 0x06005ABC RID: 23228 RVA: 0x000A5540 File Offset: 0x000A3740
		private string Serialize(StatusState state)
		{
			string text = string.Join<uint>(", ", state.AffectedPlayerIndices);
			string text2 = string.Join<uint>(", ", state.AffectedFighterIndices);
			return string.Format("[name: {0}, id: {1}, stacks: {2}, turns: {3}, players: {4}, fighters: {5}]", new object[]
			{
				state.Info.statusCode,
				state.Info.Id,
				state.Stacks,
				state.Turns,
				text,
				text2
			});
		}

		// Token: 0x06005ABD RID: 23229 RVA: 0x000A55C4 File Offset: 0x000A37C4
		private void AddOrUpdateStatus(StatusState status)
		{
			if (status.Info.Invisible || status.AffectedFighterIndices.Count > 0)
			{
				return;
			}
			StatusInfo statusInfo = Locator<DataSystem>.Instance.Get<StatusInfos>(null).Get(status.Info.statusCode);
			if (statusInfo == null || statusInfo.image.IsNullOrEmpty())
			{
				return;
			}
			bool flag = false;
			StatusView statusView = this.poolStatus.FirstOrDefault((StatusView x) => x.id == status.Info.Id);
			if (statusView == null)
			{
				statusView = this.poolStatus.FirstOrDefault((StatusView x) => !x.gameObject.activeSelf);
			}
			if (statusView == null)
			{
				flag = true;
				statusView = UnityEngine.Object.Instantiate<StatusView>(this.statusTemplate, Vector3.zero, Quaternion.identity, this.statusTemplate.transform.parent);
				statusView.transform.localScale = Vector3.one;
				this.poolStatus.Add(statusView);
			}
			statusView.Setup(status);
			statusView.SetTooltipVisible(true);
			if (flag)
			{
				statusView.Emphasize();
			}
			TooltipSource component = statusView.GetComponent<TooltipSource>();
			if (component != null)
			{
				component.staticText = status.Info.statusCode;
				if (flag)
				{
					if (component.side == TooltipSide.Right)
					{
						statusView.transform.SetAsFirstSibling();
					}
					if (component.side == TooltipSide.Left)
					{
						statusView.transform.SetAsLastSibling();
					}
				}
			}
		}

		// Token: 0x06005ABE RID: 23230 RVA: 0x000A5744 File Offset: 0x000A3944
		private void RemoveStatus(StatusState status)
		{
			StatusView statusView = this.poolStatus.FirstOrDefault((StatusView x) => x.id == status.Info.Id);
			if (statusView != null)
			{
				statusView.gameObject.SetActive(false);
			}
		}

		// Token: 0x06005ABF RID: 23231 RVA: 0x000A578B File Offset: 0x000A398B
		private void RunNextFrame(System.Action action)
		{
			this.nextFrameInvokes.Enqueue(action);
		}

		// Token: 0x06005AC0 RID: 23232 RVA: 0x000A5799 File Offset: 0x000A3999
		private void Update()
		{
			while (this.nextFrameInvokes.Count > 0)
			{
				this.nextFrameInvokes.Dequeue()();
			}
		}

		// Token: 0x04001B4A RID: 6986
		public StatusView statusTemplate;

		// Token: 0x04001B4B RID: 6987
		private readonly List<StatusView> poolStatus = new List<StatusView>();

		// Token: 0x04001B4C RID: 6988
		private bool inited;

		// Token: 0x04001B4D RID: 6989
		private uint playerIndex;

		// Token: 0x04001B4E RID: 6990
		private readonly Queue<System.Action> nextFrameInvokes = new Queue<System.Action>();
	}
}
