using System;
using UnityEngine;
using UnityEngine.Events;

namespace UIManagement
{
	// Token: 0x020001B2 RID: 434
	public class BaseViewTransition : MonoBehaviour
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0001FEA5 File Offset: 0x0001E0A5
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0001FEAD File Offset: 0x0001E0AD
		public bool IsDoingTransition { get; private set; }

		// Token: 0x06000B21 RID: 2849 RVA: 0x0001FEB6 File Offset: 0x0001E0B6
		public void Init(BaseUIView view, UnityAction<AfterViewTransitionBehaviour> onFinished)
		{
			this.view = view;
			this.onFinished = onFinished;
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x0001FEC8 File Offset: 0x0001E0C8
		public void StartTransition(ViewTransitionType type, AfterViewTransitionBehaviour behaviour = AfterViewTransitionBehaviour.Show)
		{
			ViewTransitionType transitionType = type;
			if (behaviour == AfterViewTransitionBehaviour.Show)
			{
				this.defaultCloseType = this.GetDefaultCloseType(type);
			}
			else
			{
				transitionType = ((type == ViewTransitionType.None) ? this.defaultCloseType : type);
			}
			if (this.view.viewProperty.TransitionData != null)
			{
				this.StartTransition(this.view.viewProperty.TransitionData, behaviour);
				return;
			}
			if (this.baseTransitionData == null)
			{
				this.baseTransitionData = new BaseTransitionData();
			}
			this.baseTransitionData.TransitionType = transitionType;
			this.baseTransitionData.Duration = 0.3f;
			this.behaviour = behaviour;
			this.transitionLogic = this.ProcceedTransition(this.baseTransitionData);
			this.IsDoingTransition = true;
			this.transitionLogic.OnStart(this.view, this.baseTransitionData, new UnityAction<ITransitionData, ITransitionLogic>(this.OnTransitionFinished));
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x0001FF93 File Offset: 0x0001E193
		public virtual void StartTransition(ITransitionData transitionData, AfterViewTransitionBehaviour behaviour = AfterViewTransitionBehaviour.Show)
		{
			this.behaviour = behaviour;
			this.transitionLogic = this.ProcceedTransition(transitionData);
			this.IsDoingTransition = true;
			this.transitionLogic.OnStart(this.view, transitionData, new UnityAction<ITransitionData, ITransitionLogic>(this.OnTransitionFinished));
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0001FFD0 File Offset: 0x0001E1D0
		protected virtual ITransitionLogic ProcceedTransition(ITransitionData transitionData)
		{
			ITransitionLogic result = null;
			BaseTransitionData baseTransitionData = transitionData as BaseTransitionData;
			if (baseTransitionData != null)
			{
				switch (baseTransitionData.TransitionType)
				{
				case ViewTransitionType.Active:
					result = new TransitionActive();
					break;
				case ViewTransitionType.FadeIn:
					result = new TransitionFadeIn();
					break;
				case ViewTransitionType.ScaleIn:
					result = new TransitionScaleIn();
					break;
				case ViewTransitionType.Deactivate:
					result = new TransitionDeActivate();
					break;
				case ViewTransitionType.FadeOut:
					result = new TransitionFadeOut();
					break;
				case ViewTransitionType.ScaleOut:
					result = new TransitionScaleOut();
					break;
				default:
					result = new DummyTransition();
					break;
				}
			}
			return result;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00020049 File Offset: 0x0001E249
		protected virtual void OnTransitionFinished(ITransitionData v, ITransitionLogic t)
		{
			this.IsDoingTransition = false;
			UnityAction<AfterViewTransitionBehaviour> unityAction = this.onFinished;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this.behaviour);
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00020068 File Offset: 0x0001E268
		private void Update()
		{
			ITransitionLogic transitionLogic = this.transitionLogic;
			if (transitionLogic == null)
			{
				return;
			}
			transitionLogic.OnUpdate();
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0002007A File Offset: 0x0001E27A
		private ViewTransitionType GetDefaultCloseType(ViewTransitionType showType)
		{
			if (showType == ViewTransitionType.FadeIn)
			{
				return ViewTransitionType.FadeOut;
			}
			if (showType != ViewTransitionType.ScaleIn)
			{
				return ViewTransitionType.Deactivate;
			}
			return ViewTransitionType.ScaleOut;
		}

		// Token: 0x040006D5 RID: 1749
		private UnityAction<AfterViewTransitionBehaviour> onFinished;

		// Token: 0x040006D6 RID: 1750
		private ViewTransitionType defaultCloseType;

		// Token: 0x040006D7 RID: 1751
		protected AfterViewTransitionBehaviour behaviour;

		// Token: 0x040006D8 RID: 1752
		protected ITransitionLogic transitionLogic;

		// Token: 0x040006D9 RID: 1753
		protected BaseUIView view;

		// Token: 0x040006DA RID: 1754
		protected BaseTransitionData baseTransitionData;
	}
}
