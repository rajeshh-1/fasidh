using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BE6 RID: 3046
	public class FirstTimeRewardView : MonoBehaviour
	{
		// Token: 0x06006DB1 RID: 28081 RVA: 0x000E8948 File Offset: 0x000E6B48
		public void Setup(SeasonRankRewardInfo reward)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			UnitySingleton<SeasonService>.instance.GetRecentSeason();
			UserRankReward userRankReward = instance.Get<UserRankRewardData>(null).Get(reward.rank, reward.tier);
			ItemPackEntry itemPackEntry = reward.ItemPack().GetGuaranteedEntries().First<ItemPackEntry>();
			this._textName.text = reward.LRankTier();
			this._itemView.Setup(new UserItem
			{
				itemID = itemPackEntry.itemId,
				quantity = itemPackEntry.minQuantity
			});
			this._checkMark.SetActive(userRankReward.isClaimed);
		}

		// Token: 0x04002CAA RID: 11434
		[SerializeField]
		public TextMeshProUGUI _textName;

		// Token: 0x04002CAB RID: 11435
		[SerializeField]
		public ItemView _itemView;

		// Token: 0x04002CAC RID: 11436
		[SerializeField]
		private GameObject _checkMark;
	}
}
