using System;

namespace UIManagement
{
	// Token: 0x020001DB RID: 475
	public static class UIViewExtension
	{
		// Token: 0x06000BEA RID: 3050 RVA: 0x0002233C File Offset: 0x0002053C
		public static void Hide(this BaseUIView view, ViewTransitionType transitionType = ViewTransitionType.None, float delay = 0f)
		{
			view.Hide(transitionType, delay);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00022346 File Offset: 0x00020546
		public static void HideAndDestroy(this BaseUIView view, ViewTransitionType transitionType = ViewTransitionType.None, float delay = 0f)
		{
			view.HideAndDestroy(transitionType, delay);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00022350 File Offset: 0x00020550
		public static void HideWithExtendTransition(this BaseUIView view, ITransitionData extendData, bool isDestroy = false, float delay = 0f)
		{
			if (isDestroy)
			{
				view.HideAndDestroy(extendData, delay);
				return;
			}
			view.Hide(extendData, delay);
		}
	}
}
