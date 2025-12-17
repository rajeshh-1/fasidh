using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001049 RID: 4169
	public class FriendsStateReducer : TheReducer<FriendsData>
	{
		// Token: 0x06008167 RID: 33127 RVA: 0x00127058 File Offset: 0x00125258
		protected override FriendsData Reduce(FriendsData state, FluxAction action)
		{
			switch (action.GetActionType())
			{
			case FluxActions.Type.GetFriends:
				if (action.response.IsOk())
				{
					return JsonConvert.DeserializeObject<FriendsData>(action.response, GameDefines.serializerSettings);
				}
				break;
			case FluxActions.Type.GetFriend:
			case FluxActions.Type.AddFriend:
			case FluxActions.Type.AcceptFriend:
				if (action.response.IsOk())
				{
					FriendEntry item = JsonConvert.DeserializeObject<FriendEntry>(action.response, GameDefines.serializerSettings);
					UserResponseData<FriendEntry> userResponseData = new FriendsData().Add(item);
					userResponseData.MergeOld(state);
					return userResponseData as FriendsData;
				}
				break;
			case FluxActions.Type.Unfriend:
			case FluxActions.Type.RejectFriend:
				if (action.error == null)
				{
					object obj;
					action.TryGetValue("friendID", out obj);
					string friendId = ((obj != null) ? obj.ToString() : null) ?? "";
					UserResponseData<FriendEntry> userResponseData2 = new FriendsData().MergeOld(state);
					userResponseData2.RemoveAll((FriendEntry x) => x.friendId == friendId);
					return userResponseData2 as FriendsData;
				}
				break;
			case FluxActions.Type.RejectAllFriendRequests:
				if (action.error == null)
				{
					FriendsData friendsData = new FriendsData();
					friendsData.MergeOld(state);
					friendsData.RemoveAll((FriendEntry x) => !x.isMyRequest && x.friendStatus == FriendStatus.Pending);
					return friendsData;
				}
				break;
			case FluxActions.Type.BlockUser:
				if (action.error == null)
				{
					object obj2;
					action.TryGetValue("userID", out obj2);
					string userID = ((obj2 != null) ? obj2.ToString() : null) ?? "";
					UserResponseData<FriendEntry> userResponseData3 = new FriendsData().MergeOld(state);
					userResponseData3.RemoveAll((FriendEntry x) => x.friendId == userID);
					return userResponseData3 as FriendsData;
				}
				break;
			}
			return state;
		}
	}
}
