using System;

namespace Axie
{
	// Token: 0x02000D67 RID: 3431
	public class EndRewardItem : ItemView
	{
		// Token: 0x06007666 RID: 30310 RVA: 0x001075D4 File Offset: 0x001057D4
		public override void SetQuantity(int quantity)
		{
			this.tmpQuantity.SafeText("x" + quantity.Format());
			this.tmpQuantity.SafeActive(quantity >= 0);
		}
	}
}
