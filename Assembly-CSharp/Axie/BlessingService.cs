using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000A55 RID: 2645
	public class BlessingService
	{
		// Token: 0x0600656C RID: 25964 RVA: 0x000CC4C0 File Offset: 0x000CA6C0
		public static bool shouldShowButton()
		{
			if (!HttpConstants.Current.common.enableBlessings)
			{
				return false;
			}
			DataSystem instance = Locator<DataSystem>.Instance;
			BlessingInfos source = instance.Get<BlessingInfos>(null);
			DataList<UserBlessing> dataList = instance.Get<UserBlessingData>(null);
			IEnumerable<BlessingInfo> source2 = from info in source
			where info != null && info.IsValid() && info.metadata.isDisplayOnInactive
			select info;
			return dataList.Count > 0 || source2.Any<BlessingInfo>();
		}
	}
}
