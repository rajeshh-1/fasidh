using System;
using Newtonsoft.Json.Linq;

namespace Axie
{
	// Token: 0x02001008 RID: 4104
	public static class FluxActionExt
	{
		// Token: 0x06008064 RID: 32868 RVA: 0x0012354C File Offset: 0x0012174C
		public static int GetTotalItem(this FluxAction action)
		{
			int result;
			try
			{
				result = JObject.Parse(action.response)["_metadata"].ToObject<Range>().total;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
				result = 0;
			}
			return result;
		}
	}
}
