using System;
using Core;
using UnityEngine;

namespace Axie.UITransition
{
	// Token: 0x0200124F RID: 4687
	[Serializable]
	public class SaveUIElementRTJob : Job
	{
		// Token: 0x06008AB9 RID: 35513 RVA: 0x00145E43 File Offset: 0x00144043
		protected override void Execute()
		{
			this.root.GetComponentsInChildren<UITransitionElement>();
		}

		// Token: 0x040041C9 RID: 16841
		[SerializeField]
		private Transform root;
	}
}
