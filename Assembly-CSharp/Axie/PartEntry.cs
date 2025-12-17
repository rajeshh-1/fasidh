using System;
using System.Collections.Generic;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000932 RID: 2354
	public class PartEntry : MonoBehaviour
	{
		// Token: 0x06006212 RID: 25106 RVA: 0x000C0870 File Offset: 0x000BEA70
		public void SetInfo(string axieType, Part part)
		{
			CardInfo cardInfo = Locator<DataSystem>.Instance.Get<CardInfos>(null).Get(string.Format("{0}-{1:D2}", part.abilityId, part.stage));
			if (cardInfo != null)
			{
				CardVisualInfo visualInfo = cardInfo.GetVisualInfo(axieType, part.skin);
				this.nameText.SafeText(visualInfo.lName);
			}
			else
			{
				this.nameText.SafeText("Unknown");
			}
			if (this.commonCard != null)
			{
				this.commonCard.SetCardInfo(cardInfo, axieType, part.skin);
			}
			this.typeText.SafeText(string.Format("part.{0}", part.type));
			this.levelText.SafeText(part.stage);
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/Gem_{0}.png", part.@class));
			Sprite sprite2 = UnitySingleton<MasterAssetDB>.instance.GetSprite("part/Gem_Empty.png");
			for (int i = 0; i < this.levels.Count; i++)
			{
				this.levels[i].SafeSprite((i < part.stage) ? sprite : sprite2);
			}
			PartLevel partLevel = (PartLevel)Mathf.Max(1, part.stage);
			this.icon.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("part/{0}_{1}.png", partLevel, part.type)));
		}

		// Token: 0x040022A7 RID: 8871
		[SerializeField]
		protected Image icon;

		// Token: 0x040022A8 RID: 8872
		[SerializeField]
		protected TextMeshProUGUI nameText;

		// Token: 0x040022A9 RID: 8873
		[SerializeField]
		protected TextMeshProUGUI levelText;

		// Token: 0x040022AA RID: 8874
		[SerializeField]
		protected TextMeshProUGUI typeText;

		// Token: 0x040022AB RID: 8875
		[SerializeField]
		protected List<Image> levels;

		// Token: 0x040022AC RID: 8876
		[SerializeField]
		protected CommonCard commonCard;
	}
}
