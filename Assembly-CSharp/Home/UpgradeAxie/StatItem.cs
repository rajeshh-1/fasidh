using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.UpgradeAxie
{
	// Token: 0x0200013C RID: 316
	public class StatItem : MonoBehaviour
	{
		// Token: 0x0600088E RID: 2190 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00017A08 File Offset: 0x00015C08
		public void SetData(string statName, string statValue)
		{
			this.txtStatName.SafeText(statName);
			this.txtStatValue.SafeText(statValue);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00017A22 File Offset: 0x00015C22
		public void SetIcon(Sprite sprite)
		{
			if (this.imgIcon != null)
			{
				this.imgIcon.sprite = sprite;
			}
		}

		// Token: 0x040004FA RID: 1274
		[SerializeField]
		private Image imgIcon;

		// Token: 0x040004FB RID: 1275
		[SerializeField]
		private TextMeshProUGUI txtStatName;

		// Token: 0x040004FC RID: 1276
		[SerializeField]
		private TextMeshProUGUI txtStatValue;
	}
}
