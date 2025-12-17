using System;
using System.Collections;
using EasyButtons;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001AA RID: 426
	public class BaseUIView : MonoBehaviour, IBaseUIView
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0001F930 File Offset: 0x0001DB30
		[HideInInspector]
		public virtual BGData defaultBgData
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0001F933 File Offset: 0x0001DB33
		[HideInInspector]
		public virtual LayerType defaultLayerType
		{
			get
			{
				return LayerType.Popup;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x0001F936 File Offset: 0x0001DB36
		[HideInInspector]
		public virtual ViewTransitionType defaultTransitionType
		{
			get
			{
				return ViewTransitionType.Active;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		[HideInInspector]
		public virtual LayerQueueType defaultQueueType
		{
			get
			{
				return LayerQueueType.Normal;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x0001F939 File Offset: 0x0001DB39
		[HideInInspector]
		public virtual float defaultFaderAlpha
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0001F940 File Offset: 0x0001DB40
		public bool Active
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x0001F94D File Offset: 0x0001DB4D
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x0001F955 File Offset: 0x0001DB55
		private ViewProperty _property { get; set; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x0001F960 File Offset: 0x0001DB60
		public ViewProperty viewProperty
		{
			get
			{
				ViewProperty result;
				if ((result = this._property) == null)
				{
					result = (this._property = new ViewProperty());
				}
				return result;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0001F985 File Offset: 0x0001DB85
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0001F98D File Offset: 0x0001DB8D
		public ILayerView layer { get; private set; }

		// Token: 0x06000AFD RID: 2813 RVA: 0x0001F998 File Offset: 0x0001DB98
		public void Init(ILayerView layer, string viewName, object data, float faderAlpha, UnityAction<IBaseUIView> onHidden)
		{
			this.onViewHidden = onHidden;
			this.layer = layer;
			this.viewProperty.Init(viewName, layer.Type, data, faderAlpha, null);
			try
			{
				this.OnBeforeShow(data);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0001F9EC File Offset: 0x0001DBEC
		public void Init(ILayerView layer, string viewName, object data, float faderAlpha, ITransitionData transitionData)
		{
			this.layer = layer;
			this.viewProperty.Init(viewName, layer.Type, data, faderAlpha, transitionData);
			try
			{
				this.OnBeforeShow(data);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x0001FA38 File Offset: 0x0001DC38
		private void ResetView()
		{
			base.transform.localScale = Vector3.one;
			this.viewProperty.TransitionData = null;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0001FA56 File Offset: 0x0001DC56
		public void UpdateTransition(BaseViewTransition transition)
		{
			this.transition = transition;
			transition.Init(this, new UnityAction<AfterViewTransitionBehaviour>(this.OnFinishedTransition));
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0001FA74 File Offset: 0x0001DC74
		public void Show(ViewTransitionType type)
		{
			Log.Info("UI", string.Format("Show {0} [{1}]", this.viewProperty.Layer, this.viewProperty.Name), null);
			if (this.transition.IsDoingTransition)
			{
				return;
			}
			this.transition.StartTransition(type, AfterViewTransitionBehaviour.Show);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0001FACC File Offset: 0x0001DCCC
		public void Hide(ViewTransitionType type, float delay = 0f)
		{
			if (this.transition.IsDoingTransition)
			{
				return;
			}
			this.ProceedHideWithDelay(delay, type, AfterViewTransitionBehaviour.Hide);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0001FAE5 File Offset: 0x0001DCE5
		[Button]
		public virtual void Hide()
		{
			this.Hide(ViewTransitionType.None, 0f);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0001FAF3 File Offset: 0x0001DCF3
		public void HideAndDestroy()
		{
			this.HideAndDestroy(ViewTransitionType.None, 0f);
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0001FB01 File Offset: 0x0001DD01
		public void HideAndDestroy(ViewTransitionType type, float delay = 0f)
		{
			BaseViewTransition baseViewTransition = this.transition;
			if (baseViewTransition != null && baseViewTransition.IsDoingTransition)
			{
				return;
			}
			this.ProceedHideWithDelay(delay, type, AfterViewTransitionBehaviour.HideAndDestroy);
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0001FB21 File Offset: 0x0001DD21
		public void DoFreezing(bool isFreeze)
		{
			this.isFreezing = isFreeze;
			base.gameObject.SetActive(!isFreeze);
			this.OnFreezingChanged();
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0001FB40 File Offset: 0x0001DD40
		private void ProceedHideWithDelay(float delay, ViewTransitionType type, AfterViewTransitionBehaviour behaviour)
		{
			Log.Info("UI", string.Format("Hide {0} [{1}]", this.viewProperty.Layer, this.viewProperty.Name), null);
			this.OnBeforeHide();
			if (delay <= 0f || !base.gameObject.activeInHierarchy)
			{
				this.transition.StartTransition(type, behaviour);
				return;
			}
			this.layer.BlockUI(true);
			base.StartCoroutine(this.Delay(delay, delegate
			{
				this.transition.StartTransition(type, behaviour);
				this.layer.BlockUI(false);
			}));
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0001FBF1 File Offset: 0x0001DDF1
		public void Show(ITransitionData data)
		{
			if (this.transition.IsDoingTransition)
			{
				return;
			}
			this.transition.StartTransition(data, AfterViewTransitionBehaviour.Show);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0001FC0E File Offset: 0x0001DE0E
		public void Hide(ITransitionData data, float delay = 0f)
		{
			if (this.transition.IsDoingTransition)
			{
				return;
			}
			this.ProceedHideExtendWithDelay(delay, data, AfterViewTransitionBehaviour.Hide);
			this.OnBeforeHide();
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0001FC2D File Offset: 0x0001DE2D
		public void HideAndDestroy(ITransitionData data, float delay = 0f)
		{
			if (this.transition.IsDoingTransition)
			{
				return;
			}
			this.ProceedHideExtendWithDelay(delay, data, AfterViewTransitionBehaviour.HideAndDestroy);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0001FC48 File Offset: 0x0001DE48
		private void ProceedHideExtendWithDelay(float delay, ITransitionData data, AfterViewTransitionBehaviour behaviour)
		{
			this.viewProperty.TransitionData = data;
			this.OnBeforeHide();
			if (delay <= 0f || !base.gameObject.activeInHierarchy)
			{
				this.transition.StartTransition(data, behaviour);
				return;
			}
			this.layer.BlockUI(true);
			base.StartCoroutine(this.Delay(delay, delegate
			{
				this.transition.StartTransition(data, behaviour);
				this.layer.BlockUI(false);
			}));
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0001FCDA File Offset: 0x0001DEDA
		private IEnumerator Delay(float delay, UnityAction onDone)
		{
			yield return new WaitForSeconds(delay);
			if (onDone != null)
			{
				onDone();
			}
			yield break;
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0001FCF0 File Offset: 0x0001DEF0
		private void OnFinishedTransition(AfterViewTransitionBehaviour behaviour)
		{
			if (this == null || base.gameObject == null || this.layer == null)
			{
				return;
			}
			switch (behaviour)
			{
			case AfterViewTransitionBehaviour.Show:
				this.OnShown();
				if (this.layer != null)
				{
					this.layer.OnShown(this);
					return;
				}
				break;
			case AfterViewTransitionBehaviour.Hide:
			{
				base.gameObject.SetActive(false);
				this.OnHided();
				UnityAction<IBaseUIView> unityAction = this.onViewHidden;
				if (unityAction != null)
				{
					unityAction(this);
				}
				if (this.layer != null)
				{
					this.layer.OnHided(this);
				}
				this.ResetView();
				return;
			}
			case AfterViewTransitionBehaviour.HideAndDestroy:
			{
				base.gameObject.SetActive(false);
				this.OnHided();
				UnityAction<IBaseUIView> unityAction2 = this.onViewHidden;
				if (unityAction2 != null)
				{
					unityAction2(this);
				}
				if (this.layer != null)
				{
					this.layer.OnDestroyView(this);
				}
				this.ResetView();
				UnityEngine.Object.Destroy(base.gameObject);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnBeforeShow(object initData)
		{
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnBeforeHide()
		{
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnShown()
		{
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnHided()
		{
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnFreezingChanged()
		{
		}

		// Token: 0x040006B7 RID: 1719
		protected bool isFreezing;

		// Token: 0x040006B8 RID: 1720
		private BaseViewTransition transition;

		// Token: 0x040006BA RID: 1722
		private UnityAction<IBaseUIView> onViewHidden;
	}
}
