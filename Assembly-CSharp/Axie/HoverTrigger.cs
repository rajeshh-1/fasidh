using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011DF RID: 4575
	public class HoverTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x060087F6 RID: 34806 RVA: 0x0013C6F0 File Offset: 0x0013A8F0
		private void OnEnable()
		{
			UnityEvent unityEvent = this.onEnable;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087F7 RID: 34807 RVA: 0x0013C702 File Offset: 0x0013A902
		private void OnDisable()
		{
			UnityEvent unityEvent = this.onDisable;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087F8 RID: 34808 RVA: 0x0013C714 File Offset: 0x0013A914
		public void OnPointerDown(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				UnityEvent unityEvent = this.onHoverExit;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke();
			}
		}

		// Token: 0x060087F9 RID: 34809 RVA: 0x0013C72D File Offset: 0x0013A92D
		public void OnPointerEnter(PointerEventData eventData)
		{
			UnityEvent unityEvent = this.onHoverEnter;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087FA RID: 34810 RVA: 0x0013C73F File Offset: 0x0013A93F
		public void OnPointerExit(PointerEventData eventData)
		{
			UnityEvent unityEvent = this.onHoverExit;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke();
		}

		// Token: 0x060087FB RID: 34811 RVA: 0x0013C751 File Offset: 0x0013A951
		public void OnPointerUp(PointerEventData eventData)
		{
			if (!Application.isMobilePlatform)
			{
				UnityEvent unityEvent = this.onHoverEnter;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke();
			}
		}

		// Token: 0x04004064 RID: 16484
		public UnityEvent onEnable;

		// Token: 0x04004065 RID: 16485
		public UnityEvent onDisable;

		// Token: 0x04004066 RID: 16486
		public UnityEvent onHoverEnter;

		// Token: 0x04004067 RID: 16487
		public UnityEvent onHoverExit;
	}
}
