using System;
using System.Collections.Generic;
using Core;

namespace Axie
{
	// Token: 0x020010FA RID: 4346
	public class UserEsportData : PersistentData
	{
		// Token: 0x04003DC6 RID: 15814
		public List<AxieConfig> axieConfigs = new List<AxieConfig>();

		// Token: 0x04003DC7 RID: 15815
		public List<AxieConfig> normalConfigs = new List<AxieConfig>();
	}
}
