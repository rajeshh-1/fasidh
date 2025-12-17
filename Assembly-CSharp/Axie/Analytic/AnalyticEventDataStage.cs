using System;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x02001362 RID: 4962
	public class AnalyticEventDataStage : TrackEventData
	{
		// Token: 0x06008FD3 RID: 36819 RVA: 0x00158559 File Offset: 0x00156759
		public AnalyticEventDataStage(int index, AnalyticEnums.EStageStatus status)
		{
			this.action = "data_stage";
			this.action_properties = new
			{
				index,
				status
			};
		}
	}
}
