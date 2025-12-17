using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001047 RID: 4167
	public class FriendOnlineStateReducer : TheReducer<FriendOnlinesData>
	{
		// Token: 0x06008164 RID: 33124 RVA: 0x00127019 File Offset: 0x00125219
		protected override FriendOnlinesData Reduce(FriendOnlinesData state, FluxAction action)
		{
			if (action.GetActionType() == FluxActions.Type.GetFriendsWithState && action.response.IsOk())
			{
				FriendOnlinesData friendOnlinesData = JsonConvert.DeserializeObject<FriendOnlinesData>(action.response);
				friendOnlinesData.MergeOld(state);
				return friendOnlinesData;
			}
			return state;
		}
	}
}
