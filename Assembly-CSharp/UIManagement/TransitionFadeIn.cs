using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B8 RID: 440
	public class TransitionFadeIn : ITransitionLogic
	{
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00020248 File Offset: 0x0001E448
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00020250 File Offset: 0x0001E450
		public ITransitionData transitionData { get; set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00020259 File Offset: 0x0001E459
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00020261 File Offset: 0x0001E461
		private UnityAction<ITransitionData, ITransitionLogic> onFinished { get; set; }

		// Token: 0x06000B4C RID: 2892 RVA: 0x0002026A File Offset: 0x0001E46A
		public void OnFisnished()
		{
			UnityEngine.Object.DestroyImmediate(this.canvasGroup);
			UnityAction<ITransitionData, ITransitionLogic> onFinished = this.onFinished;
			if (onFinished == null)
			{
				return;
			}
			onFinished(this.transitionData, this);
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x00020290 File Offset: 0x0001E490
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.transitionData = transitionData;
			BaseTransitionData baseTransitionData = transitionData as BaseTransitionData;
			this.onFinished = onFinished;
			this.canvasGroup = view.gameObject.GetComponent<CanvasGroup>();
			if (this.canvasGroup == null)
			{
				this.canvasGroup = view.gameObject.AddComponent<CanvasGroup>();
			}
			this.rate = this.canvasGroup.alpha / (baseTransitionData.Duration / Time.unscaledDeltaTime);
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00020300 File Offset: 0x0001E500
		public void OnUpdate()
		{
			if (this.canvasGroup == null)
			{
				return;
			}
			this.canvasGroup.alpha += this.rate;
			if (this.canvasGroup.alpha >= 1f)
			{
				this.OnFisnished();
			}
		}

		// Token: 0x040006E4 RID: 1764
		private CanvasGroup canvasGroup;

		// Token: 0x040006E5 RID: 1765
		private float rate;
	}
}
