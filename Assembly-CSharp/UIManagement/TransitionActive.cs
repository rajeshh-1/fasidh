using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B5 RID: 437
	public class TransitionActive : ITransitionLogic
	{
		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x000200A9 File Offset: 0x0001E2A9
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x000200B1 File Offset: 0x0001E2B1
		public ITransitionData transitionData { get; set; }

		// Token: 0x06000B36 RID: 2870 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnFisnished()
		{
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x000200BC File Offset: 0x0001E2BC
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			this.transitionData = transitionData;
			BaseTransitionData arg = transitionData as BaseTransitionData;
			if (view != null && view.gameObject != null)
			{
				view.gameObject.SetActive(true);
			}
			if (onFinished != null)
			{
				onFinished(arg, this);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnUpdate()
		{
		}
	}
}
