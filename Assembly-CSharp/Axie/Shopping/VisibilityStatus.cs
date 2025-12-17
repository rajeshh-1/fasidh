using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012EE RID: 4846
	public class VisibilityStatus : MonoBehaviour
	{
		// Token: 0x06008DC6 RID: 36294 RVA: 0x00150E55 File Offset: 0x0014F055
		private void OnEnable()
		{
			base.StopCoroutine(this.Update2());
			base.StartCoroutine(this.Update2());
		}

		// Token: 0x06008DC7 RID: 36295 RVA: 0x00150E70 File Offset: 0x0014F070
		private void OnDisable()
		{
			base.StopCoroutine(this.Update2());
		}

		// Token: 0x06008DC8 RID: 36296 RVA: 0x00150E7E File Offset: 0x0014F07E
		private void Start()
		{
			this._scrollRect = base.GetComponentInParent<ScrollRect>();
		}

		// Token: 0x1700183D RID: 6205
		// (get) Token: 0x06008DC9 RID: 36297 RVA: 0x00150E8C File Offset: 0x0014F08C
		public bool Showed
		{
			get
			{
				return this._showed;
			}
		}

		// Token: 0x1700183E RID: 6206
		// (get) Token: 0x06008DCA RID: 36298 RVA: 0x00150E94 File Offset: 0x0014F094
		public bool Showing
		{
			get
			{
				return this._showing;
			}
		}

		// Token: 0x06008DCB RID: 36299 RVA: 0x00150E9C File Offset: 0x0014F09C
		private IEnumerator Update2()
		{
			WaitForSeconds wait = new WaitForSeconds(0.5f);
			while (base.gameObject.activeInHierarchy)
			{
				yield return wait;
				if (this._scrollRect == null)
				{
					this._scrollRect = base.GetComponent<ScrollRect>();
				}
				if (this._scrollRect != null)
				{
					this._showing = this.IsShowing();
					this._showed |= this._showing;
				}
			}
			yield break;
		}

		// Token: 0x06008DCC RID: 36300 RVA: 0x00150EAC File Offset: 0x0014F0AC
		private bool IsShowing()
		{
			RectTransform rectTransform = (RectTransform)base.transform;
			RectTransform rectTransform2 = (RectTransform)this._scrollRect.transform;
			Rect rect = rectTransform2.rect;
			return rectTransform.position.x >= rectTransform2.position.x + rect.xMin && rectTransform.position.x <= rectTransform2.position.x + rect.xMax;
		}

		// Token: 0x04004400 RID: 17408
		private bool _showed;

		// Token: 0x04004401 RID: 17409
		private bool _showing;

		// Token: 0x04004402 RID: 17410
		private ScrollRect _scrollRect;
	}
}
