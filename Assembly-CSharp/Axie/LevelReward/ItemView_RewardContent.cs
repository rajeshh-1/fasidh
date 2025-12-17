using System;
using System.Collections.Generic;
using Core;
using TMPro;
using UnityEngine;

namespace Axie.LevelReward
{
	// Token: 0x02001301 RID: 4865
	public class ItemView_RewardContent : ItemView_Reward
	{
		// Token: 0x06008E32 RID: 36402 RVA: 0x00151E5A File Offset: 0x0015005A
		protected override void Awake()
		{
			base.Awake();
			this.refItemView.SafeActive(false);
		}

		// Token: 0x06008E33 RID: 36403 RVA: 0x00151E70 File Offset: 0x00150070
		protected override void OnSetup(ItemPackInfo packInfo, List<ItemPackEntry> rewardEntries)
		{
			base.OnSetup(packInfo, rewardEntries);
			this.items.DestroyChildren<ItemView>();
			this.scrollViewItems.SafeActive(rewardEntries.Count > 1);
			if (rewardEntries.Count > 1)
			{
				if (packInfo != null)
				{
					string text = "Item/i2l_pack_title_" + packInfo.id;
					string text2 = "Item/i2l_pack_desc_" + packInfo.id;
					this.txtTitle.text = I2L.SafeGet(text, text, null);
					this.txtDescription.text = I2L.SafeGet(text2, text2, null);
				}
				for (int i = 0; i < rewardEntries.Count; i++)
				{
					ItemView component = UnityEngine.Object.Instantiate<GameObject>(this.refItemView, this.refItemView.transform.parent, false).GetComponent<ItemView>();
					component.Setup(rewardEntries[i].Item());
					component.SetQuantity(rewardEntries[i].minQuantity);
					component.SafeActive(true);
					this.items.Add(component);
				}
				return;
			}
			if (rewardEntries.Count == 1)
			{
				ItemPackEntry itemPackEntry = rewardEntries[0];
				ItemInfo itemInfo = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(itemPackEntry.itemId);
				if (itemInfo != null)
				{
					List<string> values = new List<string>
					{
						itemInfo.LDesc()
					};
					this.txtTitle.text = itemInfo.LName();
					this.txtDescription.text = string.Join("\n", values);
				}
			}
		}

		// Token: 0x04004443 RID: 17475
		[SerializeField]
		private Transform scrollViewItems;

		// Token: 0x04004444 RID: 17476
		[SerializeField]
		private GameObject refItemView;

		// Token: 0x04004445 RID: 17477
		[SerializeField]
		private TextMeshProUGUI txtTitle;

		// Token: 0x04004446 RID: 17478
		[SerializeField]
		private TextMeshProUGUI txtDescription;

		// Token: 0x04004447 RID: 17479
		private List<ItemView> items = new List<ItemView>();
	}
}
