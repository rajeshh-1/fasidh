using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B7 RID: 439
	public class TransitionFadeOut : ITransitionLogic
	{
		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00020161 File Offset: 0x0001E361
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00020169 File Offset: 0x0001E369
		public ITransitionData transitionData { get; set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00020172 File Offset: 0x0001E372
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x0002017A File Offset: 0x0001E37A
		private UnityAction<ITransitionData, ITransitionLogic> onFinished { get; set; }

		// Token: 0x06000B44 RID: 2884 RVA: 0x00020183 File Offset: 0x0001E383
		public void OnFisnished()
		{
			UnityEngine.Object.Destroy(this.canvasGroup);
			UnityAction<ITransitionData, ITransitionLogic> onFinished = this.onFinished;
			if (onFinished == null)
			{
				return;
			}
			onFinished(this.transitionData, this);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000201A8 File Offset: 0x0001E3A8
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.transitionData = transitionData;
			BaseTransitionData baseTransitionData = transitionData as BaseTransitionData;
			this.onFinished = onFinished;
			this.canvasGroup = view.gameObject.AddComponent<CanvasGroup>();
			this.rate = this.canvasGroup.alpha / (baseTransitionData.Duration / Time.unscaledDeltaTime);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000201FC File Offset: 0x0001E3FC
		public void OnUpdate()
		{
			if (this.canvasGroup == null)
			{
				return;
			}
			this.canvasGroup.alpha -= this.rate;
			if (this.canvasGroup.alpha <= 0f)
			{
				this.OnFisnished();
			}
		}

		// Token: 0x040006E0 RID: 1760
		private CanvasGroup canvasGroup;

		// Token: 0x040006E1 RID: 1761
		private float rate;
	}
}
