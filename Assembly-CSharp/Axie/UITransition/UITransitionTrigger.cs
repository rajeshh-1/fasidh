using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001254 RID: 4692
	[Serializable]
	public class UITransitionTrigger : CoroutineJob
	{
		// Token: 0x06008AC1 RID: 35521 RVA: 0x00145F3E File Offset: 0x0014413E
		protected override IEnumerator ExecuteCoroutine()
		{
			yield return this.controller.GetTransitionJob(this.transitionName).StartAndWait();
			yield break;
		}

		// Token: 0x040041D4 RID: 16852
		[SerializeField]
		private UITransitionController controller;

		// Token: 0x040041D5 RID: 16853
		[SerializeField]
		private string transitionName;
	}
}
