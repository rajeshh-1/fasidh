using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B3 RID: 435
	public interface ITransitionLogic
	{
		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000B29 RID: 2857
		// (set) Token: 0x06000B2A RID: 2858
		ITransitionData transitionData { get; set; }

		// Token: 0x06000B2B RID: 2859
		void OnStart(BaseUIView view, ITransitionData transitionData, UnityAction<ITransitionData, ITransitionLogic> onFinished);

		// Token: 0x06000B2C RID: 2860
		void OnUpdate();

		// Token: 0x06000B2D RID: 2861
		void OnFisnished();
	}
}
