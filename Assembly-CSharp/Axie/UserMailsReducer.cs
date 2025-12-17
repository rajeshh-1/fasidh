using System;
using System.Collections.ObjectModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200107A RID: 4218
	public class UserMailsReducer : TheReducer<UserMailsData>
	{
		// Token: 0x06008209 RID: 33289 RVA: 0x00128E18 File Offset: 0x00127018
		protected override UserMailsData Reduce(UserMailsData state, FluxAction action)
		{
			if (action.GetActionType() == FluxActions.Type.GetMails && action.response.IsOk())
			{
				UserMailsData userMailsData = JsonConvert.DeserializeObject<UserMailsData>(action.response);
				if (userMailsData != null)
				{
					userMailsData.MergeOld(state);
					this.RemoveExpiredMail(userMailsData);
					UserMailsReducer.LoadPages(userMailsData);
					MailService.InjectMails(userMailsData);
					return userMailsData;
				}
			}
			return state;
		}

		// Token: 0x0600820A RID: 33290 RVA: 0x00128E6C File Offset: 0x0012706C
		private static void LoadPages(UserMailsData data)
		{
			Range range = data.Range;
			if (range.hasNext)
			{
				GameServerAPI.Dispatch(FluxActions.GetMails(range.offset + range.limit, range.limit));
			}
		}

		// Token: 0x0600820B RID: 33291 RVA: 0x00128EA8 File Offset: 0x001270A8
		private void RemoveExpiredMail(UserMailsData data)
		{
			ReadOnlyCollection<UserMail> items = data.Items;
			int i = 0;
			while (i < items.Count)
			{
				if (items[i].expiresAt - DateTime.UtcNow.ToUnixTimeS() <= 0L)
				{
					data.Remove(items[i].Id);
				}
				else
				{
					i++;
				}
			}
		}
	}
}
