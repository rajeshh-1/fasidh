using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000ABF RID: 2751
	public static class DailyEventService
	{
		// Token: 0x060067CC RID: 26572 RVA: 0x000D5A55 File Offset: 0x000D3C55
		public static IEnumerator GetUserDataDaily()
		{
			List<DailyLoginInfoItem> listEventDailyDataAvailable = DailyEventService.GetListEventDailyDataAvailable();
			int totalEvent = listEventDailyDataAvailable.Count;
			Action<FluxAction> <>9__1;
			foreach (DailyLoginInfoItem dailyLoginInfoItem in listEventDailyDataAvailable)
			{
				FluxAction userDailyReward = FluxActions.GetUserDailyReward(dailyLoginInfoItem.eventID);
				Action<FluxAction> callback;
				if ((callback = <>9__1) == null)
				{
					callback = (<>9__1 = delegate(FluxAction action)
					{
						int totalEvent = totalEvent;
						totalEvent--;
					});
				}
				GameServerAPI.Dispatch(userDailyReward, callback);
			}
			yield return new WaitUntil(() => totalEvent == 0);
			yield break;
		}

		// Token: 0x060067CD RID: 26573 RVA: 0x000D5A60 File Offset: 0x000D3C60
		public static void ReclaimDailyReward(long date, string eventId, Action onComplete)
		{
			UnitySingleton<UIManager>.instance.ShowLoading("ReclaimDailyReward", -1f, null);
			GameServerAPI.Dispatch(FluxActions.ReclaimDailyReward(date, eventId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("ReclaimDailyReward");
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				Action onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
			});
		}

		// Token: 0x060067CE RID: 26574 RVA: 0x000D5AA8 File Offset: 0x000D3CA8
		public static void ClaimDailyReward(string dayId, string eventId, Action onComplete)
		{
			UnitySingleton<UIManager>.instance.ShowLoading("ClaimDailyReward", -1f, null);
			GameServerAPI.Dispatch(FluxActions.ClaimDailyReward(dayId, eventId), delegate(FluxAction action)
			{
				UnitySingleton<UIManager>.instance.HideLoading("ClaimDailyReward");
				if (!action.response.IsOk())
				{
					UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.error, action.error.errorMessage2L, true, null, true);
					return;
				}
				Action onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
			});
		}

		// Token: 0x060067CF RID: 26575 RVA: 0x000D5AF0 File Offset: 0x000D3CF0
		public static UserDailyEventData GetDailyEventAvailable()
		{
			List<DailyLoginInfoItem> listEventDailyDataAvailable = DailyEventService.GetListEventDailyDataAvailable();
			using (Dictionary<string, UserDailyEventData>.Enumerator enumerator = GameServerAPI.DailyEventData.userDailyEventDatas.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, UserDailyEventData> keyValuePair = enumerator.Current;
					if (listEventDailyDataAvailable.Find((DailyLoginInfoItem r) => r.eventID == keyValuePair.Key) != null)
					{
						if (keyValuePair.Value.items.Any((UserDailyEventDetail r) => r.status == DailyRewardState.Claimable))
						{
							return keyValuePair.Value;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060067D0 RID: 26576 RVA: 0x000D5BAC File Offset: 0x000D3DAC
		public static DailyLoginInfoItem GetConfigDailyDataByEventId(string eventId)
		{
			return Locator<DataSystem>.Instance.Get<DailyLoginInfo>(null).FirstOrDefault((DailyLoginInfoItem r) => r.eventID == eventId);
		}

		// Token: 0x060067D1 RID: 26577 RVA: 0x000D5BE4 File Offset: 0x000D3DE4
		public static List<DailyLoginInfoItem> GetListEventDailyDataAvailable()
		{
			long dateTimeNow = DateTime.UtcNow.ToUnixTimeS();
			List<DailyLoginInfoItem> list = Locator<DataSystem>.Instance.Get<DailyLoginInfo>(null).ToList<DailyLoginInfoItem>();
			list.RemoveAll((DailyLoginInfoItem data) => data.eventTo < dateTimeNow || data.eventFrom > dateTimeNow);
			list.RemoveAll(delegate(DailyLoginInfoItem data)
			{
				if (string.IsNullOrEmpty(data.requiredItem))
				{
					return false;
				}
				UserItem userItem = GameServerAPI.UserItems.Find(data.requiredItem);
				return userItem == null || userItem.quantity == 0;
			});
			return list;
		}
	}
}
