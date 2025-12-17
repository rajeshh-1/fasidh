using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001055 RID: 4181
	public class ProfileStateReducer : BaseReducer
	{
		// Token: 0x06008186 RID: 33158 RVA: 0x0012759F File Offset: 0x0012579F
		public ProfileStateReducer() : base(ProfileStateReducer.StateName, () => new ProfileData())
		{
		}

		// Token: 0x06008187 RID: 33159 RVA: 0x001275CC File Offset: 0x001257CC
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.RestoreData)
			{
				if (actionType - FluxActions.Type.CreateProfile <= 3)
				{
					if (action.response.IsOk())
					{
						ProfileData profileData = JsonConvert.DeserializeObject<ProfileData>(action.response);
						if (profileData == null)
						{
							return null;
						}
						return profileData.fixTier();
					}
				}
			}
			else if (action.ContainsKey(ProfileStateReducer.StateName))
			{
				return JsonConvert.DeserializeObject<ProfileData>((string)action[ProfileStateReducer.StateName], GameDefines.serializerSettings);
			}
			return state;
		}

		// Token: 0x04003B35 RID: 15157
		public static readonly string StateName = HttpConstants.Current.profile + "_profile.json";
	}
}
