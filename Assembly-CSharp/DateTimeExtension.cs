using System;

// Token: 0x020000A1 RID: 161
public static class DateTimeExtension
{
	// Token: 0x0600030D RID: 781 RVA: 0x0000C030 File Offset: 0x0000A230
	public static long ToUnixTimeMS(this DateTime date)
	{
		DateTime d = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return Convert.ToInt64((date - d).TotalMilliseconds);
	}

	// Token: 0x0600030E RID: 782 RVA: 0x0000C064 File Offset: 0x0000A264
	public static DateTime FromUnixTimeMS(this long unixTime)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return dateTime.AddMilliseconds((double)unixTime);
	}

	// Token: 0x0600030F RID: 783 RVA: 0x0000C08C File Offset: 0x0000A28C
	public static DateTime FromUnixTimeMSLocal(this long unixTime)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
		return dateTime.AddMilliseconds((double)unixTime);
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
	public static long ToUnixTimeS(this DateTime date)
	{
		DateTime d = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return Convert.ToInt64((date - d).TotalSeconds);
	}

	// Token: 0x06000311 RID: 785 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
	public static DateTime FromUnixTimeS(this long unixTime)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return dateTime.AddSeconds((double)unixTime);
	}

	// Token: 0x06000312 RID: 786 RVA: 0x0000C110 File Offset: 0x0000A310
	public static DateTime FromUnixTimeSLocal(this long unixTime)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
		return dateTime.AddSeconds((double)unixTime);
	}
}
