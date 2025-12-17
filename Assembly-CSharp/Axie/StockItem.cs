using System;

namespace Axie
{
	// Token: 0x02000AD9 RID: 2777
	public class StockItem
	{
		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06006837 RID: 26679 RVA: 0x000D70FA File Offset: 0x000D52FA
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
		}

		// Token: 0x06006838 RID: 26680 RVA: 0x000D7102 File Offset: 0x000D5302
		public string QuantityToString()
		{
			if (this.QuantityToStringFunc != null)
			{
				return this.QuantityToStringFunc();
			}
			if (this.QuantityToStringFunc2 != null)
			{
				return this.QuantityToStringFunc2(this);
			}
			return string.Format("{0}", this.quantity);
		}

		// Token: 0x0400294E RID: 10574
		public string itemId;

		// Token: 0x0400294F RID: 10575
		public int quantity;

		// Token: 0x04002950 RID: 10576
		public int capacity;

		// Token: 0x04002951 RID: 10577
		public Func<string> QuantityToStringFunc;

		// Token: 0x04002952 RID: 10578
		public Func<StockItem, string> QuantityToStringFunc2;
	}
}
