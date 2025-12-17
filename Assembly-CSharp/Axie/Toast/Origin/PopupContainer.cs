using System;
using Axie.Toast.Core;
using DG.Tweening;
using UnityEngine;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A4 RID: 4772
	public class PopupContainer : Container
	{
		// Token: 0x06008C1A RID: 35866 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06008C1B RID: 35867 RVA: 0x0014C014 File Offset: 0x0014A214
		protected override void OnShow(IToastView view)
		{
			view.transform.position = Vector3.zero;
			RectTransform rectTransform = view.transform as RectTransform;
			rectTransform.anchoredPosition = Vector2.zero;
			Vector2 endValue = rectTransform.anchoredPosition + Vector2.up * 40f;
			CanvasGroup component = view.gameObject.GetComponent<CanvasGroup>();
			Sequence sequence = DOTween.Sequence();
			if (component != null)
			{
				component.alpha = 1f;
			}
			sequence.Append(rectTransform.DOAnchorPos(endValue, 0.5f, false));
			sequence.AppendInterval(1f);
			if (component != null)
			{
				sequence.Append(component.DOFade(0f, 0.4f));
			}
			sequence.Play<Sequence>();
		}

		// Token: 0x06008C1C RID: 35868 RVA: 0x000072EE File Offset: 0x000054EE
		protected override void OnHide(IToastView view)
		{
		}
	}
}
