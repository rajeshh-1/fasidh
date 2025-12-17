using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000ABD RID: 2749
	public class ResourceView : MonoBehaviour
	{
		// Token: 0x060067C4 RID: 26564 RVA: 0x000D5888 File Offset: 0x000D3A88
		private void OnValidate()
		{
			if (this.itemView == null)
			{
				this.itemView = base.GetComponentInChildren<ItemView>();
			}
		}

		// Token: 0x060067C5 RID: 26565 RVA: 0x000D58A0 File Offset: 0x000D3AA0
		public void Setup(string itemID, int quantity, int quantityNew)
		{
			this.itemView.Setup(new UserItem
			{
				itemID = itemID,
				quantity = quantity
			});
			this.itemView.SetQuantityColor((quantityNew < 0) ? this.colorLack : this.colorNormal);
			this.tmpQuantityFrom.SafeText(quantity);
			this.tmpQuantityTo.SafeText(quantityNew);
			this.tmpQuantityTo.SafeActive(quantityNew >= 0);
		}

		// Token: 0x040028EE RID: 10478
		public Color colorNormal = Color.white;

		// Token: 0x040028EF RID: 10479
		public Color colorLack = Color.red;

		// Token: 0x040028F0 RID: 10480
		public ItemView itemView;

		// Token: 0x040028F1 RID: 10481
		public TextMeshProUGUI tmpQuantityFrom;

		// Token: 0x040028F2 RID: 10482
		public TextMeshProUGUI tmpQuantityTo;
	}
}
