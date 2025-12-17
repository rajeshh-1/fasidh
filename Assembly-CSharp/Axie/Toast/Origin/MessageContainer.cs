using System;
using System.Collections.Generic;
using Axie.Toast.Core;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Toast.Origin
{
	// Token: 0x020012A3 RID: 4771
	public class MessageContainer : Container
	{
		// Token: 0x06008C15 RID: 35861 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x06008C16 RID: 35862 RVA: 0x0014BE9C File Offset: 0x0014A09C
		private void Update()
		{
			if (this.empties.Count > 0)
			{
				int i = 0;
				while (i < this.empties.Count)
				{
					RectTransform rectTransform = this.empties[i];
					Vector2 sizeDelta = rectTransform.sizeDelta;
					sizeDelta.y -= Time.deltaTime * (float)this.moveSpeed;
					rectTransform.sizeDelta = sizeDelta;
					if (sizeDelta.y <= 0f)
					{
						UnityEngine.Object.Destroy(rectTransform.gameObject);
						this.empties.RemoveAt(i);
					}
					else
					{
						i++;
					}
				}
				LayoutRebuilder.MarkLayoutForRebuild((RectTransform)base.transform);
			}
		}

		// Token: 0x06008C17 RID: 35863 RVA: 0x0014BF38 File Offset: 0x0014A138
		protected override void OnShow(IToastView view)
		{
			CanvasGroup component = view.transform.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
				component.DOFade(1f, 0.7f);
			}
		}

		// Token: 0x06008C18 RID: 35864 RVA: 0x0014BF78 File Offset: 0x0014A178
		protected override void OnHide(IToastView view)
		{
			GameObject gameObject = new GameObject("Empty", new Type[]
			{
				typeof(RectTransform)
			});
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.SetSiblingIndex(view.transform.GetSiblingIndex());
			RectTransform rectTransform = gameObject.transform as RectTransform;
			RectTransform rectTransform2 = view.transform as RectTransform;
			rectTransform.sizeDelta = rectTransform2.sizeDelta;
			this.empties.Add(rectTransform);
		}

		// Token: 0x040042F9 RID: 17145
		[SerializeField]
		[Range(50f, 200f)]
		private int moveSpeed = 50;

		// Token: 0x040042FA RID: 17146
		private List<RectTransform> empties = new List<RectTransform>();
	}
}
