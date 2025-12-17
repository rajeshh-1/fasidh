using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Axie
{
	// Token: 0x020010B9 RID: 4281
	public class PointerAnimatorScript : MonoBehaviour
	{
		// Token: 0x0600833D RID: 33597 RVA: 0x0012E474 File Offset: 0x0012C674
		private void OnValidate()
		{
			this.rect = base.GetComponent<RectTransform>();
		}

		// Token: 0x0600833E RID: 33598 RVA: 0x0012E482 File Offset: 0x0012C682
		public void Enable(bool val)
		{
			this.animator.enabled = val;
			base.enabled = val;
			this.rect.anchoredPosition = this.start;
		}

		// Token: 0x0600833F RID: 33599 RVA: 0x0012E4A8 File Offset: 0x0012C6A8
		[Button]
		public void TriggerMove(Vector2 _end)
		{
			this.end = _end;
			this.rect.DOKill(false);
			this.animator.SetTrigger(PointerAnimatorScript.Move);
		}

		// Token: 0x06008340 RID: 33600 RVA: 0x0012E4CE File Offset: 0x0012C6CE
		[Button]
		public void OnStart()
		{
			this.rect.DOKill(false);
			this.rect.anchoredPosition = this.start;
		}

		// Token: 0x06008341 RID: 33601 RVA: 0x0012E4EE File Offset: 0x0012C6EE
		[Button]
		public void OnMove(float duration)
		{
			this.rect.DOKill(false);
			this.rect.DOAnchorPos(this.end, duration, false);
		}

		// Token: 0x06008342 RID: 33602 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnBack()
		{
		}

		// Token: 0x04003CD7 RID: 15575
		public Animator animator;

		// Token: 0x04003CD8 RID: 15576
		public RectTransform rect;

		// Token: 0x04003CD9 RID: 15577
		public Vector2 start = new Vector2(50.8f, -36.8f);

		// Token: 0x04003CDA RID: 15578
		public Vector2 end = new Vector2(-375f, 175f);

		// Token: 0x04003CDB RID: 15579
		private static readonly int Move = Animator.StringToHash("move");
	}
}
