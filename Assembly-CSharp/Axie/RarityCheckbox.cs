using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000933 RID: 2355
	public class RarityCheckbox : MyToggle
	{
		// Token: 0x06006214 RID: 25108 RVA: 0x000C09E0 File Offset: 0x000BEBE0
		public void Setup(string theRarity, bool isTurnOn)
		{
			this.Rarity = theRarity;
			this.rarityImg.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/" + theRarity + ".png"));
			string text = I2L.SafeGet("rarity_" + theRarity.ToLower(), "rarity_" + theRarity.ToLower(), null);
			this.rarityTxt.SafeText(text);
			base.isOn = isTurnOn;
			this.OnValidate();
		}

		// Token: 0x040022AD RID: 8877
		[SerializeField]
		private Image rarityImg;

		// Token: 0x040022AE RID: 8878
		public TextMeshProUGUI rarityTxt;

		// Token: 0x040022AF RID: 8879
		[NonSerialized]
		public string Rarity;
	}
}
