using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200088A RID: 2186
	public class CardAttributeView : MonoBehaviour
	{
		// Token: 0x06005E8E RID: 24206 RVA: 0x000B4980 File Offset: 0x000B2B80
		public void Setup(Sprite abilitySprite, string attribute, bool isShowName)
		{
			string colorHexFromCardAttribute = GameDefines.GetColorHexFromCardAttribute(attribute);
			this.nameTxt.text = I2L.SafeGet("CardTag/card.tag." + attribute, "CardTag/card.tag." + attribute, null);
			this.nameTxt.color = ColorConstants.ColorFromHex(colorHexFromCardAttribute);
			this.nameTxt.SafeActive(isShowName);
			this.abilityImg.sprite = abilitySprite;
			if (this.layoutElement && this.parentRectTransform)
			{
				if (isShowName)
				{
					this.abilityImgRect.anchorMax = new Vector2(this.anchorIconXmax, this.abilityImgRect.anchorMax.y);
					this.layoutElement.preferredWidth = this.parentRectTransform.rect.height * this.attributeWidthHeightRatioWithName;
					return;
				}
				this.abilityImgRect.anchorMax = new Vector2(this.anchorNameXmax, this.abilityImgRect.anchorMax.y);
				this.layoutElement.preferredWidth = this.parentRectTransform.rect.height * this.attributeWidthHeightRatioWithoutName;
			}
		}

		// Token: 0x04001FD7 RID: 8151
		[SerializeField]
		private Image abilityImg;

		// Token: 0x04001FD8 RID: 8152
		[SerializeField]
		private RectTransform abilityImgRect;

		// Token: 0x04001FD9 RID: 8153
		[SerializeField]
		private TextMeshProUGUI nameTxt;

		// Token: 0x04001FDA RID: 8154
		[SerializeField]
		private RectTransform parentRectTransform;

		// Token: 0x04001FDB RID: 8155
		[SerializeField]
		private LayoutElement layoutElement;

		// Token: 0x04001FDC RID: 8156
		private readonly float attributeWidthHeightRatioWithName = 2.8f;

		// Token: 0x04001FDD RID: 8157
		private readonly float attributeWidthHeightRatioWithoutName = 1.2f;

		// Token: 0x04001FDE RID: 8158
		private float anchorIconXmax = 0.308f;

		// Token: 0x04001FDF RID: 8159
		private float anchorNameXmax = 0.922f;
	}
}
