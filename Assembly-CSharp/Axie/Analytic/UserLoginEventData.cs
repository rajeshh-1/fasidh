using System;
using System.Collections.Generic;
using Analytic;

namespace Axie.Analytic
{
	// Token: 0x0200135F RID: 4959
	public class UserLoginEventData : IdentifyEventData
	{
		// Token: 0x06008FD0 RID: 36816 RVA: 0x00158478 File Offset: 0x00156678
		public UserLoginEventData(UserLoginSignal signal)
		{
			string value = HttpConstants.Current.analytic.hashAddress ? signal.roninAddress.sha256WithSalt("eohteaxDtVBDcDfdJVUC") : signal.roninAddress;
			this.user_properties = new Dictionary<string, object>
			{
				{
					"ronin_address",
					value
				},
				{
					"language",
					signal.language
				},
				{
					"quality",
					signal.quality
				},
				{
					"avatar",
					signal.avatar
				},
				{
					"border",
					signal.border
				}
			};
		}
	}
}
