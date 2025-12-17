using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Newtonsoft.Json;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x0200068F RID: 1679
	public class ReplayBattleProcessor : BattleProcessor
	{
		// Token: 0x060054C6 RID: 21702 RVA: 0x0008C28C File Offset: 0x0008A48C
		public override void InitConnection()
		{
			this.replayStage = UnitySingleton<StageManager>.instance.GetStageAs<BattleReplayStage>();
			this.AddAllMessages();
		}

		// Token: 0x060054C7 RID: 21703 RVA: 0x0008C2A4 File Offset: 0x0008A4A4
		protected virtual void AddAllMessages()
		{
			foreach (ActionMessage actionMessage in this.replayStage.GetActions())
			{
				foreach (Origin.State.Action item in actionMessage.GetActions())
				{
					this.pendingActions.Enqueue(item);
				}
				this.rawMessages.Add(actionMessage.Index, actionMessage);
			}
		}

		// Token: 0x060054C8 RID: 21704 RVA: 0x0008C348 File Offset: 0x0008A548
		protected virtual void Update()
		{
			if (this.firstMessage == null)
			{
				return;
			}
			long num = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
			while (this.waitingMessages.Count > 0 && this.waitingMessages.Peek().Timestamp < num)
			{
				ActionMessage msg = this.waitingMessages.Dequeue();
				this.AddOneMessage(msg);
			}
		}

		// Token: 0x060054C9 RID: 21705 RVA: 0x0008C3B8 File Offset: 0x0008A5B8
		protected virtual void InitRealtime()
		{
			IEnumerable<ActionMessage> actions = this.replayStage.GetActions();
			this.firstMessage = actions.First<ActionMessage>();
			long num = (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds - this.firstMessage.Timestamp;
			this.waitingMessages = new Queue<ActionMessage>(this.replayStage.GetActions());
			foreach (ActionMessage actionMessage in this.waitingMessages)
			{
				actionMessage.Timestamp += num;
			}
		}

		// Token: 0x060054CA RID: 21706 RVA: 0x0008C470 File Offset: 0x0008A670
		protected virtual void AddOneMessage(ActionMessage msg)
		{
			Debug.Log(string.Format("[tut] add message: {0}\n", msg.Index) + JsonConvert.SerializeObject(msg));
			foreach (Origin.State.Action item in msg.GetActions())
			{
				this.pendingActions.Enqueue(item);
			}
			this.rawMessages.Add(msg.Index, msg);
			UnityAction<ActionMessage> onNewRawMessage = this.OnNewRawMessage;
			if (onNewRawMessage == null)
			{
				return;
			}
			onNewRawMessage(msg);
		}

		// Token: 0x040017C3 RID: 6083
		protected BattleReplayStage replayStage;

		// Token: 0x040017C4 RID: 6084
		protected ActionMessage firstMessage;

		// Token: 0x040017C5 RID: 6085
		protected Queue<ActionMessage> waitingMessages = new Queue<ActionMessage>();
	}
}
