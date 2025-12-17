using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001076 RID: 4214
	public class UserItemsReducer : TheReducer<UserItemsData>
	{
		// Token: 0x06008202 RID: 33282 RVA: 0x00128D28 File Offset: 0x00126F28
		protected override UserItemsData Reduce(UserItemsData state, FluxAction action)
		{
			if (action.GetActionType() == FluxActions.Type.GetUserItems && action.response.IsOk())
			{
				UserItemsData userItemsData = JsonConvert.DeserializeObject<UserItemsData>(action.response);
				state.AddOrReplace(userItemsData.Items);
				state.forceChanges = true;
			}
			return state;
		}
	}
}
