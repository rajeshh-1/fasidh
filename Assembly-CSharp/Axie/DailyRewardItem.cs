using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AC8 RID: 2760
	public class DailyRewardItem : MonoBehaviour
	{
		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060067E9 RID: 26601 RVA: 0x000D5EB0 File Offset: 0x000D40B0
		public Image BackgroundItem
		{
			get
			{
				return this.backgroundItem;
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060067EA RID: 26602 RVA: 0x000D5EB8 File Offset: 0x000D40B8
		public Image BackgroundClaimableItem
		{
			get
			{
				return this.claimableGO.GetComponent<Image>();
			}
		}

		// Token: 0x060067EB RID: 26603 RVA: 0x000D5EC5 File Offset: 0x000D40C5
		public void Setup(DailyEventDataDetail dailyEventDataDetail, DailyRewardState state, bool canReclaimReward)
		{
			this.DataDetail = dailyEventDataDetail;
			this.currentState = state;
			this.canReclaim = canReclaimReward;
			this.Refresh();
		}

		// Token: 0x060067EC RID: 26604 RVA: 0x000D5EE4 File Offset: 0x000D40E4
		private void Refresh()
		{
			this.Reset();
			this.grayScale.SetGrayscaleForce((float)((this.currentState == DailyRewardState.Missed) ? 1 : 0));
			switch (this.currentState)
			{
			case DailyRewardState.Claimed:
				this.claimedGO.SafeActive(true);
				break;
			case DailyRewardState.Claimable:
				this.claimableGO.SafeActive(true);
				this.tapToClaim.SafeActive(true);
				break;
			}
			this.txtDay.SafeText(I2L.day_x.Replace("{x}", this.DataDetail.day.ToString()));
			this.itemView.Setup(this.DataDetail.items[0]);
			this.itemView.OnClicked.AddListener(delegate(ItemView r)
			{
				this.OnClickClaim();
			});
			this.redemtionItem.transform.parent.SafeActive(this.canReclaim);
			this.redemtionItem.Setup(this.DataDetail.redemptionItems[0]);
			this.redAlertGO.SafeActive(this.currentState == DailyRewardState.Claimable);
		}

		// Token: 0x060067ED RID: 26605 RVA: 0x000D6004 File Offset: 0x000D4204
		private void Reset()
		{
			this.claimableGO.SafeActive(false);
			this.claimedGO.SafeActive(false);
			this.tapToClaim.SafeActive(false);
			this.grayScale.SetGrayscaleForce(0f);
			this.itemView.OnClicked.RemoveAllListeners();
		}

		// Token: 0x060067EE RID: 26606 RVA: 0x000D6055 File Offset: 0x000D4255
		public void OnClickReclaim()
		{
			if (this.currentState != DailyRewardState.Missed)
			{
				return;
			}
			Action<DailyRewardItem> onReclaimReward = this.OnReclaimReward;
			if (onReclaimReward == null)
			{
				return;
			}
			onReclaimReward(this);
		}

		// Token: 0x060067EF RID: 26607 RVA: 0x000D6072 File Offset: 0x000D4272
		public void OnClickClaim()
		{
			if (this.currentState != DailyRewardState.Claimable)
			{
				return;
			}
			Action<DailyRewardItem> onClaimReward = this.OnClaimReward;
			if (onClaimReward == null)
			{
				return;
			}
			onClaimReward(this);
		}

		// Token: 0x04002908 RID: 10504
		[SerializeField]
		private UIGrayScale grayScale;

		// Token: 0x04002909 RID: 10505
		[SerializeField]
		private GameObject claimableGO;

		// Token: 0x0400290A RID: 10506
		[SerializeField]
		private TextMeshProUGUI txtDay;

		// Token: 0x0400290B RID: 10507
		[SerializeField]
		private ItemView itemView;

		// Token: 0x0400290C RID: 10508
		[SerializeField]
		private GameObject tapToClaim;

		// Token: 0x0400290D RID: 10509
		[SerializeField]
		private ItemView redemtionItem;

		// Token: 0x0400290E RID: 10510
		[SerializeField]
		private Image backgroundItem;

		// Token: 0x0400290F RID: 10511
		[SerializeField]
		private GameObject claimedGO;

		// Token: 0x04002910 RID: 10512
		[SerializeField]
		private GameObject redAlertGO;

		// Token: 0x04002911 RID: 10513
		public Action<DailyRewardItem> OnClaimReward;

		// Token: 0x04002912 RID: 10514
		public Action<DailyRewardItem> OnReclaimReward;

		// Token: 0x04002913 RID: 10515
		private DailyRewardState currentState;

		// Token: 0x04002914 RID: 10516
		private bool canReclaim;

		// Token: 0x04002915 RID: 10517
		public DailyEventDataDetail DataDetail;
	}
}
