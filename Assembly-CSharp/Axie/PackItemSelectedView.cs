using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000CC0 RID: 3264
	public class PackItemSelectedView : ItemView
	{
		// Token: 0x06007259 RID: 29273 RVA: 0x000FAF28 File Offset: 0x000F9128
		public void SetSelectedQuantity(int quantity)
		{
			this.txtQuantity.SafeText(string.Format("{0}x", quantity));
		}

		// Token: 0x0600725A RID: 29274 RVA: 0x000FAF45 File Offset: 0x000F9145
		public void ListenerClickRemoveItem()
		{
			Action<string> onRemoveItem = this.OnRemoveItem;
			if (onRemoveItem == null)
			{
				return;
			}
			onRemoveItem(this.item.id);
		}

		// Token: 0x04002FDD RID: 12253
		[SerializeField]
		private TextMeshProUGUI txtQuantity;

		// Token: 0x04002FDE RID: 12254
		public Action<string> OnRemoveItem;
	}
}
