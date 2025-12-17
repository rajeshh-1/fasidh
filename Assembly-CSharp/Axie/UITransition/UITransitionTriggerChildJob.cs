using System;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x02001253 RID: 4691
	[Serializable]
	public class UITransitionTriggerChildJob : Job
	{
		// Token: 0x06008ABF RID: 35519 RVA: 0x00145EF4 File Offset: 0x001440F4
		protected override void Execute()
		{
			if (this.root == null)
			{
				return;
			}
			UITransitionController[] componentsInChildren = this.root.GetComponentsInChildren<UITransitionController>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GetTransitionJob(this.transitionName).StartAndWait();
			}
		}

		// Token: 0x040041D2 RID: 16850
		[SerializeField]
		private Transform root;

		// Token: 0x040041D3 RID: 16851
		[SerializeField]
		private string transitionName;
	}
}
