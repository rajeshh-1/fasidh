using System;
using System.Collections.Generic;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x0200135D RID: 4957
	public class AxieShieldEventData : TrackEventData
	{
		// Token: 0x06008FCE RID: 36814 RVA: 0x001583E9 File Offset: 0x001565E9
		public AxieShieldEventData(AxieShield.DeviceFingerprintV1 finger)
		{
			this.action = "axie_shield";
			this.action_properties = new Dictionary<string, object>
			{
				{
					"shield",
					finger.ToString()
				}
			};
		}
	}
}
