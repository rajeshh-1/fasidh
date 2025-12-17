using System;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001BE RID: 446
	public class BroadcastLayerView : BaseLayerView
	{
		// Token: 0x06000B66 RID: 2918 RVA: 0x00020873 File Offset: 0x0001EA73
		public override BaseUIView Show(string viewName, ViewTransitionType transitionType, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose = false, UnityAction<IBaseUIView> onHidden = null)
		{
			BaseUIView result = base.Show(viewName, transitionType, initData, queueType, faderAlpha, tapFaderToClose, null);
			this.fader.SetActive(faderAlpha > 0f);
			this.fader.raycastTarget = false;
			return result;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000208A5 File Offset: 0x0001EAA5
		public override BaseUIView Show(string viewName, ITransitionData transitionData, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose = false)
		{
			BaseUIView result = base.Show(viewName, transitionData, initData, queueType, faderAlpha, tapFaderToClose);
			this.fader.SetActive(faderAlpha > 0f);
			this.fader.raycastTarget = false;
			return result;
		}
	}
}
