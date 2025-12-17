using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x02000D9E RID: 3486
	public class TouchInside : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600779C RID: 30620 RVA: 0x0010B095 File Offset: 0x00109295
		private void Update()
		{
			if (Input.GetMouseButtonDown(0) && this._entered)
			{
				this.OnTouchInside.Invoke();
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x0600779D RID: 30621 RVA: 0x0010B0B2 File Offset: 0x001092B2
		// (set) Token: 0x0600779E RID: 30622 RVA: 0x0010B0BA File Offset: 0x001092BA
		public UnityEvent OnTouchInside { get; private set; } = new UnityEvent();

		// Token: 0x0600779F RID: 30623 RVA: 0x0010B0C3 File Offset: 0x001092C3
		public void OnPointerEnter(PointerEventData eventData)
		{
			this._entered = true;
		}

		// Token: 0x060077A0 RID: 30624 RVA: 0x0010B0CC File Offset: 0x001092CC
		public void OnPointerExit(PointerEventData eventData)
		{
			this._entered = false;
		}

		// Token: 0x04003278 RID: 12920
		private bool _entered;
	}
}
