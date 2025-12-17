using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001141 RID: 4417
	public struct HSBC : IEquatable<HSBC>
	{
		// Token: 0x1700171E RID: 5918
		// (get) Token: 0x06008560 RID: 34144 RVA: 0x001348C3 File Offset: 0x00132AC3
		public float fHue
		{
			get
			{
				return Mathf.Clamp01((float)this.Hue / 100f);
			}
		}

		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06008561 RID: 34145 RVA: 0x001348D7 File Offset: 0x00132AD7
		public float fSaturation
		{
			get
			{
				return Mathf.Clamp01((float)(this.Saturation + 50) / 100f);
			}
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06008562 RID: 34146 RVA: 0x001348EE File Offset: 0x00132AEE
		public float fBrightness
		{
			get
			{
				return Mathf.Clamp01((float)(this.Brightness + 50) / 100f);
			}
		}

		// Token: 0x17001721 RID: 5921
		// (get) Token: 0x06008563 RID: 34147 RVA: 0x00134905 File Offset: 0x00132B05
		public float fContrast
		{
			get
			{
				return Mathf.Clamp01((float)(this.Contrast + 50) / 100f);
			}
		}

		// Token: 0x06008564 RID: 34148 RVA: 0x0013491C File Offset: 0x00132B1C
		public HSBC(int hue, int saturation, int brightness, int contrast)
		{
			this.Hue = hue;
			this.Saturation = saturation;
			this.Brightness = brightness;
			this.Contrast = contrast;
		}

		// Token: 0x06008565 RID: 34149 RVA: 0x0013493B File Offset: 0x00132B3B
		public bool Equals(HSBC other)
		{
			return this.Hue == other.Hue && this.Saturation == other.Saturation && this.Brightness == other.Brightness && this.Contrast == other.Contrast;
		}

		// Token: 0x04003EA0 RID: 16032
		public int Hue;

		// Token: 0x04003EA1 RID: 16033
		public int Saturation;

		// Token: 0x04003EA2 RID: 16034
		public int Brightness;

		// Token: 0x04003EA3 RID: 16035
		public int Contrast;
	}
}
