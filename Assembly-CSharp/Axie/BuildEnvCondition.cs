using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000944 RID: 2372
	public class BuildEnvCondition : IAppCondition
	{
		// Token: 0x0600627B RID: 25211 RVA: 0x000C1C47 File Offset: 0x000BFE47
		public bool IsValid()
		{
			return this.envs.Contains(HttpConstants.Current.profile);
		}

		// Token: 0x040022FB RID: 8955
		public List<string> envs = new List<string>();
	}
}
