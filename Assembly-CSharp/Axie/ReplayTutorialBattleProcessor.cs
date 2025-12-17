using System;
using System.Collections.Generic;
using Axie.Tutorial;
using AxieCore.Singleton;
using EasyButtons;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000690 RID: 1680
	public class ReplayTutorialBattleProcessor : ReplayBattleProcessor
	{
		// Token: 0x060054CC RID: 21708 RVA: 0x0008C524 File Offset: 0x0008A724
		public override void InitConnection()
		{
			this.replayStage = UnitySingleton<StageManager>.instance.GetStageAs<BattleReplayStage>();
			this.waitingMessages = new Queue<ActionMessage>(this.replayStage.GetActions());
			Runner.RunAfterCheck(() => this.controller.initialized, delegate
			{
				this.AddMessages(this.battleState.startMessageIndex + 1);
			}, null, float.MaxValue, null);
		}

		// Token: 0x060054CD RID: 21709 RVA: 0x0008C57C File Offset: 0x0008A77C
		[Button]
		public void AddMessages(int upToMessageIndex)
		{
			if (upToMessageIndex < 0)
			{
				return;
			}
			Debug.Log(string.Format("[tut] add up to message {0}", upToMessageIndex));
			while (this.waitingMessages.Count > 0)
			{
				ActionMessage actionMessage = this.waitingMessages.Peek();
				if ((ulong)actionMessage.Index > (ulong)((long)upToMessageIndex))
				{
					break;
				}
				this.AddOneMessage(actionMessage);
				this.waitingMessages.Dequeue();
			}
		}

		// Token: 0x060054CE RID: 21710 RVA: 0x0008C5DD File Offset: 0x0008A7DD
		[Button]
		public static void NextStep()
		{
			BattleTutorialManager.instance.tutorialView.Finish();
		}

		// Token: 0x060054CF RID: 21711 RVA: 0x000072EE File Offset: 0x000054EE
		public override void Request(RequestJson requestJson)
		{
		}

		// Token: 0x060054D0 RID: 21712 RVA: 0x000072EE File Offset: 0x000054EE
		public override void RequestGameReady()
		{
		}

		// Token: 0x060054D1 RID: 21713 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestCastCard(int cardUniqueId, int[] fighters, int[] positions)
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D2 RID: 21714 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestLunarTribute(uint[] cards)
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D3 RID: 21715 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestEndTurn()
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D4 RID: 21716 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestSurrender()
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D5 RID: 21717 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestSelectCardTarget(uint cardId, uint[] cards)
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D6 RID: 21718 RVA: 0x0008C5EE File Offset: 0x0008A7EE
		public override void RequestCancelPlayCard(uint cardId)
		{
			ReplayTutorialBattleProcessor.NextStep();
		}

		// Token: 0x060054D7 RID: 21719 RVA: 0x000072EE File Offset: 0x000054EE
		public override void RequestAnimateDone()
		{
		}
	}
}
