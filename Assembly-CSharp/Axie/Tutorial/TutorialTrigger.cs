using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Tutorial
{
	// Token: 0x0200128F RID: 4751
	public class TutorialTrigger : MonoBehaviour
	{
		// Token: 0x06008BAC RID: 35756 RVA: 0x00148E34 File Offset: 0x00147034
		public static IEnumerator JobCheckAndShow(float delay = 0f)
		{
			if (TutorialTrigger.instance == null || TutorialTrigger.instance.isUpdating)
			{
				yield break;
			}
			TutorialInfo info = TutorialTrigger.instance.Check();
			if (info == null)
			{
				yield break;
			}
			if (HttpConstants.Current.common.skipTutorial)
			{
				TutorialManager.CompleteTutorial(info.id, true, true, null);
			}
			else
			{
				if (delay > 0.001f)
				{
					yield return new WaitForSeconds(delay);
				}
				TutorialTrigger.instance.ShowConfirm(info);
				yield return new WaitUntil(() => !TutorialTrigger.instance.isConfirming);
				yield return null;
				if (TutorialManager.isPlaying)
				{
					yield return new WaitForSeconds(4f);
				}
			}
			yield break;
		}

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x06008BAD RID: 35757 RVA: 0x00148E43 File Offset: 0x00147043
		protected static TutorialTrigger instance
		{
			get
			{
				if (TutorialTrigger._instance == null)
				{
					TutorialTrigger._instance = UnityEngine.Object.FindObjectsOfType<TutorialTrigger>(true).FirstOrDefault<TutorialTrigger>();
					if (TutorialTrigger._instance == null)
					{
						Log.Error("not found Tutorial Trigger instance", null);
					}
				}
				return TutorialTrigger._instance;
			}
		}

		// Token: 0x06008BAE RID: 35758 RVA: 0x00148E80 File Offset: 0x00147080
		protected void Start()
		{
			TutorialInfos source = Locator<DataSystem>.Instance.Get<TutorialInfos>(null);
			this.tutorialInfos = source.ToList<TutorialInfo>();
			GameServerAPI.UnregisterActionRequestEvent(new GameServerAPI.OnActionEvent(this.OnActionRequest));
			GameServerAPI.RegisterActionRequestEvent(new GameServerAPI.OnActionEvent(this.OnActionRequest));
			GameServerAPI.UnregisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponsed));
			GameServerAPI.RegisterActionResponsedEvent(new GameServerAPI.OnActionEvent(this.OnActionResponsed));
		}

		// Token: 0x06008BAF RID: 35759 RVA: 0x00148EE9 File Offset: 0x001470E9
		private void OnActionResponsed(FluxAction fluxaction)
		{
			if (fluxaction.GetActionType() == FluxActions.Type.OnboardingItem)
			{
				this.isUpdating = false;
			}
		}

		// Token: 0x06008BB0 RID: 35760 RVA: 0x00148EFC File Offset: 0x001470FC
		private void OnActionRequest(FluxAction fluxaction)
		{
			if (fluxaction.GetActionType() == FluxActions.Type.OnboardingItem)
			{
				this.isUpdating = true;
			}
		}

		// Token: 0x06008BB1 RID: 35761 RVA: 0x00148F10 File Offset: 0x00147110
		protected virtual TutorialInfo Check()
		{
			if (TutorialManager.isPlaying)
			{
				return null;
			}
			if (this.isConfirming)
			{
				return null;
			}
			UserItemsData userItems = GameServerAPI.UserItems;
			foreach (TutorialInfo tutorialInfo in this.tutorialInfos)
			{
				if (!tutorialInfo.itemId.IsNullOrEmpty() && !HttpConstants.Current.featureSetting.IsHidden(tutorialInfo.itemId))
				{
					UserItem userItem = userItems.SafeFind(tutorialInfo.itemId);
					if (userItem != null && userItem.quantity == 1 && (!(tutorialInfo.itemId == "feature_sync_axie_tutorial") || !string.IsNullOrEmpty(GameServerAPI.LoginState.payload.roninAddress)))
					{
						return tutorialInfo;
					}
				}
			}
			if (ClientData.Progression.tutorial == 1)
			{
				return TutorialManager.FirstTutorial();
			}
			return null;
		}

		// Token: 0x06008BB2 RID: 35762 RVA: 0x00148FF8 File Offset: 0x001471F8
		protected virtual void ShowConfirm(TutorialInfo info)
		{
			TutorialTrigger.<>c__DisplayClass11_0 CS$<>8__locals1 = new TutorialTrigger.<>c__DisplayClass11_0();
			CS$<>8__locals1.info = info;
			CS$<>8__locals1.<>4__this = this;
			if (this.isConfirming)
			{
				return;
			}
			SignalHub.Emit<TutorialShowSignal>(new TutorialShowSignal
			{
				info = CS$<>8__locals1.info
			});
			if (CS$<>8__locals1.info == TutorialManager.FirstTutorial())
			{
				CS$<>8__locals1.<ShowConfirm>g__PlayTutorial|0(CS$<>8__locals1.info);
				return;
			}
			this.isConfirming = true;
			string key = (Utils.GetTutorialQuantity(CS$<>8__locals1.info.id) <= 1) ? ("Tutorial/play_" + CS$<>8__locals1.info.id) : ("Tutorial/replay_" + CS$<>8__locals1.info.id);
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.notice, I2L.SafeGet(key, null, null), false, I2L.confirm_play, I2L.confirm_skip, delegate(bool ok)
			{
				if (ok)
				{
					base.<ShowConfirm>g__PlayTutorial|0(CS$<>8__locals1.info);
					base.<ShowConfirm>g__Complete|3();
					return;
				}
				TutorialManager.CompleteTutorial(CS$<>8__locals1.info.id, true, true, null);
				if (GuideReplayTutorial.IsShowReplayGuide(CS$<>8__locals1.info.id))
				{
					UIManager instance = UnitySingleton<UIManager>.instance;
					string viewName = "NewUI/GuideReplayTutorial";
					LayerType layerType = LayerType.Popup;
					ViewTransitionType transitionType = ViewTransitionType.Active;
					UnityAction<BaseUIView> onShownCompleted = null;
					GuideReplayTutorial.ViewData viewData = new GuideReplayTutorial.ViewData();
					viewData.tutorialId = CS$<>8__locals1.info.id;
					LayerQueueType queueType = LayerQueueType.Normal;
					string bgname = "";
					float faderAlpha = 0.8f;
					bool tapFaderToClose = false;
					UnityAction<IBaseUIView> onHidden;
					if ((onHidden = CS$<>8__locals1.<>9__2) == null)
					{
						onHidden = (CS$<>8__locals1.<>9__2 = delegate(IBaseUIView view)
						{
							base.<ShowConfirm>g__Complete|3();
						});
					}
					instance.Show(viewName, layerType, transitionType, onShownCompleted, viewData, queueType, bgname, faderAlpha, tapFaderToClose, onHidden);
					return;
				}
				base.<ShowConfirm>g__Complete|3();
			}, true);
		}

		// Token: 0x040042A5 RID: 17061
		protected List<TutorialInfo> tutorialInfos = new List<TutorialInfo>();

		// Token: 0x040042A6 RID: 17062
		protected bool isConfirming;

		// Token: 0x040042A7 RID: 17063
		protected static TutorialTrigger _instance;

		// Token: 0x040042A8 RID: 17064
		private bool isUpdating;
	}
}
