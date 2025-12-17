using System;

namespace Core
{
	// Token: 0x02001392 RID: 5010
	public interface IAPIMiddleware
	{
		// Token: 0x060090C1 RID: 37057
		void OnRequestPreBuild(APIRequest request);

		// Token: 0x060090C2 RID: 37058
		void OnRequestPreSend(APIRequest request);

		// Token: 0x060090C3 RID: 37059
		void OnRequestPostSend(APIRequest request);

		// Token: 0x060090C4 RID: 37060
		void OnRequestCompleted(APIRequest request);
	}
}
