using System;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;

namespace Home.UpgradeAxie
{
	// Token: 0x02000139 RID: 313
	public class RewardTooltip : MonoBehaviour
	{
		// Token: 0x06000882 RID: 2178 RVA: 0x000177AA File Offset: 0x000159AA
		private void Start()
		{
			this.itemRef.SafeActive(false);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x000177B8 File Offset: 0x000159B8
		public void Show(int star, UserItem[] userItems, bool claimable, bool claimed)
		{
			foreach (RewardTooltipItem rewardTooltipItem in this.items)
			{
				UnityEngine.Object.Destroy(rewardTooltipItem.gameObject);
			}
			this.items.Clear();
			for (int i = 0; i < userItems.Length; i++)
			{
				UserItem userItem = userItems[i];
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(userItem.itemID);
				RewardTooltipItem rewardItem = this.itemRef.CreateInstance(this.itemRef.transform.parent, false, true);
				rewardItem.ItemName = itemInfo.LName();
				rewardItem.Quantity = "x" + userItem.quantity.ToString();
				rewardItem.Item = itemInfo;
				UnitySingleton<MasterAssetDB>.instance.LoadAsync<Sprite>(itemInfo.image, delegate(string s, Sprite sprite)
				{
					rewardItem.Icon = sprite;
				}, null);
				this.items.Add(rewardItem);
			}
			this.txtStar.SafeText(star);
			if (claimed)
			{
				this.txtClaimable.text = I2L.claimed;
				this.txtClaimable.color = RewardTooltip.COLOR_GREEN;
				this.txtClaimable.gameObject.SetActive(true);
				return;
			}
			if (!claimable)
			{
				this.txtClaimable.text = I2L.not_claimable;
				this.txtClaimable.color = RewardTooltip.COLOR_RED;
				this.txtClaimable.gameObject.SetActive(true);
				return;
			}
			this.txtClaimable.gameObject.SetActive(false);
		}

		// Token: 0x040004EF RID: 1263
		[SerializeField]
		private TextMeshProUGUI txtStar;

		// Token: 0x040004F0 RID: 1264
		[SerializeField]
		private RewardTooltipItem itemRef;

		// Token: 0x040004F1 RID: 1265
		[SerializeField]
		private TextMeshProUGUI txtClaimable;

		// Token: 0x040004F2 RID: 1266
		private List<RewardTooltipItem> items = new List<RewardTooltipItem>();

		// Token: 0x040004F3 RID: 1267
		private static readonly Color COLOR_RED = new Color(1f, 0.3529412f, 0f);

		// Token: 0x040004F4 RID: 1268
		private static readonly Color COLOR_GREEN = new Color(0f, 0.54901963f, 0.078431375f);
	}
}
