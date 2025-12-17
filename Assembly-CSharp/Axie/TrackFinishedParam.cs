using System;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000830 RID: 2096
	public class TrackFinishedParam : TransitionCardParam
	{
		// Token: 0x06005CA9 RID: 23721 RVA: 0x000AE462 File Offset: 0x000AC662
		public TrackFinishedParam()
		{
			this.onComplete = null;
		}

		// Token: 0x06005CAA RID: 23722 RVA: 0x000AE471 File Offset: 0x000AC671
		public TrackFinishedParam(UnityAction onComplete)
		{
			this.onComplete = onComplete;
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06005CAB RID: 23723 RVA: 0x000AE480 File Offset: 0x000AC680
		// (set) Token: 0x06005CAC RID: 23724 RVA: 0x000AE488 File Offset: 0x000AC688
		public UnityAction onComplete { get; private set; }

		// Token: 0x06005CAD RID: 23725 RVA: 0x000AE491 File Offset: 0x000AC691
		public override TransitionCardParam.TransitionType GetCode()
		{
			return TransitionCardParam.TransitionType.TrackFinished;
		}

		// Token: 0x06005CAE RID: 23726 RVA: 0x000AE494 File Offset: 0x000AC694
		public TrackFinishedParam SetOnComplete(UnityAction onComplete)
		{
			this.onComplete = onComplete;
			return this;
		}
	}
}
