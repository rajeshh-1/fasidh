using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011EE RID: 4590
	public class PointerExitCaller : MonoBehaviour, IPointerExitHandler, IEventSystemHandler
	{
		// Token: 0x06008862 RID: 34914 RVA: 0x0013D438 File Offset: 0x0013B638
		private void Awake()
		{
			this.isOnMobile = (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer);
			foreach (MonoBehaviour monoBehaviour in this.pointerExitHolders)
			{
				IPointerExitHandler pointerExitHandler = monoBehaviour as IPointerExitHandler;
				if (pointerExitHandler != null)
				{
					this.pointerExitHandlers.Add(pointerExitHandler);
				}
			}
		}

		// Token: 0x06008863 RID: 34915 RVA: 0x0013D4B4 File Offset: 0x0013B6B4
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.isCallOnMobileOnly && !this.isOnMobile)
			{
				return;
			}
			foreach (IPointerExitHandler pointerExitHandler in this.pointerExitHandlers)
			{
				pointerExitHandler.OnPointerExit(eventData);
			}
		}

		// Token: 0x04004098 RID: 16536
		[SerializeField]
		private List<MonoBehaviour> pointerExitHolders;

		// Token: 0x04004099 RID: 16537
		private List<IPointerExitHandler> pointerExitHandlers = new List<IPointerExitHandler>();

		// Token: 0x0400409A RID: 16538
		[SerializeField]
		private bool isCallOnMobileOnly = true;

		// Token: 0x0400409B RID: 16539
		private bool isOnMobile;
	}
}
