using System;

namespace Axie
{
	// Token: 0x02000E3F RID: 3647
	public class MetamorphClassMaterialInfos : DataDict<MetamorphClassMaterialInfo>
	{
		// Token: 0x0600793C RID: 31036 RVA: 0x0010DF28 File Offset: 0x0010C128
		public MetamorphClassMaterialInfo Get(AxieClass @class)
		{
			return base.Get(@class.ToString());
		}
	}
}
