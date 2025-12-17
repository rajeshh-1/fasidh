using System;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000067 RID: 103
public class XpCapacityPopup : MonoBehaviour
{
	// Token: 0x06000223 RID: 547 RVA: 0x00008E3C File Offset: 0x0000703C
	public void Setup(AxieData data)
	{
		this.xpSlider.SafeValue((float)data.xp.todayGained / (float)data.xp.todayCap);
		this.tmpNumbers.SafeText(data.xp.todayGained.Format() + " / " + data.xp.todayCap.Format());
		this.sliderFillImage.SafeSprite((data.xp.todayGained < data.xp.todayCap) ? this.spriteGreen : this.spriteRed);
	}

	// Token: 0x04000111 RID: 273
	public TextMeshProUGUI tmpNumbers;

	// Token: 0x04000112 RID: 274
	public Slider xpSlider;

	// Token: 0x04000113 RID: 275
	public Sprite spriteRed;

	// Token: 0x04000114 RID: 276
	public Sprite spriteGreen;

	// Token: 0x04000115 RID: 277
	public Image sliderFillImage;
}
