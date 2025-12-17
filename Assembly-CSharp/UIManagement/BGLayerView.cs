using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UIManagement
{
	// Token: 0x020001BD RID: 445
	public class BGLayerView : BaseLayerView
	{
		// Token: 0x06000B5D RID: 2909 RVA: 0x000205BE File Offset: 0x0001E7BE
		private void Awake()
		{
			this.canvas = base.gameObject.GetComponent<Canvas>();
			this.defaultBG.gameObject.SetActive(false);
			this.aspectRatioFitter = this.defaultBG.GetComponent<AspectRatioFitter>();
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000205F4 File Offset: 0x0001E7F4
		public override BaseUIView Show(string viewName, ViewTransitionType transitionType, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose = false, UnityAction<IBaseUIView> onHidden = null)
		{
			this.fader.SetAlpha(faderAlpha);
			if (!this.views.ContainsKey(viewName))
			{
				this.views.Add(viewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView;
			if (this.views[viewName].Count == 0)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.uiResources.GetPrefab(viewName), this.safeArea);
				baseUIView = gameObject.GetComponent<BaseUIView>();
				if (baseUIView == null)
				{
					baseUIView = gameObject.AddComponent<BaseUIView>();
				}
				this.views[viewName].Add(baseUIView);
			}
			else
			{
				baseUIView = this.views[viewName][0];
			}
			this.currentView = this.ProcceedNewView(baseUIView, viewName, transitionType, initData, queueType, faderAlpha, tapFaderToClose, onHidden);
			return this.currentView;
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000206B8 File Offset: 0x0001E8B8
		public BaseUIView ShowDefaultBG(string viewName)
		{
			this.fader.SetAlpha(0f);
			if (!this.views.ContainsKey(viewName))
			{
				this.views.Add(viewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView = this.defaultBG;
			if (this.views[viewName].Count == 0)
			{
				this.views[viewName].Add(baseUIView);
			}
			else
			{
				baseUIView = this.views[viewName][0];
			}
			this.currentView = this.ProcceedNewView(baseUIView, viewName, ViewTransitionType.Active, null, LayerQueueType.FreezeLayer, 0f, false, null);
			return this.currentView;
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00020754 File Offset: 0x0001E954
		public void ShowBackground(BGData bGData, LayerType requestor)
		{
			this.ReOrder(requestor);
			if (this.bgDatas.ContainsKey(bGData.BGName))
			{
				this.bgDatas.Remove(bGData.BGName);
			}
			this.bgDatas.Add(bGData.BGName, bGData);
			if (bGData.Type == BGType.Single)
			{
				this.ShowDefaultBG(bGData.BGName);
				return;
			}
			this.Show(bGData.BGName, ViewTransitionType.Active, bGData.BGViewData, LayerQueueType.FreezeLayer, 0f, false, null);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000207D1 File Offset: 0x0001E9D1
		public void HideBackground(BGData bGData)
		{
			this.ReOrder(LayerType.Panel);
			if (this.bgDatas.ContainsKey(bGData.BGName))
			{
				this.bgDatas.Remove(bGData.BGName);
				this.Hide(bGData.BGName, ViewTransitionType.Deactivate, 0f);
			}
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00020811 File Offset: 0x0001EA11
		public override void HideAll(bool isDestroy = false)
		{
			base.HideAll(isDestroy);
			this.bgDatas.Clear();
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00020825 File Offset: 0x0001EA25
		public override void ReCheckVision(bool recheckCurrentView = false)
		{
			base.gameObject.SetActive(this.bgDatas.Count > 0);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00020840 File Offset: 0x0001EA40
		private void ReOrder(LayerType requestor)
		{
			int sortingOrder = requestor * (LayerType)100 - LayerType.Panel;
			this.canvas.sortingOrder = sortingOrder;
		}

		// Token: 0x040006F6 RID: 1782
		[SerializeField]
		private BaseUIView defaultBG;

		// Token: 0x040006F7 RID: 1783
		private AspectRatioFitter aspectRatioFitter;

		// Token: 0x040006F8 RID: 1784
		private Dictionary<string, BGData> bgDatas = new Dictionary<string, BGData>();

		// Token: 0x040006F9 RID: 1785
		private Canvas canvas;
	}
}
