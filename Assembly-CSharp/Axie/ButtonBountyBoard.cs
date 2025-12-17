using System;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A60 RID: 2656
	public class ButtonBountyBoard : MonoBehaviour
	{
		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x060065A0 RID: 26016 RVA: 0x000CD028 File Offset: 0x000CB228
		public Button btn
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x060065A1 RID: 26017 RVA: 0x000CD036 File Offset: 0x000CB236
		public Image imgNoti
		{
			get
			{
				return this._linker.UnsafeGet<Image>(1);
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x060065A2 RID: 26018 RVA: 0x000CD044 File Offset: 0x000CB244
		public RectTransform tfRoot
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(2);
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x060065A3 RID: 26019 RVA: 0x000CD052 File Offset: 0x000CB252
		private UserFeatureMarkerData MarkerData
		{
			get
			{
				return Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			}
		}

		// Token: 0x060065A4 RID: 26020 RVA: 0x000CD060 File Offset: 0x000CB260
		private void Awake()
		{
			BountyBoard bountyBoard = HttpConstants.Current.bountyBoard;
			this.tfRoot.gameObject.SetActive(bountyBoard.enable);
			this.btn.onClick.AddListener(new UnityAction(this.OnClicked));
			bool active = bountyBoard.enableNoti && this.MarkerData.lastShownBountyBoardNotiWeek != this.GetCurrentWeek();
			this.imgNoti.gameObject.SetActive(active);
		}

		// Token: 0x060065A5 RID: 26021 RVA: 0x000CD0E0 File Offset: 0x000CB2E0
		public void OnClicked()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/BountyBoardPopup", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
			if (this.imgNoti.gameObject.activeSelf)
			{
				this.MarkerData.lastShownBountyBoardNotiWeek = this.GetCurrentWeek();
				this.MarkerData.MarkDirty();
				this.imgNoti.gameObject.SetActive(false);
			}
		}

		// Token: 0x060065A6 RID: 26022 RVA: 0x000CD14C File Offset: 0x000CB34C
		private int GetCurrentWeek()
		{
			BountyBoard bountyBoard = HttpConstants.Current.bountyBoard;
			return (int)(DateTime.UtcNow - bountyBoard.baseTime).TotalDays / 7;
		}

		// Token: 0x040026EE RID: 9966
		[SerializeField]
		private ComponentLinker _linker;
	}
}
