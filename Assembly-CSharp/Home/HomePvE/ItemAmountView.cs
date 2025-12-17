using System;
using Axie;
using TMPro;
using UnityEngine;

namespace Home.HomePvE
{
	// Token: 0x02000186 RID: 390
	public class ItemAmountView : MonoBehaviour
	{
		// Token: 0x06000A2B RID: 2603 RVA: 0x0001CFB8 File Offset: 0x0001B1B8
		public void Setup(ItemInfo theItem, int defaultValue = 0)
		{
			this.item = theItem;
			this.itemView.Setup(this.item);
			this.value = defaultValue;
			this.tmpQuantity.SafeText(this.value);
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0001CFEF File Offset: 0x0001B1EF
		public void ClickAdd()
		{
			if (!this.increasable)
			{
				return;
			}
			this.value++;
			this.tmpQuantity.SafeText(this.value);
			Action<ItemAmountView> onChange = this.OnChange;
			if (onChange == null)
			{
				return;
			}
			onChange(this);
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0001D02F File Offset: 0x0001B22F
		public void ClickRemove()
		{
			if (this.value == 0)
			{
				return;
			}
			this.value--;
			this.tmpQuantity.SafeText(this.value);
			Action<ItemAmountView> onChange = this.OnChange;
			if (onChange == null)
			{
				return;
			}
			onChange(this);
		}

		// Token: 0x04000621 RID: 1569
		public ItemView itemView;

		// Token: 0x04000622 RID: 1570
		public TextMeshProUGUI tmpQuantity;

		// Token: 0x04000623 RID: 1571
		public int value;

		// Token: 0x04000624 RID: 1572
		public bool increasable = true;

		// Token: 0x04000625 RID: 1573
		public ItemInfo item;

		// Token: 0x04000626 RID: 1574
		public Action<ItemAmountView> OnChange;
	}
}
