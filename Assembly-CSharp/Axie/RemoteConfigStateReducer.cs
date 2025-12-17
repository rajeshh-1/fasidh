using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02001057 RID: 4183
	public class RemoteConfigStateReducer : BaseReducer
	{
		// Token: 0x0600818C RID: 33164 RVA: 0x00127668 File Offset: 0x00125868
		public RemoteConfigStateReducer() : base(RemoteConfigStateReducer.StateName, () => new RemoteConfigData())
		{
		}

		// Token: 0x0600818D RID: 33165 RVA: 0x00127694 File Offset: 0x00125894
		public override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			if (action.GetActionType() == FluxActions.Type.GetRemoteConfig)
			{
				ErrorMessage error = action.error;
				if (error != null && error.errorCode == 404)
				{
					HttpConstants.RemoteConfigUrlIndex++;
				}
				if (action.response.IsOk())
				{
					return JsonConvert.DeserializeObject<RemoteConfigData>(action.response, GameDefines.serializerSettings);
				}
			}
			return state;
		}

		// Token: 0x04003B38 RID: 15160
		public static readonly string StateName = HttpConstants.Current.profile + "_remote_config.json";
	}
}
