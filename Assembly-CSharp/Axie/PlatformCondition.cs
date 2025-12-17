using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000946 RID: 2374
	public class PlatformCondition : IAppCondition
	{
		// Token: 0x0600627F RID: 25215 RVA: 0x000C1CA8 File Offset: 0x000BFEA8
		public bool IsValid()
		{
			RuntimePlatform platform = Application.platform;
			string text;
			switch (platform)
			{
			case RuntimePlatform.OSXEditor:
				text = "Mac";
				goto IL_6D;
			case RuntimePlatform.OSXPlayer:
				text = "Mac";
				goto IL_6D;
			case RuntimePlatform.WindowsPlayer:
				text = "Win";
				goto IL_6D;
			case RuntimePlatform.OSXWebPlayer:
			case RuntimePlatform.OSXDashboardPlayer:
			case RuntimePlatform.WindowsWebPlayer:
			case (RuntimePlatform)6:
				break;
			case RuntimePlatform.WindowsEditor:
				text = "Win";
				goto IL_6D;
			case RuntimePlatform.IPhonePlayer:
				text = "iOS";
				goto IL_6D;
			default:
				if (platform == RuntimePlatform.Android)
				{
					text = "Android";
					goto IL_6D;
				}
				break;
			}
			text = string.Empty;
			IL_6D:
			string item = text;
			return this.platforms.Contains(item);
		}

		// Token: 0x040022FE RID: 8958
		public List<string> platforms;
	}
}
