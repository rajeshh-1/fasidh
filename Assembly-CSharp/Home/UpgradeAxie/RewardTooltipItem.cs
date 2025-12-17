using System;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Home.UpgradeAxie
{
	// Token: 0x0200013B RID: 315
	public class RewardTooltipItem : MonoBehaviour, IItemView
	{
		// Token: 0x170003B3 RID: 947
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x000179CD File Offset: 0x00015BCD
		public Sprite Icon
		{
			set
			{
				this.imgIcon.sprite = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x000179DB File Offset: 0x00015BDB
		public string ItemName
		{
			set
			{
				this.txtName.SafeText(value);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (set) Token: 0x0600088A RID: 2186 RVA: 0x000179E9 File Offset: 0x00015BE9
		public string Quantity
		{
			set
			{
				this.txtQuantity.SafeText(value);
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x000179F7 File Offset: 0x00015BF7
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x000179FF File Offset: 0x00015BFF
		public ItemInfo Item { get; set; }

		// Token: 0x040004F6 RID: 1270
		[SerializeField]
		private Image imgIcon;

		// Token: 0x040004F7 RID: 1271
		[SerializeField]
		private TextMeshProUGUI txtName;

		// Token: 0x040004F8 RID: 1272
		[SerializeField]
		private TextMeshProUGUI txtQuantity;
	}
}
