using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B9 RID: 441
	public class TransitionScaleIn : ITransitionLogic
	{
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0002034C File Offset: 0x0001E54C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00020354 File Offset: 0x0001E554
		public ITransitionData transitionData { get; set; }

		// Token: 0x06000B52 RID: 2898 RVA: 0x0002035D File Offset: 0x0001E55D
		public void OnFisnished()
		{
			UnityAction<ITransitionData, ITransitionLogic> unityAction = this.onFinished;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this.transitionData, this);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00020378 File Offset: 0x0001E578
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.onFinished = onFinished;
			this.transitionData = transitionData;
			BaseTransitionData baseTransitionData = transitionData as BaseTransitionData;
			this.view = view;
			view.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			this.curScale = view.transform.localScale;
			this.rate = 0.9f / (baseTransitionData.Duration / Time.unscaledDeltaTime);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000203EC File Offset: 0x0001E5EC
		public void OnUpdate()
		{
			if (this.view == null)
			{
				return;
			}
			this.curScale.x = (this.curScale.y = (this.curScale.z = this.curScale.z + this.rate));
			if (this.curScale.x < 1f)
			{
				this.view.transform.localScale = this.curScale;
				return;
			}
			this.view.transform.localScale = Vector3.one;
			UnityAction<ITransitionData, ITransitionLogic> unityAction = this.onFinished;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this.transitionData, this);
		}

		// Token: 0x040006E7 RID: 1767
		private UnityAction<ITransitionData, ITransitionLogic> onFinished;

		// Token: 0x040006E8 RID: 1768
		private float rate;

		// Token: 0x040006E9 RID: 1769
		private Vector3 curScale;

		// Token: 0x040006EA RID: 1770
		private BaseUIView view;
	}
}
