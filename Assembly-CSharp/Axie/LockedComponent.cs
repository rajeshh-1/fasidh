using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000903 RID: 2307
	[RequireComponent(typeof(CanvasGroup))]
	public class LockedComponent : MonoBehaviour
	{
		// Token: 0x0600611D RID: 24861 RVA: 0x000BD164 File Offset: 0x000BB364
		protected virtual void Awake()
		{
			this.canvasGroup = base.GetComponent<CanvasGroup>();
			this.canvasGroup.blocksRaycasts = false;
			this.canvasGroup.alpha = 0f;
			ButtonEventTrigger[] componentsInChildren = base.gameObject.GetComponentsInChildren<ButtonEventTrigger>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}

		// Token: 0x040021F6 RID: 8694
		private CanvasGroup canvasGroup;
	}
}
