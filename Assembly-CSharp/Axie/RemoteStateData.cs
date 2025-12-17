using System;

namespace Axie
{
	// Token: 0x02000A74 RID: 2676
	public class RemoteStateData : ResponseData, IUserData
	{
		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06006613 RID: 26131 RVA: 0x000CE6BC File Offset: 0x000CC8BC
		public string Id
		{
			get
			{
				return this.playerID;
			}
		}

		// Token: 0x06006614 RID: 26132 RVA: 0x000CE6C4 File Offset: 0x000CC8C4
		public static RemoteStateData Unknown()
		{
			return new RemoteStateData
			{
				state = "unknown"
			};
		}

		// Token: 0x06006615 RID: 26133 RVA: 0x000CE6D6 File Offset: 0x000CC8D6
		public static RemoteStateData Idle()
		{
			return new RemoteStateData
			{
				state = "idle"
			};
		}

		// Token: 0x06006616 RID: 26134 RVA: 0x000CE6E8 File Offset: 0x000CC8E8
		public bool isOnline()
		{
			return this.state != "idle" || DateTime.UtcNow.ToUnixTimeS() - this.lastTimeOnline < 60L;
		}

		// Token: 0x04002740 RID: 10048
		public string playerID;

		// Token: 0x04002741 RID: 10049
		public string state;

		// Token: 0x04002742 RID: 10050
		public string previousState;

		// Token: 0x04002743 RID: 10051
		public long lastTimeOnline;

		// Token: 0x04002744 RID: 10052
		public RemoteStateData.StateData data = new RemoteStateData.StateData();

		// Token: 0x04002745 RID: 10053
		public readonly RemoteStateData.BanData ban = new RemoteStateData.BanData();

		// Token: 0x02000A75 RID: 2677
		public class StateData
		{
			// Token: 0x04002746 RID: 10054
			public string connection;

			// Token: 0x04002747 RID: 10055
			public string mode;

			// Token: 0x04002748 RID: 10056
			public string challengee;

			// Token: 0x04002749 RID: 10057
			public string challenger;

			// Token: 0x0400274A RID: 10058
			public string friendID;
		}

		// Token: 0x02000A76 RID: 2678
		public class BanData
		{
			// Token: 0x0400274B RID: 10059
			public bool banStatus;

			// Token: 0x0400274C RID: 10060
			public long banUntil;
		}
	}
}
