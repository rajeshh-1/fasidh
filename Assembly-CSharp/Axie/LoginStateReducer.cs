using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001053 RID: 4179
	public class LoginStateReducer : BaseReducer
	{
		// Token: 0x06008180 RID: 33152 RVA: 0x001273F1 File Offset: 0x001255F1
		public LoginStateReducer() : base(LoginStateReducer.StateName, () => new LoginData())
		{
		}

		// Token: 0x06008181 RID: 33153 RVA: 0x00127420 File Offset: 0x00125620
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			FluxActions.Type actionType = action.GetActionType();
			if (actionType != FluxActions.Type.RestoreData)
			{
				switch (actionType)
				{
				case FluxActions.Type.RegisterByEmail:
				case FluxActions.Type.LoginByEmail:
				case FluxActions.Type.LoginAnonymous:
				case FluxActions.Type.LoginBySocial:
				case FluxActions.Type.AnonymousLinkEmail:
				case FluxActions.Type.LinkSocial:
				case FluxActions.Type.RefreshToken:
				case FluxActions.Type.Verify2FA:
					if (action.response.IsOk())
					{
						return JsonConvert.DeserializeObject<LoginData>(action.response) ?? state;
					}
					break;
				case FluxActions.Type.OverrideTokens:
					if (action.ContainsKey("accessToken"))
					{
						string accessToken = (string)action.SafeGet("accessToken", null);
						string refreshToken = (string)action.SafeGet("refreshToken", null);
						TokenPayload payload = LoginData.GetPayload(accessToken);
						return new LoginData
						{
							userID = payload.id,
							accessToken = accessToken,
							refreshToken = refreshToken,
							accessTokenExpiresAt = payload.exp.FromUnixTimeS(),
							accessTokenExpiresIn = (int)(payload.exp.FromUnixTimeS() - DateTime.UtcNow).TotalSeconds
						};
					}
					break;
				}
			}
			else if (action.ContainsKey(LoginStateReducer.StateName))
			{
				LoginData loginData = JsonConvert.DeserializeObject<LoginData>((string)action[LoginStateReducer.StateName], GameDefines.serializerSettings);
				if (loginData != null)
				{
					return loginData;
				}
			}
			return state;
		}

		// Token: 0x04003B32 RID: 15154
		public static readonly string StateName = HttpConstants.Current.profile + "_login.json";
	}
}
