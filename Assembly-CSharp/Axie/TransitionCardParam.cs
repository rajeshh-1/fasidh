using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x0200082C RID: 2092
	public abstract class TransitionCardParam
	{
		// Token: 0x06005C9F RID: 23711
		public abstract TransitionCardParam.TransitionType GetCode();

		// Token: 0x06005CA0 RID: 23712 RVA: 0x000AE42F File Offset: 0x000AC62F
		public static SmoothMovingCardParam NewMovingCardParam(Vector3 initPosition, Vector3 targetPosition)
		{
			return new SmoothMovingCardParam().Move(initPosition, targetPosition);
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x000AE43D File Offset: 0x000AC63D
		public static HideCardParam NewHideCardParam(CommonCard focusingCard = null)
		{
			return new HideCardParam
			{
				focusingCard = focusingCard
			};
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x000AE44B File Offset: 0x000AC64B
		public static DismissCardParam NewDismissCardParam()
		{
			return new DismissCardParam();
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x000AE452 File Offset: 0x000AC652
		public static TrackFinishedParam NewTrackFinishedParam(UnityAction onComplete)
		{
			return new TrackFinishedParam(onComplete);
		}

		// Token: 0x0200082D RID: 2093
		public enum TransitionType
		{
			// Token: 0x04001DD6 RID: 7638
			Moving,
			// Token: 0x04001DD7 RID: 7639
			Dismiss,
			// Token: 0x04001DD8 RID: 7640
			Hide,
			// Token: 0x04001DD9 RID: 7641
			TrackFinished
		}
	}
}
