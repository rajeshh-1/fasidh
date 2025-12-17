using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001A7 RID: 423
	public class BaseLayerView : MonoBehaviour, ILayerView
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0001EE89 File Offset: 0x0001D089
		public string CurrentViewName
		{
			get
			{
				if (!(this.currentView != null))
				{
					return "";
				}
				return this.currentView.viewProperty.Name;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0001EEAF File Offset: 0x0001D0AF
		public BaseUIView CurrentView
		{
			get
			{
				return this.currentView;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0001EEB7 File Offset: 0x0001D0B7
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x0001EEBF File Offset: 0x0001D0BF
		public LayerType Type { get; protected set; }

		// Token: 0x06000ACB RID: 2763 RVA: 0x0001EEC8 File Offset: 0x0001D0C8
		public void Init(IUIResources uiResources, LayerType layerType, UnityAction<BaseLayerView, BaseUIView> onCreated = null, UnityAction<BaseLayerView, BaseUIView> onShown = null, UnityAction<BaseLayerView, BaseUIView> onHided = null, UnityAction<BaseLayerView, BaseUIView> onPriorityTakeover = null, UnityAction<BaseLayerView, bool> onBlockUI = null)
		{
			this.Type = layerType;
			this.uiResources = uiResources;
			this.onShown = onShown;
			this.onHided = onHided;
			this.onPriorityTakeover = onPriorityTakeover;
			this.onCreated = onCreated;
			this.onBlockUI = onBlockUI;
			if (this.safeArea == null)
			{
				this.safeArea = base.transform.Find("safeArea");
				if (this.safeArea == null)
				{
					this.safeArea = base.transform;
				}
			}
			if (this.fader == null)
			{
				this.fader = base.GetComponentInChildren<UIFader>();
				if (this.fader == null)
				{
					UIFader original = Resources.Load<UIFader>("UIFader");
					this.fader = UnityEngine.Object.Instantiate<UIFader>(original);
					this.fader.name = "UIFader";
				}
				this.fader.SetActive(false);
				this.fader.transform.SetParent(this.safeArea, false);
			}
			int sortingOrder = (int)(layerType * (LayerType)100);
			base.GetComponent<Canvas>().sortingOrder = sortingOrder;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0001EFCB File Offset: 0x0001D1CB
		public virtual void OnHided(BaseUIView view)
		{
			this.ForceCheckCurrentView();
			if (this.onHided != null)
			{
				this.onHided(this, view);
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
		private void ForceCheckCurrentView()
		{
			BaseUIView x = null;
			int num = -1;
			foreach (List<BaseUIView> list in this.views.Values)
			{
				foreach (BaseUIView baseUIView in list)
				{
					int siblingIndex = baseUIView.transform.GetSiblingIndex();
					if (baseUIView.Active && siblingIndex > num)
					{
						x = baseUIView;
						num = siblingIndex;
					}
				}
			}
			this.fader.SetActive(x != null);
			this.fader.transform.SetAsLastSibling();
			this.currentView = x;
			if (this.currentView != null)
			{
				this.currentView.transform.SetAsLastSibling();
				this.fader.SetAlpha(this.currentView.viewProperty.FaderAlpha);
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		public virtual void OnDestroyView(BaseUIView view)
		{
			this.views[view.viewProperty.Name].Remove(view);
			this.OnHided(view);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0001F11E File Offset: 0x0001D31E
		public virtual void OnShown(BaseUIView view)
		{
			if (this.onShown != null)
			{
				this.onShown(this, view);
			}
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0001F135 File Offset: 0x0001D335
		public void BlockUI(bool isBlock)
		{
			if (this.onBlockUI != null)
			{
				this.onBlockUI(this, isBlock);
			}
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0001F14C File Offset: 0x0001D34C
		public virtual BaseUIView Show(string viewName, ViewTransitionType transitionType, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose = false, UnityAction<IBaseUIView> onHidden = null)
		{
			this.fader.SetAlpha(faderAlpha);
			if (!this.views.ContainsKey(viewName))
			{
				this.views.Add(viewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView;
			if (this.views[viewName].Count == 0)
			{
				BaseUIView viewPrefab = this.uiResources.GetViewPrefab(viewName);
				if (viewPrefab == null)
				{
					Debug.LogError("Not found view: " + viewName);
				}
				baseUIView = UnityEngine.Object.Instantiate<BaseUIView>(viewPrefab, this.safeArea);
				this.views[viewName].Add(baseUIView);
			}
			else
			{
				baseUIView = this.views[viewName][0];
			}
			this.currentView = this.ProcceedNewView(baseUIView, viewName, transitionType, initData, queueType, faderAlpha, tapFaderToClose, onHidden);
			return this.currentView;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0001F210 File Offset: 0x0001D410
		public virtual BaseUIView Show(string viewName, ITransitionData transitionData, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose = false)
		{
			this.fader.SetAlpha(faderAlpha);
			if (!this.views.ContainsKey(viewName))
			{
				this.views.Add(viewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView;
			if (this.views[viewName].Count == 0)
			{
				baseUIView = UnityEngine.Object.Instantiate<BaseUIView>(this.uiResources.GetViewPrefab(viewName), this.safeArea);
				this.views[viewName].Add(baseUIView);
			}
			else
			{
				baseUIView = this.views[viewName][0];
			}
			this.currentView = this.ProcceedNewView(baseUIView, viewName, transitionData, initData, queueType, faderAlpha, tapFaderToClose);
			return this.currentView;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		protected virtual BaseUIView ProcceedNewView(BaseUIView view, string viewName, ViewTransitionType transitionType, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose, UnityAction<IBaseUIView> onHidden = null)
		{
			this.currentView = view;
			view.gameObject.SetActive(true);
			view.Init(this, viewName, initData, faderAlpha, onHidden);
			if (this.onCreated != null)
			{
				this.onCreated(this, view);
			}
			view = this.ProceedViewAfterCreated(view, queueType, tapFaderToClose);
			view.Show(transitionType);
			return view;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0001F314 File Offset: 0x0001D514
		protected virtual BaseUIView ProcceedNewView(BaseUIView view, string viewName, ITransitionData transitionData, object initData, LayerQueueType queueType, float faderAlpha, bool tapFaderToClose)
		{
			this.currentView = view;
			view.gameObject.SetActive(true);
			view.Init(this, viewName, initData, faderAlpha, transitionData);
			if (this.onCreated != null)
			{
				this.onCreated(this, view);
			}
			view = this.ProceedViewAfterCreated(view, queueType, tapFaderToClose);
			view.Show(transitionData);
			return view;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0001F36B File Offset: 0x0001D56B
		private BaseUIView ProceedViewAfterCreated(BaseUIView view, LayerQueueType queueType, bool tapFaderToClose)
		{
			this.ProceedQueue(queueType);
			this.fader.SetActive(true);
			this.fader.transform.SetAsLastSibling();
			view.transform.SetAsLastSibling();
			this.ProcceedFaderButton(tapFaderToClose);
			return view;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0001F3A4 File Offset: 0x0001D5A4
		private void ProceedQueue(LayerQueueType queueType)
		{
			switch (queueType)
			{
			case LayerQueueType.HidePrevious:
			{
				BaseUIView lastedView = this.GetLastedView();
				if (lastedView != null)
				{
					lastedView.Hide();
					return;
				}
				return;
			}
			case LayerQueueType.HideAll:
				using (Dictionary<string, List<BaseUIView>>.ValueCollection.Enumerator enumerator = this.views.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						List<BaseUIView> list = enumerator.Current;
						foreach (BaseUIView baseUIView in list)
						{
							if (!baseUIView.Equals(this.currentView))
							{
								baseUIView.Hide();
							}
						}
					}
					return;
				}
				break;
			case LayerQueueType.FreezeLayer:
				break;
			case LayerQueueType.FreezeAllOthers:
				if (this.onPriorityTakeover != null)
				{
					this.onPriorityTakeover(null, this.currentView);
					return;
				}
				return;
			default:
				return;
			}
			if (this.onPriorityTakeover != null)
			{
				this.onPriorityTakeover(this, this.currentView);
				return;
			}
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
		public virtual BaseUIView GetLastedView()
		{
			int num = -1;
			BaseUIView result = null;
			foreach (List<BaseUIView> list in this.views.Values)
			{
				foreach (BaseUIView baseUIView in list)
				{
					if (baseUIView.Active && !baseUIView.Equals(this.currentView))
					{
						int siblingIndex = baseUIView.transform.GetSiblingIndex();
						if (siblingIndex > num)
						{
							result = baseUIView;
							num = siblingIndex;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0001F564 File Offset: 0x0001D764
		public virtual void HideAll(bool isDestroy = false)
		{
			foreach (List<BaseUIView> list in this.views.Values)
			{
				foreach (BaseUIView baseUIView in list)
				{
					if (baseUIView.Active)
					{
						baseUIView.Hide(ViewTransitionType.Deactivate, 0f);
					}
					else
					{
						this.OnHided(baseUIView);
					}
					if (isDestroy)
					{
						UnityEngine.Object.Destroy(baseUIView.gameObject);
					}
				}
			}
			this.fader.SetActive(false);
			this.currentView = null;
			this.views.Clear();
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0001F634 File Offset: 0x0001D834
		public virtual void Hide(string viewName, ViewTransitionType transitionType, float delay)
		{
			if (this.views.ContainsKey(viewName))
			{
				List<BaseUIView> list = this.views[viewName];
				int num = -1;
				BaseUIView baseUIView = null;
				foreach (BaseUIView baseUIView2 in list)
				{
					int siblingIndex = baseUIView2.transform.GetSiblingIndex();
					if (num < siblingIndex)
					{
						num = siblingIndex;
						baseUIView = baseUIView2;
					}
				}
				if (baseUIView != null)
				{
					baseUIView.Hide(transitionType, delay);
				}
			}
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0001F6C0 File Offset: 0x0001D8C0
		public virtual void ReCheckVision(bool recheckCurrentView = false)
		{
			if (recheckCurrentView)
			{
				this.ForceCheckCurrentView();
			}
			base.gameObject.SetActive(this.views.Count > 0 && this.currentView != null);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0001F6F3 File Offset: 0x0001D8F3
		private void ProcceedFaderButton(bool tapToClose)
		{
			this.fader.ProcceedFaderButton(tapToClose, new UnityAction(this.OnTapFader));
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0001F70D File Offset: 0x0001D90D
		private void OnTapFader()
		{
			if (this.currentView == null)
			{
				return;
			}
			this.currentView.Hide(ViewTransitionType.None, 0f);
			this.currentView = null;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0001F738 File Offset: 0x0001D938
		private List<BaseUIView> GetActiveViews()
		{
			List<BaseUIView> list = new List<BaseUIView>();
			foreach (List<BaseUIView> list2 in this.views.Values)
			{
				foreach (BaseUIView baseUIView in list2)
				{
					if (baseUIView.Active)
					{
						list.Add(baseUIView);
					}
				}
			}
			return list;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		public List<BaseUIView> FreezeLayer(BaseUIView exceptView)
		{
			this.fader.SetActive(false);
			List<BaseUIView> list = new List<BaseUIView>();
			foreach (List<BaseUIView> list2 in this.views.Values)
			{
				foreach (BaseUIView baseUIView in list2)
				{
					if (baseUIView.Active && !baseUIView.Equals(exceptView))
					{
						baseUIView.DoFreezing(true);
						list.Add(baseUIView);
					}
				}
			}
			return list;
		}

		// Token: 0x040006A5 RID: 1701
		protected Dictionary<string, List<BaseUIView>> views = new Dictionary<string, List<BaseUIView>>();

		// Token: 0x040006A6 RID: 1702
		protected UnityAction<BaseLayerView, BaseUIView> onCreated;

		// Token: 0x040006A7 RID: 1703
		protected UnityAction<BaseLayerView, BaseUIView> onHided;

		// Token: 0x040006A8 RID: 1704
		protected UnityAction<BaseLayerView, BaseUIView> onShown;

		// Token: 0x040006A9 RID: 1705
		protected UnityAction<BaseLayerView, BaseUIView> onPriorityTakeover;

		// Token: 0x040006AA RID: 1706
		protected UnityAction<BaseLayerView, bool> onBlockUI;

		// Token: 0x040006AB RID: 1707
		protected IUIResources uiResources;

		// Token: 0x040006AC RID: 1708
		protected BaseViewTransition transition;

		// Token: 0x040006AD RID: 1709
		protected BaseUIView currentView;

		// Token: 0x040006AE RID: 1710
		protected Transform safeArea;

		// Token: 0x040006AF RID: 1711
		protected UIFader fader;
	}
}
