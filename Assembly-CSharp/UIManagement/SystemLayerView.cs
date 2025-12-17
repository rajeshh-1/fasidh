using System;
using System.Collections.Generic;
using UnityEngine;

namespace UIManagement
{
	// Token: 0x020001CF RID: 463
	public class SystemLayerView : BaseLayerView
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00020EF0 File Offset: 0x0001F0F0
		public BaseUIView ShowStack(string viewName, ViewTransitionType transitionType, object initData, float faderAlpha, bool tapFaderToClose = false)
		{
			this.fader.SetAlpha(faderAlpha);
			if (!this.views.ContainsKey(viewName))
			{
				this.views.Add(viewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView = this.views[viewName].Find((BaseUIView x) => !x.Active);
			if (baseUIView == null)
			{
				BaseUIView baseUIView2 = this.uiResources.GetViewPrefab(viewName);
				if (baseUIView2 == null)
				{
					baseUIView2 = Resources.Load<BaseUIView>(viewName);
				}
				baseUIView = UnityEngine.Object.Instantiate<BaseUIView>(baseUIView2, this.safeArea);
				this.views[viewName].Add(baseUIView);
			}
			this.currentView = this.ProcceedNewView(baseUIView, viewName, transitionType, initData, LayerQueueType.Normal, faderAlpha, tapFaderToClose, null);
			return this.currentView;
		}
	}
}
