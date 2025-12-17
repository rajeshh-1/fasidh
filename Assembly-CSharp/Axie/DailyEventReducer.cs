using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001046 RID: 4166
	public class DailyEventReducer : TheReducer<UserDailyEventResponseData>
	{
		// Token: 0x06008162 RID: 33122 RVA: 0x00126F54 File Offset: 0x00125154
		protected override UserDailyEventResponseData Reduce(UserDailyEventResponseData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.GetUserDailyReward && actionType - FluxActions.Type.ClaimDailyReward > 1)
			{
				return state;
			}
			if (!action.response.IsOk())
			{
				return state;
			}
			string eventId = (string)action.requestData;
			UserDailyEventData userDailyEventData = JsonConvert.DeserializeObject<UserDailyEventData>(action.response);
			UserDailyEventResponseData userDailyEventResponseData = new UserDailyEventResponseData();
			userDailyEventData.eventId = eventId;
			if (state == null)
			{
				state = new UserDailyEventResponseData();
				state.userDailyEventDatas.Add(userDailyEventData.eventId, userDailyEventData);
			}
			else
			{
				if (!state.userDailyEventDatas.ContainsKey(userDailyEventData.eventId))
				{
					state.userDailyEventDatas.Add(userDailyEventData.eventId, new UserDailyEventData());
				}
				state.userDailyEventDatas[userDailyEventData.eventId] = userDailyEventData;
			}
			userDailyEventResponseData.userDailyEventDatas = state.userDailyEventDatas;
			return userDailyEventResponseData;
		}
	}
}
