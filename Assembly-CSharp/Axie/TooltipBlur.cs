using System;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020010A1 RID: 4257
	public class TooltipBlur : MonoBehaviour
	{
		// Token: 0x060082CF RID: 33487 RVA: 0x0012BE60 File Offset: 0x0012A060
		private void Awake()
		{
			this.enableBlur = HttpConstants.Current.common.enableTooltipBlur;
			this.normalFaderImg.enabled = !this.enableBlur;
			this.blurFaderImg.enabled = this.enableBlur;
			this.blurFaderImg.color = HttpConstants.Current.common.tooltipBlurBaseColor;
		}

		// Token: 0x060082D0 RID: 33488 RVA: 0x0012BEC4 File Offset: 0x0012A0C4
		private void Update()
		{
			bool flag = TooltipView.getInstance().IsShowing && this.enableBlur;
			if (flag != this.wasToolTipShowing)
			{
				this.wasToolTipShowing = flag;
				this.OnTooltipVisibilityChanged(flag);
			}
		}

		// Token: 0x060082D1 RID: 33489 RVA: 0x0012BEFE File Offset: 0x0012A0FE
		private void OnTooltipVisibilityChanged(bool isShowing)
		{
			if (isShowing)
			{
				BlurRendererFeature.EnableBlur("tooltip", "tooltip");
				return;
			}
			BlurRendererFeature.DisableBlur("tooltip", "tooltip");
		}

		// Token: 0x04003C0E RID: 15374
		[SerializeField]
		private Image normalFaderImg;

		// Token: 0x04003C0F RID: 15375
		[SerializeField]
		private Image blurFaderImg;

		// Token: 0x04003C10 RID: 15376
		private bool wasToolTipShowing;

		// Token: 0x04003C11 RID: 15377
		private bool enableBlur;
	}
}
