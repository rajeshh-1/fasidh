using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000994 RID: 2452
	public class RemoteConfigData : ResponseData
	{
		// Token: 0x060062FC RID: 25340 RVA: 0x000C519C File Offset: 0x000C339C
		public VersionData GetCurrentVersionData()
		{
			RuntimePlatform platform = Application.platform;
			if (platform <= RuntimePlatform.Android)
			{
				switch (platform)
				{
				case RuntimePlatform.OSXEditor:
					return this.osx;
				case RuntimePlatform.OSXPlayer:
					return this.osx;
				case RuntimePlatform.WindowsPlayer:
					return this.windows;
				case RuntimePlatform.OSXWebPlayer:
				case RuntimePlatform.OSXDashboardPlayer:
				case RuntimePlatform.WindowsWebPlayer:
				case (RuntimePlatform)6:
					break;
				case RuntimePlatform.WindowsEditor:
					return this.windows;
				case RuntimePlatform.IPhonePlayer:
					return this.ios;
				default:
					if (platform == RuntimePlatform.Android)
					{
						return this.android;
					}
					break;
				}
			}
			else
			{
				if (platform == RuntimePlatform.LinuxPlayer)
				{
					return this.linux;
				}
				if (platform == RuntimePlatform.LinuxEditor)
				{
					return this.linux;
				}
			}
			return null;
		}

		// Token: 0x04002503 RID: 9475
		public Env env;

		// Token: 0x04002504 RID: 9476
		public MaintenanceData sm;

		// Token: 0x04002505 RID: 9477
		public VersionData android;

		// Token: 0x04002506 RID: 9478
		public VersionData ios;

		// Token: 0x04002507 RID: 9479
		public VersionData linux;

		// Token: 0x04002508 RID: 9480
		public VersionData osx;

		// Token: 0x04002509 RID: 9481
		public VersionData windows;
	}
}
