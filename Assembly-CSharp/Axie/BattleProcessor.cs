using System;
using System.Collections.Generic;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000688 RID: 1672
	public class BattleProcessor : MonoBehaviour
	{
		// Token: 0x06005490 RID: 21648 RVA: 0x0008B75C File Offset: 0x0008995C
		protected virtual void Awake()
		{
			this.controller = UnityEngine.Object.FindObjectOfType<BattleController>();
		}

		// Token: 0x06005491 RID: 21649 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void InitConnection()
		{
		}

		// Token: 0x06005492 RID: 21650 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Request(RequestJson requestJson)
		{
		}

		// Token: 0x06005493 RID: 21651 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestGameReady()
		{
		}

		// Token: 0x06005494 RID: 21652 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestCastCard(int cardUniqueId, int[] fighters, int[] positions)
		{
		}

		// Token: 0x06005495 RID: 21653 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestLunarTribute(uint[] cards)
		{
		}

		// Token: 0x06005496 RID: 21654 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestEndTurn()
		{
		}

		// Token: 0x06005497 RID: 21655 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestSurrender()
		{
		}

		// Token: 0x06005498 RID: 21656 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestSelectCardTarget(uint cardId, uint[] cards)
		{
		}

		// Token: 0x06005499 RID: 21657 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestCancelPlayCard(uint cardId)
		{
		}

		// Token: 0x0600549A RID: 21658 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void RequestAnimateDone()
		{
		}

		// Token: 0x040017AF RID: 6063
		public BattleController controller;

		// Token: 0x040017B0 RID: 6064
		public readonly Queue<Origin.State.Action> pendingActions = new Queue<Origin.State.Action>();

		// Token: 0x040017B1 RID: 6065
		public readonly Dictionary<uint, ActionMessage> rawMessages = new Dictionary<uint, ActionMessage>();

		// Token: 0x040017B2 RID: 6066
		public BattleState battleState;

		// Token: 0x040017B3 RID: 6067
		public EndBattleData.Data battleReward;

		// Token: 0x040017B4 RID: 6068
		public UnityAction<ActionMessage> OnNewRawMessage;
	}
}
