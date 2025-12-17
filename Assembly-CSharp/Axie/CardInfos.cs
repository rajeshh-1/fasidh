using System;

namespace Axie
{
	// Token: 0x02000DF0 RID: 3568
	public class CardInfos : DataDict<CardInfo>
	{
		// Token: 0x060078A9 RID: 30889 RVA: 0x0010D5D8 File Offset: 0x0010B7D8
		public CardInfo Get(string abilityId, int stage)
		{
			CardInfo result;
			base.TryGet(string.Format("{0}-{1:D2}", abilityId, stage), out result);
			return result;
		}
	}
}
