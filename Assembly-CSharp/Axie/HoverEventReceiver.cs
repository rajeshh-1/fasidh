using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020008A1 RID: 2209
	public class HoverEventReceiver : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x06005F39 RID: 24377 RVA: 0x000B70BA File Offset: 0x000B52BA
		public void OnPointerEnter(PointerEventData eventData)
		{
			Action<object> onEnter = this.OnEnter;
			if (onEnter == null)
			{
				return;
			}
			onEnter(this.data);
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x000B70D2 File Offset: 0x000B52D2
		public void OnPointerExit(PointerEventData eventData)
		{
			Action<object> onExit = this.OnExit;
			if (onExit == null)
			{
				return;
			}
			onExit(this.data);
		}

		// Token: 0x0400205E RID: 8286
		public Action<object> OnEnter;

		// Token: 0x0400205F RID: 8287
		public Action<object> OnExit;

		// Token: 0x04002060 RID: 8288
		public MonoBehaviour data;
	}
}
