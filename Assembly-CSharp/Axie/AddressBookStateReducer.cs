using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200103E RID: 4158
	public class AddressBookStateReducer : BaseReducer
	{
		// Token: 0x06008150 RID: 33104 RVA: 0x001268FD File Offset: 0x00124AFD
		public AddressBookStateReducer() : base(AddressBookStateReducer.StateName, () => new AddressBookData())
		{
		}

		// Token: 0x06008151 RID: 33105 RVA: 0x0012692C File Offset: 0x00124B2C
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType <= FluxActions.Type.GetSeasonLeaderboard)
			{
				if (actionType != FluxActions.Type.RestoreData)
				{
					if (actionType - FluxActions.Type.GetLeaderboard <= 1)
					{
						if (action.response.IsOk())
						{
							LeaderboardData leaderboardData = JsonConvert.DeserializeObject<LeaderboardData>(action.response, GameDefines.serializerSettings);
							if (leaderboardData != null && leaderboardData.Items.Count > 0)
							{
								AddressBookData oldData = (AddressBookData)state;
								AddressBookData addressBookData = new AddressBookData();
								foreach (RankProfileData rankProfileData in leaderboardData.Items)
								{
									rankProfileData.fixTier();
									if (rankProfileData.userID.IsOk())
									{
										rankProfileData.lastUpdate = DateTime.UtcNow.ToUnixTimeS();
										addressBookData.items.AddIfNotExist(rankProfileData.userID, rankProfileData);
									}
								}
								addressBookData.MergeOld(oldData);
								return addressBookData;
							}
						}
					}
				}
				else if (action.ContainsKey(AddressBookStateReducer.StateName))
				{
					AddressBookData addressBookData2 = JsonConvert.DeserializeObject<AddressBookData>((string)action[AddressBookStateReducer.StateName], GameDefines.serializerSettings);
					if (addressBookData2 != null)
					{
						return addressBookData2;
					}
				}
			}
			else if (actionType != FluxActions.Type.GetMyProfile)
			{
				if (actionType == FluxActions.Type.GetProfile)
				{
					if (action.response.IsOk())
					{
						ProfileData profileData = JsonConvert.DeserializeObject<ProfileData>(action.response);
						if (profileData != null)
						{
							profileData.fixTier();
						}
						if (profileData != null && profileData.userID.IsOk())
						{
							profileData.lastUpdate = DateTime.UtcNow.ToUnixTimeS();
							AddressBookData addressBookData3 = new AddressBookData();
							addressBookData3.items.Add(profileData.userID, profileData);
							AddressBookData oldData2 = (AddressBookData)state;
							addressBookData3.MergeOld(oldData2);
							return addressBookData3;
						}
					}
				}
			}
			else if (action.response.IsOk())
			{
				ProfileData profileData2 = JsonConvert.DeserializeObject<ProfileData>(action.response);
				if (profileData2 != null)
				{
					profileData2.fixTier();
				}
				AddressBookData addressBookData4 = new AddressBookData();
				addressBookData4.items.Add(profileData2.userID, profileData2);
				AddressBookData oldData3 = (AddressBookData)state;
				addressBookData4.MergeOld(oldData3);
				return addressBookData4;
			}
			return state;
		}

		// Token: 0x04003B21 RID: 15137
		public static readonly string StateName = HttpConstants.Current.profile + "_address_book.json";
	}
}
