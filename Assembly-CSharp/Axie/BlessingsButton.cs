using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A4E RID: 2638
	public class BlessingsButton : MonoBehaviour
	{
		// Token: 0x0600654D RID: 25933 RVA: 0x000CC038 File Offset: 0x000CA238
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponentInChildren<Button>();
			}
			if (this.button != null)
			{
				this.button.onClick.RemoveAllListeners();
				this.button.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x0600654E RID: 25934 RVA: 0x000CC099 File Offset: 0x000CA299
		private void Start()
		{
			this.OnValidate();
			Locator<DataSystem>.Instance.OnChange.Connect<UserBlessingData>(new Action<UserBlessingData>(this.OnDataChanged));
		}

		// Token: 0x0600654F RID: 25935 RVA: 0x000CC0BC File Offset: 0x000CA2BC
		private void OnDestroy()
		{
			Locator<DataSystem>.Instance.OnChange.Disconnect<UserBlessingData>(new Action<UserBlessingData>(this.OnDataChanged));
		}

		// Token: 0x06006550 RID: 25936 RVA: 0x000CC0D9 File Offset: 0x000CA2D9
		private void OnEnable()
		{
			this.Refresh();
		}

		// Token: 0x06006551 RID: 25937 RVA: 0x000CC0D9 File Offset: 0x000CA2D9
		private void OnDataChanged(UserBlessingData data)
		{
			this.Refresh();
		}

		// Token: 0x06006552 RID: 25938 RVA: 0x000CC0E4 File Offset: 0x000CA2E4
		private void Refresh()
		{
			UserBlessingData userBlessingData = Locator<DataSystem>.Instance.Get<UserBlessingData>(null);
			this.tmpQuantity.SafeText(userBlessingData.Count);
			this.grayScale.SetGrayscaleForce((float)((userBlessingData.Count > 0) ? 0 : 1));
			this.button.SafeActive(BlessingService.shouldShowButton());
		}

		// Token: 0x06006553 RID: 25939 RVA: 0x000CC13C File Offset: 0x000CA33C
		private void OnClick()
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/Blessings", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x040026B4 RID: 9908
		public Button button;

		// Token: 0x040026B5 RID: 9909
		public UIGrayScale grayScale;

		// Token: 0x040026B6 RID: 9910
		public TextMeshProUGUI tmpQuantity;
	}
}
