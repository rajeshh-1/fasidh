using System;

namespace Axie
{
	// Token: 0x02000E6D RID: 3693
	public class StarterAxiesStageInfos : DataDict<StarterAxiesStageInfo>
	{
		// Token: 0x0600798E RID: 31118 RVA: 0x0010E3EE File Offset: 0x0010C5EE
		public StarterAxiesStageInfo Get(int axieId, int bodyStage)
		{
			return base.Get(string.Format("{0}_{1}", axieId, bodyStage));
		}
	}
}
