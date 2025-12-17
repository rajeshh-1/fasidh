using System;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010B6 RID: 4278
	public class PointerAnimator : MonoBehaviour
	{
		// Token: 0x06008337 RID: 33591 RVA: 0x0012E1B7 File Offset: 0x0012C3B7
		private void Start()
		{
			this.originalAnchoredPos = base.GetComponent<RectTransform>().anchoredPosition;
			this.Setup(new PointerAnimator.PointerInfo());
		}

		// Token: 0x06008338 RID: 33592 RVA: 0x0012E1D8 File Offset: 0x0012C3D8
		public void Setup(PointerAnimator.PointerInfo thePointerInfo)
		{
			this.pointerInfo = thePointerInfo;
			Sequence sequence = this.dragSequence;
			if (sequence != null)
			{
				sequence.Kill(false);
			}
			this.canvasGroup.alpha = 1f;
			RectTransform component = base.GetComponent<RectTransform>();
			component.anchoredPosition = this.originalAnchoredPos;
			if (this.pointerInfo.anim == PointerAnimator.Anim.Drag)
			{
				base.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
				for (int i = 0; i < this.graphics.Length; i++)
				{
					this.graphics[i].SafeActive(i == 0);
				}
				this.pointerInfo.dragDistance /= base.transform.localScale.y;
				this.dragSequence = DOTween.Sequence();
				if (this.pointerInfo.target != Vector2.zero)
				{
					this.dragSequence.Append(component.DOLocalMove(this.pointerInfo.target, this.pointerInfo.dragInterval, false));
				}
				else
				{
					this.dragSequence.Append(component.DOAnchorPosY(this.originalAnchoredPos.y + this.pointerInfo.dragDistance, this.pointerInfo.dragInterval, false));
				}
				this.dragSequence.Append(this.canvasGroup.DOFade(0f, 0.25f));
				this.dragSequence.AppendInterval(0.5f);
				this.dragSequence.SetLoops(-1, LoopType.Restart);
			}
		}

		// Token: 0x06008339 RID: 33593 RVA: 0x0012E35E File Offset: 0x0012C55E
		private void OnDisable()
		{
			Sequence sequence = this.dragSequence;
			if (sequence == null)
			{
				return;
			}
			sequence.Kill(false);
		}

		// Token: 0x0600833A RID: 33594 RVA: 0x0012E374 File Offset: 0x0012C574
		private void Update()
		{
			if (this.pointerInfo.anim == PointerAnimator.Anim.Drag)
			{
				return;
			}
			float num = Time.realtimeSinceStartup % this.interval;
			num /= this.interval;
			num = num * 2f * 3.1415927f;
			num = Mathf.Sin(num);
			num += 1f;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, this.minRotate + (this.maxRorate - this.minRotate) * num);
			int num2 = (int)(num * (float)(this.graphics.Length - 1));
			for (int i = 0; i < this.graphics.Length; i++)
			{
				this.graphics[i].SafeActive(i == num2);
			}
		}

		// Token: 0x04003CC7 RID: 15559
		public float interval = 1f;

		// Token: 0x04003CC8 RID: 15560
		public float minRotate;

		// Token: 0x04003CC9 RID: 15561
		public float maxRorate;

		// Token: 0x04003CCA RID: 15562
		public RectTransform[] graphics;

		// Token: 0x04003CCB RID: 15563
		public CanvasGroup canvasGroup;

		// Token: 0x04003CCC RID: 15564
		public Vector2 originalAnchoredPos = Vector2.zero;

		// Token: 0x04003CCD RID: 15565
		private PointerAnimator.PointerInfo pointerInfo = new PointerAnimator.PointerInfo();

		// Token: 0x04003CCE RID: 15566
		private Sequence dragSequence;

		// Token: 0x020010B7 RID: 4279
		public enum Anim
		{
			// Token: 0x04003CD0 RID: 15568
			Auto,
			// Token: 0x04003CD1 RID: 15569
			Click,
			// Token: 0x04003CD2 RID: 15570
			Drag
		}

		// Token: 0x020010B8 RID: 4280
		public class PointerInfo
		{
			// Token: 0x04003CD3 RID: 15571
			public PointerAnimator.Anim anim = PointerAnimator.Anim.Click;

			// Token: 0x04003CD4 RID: 15572
			public float dragInterval = 0.8f;

			// Token: 0x04003CD5 RID: 15573
			public float dragDistance = 150f;

			// Token: 0x04003CD6 RID: 15574
			public Vector2 target;
		}
	}
}
