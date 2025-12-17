using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B6 RID: 438
	public class TransitionDeActivate : ITransitionLogic
	{
		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00020105 File Offset: 0x0001E305
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x0002010D File Offset: 0x0001E30D
		public ITransitionData transitionData { get; set; }

		// Token: 0x06000B3C RID: 2876 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnFisnished()
		{
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00020118 File Offset: 0x0001E318
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.transitionData = transitionData;
			BaseTransitionData arg = transitionData as BaseTransitionData;
			if (view != null && view.gameObject != null)
			{
				view.gameObject.SetActive(false);
			}
			if (onFinished != null)
			{
				onFinished(arg, this);
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnUpdate()
		{
		}
	}
}
