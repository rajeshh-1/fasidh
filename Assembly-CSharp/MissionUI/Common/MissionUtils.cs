using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Axie;

namespace MissionUI.Common
{
	// Token: 0x020000DD RID: 221
	public static class MissionUtils
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x000126A8 File Offset: 0x000108A8
		public static string GetActionSpriteNames(string type)
		{
			Env.Mission mission = HttpConstants.Current.mission;
			foreach (KeyValuePair<string, string> keyValuePair in mission.customActionSpriteNames)
			{
				if (Regex.IsMatch(type, keyValuePair.Key))
				{
					return keyValuePair.Value;
				}
			}
			return mission.fallbackActionSpriteName;
		}
	}
}
