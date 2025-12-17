using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B4 RID: 436
	public class DummyTransition : ITransitionLogic
	{
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0002008B File Offset: 0x0001E28B
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00020093 File Offset: 0x0001E293
		public ITransitionData transitionData { get; set; }

		// Token: 0x06000B30 RID: 2864 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnFisnished()
		{
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0002009C File Offset: 0x0001E29C
		public void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished)
		{
			if (onFinished != null)
			{
				onFinished(transitionData, this);
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000072EE File Offset: 0x000054EE
		public void OnUpdate()
		{
		}
	}
}
