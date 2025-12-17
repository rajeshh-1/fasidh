using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000918 RID: 2328
	public class CardPartEntry : MonoBehaviour
	{
		// Token: 0x06006180 RID: 24960 RVA: 0x000BE964 File Offset: 0x000BCB64
		public void SetInfo(Part part)
		{
			CardInfo cardInfo = CardInfoDictionary.Find(part.abilityId, part.stage);
			if (cardInfo != null)
			{
				CardVisualInfo visualInfo = cardInfo.GetVisualInfo(null, part.skin);
				this.nameText.SafeText(visualInfo.lName);
				this.energyText.SafeText((cardInfo.energy > 0) ? cardInfo.energy.ToString() : "");
				this.attackText.text = (cardInfo.attack.ToString() ?? "");
				this.defenseText.text = (cardInfo.defense.ToString() ?? "");
				this.healingText.text = (cardInfo.healing.ToString() ?? "");
				this.descriptionText.text = visualInfo.lDesc;
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(visualInfo.spriteName, delegate(string _, Sprite spr)
				{
					this.cardSmallImage.sprite = spr;
				}, null);
				return;
			}
			this.energyText.text = "";
			this.attackText.text = "";
			this.defenseText.text = "";
			this.healingText.text = "";
			this.descriptionText.text = "";
			this.cardSmallImage.sprite = null;
		}

		// Token: 0x04002243 RID: 8771
		[SerializeField]
		private Image cardSmallImage;

		// Token: 0x04002244 RID: 8772
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002245 RID: 8773
		[SerializeField]
		private TextMeshProUGUI energyText;

		// Token: 0x04002246 RID: 8774
		[SerializeField]
		private TextMeshProUGUI attackText;

		// Token: 0x04002247 RID: 8775
		[SerializeField]
		private TextMeshProUGUI defenseText;

		// Token: 0x04002248 RID: 8776
		[SerializeField]
		private TextMeshProUGUI healingText;

		// Token: 0x04002249 RID: 8777
		[SerializeField]
		private TextMeshProUGUI descriptionText;
	}
}
