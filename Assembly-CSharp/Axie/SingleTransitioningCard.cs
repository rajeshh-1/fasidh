using System;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000720 RID: 1824
	public class SingleTransitioningCard
	{
		// Token: 0x060057F6 RID: 22518 RVA: 0x0009944C File Offset: 0x0009764C
		public void Setup(CommonCard commonCard)
		{
			this.card = commonCard;
			this.no = 0;
			this.card.SafeActive(false);
			this.canvasGroup = this.card.gameObject.AddComponent<CanvasGroup>();
			this.canvasGroup.blocksRaycasts = false;
			this.isForceKilling = false;
			this.card.rectTransform.pivot = new Vector2(0.5f, 0.5f);
			this.card.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			this.card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			this.card.rectTransform.anchoredPosition = Vector3.zero;
			this.tooltipSource = this.card.rootTransform.gameObject.AddComponent<TooltipSource>();
			this.tooltipSource.type = TooltipType.Card;
			this.tooltipSource.width = 250f;
			this.tooltipSource.side = TooltipSide.Left;
			this.tooltipSource.autoSentEvent = false;
		}

		// Token: 0x040019A5 RID: 6565
		public CanvasGroup canvasGroup;

		// Token: 0x040019A6 RID: 6566
		public CommonCard card;

		// Token: 0x040019A7 RID: 6567
		public bool isForceKilling;

		// Token: 0x040019A8 RID: 6568
		public int no;

		// Token: 0x040019A9 RID: 6569
		public SmoothMovingCardParam param;

		// Token: 0x040019AA RID: 6570
		public Sequence playingSequence;

		// Token: 0x040019AB RID: 6571
		public TooltipSource tooltipSource;
	}
}
