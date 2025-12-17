using System;
using System.Collections.Generic;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000779 RID: 1913
	public class BaseStateProcessor : MonoBehaviour
	{
		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06005A03 RID: 23043 RVA: 0x000A27EA File Offset: 0x000A09EA
		public BattleState battleState
		{
			get
			{
				return this.controller.battleState;
			}
		}

		// Token: 0x04001AB1 RID: 6833
		public BattleController controller;

		// Token: 0x04001AB2 RID: 6834
		public Origin.State.Action theAction;

		// Token: 0x04001AB3 RID: 6835
		public bool autoDestroy = true;

		// Token: 0x04001AB4 RID: 6836
		public float delayFinish;

		// Token: 0x04001AB5 RID: 6837
		public float delayFinishParent;

		// Token: 0x04001AB6 RID: 6838
		public float startedTime;

		// Token: 0x04001AB7 RID: 6839
		public float finishedTime;

		// Token: 0x04001AB8 RID: 6840
		public bool completed;

		// Token: 0x04001AB9 RID: 6841
		public IList<Origin.State.Action> siblings = new List<Origin.State.Action>();
	}
}
