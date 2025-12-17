using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011D2 RID: 4562
	public class DetectMultiClick : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x060087B4 RID: 34740 RVA: 0x0013BEC6 File Offset: 0x0013A0C6
		private void OnEnable()
		{
			this.listTimeClick.Clear();
		}

		// Token: 0x060087B5 RID: 34741 RVA: 0x0013BED4 File Offset: 0x0013A0D4
		public void OnPointerClick(PointerEventData eventData)
		{
			this.listTimeClick.Insert(0, Time.time);
			if (this.listTimeClick.Count > this.clickCount)
			{
				this.listTimeClick.RemoveAt(this.listTimeClick.Count - 1);
			}
			if (this.listTimeClick.Count != this.clickCount)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < this.clickCount - 1; i++)
			{
				flag = (this.listTimeClick[i] - this.listTimeClick[i + 1] <= this.timeInterval);
				if (!flag)
				{
					return;
				}
			}
			if (flag)
			{
				UnityEvent onMultiClick = this.OnMultiClick;
				if (onMultiClick == null)
				{
					return;
				}
				onMultiClick.Invoke();
			}
		}

		// Token: 0x0400403D RID: 16445
		private List<float> listTimeClick = new List<float>();

		// Token: 0x0400403E RID: 16446
		public int clickCount = 2;

		// Token: 0x0400403F RID: 16447
		public float timeInterval = 0.65f;

		// Token: 0x04004040 RID: 16448
		public UnityEvent OnMultiClick;
	}
}
