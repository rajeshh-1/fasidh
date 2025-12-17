using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D65 RID: 3429
	public class CollectibleRewardView : MonoBehaviour
	{
		// Token: 0x0600765D RID: 30301 RVA: 0x001073FC File Offset: 0x001055FC
		public void Setup(CollectibleRewardInfo reward)
		{
			if (reward.fromRank == reward.toRank)
			{
				this.tmpRanks.SafeText(I2L.season_end_rank_top.Replace("{top}", reward.fromRank.Format()));
			}
			else if (reward.toRank > -1)
			{
				this.tmpRanks.SafeText(I2L.season_end_rank.Replace("{from}", reward.fromRank.Format()).Replace("{to}", reward.toRank.Format()));
			}
			else
			{
				this.tmpRanks.SafeText(I2L.season_end_rank_lowest.Replace("{from}", reward.fromRank.Format()));
			}
			List<UserItem> list = new List<UserItem>();
			foreach (CollectibleRewardInfo.Item item in reward.items)
			{
				list.Add(new UserItem
				{
					itemID = item.itemID,
					quantity = item.quantity
				});
			}
			this.listItemView.Setup(list, false);
			Runner.StartCoroutine(this.RebuildLayout(), null);
		}

		// Token: 0x0600765E RID: 30302 RVA: 0x0010752C File Offset: 0x0010572C
		private IEnumerator RebuildLayout()
		{
			yield return new WaitForEndOfFrame();
			LayoutGroup[] componentsInChildren = base.GetComponentsInChildren<LayoutGroup>();
			for (int i = componentsInChildren.Length - 1; i >= 0; i--)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)componentsInChildren[i].transform);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)base.transform);
			yield break;
		}

		// Token: 0x040031D2 RID: 12754
		public TextMeshProUGUI tmpRanks;

		// Token: 0x040031D3 RID: 12755
		public ListUserItemView listItemView;
	}
}
