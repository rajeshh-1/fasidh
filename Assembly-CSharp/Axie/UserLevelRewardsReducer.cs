using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001078 RID: 4216
	public class UserLevelRewardsReducer : TheReducer<UserLevelRewardsData>
	{
		// Token: 0x06008205 RID: 33285 RVA: 0x00128D7C File Offset: 0x00126F7C
		protected override UserLevelRewardsData Reduce(UserLevelRewardsData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.GetUserLevelRewards)
			{
				if (actionType != FluxActions.Type.ClaimUserLevelRewards)
				{
				}
			}
			else if (action.response.IsOk())
			{
				UserLevelRewardsData userLevelRewardsData = JsonConvert.DeserializeObject<UserLevelRewardsData>(action.response);
				if (userLevelRewardsData != null)
				{
					userLevelRewardsData.MergeOld(state);
					UserLevelRewardsReducer.LoadPages(userLevelRewardsData);
					return userLevelRewardsData;
				}
			}
			return state;
		}

		// Token: 0x06008206 RID: 33286 RVA: 0x00128DCC File Offset: 0x00126FCC
		private static void LoadPages(UserLevelRewardsData data)
		{
			Range range = data.Range;
			if (range.hasNext)
			{
				GameServerAPI.Dispatch(FluxActions.GetUserLevelRewards(range.offset + range.limit, range.limit));
			}
		}
	}
}
