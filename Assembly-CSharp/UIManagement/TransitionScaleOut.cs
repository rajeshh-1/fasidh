using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001BA RID: 442
	public class TransitionScaleOut : ITransitionLogic
	{
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0002048E File Offset: 0x0001E68E
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00020496 File Offset: 0x0001E696
		public ITransitionData transitionData { get; set; }

		// Token: 0x06000B58 RID: 2904 RVA: 0x0002049F File Offset: 0x0001E69F
		public void OnFisnished()
		{
			UnityAction<ITransitionData, ITransitionLogic> unityAction = this.onFinished;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this.transitionData, this);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000204B8 File Offset: 0x0001E6B8
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.onFinished = onFinished;
			this.transitionData = transitionData;
			BaseTransitionData baseTransitionData = transitionData as BaseTransitionData;
			this.view = view;
			view.transform.localScale = Vector3.one;
			this.curScale = view.transform.localScale;
			this.rate = 1f / (baseTransitionData.Duration / Time.unscaledDeltaTime);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0002051C File Offset: 0x0001E71C
		public void OnUpdate()
		{
			if (this.view == null)
			{
				return;
			}
			this.curScale.x = (this.curScale.y = (this.curScale.z = this.curScale.z - this.rate));
			if (this.curScale.x > 0f)
			{
				this.view.transform.localScale = this.curScale;
				return;
			}
			this.view.transform.localScale = Vector3.zero;
			UnityAction<ITransitionData, ITransitionLogic> unityAction = this.onFinished;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this.transitionData, this);
		}

		// Token: 0x040006EC RID: 1772
		private UnityAction<ITransitionData, ITransitionLogic> onFinished;

		// Token: 0x040006ED RID: 1773
		private float rate;

		// Token: 0x040006EE RID: 1774
		private Vector3 curScale;

		// Token: 0x040006EF RID: 1775
		private BaseUIView view;
	}
}
