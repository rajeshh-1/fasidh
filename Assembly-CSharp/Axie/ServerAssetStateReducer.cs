using System;
using System.Linq;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001059 RID: 4185
	public class ServerAssetStateReducer : TheReducer<ServerAssetData>
	{
		// Token: 0x06008192 RID: 33170 RVA: 0x0012771C File Offset: 0x0012591C
		protected override ServerAssetData Reduce(ServerAssetData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.RestoreData)
			{
				if (actionType == FluxActions.Type.CheckServerAssetVersion)
				{
					if (action.response.IsOk())
					{
						ServerAssetData serverAssetData = JsonConvert.DeserializeObject<ServerAssetData>(action.response);
						serverAssetData.items = serverAssetData.items.Union(state.items).ToList<ServerAssetInfo>();
						return serverAssetData;
					}
				}
			}
			else if (action.ContainsKey(TheReducer<ServerAssetData>.StateName))
			{
				ServerAssetData serverAssetData2 = JsonConvert.DeserializeObject<ServerAssetData>((string)action[TheReducer<ServerAssetData>.StateName], GameDefines.serializerSettings);
				if (serverAssetData2 != null)
				{
					return serverAssetData2;
				}
			}
			return state;
		}
	}
}
