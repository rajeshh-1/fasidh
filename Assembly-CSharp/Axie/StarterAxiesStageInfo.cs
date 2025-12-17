using System;

namespace Axie
{
	// Token: 0x02000E6C RID: 3692
	public class StarterAxiesStageInfo : IIdentifiable
	{
		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x0600798C RID: 31116 RVA: 0x0010E3CC File Offset: 0x0010C5CC
		public string Id
		{
			get
			{
				return string.Format("{0}_{1}", this.axieId, this.bodyStage);
			}
		}

		// Token: 0x04003530 RID: 13616
		public int axieId;

		// Token: 0x04003531 RID: 13617
		public int bodyStage;

		// Token: 0x04003532 RID: 13618
		public string asset;

		// Token: 0x04003533 RID: 13619
		public int baseHp;

		// Token: 0x04003534 RID: 13620
		public int milestone1;

		// Token: 0x04003535 RID: 13621
		public string milestone1Reward;

		// Token: 0x04003536 RID: 13622
		public int milestone2;

		// Token: 0x04003537 RID: 13623
		public string milestone2Reward;

		// Token: 0x04003538 RID: 13624
		public int milestone3;

		// Token: 0x04003539 RID: 13625
		public string milestone3Reward;

		// Token: 0x0400353A RID: 13626
		public int milestone4;

		// Token: 0x0400353B RID: 13627
		public string milestone4Reward;
	}
}
