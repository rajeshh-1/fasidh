using System;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x02001361 RID: 4961
	public class AnalyticEventDataOpponentInfo : TrackEventData
	{
		// Token: 0x06008FD2 RID: 36818 RVA: 0x0015853A File Offset: 0x0015673A
		public AnalyticEventDataOpponentInfo(string position)
		{
			this.action = "opponent_info";
			this.action_properties = new
			{
				position
			};
		}
	}
}
