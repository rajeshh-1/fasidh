using System;
using System.Collections;
using System.Collections.Generic;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000D8F RID: 3471
	public class SeasonEndRewardView : MonoBehaviour
	{
		// Token: 0x0600776A RID: 30570 RVA: 0x0010A83C File Offset: 0x00108A3C
		public void Setup(SeasonEndRewardInfo reward, List<UserItem> items)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(reward.image, delegate(string _, Sprite spr)
			{
				this.rankImg.SafeSprite(spr);
			}, null);
			if (reward.rankFrom == reward.rankTo)
			{
				this.tmpRanks.SafeText(I2L.season_end_rank_top.Replace("{top}", reward.rankFrom.Format()));
			}
			else if (reward.rankTo > -1)
			{
				this.tmpRanks.SafeText(I2L.season_end_rank.Replace("{from}", reward.rankFrom.Format()).Replace("{to}", reward.rankTo.Format()));
			}
			else
			{
				this.tmpRanks.SafeText(I2L.season_end_rank_lowest.Replace("{from}", reward.rankFrom.Format()));
			}
			this.listItemView.Setup(items, false);
			Runner.StartCoroutine(this.RebuildLayout(), null);
		}

		// Token: 0x0600776B RID: 30571 RVA: 0x0010A91F File Offset: 0x00108B1F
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

		// Token: 0x0400324F RID: 12879
		public Image rankImg;

		// Token: 0x04003250 RID: 12880
		public TextMeshProUGUI tmpRanks;

		// Token: 0x04003251 RID: 12881
		public ListUserItemView listItemView;
	}
}
