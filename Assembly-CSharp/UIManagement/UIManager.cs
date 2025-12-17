using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AxieCore.Singleton;
using UIManagement.Helper;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001D7 RID: 471
	[UnitySingleton(UnitySingletonAttribute.Type.LoadedFromResources, true, "UIManager", false, new string[]
	{

	})]
	public class UIManager : UnitySingleton<UIManager>
	{
		// Token: 0x06000BBA RID: 3002 RVA: 0x00021240 File Offset: 0x0001F440
		protected override void InitManager()
		{
			base.InitManager();
			UnitySingleton<UIManager>.instance.name = "UIManager";
			UnitySingleton<UIManager>.instance.transitionContainer = new GameObject("Transition");
			UnitySingleton<UIManager>.instance.transitionContainer.transform.SetParent(UnitySingleton<UIManager>.instance.transform, false);
			UnitySingleton<UIManager>.instance.transitionContainer.transform.SetAsLastSibling();
			UnitySingleton<UIManager>.instance.blockUI = UnitySingleton<UIManager>.instance.transform.Find("blockUI").gameObject;
			UnitySingleton<UIManager>.instance.blockUI.gameObject.SetActive(false);
			this.UpdateCanvasCameras();
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000212E8 File Offset: 0x0001F4E8
		public void UpdateCanvasCameras()
		{
			Camera camera = Camera.main ?? UnityEngine.Object.FindObjectOfType<Camera>();
			Dictionary<string, Camera> dictionary = new Dictionary<string, Camera>();
			foreach (Camera camera2 in Camera.allCameras)
			{
				CameraId component = camera2.GetComponent<CameraId>();
				if (component != null)
				{
					dictionary[component.id] = camera2;
				}
			}
			foreach (LayerViewGroup layerViewGroup in UnitySingleton<UIManager>.instance.layers)
			{
				Canvas component2 = layerViewGroup.Layer.GetComponent<Canvas>();
				Camera camera3;
				dictionary.TryGetValue(layerViewGroup.cameraId, out camera3);
				component2.worldCamera = (camera3 ?? camera);
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00021390 File Offset: 0x0001F590
		private Dictionary<LayerType, BaseLayerView> layerAsDict
		{
			get
			{
				if (this._layerAsDict == null)
				{
					this._layerAsDict = new Dictionary<LayerType, BaseLayerView>();
					foreach (LayerViewGroup layerViewGroup in this.layers)
					{
						if (!this._layerAsDict.ContainsKey(layerViewGroup.Type))
						{
							this._layerAsDict.Add(layerViewGroup.Type, layerViewGroup.Layer);
							layerViewGroup.Layer.gameObject.SetActive(false);
						}
					}
				}
				return this._layerAsDict;
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0002140C File Offset: 0x0001F60C
		public void Init(IUIResources uiResources)
		{
			this.transitionComponentType = uiResources.GetTransitionComponentType();
			this.uiResources = uiResources;
			foreach (KeyValuePair<LayerType, BaseLayerView> keyValuePair in this.layerAsDict)
			{
				keyValuePair.Value.Init(uiResources, keyValuePair.Key, new UnityAction<BaseLayerView, BaseUIView>(this.OnViewCreated), new UnityAction<BaseLayerView, BaseUIView>(this.OnViewShown), new UnityAction<BaseLayerView, BaseUIView>(this.OnViewHided), new UnityAction<BaseLayerView, BaseUIView>(this.OnPriorityTookover), new UnityAction<BaseLayerView, bool>(this.OnBlockUI));
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000214BC File Offset: 0x0001F6BC
		private ValueTuple<BGData, LayerType, ViewTransitionType, LayerQueueType, float> DefaultParameters(string viewName, BGData bgData, LayerType layerType, ViewTransitionType transitionType, LayerQueueType queueType, float faderAlpha)
		{
			UIManager.<>c__DisplayClass16_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.viewName = viewName;
			CS$<>8__locals1.baseUIView = null;
			if (bgData == null)
			{
				bgData = this.<DefaultParameters>g__getBaseUIView|16_0(ref CS$<>8__locals1).defaultBgData;
			}
			if (layerType == LayerType.None)
			{
				layerType = this.<DefaultParameters>g__getBaseUIView|16_0(ref CS$<>8__locals1).defaultLayerType;
			}
			if (transitionType == ViewTransitionType.None)
			{
				transitionType = this.<DefaultParameters>g__getBaseUIView|16_0(ref CS$<>8__locals1).defaultTransitionType;
			}
			if (queueType == LayerQueueType.None)
			{
				queueType = this.<DefaultParameters>g__getBaseUIView|16_0(ref CS$<>8__locals1).defaultQueueType;
			}
			if (faderAlpha < 0f)
			{
				faderAlpha = this.<DefaultParameters>g__getBaseUIView|16_0(ref CS$<>8__locals1).defaultFaderAlpha;
			}
			return new ValueTuple<BGData, LayerType, ViewTransitionType, LayerQueueType, float>(bgData, layerType, transitionType, queueType, faderAlpha);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00021554 File Offset: 0x0001F754
		public void Show(string viewName, LayerType layerType = LayerType.Popup, ViewTransitionType transitionType = ViewTransitionType.Active, UnityAction<BaseUIView> onShownCompleted = null, object initData = null, LayerQueueType queueType = LayerQueueType.Normal, string BGName = "", float faderAlpha = 0.8f, bool tapFaderToClose = false, UnityAction<IBaseUIView> onHidden = null)
		{
			if (!this.layerAsDict.ContainsKey(layerType))
			{
				return;
			}
			if (!string.IsNullOrEmpty(BGName) && !this.backgroundList.ContainsKey(viewName))
			{
				faderAlpha = 0f;
				this.backgroundList.Add(viewName, new BGData
				{
					BGName = BGName,
					Type = BGType.Single
				});
			}
			BaseUIView arg = this.layerAsDict[layerType].Show(viewName, transitionType, initData, queueType, faderAlpha, tapFaderToClose, onHidden);
			if (onShownCompleted != null)
			{
				onShownCompleted(arg);
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000215D8 File Offset: 0x0001F7D8
		public void Show(string viewName, BGData backgroundData, LayerType layerType = LayerType.Popup, ViewTransitionType transitionType = ViewTransitionType.Active, UnityAction<BaseUIView> onShownCompleted = null, object initData = null, LayerQueueType queueType = LayerQueueType.Normal, float faderAlpha = 0.5f, bool tapFaderToClose = false)
		{
			ValueTuple<BGData, LayerType, ViewTransitionType, LayerQueueType, float> valueTuple = this.DefaultParameters(viewName, backgroundData, layerType, transitionType, queueType, faderAlpha);
			backgroundData = valueTuple.Item1;
			layerType = valueTuple.Item2;
			transitionType = valueTuple.Item3;
			queueType = valueTuple.Item4;
			faderAlpha = valueTuple.Item5;
			if (!this.layerAsDict.ContainsKey(layerType))
			{
				return;
			}
			if (backgroundData != null && !this.backgroundList.ContainsKey(viewName))
			{
				faderAlpha = 0f;
				this.backgroundList.Add(viewName, backgroundData);
			}
			BaseUIView arg = this.layerAsDict[layerType].Show(viewName, transitionType, initData, queueType, faderAlpha, tapFaderToClose, null);
			if (onShownCompleted != null)
			{
				onShownCompleted(arg);
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0002167C File Offset: 0x0001F87C
		public void ShowPanel(string viewName, object initData = null, UnityAction<IBaseUIView> onHidden = null, UnityAction<BaseUIView> onShown = null)
		{
			this.Show(viewName, LayerType.Panel, ViewTransitionType.Active, onShown, initData, LayerQueueType.FreezeAllOthers, "", 0f, false, onHidden);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000216A8 File Offset: 0x0001F8A8
		public void ShowExtend(string viewName, ITransitionData transitionData, LayerType layerType = LayerType.Popup, UnityAction<BaseUIView> onShownCompleted = null, object initData = null, LayerQueueType queueType = LayerQueueType.Normal, string BGName = "", float faderAlpha = 0.5f, bool tapFaderToClose = false)
		{
			if (!this.layerAsDict.ContainsKey(layerType))
			{
				return;
			}
			if (!string.IsNullOrEmpty(BGName) && !this.backgroundList.ContainsKey(viewName))
			{
				faderAlpha = 0f;
				this.backgroundList.Add(viewName, new BGData
				{
					BGName = BGName,
					Type = BGType.Single
				});
			}
			BaseUIView arg = this.layerAsDict[layerType].Show(viewName, transitionData, initData, queueType, faderAlpha, tapFaderToClose);
			if (onShownCompleted != null)
			{
				onShownCompleted(arg);
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0002172C File Offset: 0x0001F92C
		public void ShowExtend(string viewName, ITransitionData transitionData, BGData backgroundData, LayerType layerType = LayerType.Popup, UnityAction<BaseUIView> onShownCompleted = null, object initData = null, LayerQueueType queueType = LayerQueueType.Normal, float faderAlpha = 0.5f, bool tapFaderToClose = false)
		{
			if (!this.layerAsDict.ContainsKey(layerType))
			{
				return;
			}
			if (backgroundData != null && !this.backgroundList.ContainsKey(viewName))
			{
				faderAlpha = 0f;
				this.backgroundList.Add(viewName, backgroundData);
			}
			BaseUIView arg = this.layerAsDict[layerType].Show(viewName, transitionData, initData, queueType, faderAlpha, tapFaderToClose);
			if (onShownCompleted != null)
			{
				onShownCompleted(arg);
			}
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00021797 File Offset: 0x0001F997
		public void Hide(string viewName, LayerType layerType, ViewTransitionType transitionType = ViewTransitionType.None, float delay = 0f)
		{
			this.layerAsDict[layerType].Hide(viewName, transitionType, delay);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000217B0 File Offset: 0x0001F9B0
		private void OnViewCreated(BaseLayerView layer, BaseUIView view)
		{
			BaseViewTransition baseViewTransition;
			if (!this.transitions.ContainsKey(view))
			{
				baseViewTransition = (this.transitionContainer.AddComponent(this.transitionComponentType) as BaseViewTransition);
				if (baseViewTransition == null)
				{
					UnityEngine.Object.Destroy(baseViewTransition);
					this.transitionComponentType = typeof(BaseViewTransition);
					baseViewTransition = this.transitionContainer.AddComponent<BaseViewTransition>();
				}
				this.transitions.Add(view, baseViewTransition);
			}
			else
			{
				baseViewTransition = this.transitions[view];
			}
			view.UpdateTransition(baseViewTransition);
			layer.ReCheckVision(false);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00021839 File Offset: 0x0001FA39
		private void OnViewShown(BaseLayerView layer, BaseUIView view)
		{
			this.CheckBackground(view);
			if (UIManager.onUIChanged != null)
			{
				UIManager.onUIChanged.Invoke(layer, view);
			}
			UIVisibleChangeEvent uivisibleChangeEvent = UIManager.onUIVisibleChanged;
			if (uivisibleChangeEvent == null)
			{
				return;
			}
			uivisibleChangeEvent.Invoke(layer, view, UIMotion.Shown);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00021868 File Offset: 0x0001FA68
		private void CheckBackground(BaseUIView view)
		{
			if (this.backgroundList.ContainsKey(view.viewProperty.Name))
			{
				BGData bGData = this.backgroundList[view.viewProperty.Name];
				BGLayerView bglayerView = this.layerAsDict[LayerType.Background] as BGLayerView;
				bglayerView.ShowBackground(bGData, view.viewProperty.Layer);
				bglayerView.gameObject.SetActive(this.backgroundList.Count > 0);
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000218E0 File Offset: 0x0001FAE0
		private void OnViewHided(BaseLayerView layer, BaseUIView view)
		{
			if (this.backgroundList.ContainsKey(view.viewProperty.Name))
			{
				BGData bGData = this.backgroundList[view.viewProperty.Name];
				this.backgroundList.Remove(view.viewProperty.Name);
				BGLayerView bglayerView = this.layerAsDict[LayerType.Background] as BGLayerView;
				bglayerView.HideBackground(bGData);
				bglayerView.gameObject.SetActive(this.backgroundList.Count > 0);
			}
			this.CheckLayerFreezeAndVision(layer, view);
			base.StartCoroutine(this.CheckCameraVision());
			if (this.transitions.ContainsKey(view))
			{
				UnityEngine.Object.Destroy(this.transitions[view]);
				this.transitions.Remove(view);
			}
			if (UIManager.onUIChanged != null)
			{
				UIManager.onUIChanged.Invoke(layer, view);
			}
			UIVisibleChangeEvent uivisibleChangeEvent = UIManager.onUIVisibleChanged;
			if (uivisibleChangeEvent == null)
			{
				return;
			}
			uivisibleChangeEvent.Invoke(layer, view, UIMotion.Hidden);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000219CC File Offset: 0x0001FBCC
		private void CheckLayerFreezeAndVision(BaseLayerView layer, BaseUIView view)
		{
			if (this.freezingViews.ContainsKey(view.viewProperty.Name))
			{
				foreach (BaseUIView baseUIView in this.freezingViews[view.viewProperty.Name])
				{
					baseUIView.DoFreezing(false);
					this.CheckBackground(baseUIView);
				}
				this.freezingViews.Remove(view.viewProperty.Name);
				using (Dictionary<LayerType, BaseLayerView>.ValueCollection.Enumerator enumerator2 = this.layerAsDict.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						BaseLayerView baseLayerView = enumerator2.Current;
						baseLayerView.ReCheckVision(true);
					}
					goto IL_BF;
				}
			}
			layer.ReCheckVision(false);
			IL_BF:
			if (layer.Type == LayerType.Panel || layer.Type == LayerType.Popup)
			{
				this.CheckFreezingBG();
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00021ACC File Offset: 0x0001FCCC
		private void CheckFreezingBG()
		{
			if (this.backgroundList.Count == 0)
			{
				return;
			}
			BGLayerView bglayerView = this.layerAsDict[LayerType.Background] as BGLayerView;
			string currentViewName = this.layerAsDict[LayerType.Popup].CurrentViewName;
			if (!string.IsNullOrEmpty(currentViewName) && this.backgroundList.ContainsKey(currentViewName))
			{
				bglayerView.ShowBackground(this.backgroundList[currentViewName], LayerType.Popup);
				return;
			}
			string currentViewName2 = this.layerAsDict[LayerType.Panel].CurrentViewName;
			if (this.backgroundList.ContainsKey(currentViewName2))
			{
				bglayerView.ShowBackground(this.backgroundList[currentViewName2], LayerType.Panel);
			}
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00021B68 File Offset: 0x0001FD68
		private void OnPriorityTookover(BaseLayerView layer, BaseUIView view)
		{
			if (!this.freezingViews.ContainsKey(view.viewProperty.Name))
			{
				this.freezingViews.Add(view.viewProperty.Name, new List<BaseUIView>());
				if (layer != null)
				{
					List<BaseUIView> collection = layer.FreezeLayer(view);
					this.freezingViews[view.viewProperty.Name].AddRange(collection);
					return;
				}
				bool flag = false;
				foreach (KeyValuePair<LayerType, BaseLayerView> keyValuePair in this.layerAsDict)
				{
					if (keyValuePair.Key != LayerType.Loading && keyValuePair.Key != LayerType.Broadcast && keyValuePair.Key != LayerType.Sytem)
					{
						if (keyValuePair.Key == LayerType.Background && this.backgroundList.ContainsKey(view.viewProperty.Name))
						{
							flag = true;
						}
						else
						{
							keyValuePair.Value.Equals(layer);
							List<BaseUIView> collection2 = keyValuePair.Value.FreezeLayer(view);
							this.freezingViews[view.viewProperty.Name].AddRange(collection2);
						}
					}
				}
				if (!flag)
				{
					this.layerAsDict[LayerType.Background].gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00021CB8 File Offset: 0x0001FEB8
		private void OnBlockUI(BaseLayerView layer, bool isBlock)
		{
			if (!isBlock)
			{
				this.blockUI.gameObject.SetActive(false);
				return;
			}
			if (!layer.gameObject.activeSelf)
			{
				return;
			}
			this.blockUI.gameObject.SetActive(true);
			this.blockUI.transform.SetParent(layer.transform, true);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00021D10 File Offset: 0x0001FF10
		private IEnumerator CheckCameraVision()
		{
			yield return new WaitForSeconds(Time.unscaledDeltaTime);
			bool flag = false;
			using (Dictionary<LayerType, BaseLayerView>.ValueCollection.Enumerator enumerator = this.layerAsDict.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.gameObject.activeSelf)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				this.blockUI.gameObject.SetActive(false);
			}
			yield break;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00021D1F File Offset: 0x0001FF1F
		public void HideAll(LayerType layer, bool isDestroy = false)
		{
			this.layerAsDict[layer].HideAll(isDestroy);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00021D34 File Offset: 0x0001FF34
		public void HideAll(bool isDestroy = false)
		{
			foreach (BaseLayerView baseLayerView in this.layerAsDict.Values)
			{
				baseLayerView.HideAll(isDestroy);
			}
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00021D8C File Offset: 0x0001FF8C
		public void HideAllButSystem(bool isDestroy = false)
		{
			foreach (KeyValuePair<LayerType, BaseLayerView> keyValuePair in this.layerAsDict)
			{
				if (keyValuePair.Key == LayerType.Sytem)
				{
					break;
				}
				keyValuePair.Value.HideAll(isDestroy);
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00021DF4 File Offset: 0x0001FFF4
		public string GetTopViewName(LayerType layer)
		{
			if (this.layerAsDict.ContainsKey(layer))
			{
				return this.layerAsDict[layer].CurrentViewName;
			}
			return "";
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00021E1B File Offset: 0x0002001B
		public BaseUIView GetTopView(LayerType layer)
		{
			if (this.layerAsDict.ContainsKey(layer))
			{
				return this.layerAsDict[layer].CurrentView;
			}
			return null;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00021E40 File Offset: 0x00020040
		public BaseUIView GetCurrentView()
		{
			KeyValuePair<LayerType, BaseLayerView> keyValuePair = this.layerAsDict.LastOrDefault((KeyValuePair<LayerType, BaseLayerView> r) => r.Key != LayerType.Loading && r.Value.CurrentView != null && r.Value.CurrentView.Active);
			if (!(keyValuePair.Value == null))
			{
				return keyValuePair.Value.CurrentView;
			}
			return null;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00021E98 File Offset: 0x00020098
		public BaseUIView ShowMessagePopup(string title, string message, string confirmText, bool closable = false, UnityAction onCallback = null, bool stackPopup = true)
		{
			SystemLayerView systemLayerView = (SystemLayerView)this.layerAsDict[LayerType.Sytem];
			BaseUIView baseUIView;
			if (stackPopup)
			{
				baseUIView = systemLayerView.ShowStack(this.uiResources.GetMessagePopupName(), ViewTransitionType.Active, null, 0.5f, false);
			}
			else
			{
				baseUIView = systemLayerView.Show(this.uiResources.GetMessagePopupName(), ViewTransitionType.Active, null, LayerQueueType.HideAll, 0.5f, false, null);
			}
			SystemMessagePopup component = baseUIView.GetComponent<SystemMessagePopup>();
			if (component != null)
			{
				component.Show(title, message, closable, confirmText, onCallback);
			}
			return baseUIView;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00021F14 File Offset: 0x00020114
		public BaseUIView ShowMessagePopup(string title, string message, bool closable = true, UnityAction onCallback = null, bool stackPopup = true)
		{
			SystemLayerView systemLayerView = (SystemLayerView)this.layerAsDict[LayerType.Sytem];
			BaseUIView baseUIView;
			if (stackPopup)
			{
				baseUIView = systemLayerView.ShowStack(this.uiResources.GetMessagePopupName(), ViewTransitionType.Active, null, 0.5f, false);
			}
			else
			{
				baseUIView = systemLayerView.Show(this.uiResources.GetMessagePopupName(), ViewTransitionType.Active, null, LayerQueueType.HideAll, 0.5f, false, null);
			}
			SystemMessagePopup component = baseUIView.GetComponent<SystemMessagePopup>();
			if (component != null)
			{
				component.Show(title, message, closable, onCallback);
			}
			return baseUIView;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00021F8C File Offset: 0x0002018C
		public BaseUIView ShowBigMessagePopup(string title, string message, bool showButtonOk = true, UnityAction onCallback = null, bool stackPopup = true)
		{
			SystemLayerView systemLayerView = (SystemLayerView)this.layerAsDict[LayerType.Sytem];
			BaseUIView baseUIView;
			if (stackPopup)
			{
				baseUIView = systemLayerView.ShowStack(this.uiResources.GetBigMessagePopupName(), ViewTransitionType.Active, null, 0.5f, false);
			}
			else
			{
				baseUIView = systemLayerView.Show(this.uiResources.GetBigMessagePopupName(), ViewTransitionType.Active, null, LayerQueueType.HideAll, 0.5f, false, null);
			}
			SystemMessagePopup component = baseUIView.GetComponent<SystemMessagePopup>();
			if (component != null)
			{
				component.ShowNotice(title, message, showButtonOk, onCallback);
			}
			return baseUIView;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00022003 File Offset: 0x00020203
		public BaseUIView ShowConfirmPopup(string title, string message, bool closable, UnityAction<bool> onCallback = null, bool stackPopup = true)
		{
			return this.ShowConfirmPopup(title, message, closable, I2L.ok, I2L.cancel, onCallback, stackPopup);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0002201C File Offset: 0x0002021C
		public BaseUIView ShowConfirmPopup(string title, string message, bool closable, string confirmText, UnityAction<bool> onCallback = null, bool stackPopup = true)
		{
			return this.ShowConfirmPopup(title, message, closable, confirmText, I2L.cancel, onCallback, stackPopup);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x00022034 File Offset: 0x00020234
		public BaseUIView ShowConfirmPopup(string title, string message, bool closable, string confirmText, string cancelText, UnityAction<bool> onCallback = null, bool stackPopup = true)
		{
			SystemLayerView systemLayerView = (SystemLayerView)this.layerAsDict[LayerType.Sytem];
			BaseUIView baseUIView;
			if (stackPopup)
			{
				baseUIView = systemLayerView.ShowStack(this.uiResources.GetConfirmPopupName(), ViewTransitionType.Active, null, 0.5f, false);
			}
			else
			{
				baseUIView = systemLayerView.Show(this.uiResources.GetConfirmPopupName(), ViewTransitionType.Active, null, LayerQueueType.HideAll, 0.5f, false, null);
			}
			SystemConfirmPopup component = baseUIView.GetComponent<SystemConfirmPopup>();
			if (component != null)
			{
				component.Show(title, message, closable, confirmText, cancelText, onCallback);
			}
			return baseUIView;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x000220AF File Offset: 0x000202AF
		public BaseUIView ShowLoading(string theTag = "", float timeOutDuration = -1f, UnityAction<BaseUIView> onCompleteAction = null)
		{
			Debug.Log("[UIManager] Show loading: " + theTag);
			return ((LoadingLayerView)this.layerAsDict[LayerType.Loading]).Show(theTag, timeOutDuration, onCompleteAction);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000220DA File Offset: 0x000202DA
		public void HideLoading(string theTag = "")
		{
			Debug.Log("[UIManager] Hide loading: " + theTag);
			((LoadingLayerView)this.layerAsDict[LayerType.Loading]).Hide(theTag);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00022104 File Offset: 0x00020304
		public BaseUIView ShowBroadcast(string message, float duration = 3f, int loopTime = 1)
		{
			BaseUIView baseUIView = this.layerAsDict[LayerType.Broadcast].Show(this.uiResources.GetBroadcastViewName(), ViewTransitionType.FadeIn, null, LayerQueueType.Normal, 0f, false, null);
			SystemBroadcast component = baseUIView.GetComponent<SystemBroadcast>();
			if (component != null)
			{
				component.ShowBroadcast(message, duration, loopTime);
			}
			return baseUIView;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00022150 File Offset: 0x00020350
		public BaseUIView ShowBroadcast(BroadCastItemData data, int loopTime = 1)
		{
			BaseUIView baseUIView = this.layerAsDict[LayerType.Broadcast].Show(this.uiResources.GetBroadcastViewName(), ViewTransitionType.FadeIn, null, LayerQueueType.Normal, 0f, false, null);
			SystemBroadcast component = baseUIView.GetComponent<SystemBroadcast>();
			if (component != null)
			{
				component.ShowBroadcast(data, loopTime);
			}
			return baseUIView;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x000221DC File Offset: 0x000203DC
		[CompilerGenerated]
		private BaseUIView <DefaultParameters>g__getBaseUIView|16_0(ref UIManager.<>c__DisplayClass16_0 A_1)
		{
			if (A_1.baseUIView != null)
			{
				return A_1.baseUIView;
			}
			BaseUIView viewPrefab = this.uiResources.GetViewPrefab(A_1.viewName);
			if (viewPrefab != null)
			{
				A_1.baseUIView = viewPrefab.GetComponent<BaseUIView>();
			}
			return A_1.baseUIView;
		}

		// Token: 0x04000724 RID: 1828
		private GameObject transitionContainer;

		// Token: 0x04000725 RID: 1829
		private Type transitionComponentType;

		// Token: 0x04000726 RID: 1830
		private GameObject blockUI;

		// Token: 0x04000727 RID: 1831
		public static UIVisibleChangeEvent onUIVisibleChanged = new UIVisibleChangeEvent();

		// Token: 0x04000728 RID: 1832
		public static UIChangeEvent onUIChanged = new UIChangeEvent();

		// Token: 0x04000729 RID: 1833
		public LayerViewGroup[] layers;

		// Token: 0x0400072A RID: 1834
		private Dictionary<LayerType, BaseLayerView> _layerAsDict;

		// Token: 0x0400072B RID: 1835
		private Dictionary<string, BGData> backgroundList = new Dictionary<string, BGData>();

		// Token: 0x0400072C RID: 1836
		private Dictionary<BaseUIView, BaseViewTransition> transitions = new Dictionary<BaseUIView, BaseViewTransition>();

		// Token: 0x0400072D RID: 1837
		private Dictionary<string, List<BaseUIView>> freezingViews = new Dictionary<string, List<BaseUIView>>();

		// Token: 0x0400072E RID: 1838
		private IUIResources uiResources;
	}
}
