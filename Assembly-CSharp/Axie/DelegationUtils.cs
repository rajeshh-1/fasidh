using System;

namespace Axie
{
	// Token: 0x02000ADF RID: 2783
	public class DelegationUtils
	{
		// Token: 0x06006849 RID: 26697 RVA: 0x000D73A2 File Offset: 0x000D55A2
		public static Ownership GetMyAxieOwnership(string axieId)
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(axieId);
			if (axieData == null)
			{
				return null;
			}
			return axieData.ownership;
		}

		// Token: 0x0600684A RID: 26698 RVA: 0x000D73BC File Offset: 0x000D55BC
		public static string GetPlayerName(string userId)
		{
			if (userId.IsNotOk())
			{
				return "";
			}
			string result = Utils.GetShortenName(userId, 3);
			LiteProfileData profile = LiteProfileDataCache.GetProfile(userId);
			if (profile != null)
			{
				result = profile.name;
			}
			return result;
		}

		// Token: 0x0600684B RID: 26699 RVA: 0x000D73F4 File Offset: 0x000D55F4
		public static string GetDelegationMessage(AxieData axieData, bool coloringTime = false)
		{
			if (axieData != null && axieData.ownership != null)
			{
				DateTime dateTime = TimestampUtils.FromSeconds(axieData.ownership.ExpiredTime);
				string text = TimestampUtils.Format_Event(dateTime, "");
				string delegationOtherId = axieData.GetDelegationOtherId();
				string playerName = DelegationUtils.GetPlayerName(delegationOtherId);
				if (coloringTime)
				{
					double totalHours = TimestampUtils.Offset_Hours(dateTime, DateTime.UtcNow);
					text = TimestampUtils.TimeColoring(text, totalHours);
				}
				string key;
				if (delegationOtherId.IsOk())
				{
					key = (axieData.IsDelegating() ? "text_delegating_to_user" : "text_delegated_by_user");
				}
				else
				{
					key = (axieData.IsDelegating() ? "text_delegating_to_empty" : "text_delegated_by_empty");
				}
				return I2L.SafeGet(key, null, null).Replace("{user}", playerName).Replace("{time}", text);
			}
			return "";
		}

		// Token: 0x0600684C RID: 26700 RVA: 0x000D74B4 File Offset: 0x000D56B4
		public static string GetDelegationTooltip(AxieData axieData)
		{
			if (axieData != null && axieData.ownership != null)
			{
				DateTime from = TimestampUtils.FromSeconds(axieData.ownership.ExpiredTime);
				string text = TimestampUtils.Format_Remaining(from, DateTime.UtcNow, " ", 2);
				string delegationOtherId = axieData.GetDelegationOtherId();
				string playerName = DelegationUtils.GetPlayerName(delegationOtherId);
				double totalHours = TimestampUtils.Offset_Hours(from, DateTime.UtcNow);
				text = TimestampUtils.TimeColoring(text, totalHours);
				string key;
				if (delegationOtherId.IsOk())
				{
					key = (axieData.IsDelegating() ? "tooltip_delegating_to_user" : "tooltip_delegated_by_user");
				}
				else
				{
					key = (axieData.IsDelegating() ? "tooltip_delegating_to_empty" : "tooltip_delegated_by_empty");
				}
				return I2L.SafeGet(key, null, null).Replace("{user}", playerName).Replace("{time}", text);
			}
			return "";
		}
	}
}
