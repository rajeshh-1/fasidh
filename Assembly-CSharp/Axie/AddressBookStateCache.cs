using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02001009 RID: 4105
	public class AddressBookStateCache
	{
		// Token: 0x06008065 RID: 32869 RVA: 0x00123598 File Offset: 0x00121798
		public static void GetProfile(string userId, UnityAction<IProfileData> callback)
		{
			if (string.IsNullOrEmpty(userId) || userId.Length != 36 || userId.Contains(' '))
			{
				UnityAction<IProfileData> callback2 = callback;
				if (callback2 == null)
				{
					return;
				}
				callback2(null);
				return;
			}
			else
			{
				IProfileData profile = GameServerAPI.AddressBookState.GetProfile(userId);
				long num = DateTime.UtcNow.ToUnixTimeS();
				if (profile == null || num - profile.lastUpdate > HttpConstants.Current.common.cacheProfileTimeout)
				{
					GameServerAPI.Dispatch(FluxActions.GetProfile(userId), delegate(FluxAction action)
					{
						profile = GameServerAPI.AddressBookState.GetProfile(userId);
						UnityAction<IProfileData> callback4 = callback;
						if (callback4 == null)
						{
							return;
						}
						callback4(profile);
					});
					return;
				}
				UnityAction<IProfileData> callback3 = callback;
				if (callback3 == null)
				{
					return;
				}
				callback3(profile);
				return;
			}
		}

		// Token: 0x06008066 RID: 32870 RVA: 0x00123670 File Offset: 0x00121870
		public static List<string> QuerySuggestFriends()
		{
			FriendsData friendState = GameServerAPI.FriendsState;
			AddressBookData addressBookState = GameServerAPI.AddressBookState;
			List<string> list = new List<string>();
			list.AddRange(from x in addressBookState.items
			select x.Key);
			list.RemoveAll((string x) => friendState.Items.Any((FriendEntry y) => y.friendId == x));
			list.Remove(GameServerAPI.LoginState.userID);
			return list.Distinct<string>().ToList<string>();
		}
	}
}
