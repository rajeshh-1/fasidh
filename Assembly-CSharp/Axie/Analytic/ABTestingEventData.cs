using System;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x02001364 RID: 4964
	public class ABTestingEventData : TrackEventData
	{
		// Token: 0x06008FD5 RID: 36821 RVA: 0x001585A0 File Offset: 0x001567A0
		public ABTestingEventData(string feature, string scenarioId)
		{
			this.action = "abtest::" + feature + "::" + scenarioId;
		}
	}
}
