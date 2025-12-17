using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020011AF RID: 4527
	public class ScrollNavigation : MonoBehaviour
	{
		// Token: 0x060086FF RID: 34559 RVA: 0x00139C30 File Offset: 0x00137E30
		private void Start()
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				this.minValue = 1f;
				this.maxValue = 0f;
			}
			else
			{
				this.minValue = 0f;
				this.maxValue = 1f;
			}
			this.SetScrollRect(this.scrollRect);
		}

		// Token: 0x17001754 RID: 5972
		// (get) Token: 0x06008700 RID: 34560 RVA: 0x00139C80 File Offset: 0x00137E80
		public UnityEvent ReachedMaxEvent { get; } = new UnityEvent();

		// Token: 0x06008701 RID: 34561 RVA: 0x00139C88 File Offset: 0x00137E88
		public void SetScrollRect(ScrollRect sr)
		{
			if (this.scrollRect != null)
			{
				this.scrollRect.onValueChanged.RemoveListener(new UnityAction<Vector2>(this.OnValueChanged));
			}
			this.scrollRect = sr;
			this.scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnValueChanged));
		}

		// Token: 0x06008702 RID: 34562 RVA: 0x00139CE2 File Offset: 0x00137EE2
		public void Refresh()
		{
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.CalcSize());
			}
		}

		// Token: 0x06008703 RID: 34563 RVA: 0x00139CFE File Offset: 0x00137EFE
		private IEnumerator CalcSize()
		{
			yield return null;
			Vector2 size = this.scrollRect.content.rect.size;
			Vector2 size2 = this.scrollRect.viewport.rect.size;
			float f;
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				f = size.y / size2.y;
			}
			else
			{
				f = size.x / size2.x;
			}
			this.pageCount = Mathf.CeilToInt(f);
			if (this.pageCount == 1)
			{
				this.pageSegment = 0f;
			}
			else
			{
				this.pageSegment = 1f / (float)(this.pageCount - 1) + 0.001f;
			}
			base.StartCoroutine(this.CheckButton());
			yield break;
		}

		// Token: 0x06008704 RID: 34564 RVA: 0x00139D0D File Offset: 0x00137F0D
		private IEnumerator CheckButton()
		{
			yield return null;
			this.btnPrevious.interactable = (this.pageCount > 1);
			this.btnFirst.interactable = this.btnPrevious.interactable;
			this.btnNext.interactable = (this.pageCount > 1);
			this.btnLast.interactable = this.btnNext.interactable;
			yield break;
		}

		// Token: 0x06008705 RID: 34565 RVA: 0x00139D1C File Offset: 0x00137F1C
		private void OnValueChanged(Vector2 v)
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				float num = (this.stack.Count > 0) ? this.stack[this.stack.Count - 1] : float.MinValue;
				float verticalNormalizedPosition = this.scrollRect.verticalNormalizedPosition;
				if (verticalNormalizedPosition <= 0f && 0f < num)
				{
					this.ReachedMaxEvent.Invoke();
				}
				if (verticalNormalizedPosition > num)
				{
					this.stack.Clear();
					this.stack.Add(verticalNormalizedPosition);
					return;
				}
				if (verticalNormalizedPosition < num)
				{
					this.stack.Add(verticalNormalizedPosition);
					return;
				}
			}
			else
			{
				float num2 = (this.stack.Count > 0) ? this.stack[this.stack.Count - 1] : float.MaxValue;
				float horizontalNormalizedPosition = this.scrollRect.horizontalNormalizedPosition;
				if (horizontalNormalizedPosition >= 1f && 1f > num2)
				{
					this.ReachedMaxEvent.Invoke();
				}
				if (horizontalNormalizedPosition < num2)
				{
					this.stack.Clear();
					this.stack.Add(horizontalNormalizedPosition);
					return;
				}
				if (horizontalNormalizedPosition > num2)
				{
					this.stack.Add(horizontalNormalizedPosition);
				}
			}
		}

		// Token: 0x06008706 RID: 34566 RVA: 0x00139E3B File Offset: 0x0013803B
		public void OnClick_First()
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				this.ScrollVertical(1f);
				return;
			}
			this.ScrollHorizontal(0f);
		}

		// Token: 0x06008707 RID: 34567 RVA: 0x00139E5D File Offset: 0x0013805D
		public void OnClick_Previous()
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				this.ScrollVertical(this.scrollRect.verticalNormalizedPosition + this.pageSegment);
				return;
			}
			this.ScrollHorizontal(this.scrollRect.horizontalNormalizedPosition - this.pageSegment);
		}

		// Token: 0x06008708 RID: 34568 RVA: 0x00139E99 File Offset: 0x00138099
		public void OnClick_Next()
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				this.ScrollVertical(this.scrollRect.verticalNormalizedPosition - this.pageSegment);
				return;
			}
			this.ScrollHorizontal(this.scrollRect.horizontalNormalizedPosition + this.pageSegment);
		}

		// Token: 0x06008709 RID: 34569 RVA: 0x00139ED5 File Offset: 0x001380D5
		public void OnClick_Last()
		{
			if (this.direction == ScrollNavigation.ScrollType.Vertical)
			{
				this.ScrollVertical(0f);
			}
			else
			{
				this.ScrollHorizontal(1f);
			}
			this.ReachedMaxEvent.Invoke();
		}

		// Token: 0x0600870A RID: 34570 RVA: 0x00139F03 File Offset: 0x00138103
		private void ScrollVertical(float targetValue)
		{
			targetValue = Mathf.Clamp01(targetValue);
			DOTween.To(() => this.scrollRect.verticalNormalizedPosition, delegate(float x)
			{
				this.scrollRect.verticalNormalizedPosition = x;
			}, targetValue, 0.3f).SetEase(Ease.InOutSine).Play<TweenerCore<float, float, FloatOptions>>();
		}

		// Token: 0x0600870B RID: 34571 RVA: 0x00139F3C File Offset: 0x0013813C
		private void ScrollHorizontal(float targetValue)
		{
			targetValue = Mathf.Clamp01(targetValue);
			DOTween.To(() => this.scrollRect.horizontalNormalizedPosition, delegate(float x)
			{
				this.scrollRect.horizontalNormalizedPosition = x;
			}, targetValue, 0.3f).SetEase(Ease.InOutSine).Play<TweenerCore<float, float, FloatOptions>>();
		}

		// Token: 0x04003FC9 RID: 16329
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x04003FCA RID: 16330
		[SerializeField]
		private ScrollNavigation.ScrollType direction;

		// Token: 0x04003FCB RID: 16331
		[SerializeField]
		private Button btnFirst;

		// Token: 0x04003FCC RID: 16332
		[SerializeField]
		private Button btnPrevious;

		// Token: 0x04003FCD RID: 16333
		[SerializeField]
		private Button btnNext;

		// Token: 0x04003FCE RID: 16334
		[SerializeField]
		private Button btnLast;

		// Token: 0x04003FCF RID: 16335
		private float pageSegment;

		// Token: 0x04003FD0 RID: 16336
		private int pageCount = 1;

		// Token: 0x04003FD1 RID: 16337
		private float minValue;

		// Token: 0x04003FD2 RID: 16338
		private float maxValue = 1f;

		// Token: 0x04003FD3 RID: 16339
		private List<float> stack = new List<float>();

		// Token: 0x020011B0 RID: 4528
		public enum ScrollType
		{
			// Token: 0x04003FD6 RID: 16342
			Horizontal,
			// Token: 0x04003FD7 RID: 16343
			Vertical
		}
	}
}
