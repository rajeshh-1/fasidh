using System;
using System.Numerics;
using AxieMixer.Unity.Helper;

namespace Axie
{
	// Token: 0x02000EFE RID: 3838
	public class FighterInHistory
	{
		// Token: 0x170015B7 RID: 5559
		// (get) Token: 0x06007BDD RID: 31709 RVA: 0x00114CBE File Offset: 0x00112EBE
		public BigInteger geneBigInt
		{
			get
			{
				return GeneStore.ParseGene(this.gene);
			}
		}

		// Token: 0x170015B8 RID: 5560
		// (get) Token: 0x06007BDE RID: 31710 RVA: 0x00114CCB File Offset: 0x00112ECB
		public string packedId
		{
			get
			{
				return BaseAxieData.ToPackedId(this.axie_type, this.axie_id, this.user_id);
			}
		}

		// Token: 0x040036B5 RID: 14005
		public string gene;

		// Token: 0x040036B6 RID: 14006
		public long axie_id;

		// Token: 0x040036B7 RID: 14007
		public object axie_type;

		// Token: 0x040036B8 RID: 14008
		public string user_id;
	}
}
