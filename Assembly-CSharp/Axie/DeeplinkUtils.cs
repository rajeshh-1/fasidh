using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02001161 RID: 4449
	public static class DeeplinkUtils
	{
		// Token: 0x060085DE RID: 34270 RVA: 0x00135C1B File Offset: 0x00133E1B
		public static string GenerateLinkLiveView(string userId)
		{
			return DeeplinkUtils.GenerateLink(new Dictionary<string, string>
			{
				{
					"f",
					"lv"
				},
				{
					"q",
					userId
				}
			}, null);
		}

		// Token: 0x060085DF RID: 34271 RVA: 0x00135C44 File Offset: 0x00133E44
		public static string GenerateLinkReplay(string battleUuid, string userId)
		{
			return DeeplinkUtils.GenerateLink(new Dictionary<string, string>
			{
				{
					"f",
					"rpl"
				},
				{
					"q",
					battleUuid
				},
				{
					"userId",
					userId
				}
			}, null);
		}

		// Token: 0x060085E0 RID: 34272 RVA: 0x00135C7C File Offset: 0x00133E7C
		public static string GenerateLink(Dictionary<string, string> paras, string deeplinkUrl = null)
		{
			if (deeplinkUrl == null)
			{
				deeplinkUrl = HttpConstants.Current.deeplinkUrl;
			}
			string text = "";
			int num = 0;
			foreach (KeyValuePair<string, string> keyValuePair in paras)
			{
				num++;
				text = text + keyValuePair.Key + "=" + keyValuePair.Value;
				if (num < paras.Count)
				{
					text += "&";
				}
			}
			return deeplinkUrl + text;
		}
	}
}
