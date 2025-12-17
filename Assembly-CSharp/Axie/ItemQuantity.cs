using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010E6 RID: 4326
	public class ItemQuantity : IItemRef
	{
		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x060083F4 RID: 33780 RVA: 0x00130CCB File Offset: 0x0012EECB
		[JsonIgnore]
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x060083F5 RID: 33781 RVA: 0x00130CD3 File Offset: 0x0012EED3
		public ItemQuantity Clone()
		{
			return new ItemQuantity
			{
				itemId = this.itemId,
				quantity = this.quantity
			};
		}

		// Token: 0x04003DAA RID: 15786
		public string itemId;

		// Token: 0x04003DAB RID: 15787
		public int quantity;
	}
}
