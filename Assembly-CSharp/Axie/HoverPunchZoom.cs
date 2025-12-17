using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011DE RID: 4574
	public class HoverPunchZoom : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		// Token: 0x060087F3 RID: 34803 RVA: 0x0013C64C File Offset: 0x0013A84C
		private void Awake()
		{
			this.origin = base.transform.localScale;
		}

		// Token: 0x060087F4 RID: 34804 RVA: 0x0013C660 File Offset: 0x0013A860
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.tweener != null)
			{
				this.tweener.Kill(false);
				this.tweener = null;
			}
			base.transform.localScale = this.origin;
			this.tweener = base.transform.DOPunchScale(this.punch * Vector3.one, this.duration, this.vibrato, 1f);
		}

		// Token: 0x0400405F RID: 16479
		public float duration = 0.3f;

		// Token: 0x04004060 RID: 16480
		public float punch = 0.05f;

		// Token: 0x04004061 RID: 16481
		public int vibrato = 1;

		// Token: 0x04004062 RID: 16482
		private Vector3 origin;

		// Token: 0x04004063 RID: 16483
		private Tweener tweener;
	}
}
