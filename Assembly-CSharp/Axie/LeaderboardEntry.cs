using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000BE7 RID: 3047
	public class LeaderboardEntry : MonoBehaviour
	{
		// Token: 0x06006DB3 RID: 28083 RVA: 0x000E89D8 File Offset: 0x000E6BD8
		public void SetInfo(UserRank entry)
		{
			this.SetActive(entry != null);
			if (entry == null)
			{
				return;
			}
			this.topRankText.SafeText(entry.topRank);
			this.nameText.SafeText(entry.name);
			this.rankTierText.SafeText(entry.LRankTier());
			this.vstarText.SafeText(entry.vstar);
		}

		// Token: 0x06006DB4 RID: 28084 RVA: 0x000E8A41 File Offset: 0x000E6C41
		private void SetActive(bool isActive)
		{
			this.topRankText.SafeActive(isActive);
			this.nameText.SafeActive(isActive);
			this.rankTierText.SafeActive(isActive);
			this.vstarText.SafeActive(isActive);
			this.iconStar.SafeActive(isActive);
		}

		// Token: 0x04002CAD RID: 11437
		[SerializeField]
		private TextMeshProUGUI topRankText;

		// Token: 0x04002CAE RID: 11438
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002CAF RID: 11439
		[SerializeField]
		private TextMeshProUGUI rankTierText;

		// Token: 0x04002CB0 RID: 11440
		[SerializeField]
		private TextMeshProUGUI vstarText;

		// Token: 0x04002CB1 RID: 11441
		[SerializeField]
		private GameObject iconStar;
	}
}
