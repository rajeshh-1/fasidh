using System;
using System.Linq;
using Home.Rewards;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BB9 RID: 3001
	public class EventDailyItem : MonoBehaviour
	{
		// Token: 0x170012AA RID: 4778
		// (set) Token: 0x06006CD9 RID: 27865 RVA: 0x000E5F84 File Offset: 0x000E4184
		public DailyLoginInfoItem data
		{
			set
			{
				this.loginInfoItem = value;
				this.RefreshUi();
				this.LoadAsset();
			}
		}

		// Token: 0x06006CDA RID: 27866 RVA: 0x000E5F99 File Offset: 0x000E4199
		private void Awake()
		{
			this.btnItem.onClick.AddListener(new UnityAction(this.OnClickItem));
		}

		// Token: 0x06006CDB RID: 27867 RVA: 0x000E5FB8 File Offset: 0x000E41B8
		private void RefreshUi()
		{
			this.txtTitle1.SafeText(this.loginInfoItem.titleBanner2L);
			DateTime dateTime = this.loginInfoItem.eventFrom.FromUnixTimeS();
			DateTime dateTime2 = this.loginInfoItem.eventTo.FromUnixTimeS();
			string text = I2L.daily_reward_duration.Replace("{startDay}", dateTime.ToString("dd")).Replace("{startMonth}", dateTime.ToString("MM")).Replace("{endDay}", dateTime2.ToString("dd")).Replace("{endMonth}", dateTime2.ToString("MM"));
			this.txtDuration.SafeText(text);
		}

		// Token: 0x06006CDC RID: 27868 RVA: 0x000E6067 File Offset: 0x000E4267
		private void LoadAsset()
		{
			this.background.LoadSpriteAsync(this.loginInfoItem.eventImage.home, null);
			this.icon.LoadSpriteAsync(this.loginInfoItem.eventImage.icon, null);
		}

		// Token: 0x06006CDD RID: 27869 RVA: 0x000E60A4 File Offset: 0x000E42A4
		public void SetRedAlert()
		{
			this.redAlert.SafeActive(false);
			if (GameServerAPI.DailyEventData.userDailyEventDatas.ContainsKey(this.loginInfoItem.eventID))
			{
				this.redAlert.SafeActive(GameServerAPI.DailyEventData.userDailyEventDatas[this.loginInfoItem.eventID].items.Any((UserDailyEventDetail r) => r.status == DailyRewardState.Claimable));
			}
		}

		// Token: 0x06006CDE RID: 27870 RVA: 0x000E6127 File Offset: 0x000E4327
		public void RefreshLocalize()
		{
			this.txtTitle1.SafeText(this.loginInfoItem.titleBanner2L);
		}

		// Token: 0x06006CDF RID: 27871 RVA: 0x000E6140 File Offset: 0x000E4340
		private void OnClickItem()
		{
			if (DateTimeOffset.UtcNow.UtcDateTime.ToUnixTimeS() < this.loginInfoItem.eventFrom)
			{
				return;
			}
			DailyRewards.ShowPopup(DailyRewards.ShowMode.DailyLogin, delegate
			{
				this.SetRedAlert();
			});
		}

		// Token: 0x04002C0F RID: 11279
		[SerializeField]
		private Image background;

		// Token: 0x04002C10 RID: 11280
		[SerializeField]
		private Image icon;

		// Token: 0x04002C11 RID: 11281
		[SerializeField]
		private TextMeshProUGUI txtTitle1;

		// Token: 0x04002C12 RID: 11282
		[SerializeField]
		private TextMeshProUGUI txtTitle2;

		// Token: 0x04002C13 RID: 11283
		[SerializeField]
		private Button btnItem;

		// Token: 0x04002C14 RID: 11284
		[SerializeField]
		private TextMeshProUGUI txtDuration;

		// Token: 0x04002C15 RID: 11285
		[SerializeField]
		private GameObject redAlert;

		// Token: 0x04002C16 RID: 11286
		private DailyLoginInfoItem loginInfoItem;
	}
}
