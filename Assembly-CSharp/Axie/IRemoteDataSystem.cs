using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x02001086 RID: 4230
	public interface IRemoteDataSystem
	{
		// Token: 0x1700169E RID: 5790
		// (get) Token: 0x0600823E RID: 33342
		bool HasUpdate { get; }

		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x0600823F RID: 33343
		Dictionary<string, byte[]> Content { get; }

		// Token: 0x06008240 RID: 33344
		Task InitAsync();

		// Token: 0x06008241 RID: 33345
		Task<bool> CheckForUpdateAsync();

		// Token: 0x06008242 RID: 33346
		void DeleteObsoleteFilesExcept(string etag);

		// Token: 0x06008243 RID: 33347
		void ReleaseRawContent();
	}
}
