using System;
using System.Collections;
using System.Collections.Generic;
using UIManagement.Helper;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001C9 RID: 457
	public class LoadingLayerView : BaseLayerView
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x000209E0 File Offset: 0x0001EBE0
		public BaseUIView Show(string refTag, float timeOutDuration, UnityAction<BaseUIView> onCompleteAction)
		{
			string refTag2 = refTag;
			if (string.IsNullOrEmpty(refTag))
			{
				refTag2 = "STR_LOADING_INFINITY";
			}
			string loadingViewName = this.uiResources.GetLoadingViewName();
			if (!this.views.ContainsKey(loadingViewName))
			{
				this.views.Add(loadingViewName, new List<BaseUIView>());
			}
			BaseUIView baseUIView = this.views[loadingViewName].Find((BaseUIView x) => !x.Active);
			if (baseUIView == null)
			{
				BaseUIView baseUIView2 = this.uiResources.GetViewPrefab(loadingViewName);
				if (baseUIView2 == null)
				{
					baseUIView2 = Resources.Load<BaseUIView>("SystemLoadingCircle");
				}
				baseUIView = UnityEngine.Object.Instantiate<BaseUIView>(baseUIView2, this.safeArea);
				this.views[loadingViewName].Add(baseUIView);
			}
			LoadingLayerView.LoadingViewStackData item = new LoadingLayerView.LoadingViewStackData(refTag2, baseUIView, this.priority);
			this.viewByTags.Add(item);
			this.AddView(baseUIView);
			this.viewByTags.Sort((LoadingLayerView.LoadingViewStackData a, LoadingLayerView.LoadingViewStackData b) => a.Priority.CompareTo(b.Priority));
			SystemLoadingView component = baseUIView.GetComponent<SystemLoadingView>();
			if (component != null)
			{
				component.Init(timeOutDuration, onCompleteAction);
			}
			this.lastedTag = refTag2;
			this.priority++;
			this.currentView = this.ProcceedNewView(baseUIView, this.uiResources.GetLoadingViewName(), ViewTransitionType.Active, null, LayerQueueType.FreezeLayer, 0.01f, false, null);
			return this.currentView;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00020B4C File Offset: 0x0001ED4C
		public void Hide(string refTag)
		{
			string finalTag = refTag;
			if (string.IsNullOrEmpty(refTag))
			{
				finalTag = "STR_LOADING_INFINITY";
			}
			LoadingLayerView.LoadingViewStackData loadingViewStackData = this.viewByTags.FindLast((LoadingLayerView.LoadingViewStackData x) => x.RefTag == finalTag);
			if (loadingViewStackData != null)
			{
				base.StartCoroutine(this.DelayHide(loadingViewStackData));
				this.viewByTags.Remove(loadingViewStackData);
			}
			this.CheckNextStack();
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00020BB5 File Offset: 0x0001EDB5
		private IEnumerator DelayHide(LoadingLayerView.LoadingViewStackData stackData)
		{
			yield return new WaitForSeconds(0.1f);
			stackData.View.HideAndDestroy(ViewTransitionType.FadeOut, 0f);
			this.RemoveView(stackData.View);
			yield break;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00020BCC File Offset: 0x0001EDCC
		private void CheckNextStack()
		{
			LoadingLayerView.LoadingViewStackData loadingViewStackData = this.viewByTags.FindLast((LoadingLayerView.LoadingViewStackData x) => x.RefTag.Equals(this.lastedTag));
			if (this.lastedTag == null && this.viewByTags.Count > 0)
			{
				loadingViewStackData = this.viewByTags[this.views.Count - 1];
			}
			if (loadingViewStackData != null)
			{
				loadingViewStackData.View.Show(ViewTransitionType.Active);
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00020C30 File Offset: 0x0001EE30
		public override void OnHided(BaseUIView view)
		{
			LoadingLayerView.LoadingViewStackData loadingViewStackData = this.viewByTags.FindLast((LoadingLayerView.LoadingViewStackData x) => x.View.Equals(view));
			if (loadingViewStackData != null)
			{
				this.viewByTags.Remove(loadingViewStackData);
			}
			this.CheckNextStack();
			base.OnHided(view);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00020C84 File Offset: 0x0001EE84
		public override void ReCheckVision(bool recheckCurrentView = false)
		{
			base.gameObject.SetActive(this.viewByTags.Count > 0 && this.currentView != null);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00020CAE File Offset: 0x0001EEAE
		private void OnDisable()
		{
			this.showedViews.Clear();
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00020CBC File Offset: 0x0001EEBC
		private void AddView(BaseUIView view)
		{
			SystemLoadingView systemLoadingView = view as SystemLoadingView;
			if (systemLoadingView != null)
			{
				float rotateAngle = 0f;
				if (this.showedViews.Count > 0)
				{
					SystemLoadingView systemLoadingView2 = this.showedViews[this.showedViews.Count - 1];
					systemLoadingView2.iconTF.gameObject.SetActive(false);
					rotateAngle = systemLoadingView2.RotateAngle;
				}
				this.showedViews.Add(systemLoadingView);
				systemLoadingView.SetRotateAngle(rotateAngle);
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00020D30 File Offset: 0x0001EF30
		private void RemoveView(BaseUIView view)
		{
			SystemLoadingView systemLoadingView = view as SystemLoadingView;
			if (systemLoadingView != null)
			{
				float rotateAngle = systemLoadingView.RotateAngle;
				this.showedViews.Remove(systemLoadingView);
				if (this.showedViews.Count > 0)
				{
					SystemLoadingView systemLoadingView2 = this.showedViews[this.showedViews.Count - 1];
					systemLoadingView2.iconTF.gameObject.SetActive(true);
					systemLoadingView2.SetRotateAngle(rotateAngle);
				}
			}
		}

		// Token: 0x04000703 RID: 1795
		private const string STR_LOADING_INFINITY = "STR_LOADING_INFINITY";

		// Token: 0x04000704 RID: 1796
		private string lastedTag;

		// Token: 0x04000705 RID: 1797
		private int priority;

		// Token: 0x04000706 RID: 1798
		private readonly List<LoadingLayerView.LoadingViewStackData> viewByTags = new List<LoadingLayerView.LoadingViewStackData>();

		// Token: 0x04000707 RID: 1799
		private List<SystemLoadingView> showedViews = new List<SystemLoadingView>();

		// Token: 0x020001CA RID: 458
		private class LoadingViewStackData
		{
			// Token: 0x17000442 RID: 1090
			// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00020DCF File Offset: 0x0001EFCF
			public string RefTag { get; }

			// Token: 0x17000443 RID: 1091
			// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00020DD7 File Offset: 0x0001EFD7
			public BaseUIView View { get; }

			// Token: 0x17000444 RID: 1092
			// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00020DDF File Offset: 0x0001EFDF
			public int Priority { get; }

			// Token: 0x06000B99 RID: 2969 RVA: 0x00020DE7 File Offset: 0x0001EFE7
			public LoadingViewStackData(string refTag, BaseUIView view, int priority)
			{
				this.RefTag = refTag;
				this.View = view;
				this.Priority = priority;
			}
		}
	}
}
