using System;
using System.Numerics;
using AxieMixer.Unity.Helper;

namespace Axie
{
	// Token: 0x02000EAE RID: 3758
	public static class StarterAxieInfoExt
	{
		// Token: 0x06007A44 RID: 31300 RVA: 0x0010FE65 File Offset: 0x0010E065
		public static BigInteger GeneBigInt(this StarterAxieInfo info)
		{
			return GeneStore.ParseGene(info.genes);
		}

		// Token: 0x06007A45 RID: 31301 RVA: 0x0010FE72 File Offset: 0x0010E072
		public static StarterSpineAnimMixConfig GetMixAnimConfig(this StarterAxiesStageInfo info)
		{
			return Locators.DataSystem.Get<StarterSpineAnimMixConfigs>(null).Get(info.axieId, info.bodyStage);
		}
	}
}
