using System;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000FB7 RID: 4023
	public class MergeRemoteConfigJob : Job
	{
		// Token: 0x06007EC7 RID: 32455 RVA: 0x0011C88D File Offset: 0x0011AA8D
		public MergeRemoteConfigJob(string jsonContent)
		{
			this.jsonContent = jsonContent;
		}

		// Token: 0x06007EC8 RID: 32456 RVA: 0x0011C89C File Offset: 0x0011AA9C
		protected override void Execute()
		{
			RemoteConfigData remoteConfigData = new RemoteConfigData
			{
				env = HttpConstants.CloneBuiltin()
			};
			JsonConvert.PopulateObject(this.jsonContent, remoteConfigData);
			HttpConstants.Current = remoteConfigData.env;
		}

		// Token: 0x04003903 RID: 14595
		private string jsonContent;
	}
}
