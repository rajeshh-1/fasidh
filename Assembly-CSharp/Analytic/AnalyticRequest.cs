using System;
using System.Collections.Generic;

namespace Analytic
{
	// Token: 0x0200019F RID: 415
	[Serializable]
	public class AnalyticRequest
	{
		// Token: 0x06000AB2 RID: 2738 RVA: 0x0001EBFD File Offset: 0x0001CDFD
		public AnalyticRequest(List<AnalyticEvent> listEvents)
		{
			this.events = listEvents;
		}

		// Token: 0x0400068C RID: 1676
		public List<AnalyticEvent> events;
	}
}
