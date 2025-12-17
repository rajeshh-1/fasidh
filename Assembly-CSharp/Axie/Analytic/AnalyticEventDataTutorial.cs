using System;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x02001363 RID: 4963
	public class AnalyticEventDataTutorial : TrackEventData
	{
		// Token: 0x06008FD4 RID: 36820 RVA: 0x00158579 File Offset: 0x00156779
		public AnalyticEventDataTutorial(string tutorial_id, AnalyticEnums.ETutorialAction action)
		{
			this.action = action.ToString();
			this.action_properties = new
			{
				tutorial_id
			};
		}
	}
}
