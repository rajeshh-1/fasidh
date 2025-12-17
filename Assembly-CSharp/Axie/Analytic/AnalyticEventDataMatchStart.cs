using System;
using System.Collections.Generic;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x02001360 RID: 4960
	public class AnalyticEventDataMatchStart : TrackEventData
	{
		// Token: 0x06008FD1 RID: 36817 RVA: 0x00158510 File Offset: 0x00156710
		public AnalyticEventDataMatchStart(string theMode)
		{
			this.action = "match_start";
			this.action_properties = new Dictionary<string, object>
			{
				{
					"mode",
					theMode
				}
			};
		}
	}
}
