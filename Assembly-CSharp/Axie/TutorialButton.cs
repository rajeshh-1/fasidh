using System;
using Axie.Tutorial;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020010C0 RID: 4288
	[RequireComponent(typeof(Button))]
	[RequireComponent(typeof(HoverZoom))]
	[RequireComponent(typeof(CursorSource))]
	public class TutorialButton : MonoBehaviour
	{
		// Token: 0x170016C4 RID: 5828
		// (get) Token: 0x0600835E RID: 33630 RVA: 0x0012EEE4 File Offset: 0x0012D0E4
		private string[] TutorialIds
		{
			get
			{
				return TutorialId.tutorialIds;
			}
		}

		// Token: 0x0600835F RID: 33631 RVA: 0x0012EEEB File Offset: 0x0012D0EB
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
		}

		// Token: 0x06008360 RID: 33632 RVA: 0x0012EF08 File Offset: 0x0012D108
		private void Awake()
		{
			this.OnValidate();
			if (this.button != null)
			{
				this.button.onClick.RemoveListener(new UnityAction(this.OnClick));
				this.button.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x06008361 RID: 33633 RVA: 0x0012EF64 File Offset: 0x0012D164
		public void OnClick()
		{
			string key = (Utils.GetTutorialQuantity(this.tutorialId) <= 1) ? ("Tutorial/play_" + this.tutorialId) : ("Tutorial/replay_" + this.tutorialId);
			UnitySingleton<UIManager>.instance.ShowConfirmPopup(I2L.notice, I2L.SafeGet(key, null, null), false, I2L.play, delegate(bool ok)
			{
				if (ok)
				{
					TutorialInfo tutorialInfo = Locator<DataSystem>.Instance.Get<TutorialInfos>(null).Get(this.tutorialId);
					if (tutorialInfo != null)
					{
						UnitySingleton<TutorialManager>.instance.StartTutorial(tutorialInfo, true);
						return;
					}
					Log.Error("No tutorial found with id: " + this.tutorialId, null);
				}
			}, true);
		}

		// Token: 0x04003CFC RID: 15612
		public string tutorialId;

		// Token: 0x04003CFD RID: 15613
		public Button button;
	}
}
