using System;

namespace Axie
{
	// Token: 0x02000B01 RID: 2817
	public class AxieFilterByMorphable : DataFilterRule<AxieData>
	{
		// Token: 0x060068F2 RID: 26866 RVA: 0x000D9987 File Offset: 0x000D7B87
		public override bool IsMatch(AxieData item)
		{
			return item.CanMorph();
		}
	}
}
