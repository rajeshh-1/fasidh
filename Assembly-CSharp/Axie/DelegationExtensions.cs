using System;

namespace Axie
{
	// Token: 0x02000ADE RID: 2782
	public static class DelegationExtensions
	{
		// Token: 0x06006842 RID: 26690 RVA: 0x000D71FE File Offset: 0x000D53FE
		public static bool HasDelegation(this BaseAxieData axieData)
		{
			return axieData != null && axieData.ownership != null && (axieData.IsDelegating() || axieData.IsDelegated());
		}

		// Token: 0x06006843 RID: 26691 RVA: 0x000D7220 File Offset: 0x000D5420
		public static bool IsDelegating(this BaseAxieData axieData)
		{
			if (axieData == null || axieData.ownership == null)
			{
				return false;
			}
			double num = TimestampUtils.Offset_Milisecs(TimestampUtils.FromSeconds(axieData.ownership.ExpiredTime), DateTime.UtcNow);
			return axieData.ownership.delegatorID == axieData.userID && num > 0.0;
		}

		// Token: 0x06006844 RID: 26692 RVA: 0x000D727C File Offset: 0x000D547C
		public static bool IsDelegated(this BaseAxieData axieData)
		{
			if (axieData == null || axieData.ownership == null)
			{
				return false;
			}
			double num = TimestampUtils.Offset_Milisecs(TimestampUtils.FromSeconds(axieData.ownership.ExpiredTime), DateTime.UtcNow);
			return axieData.ownership.delegateeID == axieData.userID && num > 0.0;
		}

		// Token: 0x06006845 RID: 26693 RVA: 0x000D72D8 File Offset: 0x000D54D8
		public static string GetDelegationOtherId(this BaseAxieData axieData)
		{
			if (axieData == null || axieData.ownership == null)
			{
				return "";
			}
			if (axieData.userID == axieData.ownership.delegateeID)
			{
				return axieData.ownership.delegatorID;
			}
			if (axieData.userID == axieData.ownership.delegatorID)
			{
				return axieData.ownership.delegateeID;
			}
			return "";
		}

		// Token: 0x06006846 RID: 26694 RVA: 0x000D7343 File Offset: 0x000D5543
		public static bool IsDelegationExpired(this BaseAxieData axieData)
		{
			return axieData == null || axieData.ownership == null || TimestampUtils.Offset_Milisecs(TimestampUtils.FromSeconds(axieData.ownership.delegationExpireAt), DateTime.UtcNow) <= 0.0;
		}

		// Token: 0x06006847 RID: 26695 RVA: 0x000D737A File Offset: 0x000D557A
		public static long GetDelegationExpiredTime(this BaseAxieData axieData)
		{
			if (axieData == null || axieData.ownership == null)
			{
				return 0L;
			}
			return axieData.ownership.delegationExpireAt;
		}

		// Token: 0x06006848 RID: 26696 RVA: 0x000D7395 File Offset: 0x000D5595
		public static bool ShouldShowRCWarning(this AxieData axieData)
		{
			return ClientData.Delegation.HasWarning(axieData);
		}
	}
}
