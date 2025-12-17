using System;

namespace Axie
{
	// Token: 0x020010EC RID: 4332
	public class UserAxieAccessoryData : DataDict<AxieAccessory>
	{
		// Token: 0x06008403 RID: 33795 RVA: 0x00131019 File Offset: 0x0012F219
		public AxieAccessory Get(AxieData axieData)
		{
			return this.Get(axieData.id, axieData.axieType);
		}

		// Token: 0x06008404 RID: 33796 RVA: 0x0013102D File Offset: 0x0012F22D
		public AxieAccessory Get(long id, AxieType axieType)
		{
			if (axieType.IsStarter())
			{
				return null;
			}
			return base.Get(id.ToString()) ?? AxieAccessory.kEmpty;
		}
	}
}
