using System;

namespace Axie
{
	// Token: 0x02000E6E RID: 3694
	public class StarterAxiesUpgradingMaterialInfo : IItemPackRef
	{
		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06007990 RID: 31120 RVA: 0x0010E414 File Offset: 0x0010C614
		public string ItemPackId
		{
			get
			{
				return this.materialPackRequired;
			}
		}

		// Token: 0x0400353C RID: 13628
		public AxieClass @class;

		// Token: 0x0400353D RID: 13629
		public int currentStage;

		// Token: 0x0400353E RID: 13630
		public string upgradeAction;

		// Token: 0x0400353F RID: 13631
		public string materialPackRequired;
	}
}
