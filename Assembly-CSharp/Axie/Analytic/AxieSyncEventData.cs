using System;
using System.Collections.Generic;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x0200135E RID: 4958
	public class AxieSyncEventData : TrackEventData
	{
		// Token: 0x06008FCF RID: 36815 RVA: 0x00158420 File Offset: 0x00156620
		public AxieSyncEventData(string address)
		{
			string value = HttpConstants.Current.analytic.hashAddress ? address.sha256WithSalt("eohteaxDtVBDcDfdJVUC") : address;
			this.action = "axie_sync";
			this.action_properties = new Dictionary<string, object>
			{
				{
					"ronin_address",
					value
				}
			};
		}
	}
}
