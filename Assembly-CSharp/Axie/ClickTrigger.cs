using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011D1 RID: 4561
	public class ClickTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060087B0 RID: 34736 RVA: 0x0013BE90 File Offset: 0x0013A090
		private void OnEnable()
		{
			UnityEvent unityEvent = this.onEnable;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087B1 RID: 34737 RVA: 0x0013BEA2 File Offset: 0x0013A0A2
		private void OnDisable()
		{
			UnityEvent unityEvent = this.onDisable;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087B2 RID: 34738 RVA: 0x0013BEB4 File Offset: 0x0013A0B4
		public void OnPointerClick(PointerEventData eventData)
		{
			UnityEvent unityEvent = this.onClick;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x0400403A RID: 16442
		public UnityEvent onEnable;

		// Token: 0x0400403B RID: 16443
		public UnityEvent onDisable;

		// Token: 0x0400403C RID: 16444
		public UnityEvent onClick;
	}
}
