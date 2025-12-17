using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000942 RID: 2370
	public class BattleBGMusicConfig : ConfigData
	{
		// Token: 0x06006276 RID: 25206 RVA: 0x000C1B54 File Offset: 0x000BFD54
		public string GetBattleBG(string gameMode)
		{
			string result;
			if (!string.IsNullOrEmpty(gameMode) && this.overrideBGs.TryGetValue(gameMode, out result))
			{
				return result;
			}
			return this.defaultBG;
		}

		// Token: 0x06006277 RID: 25207 RVA: 0x000C1B84 File Offset: 0x000BFD84
		public string GetBattleMusic(string gameMode)
		{
			string result;
			if (!string.IsNullOrEmpty(gameMode) && this.overrideMusics.TryGetValue(gameMode, out result))
			{
				return result;
			}
			return this.defaultMusic;
		}

		// Token: 0x040022F4 RID: 8948
		public string defaultBG = "battle-bg/arena";

		// Token: 0x040022F5 RID: 8949
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Reuse)]
		public Dictionary<string, string> overrideBGs = new Dictionary<string, string>();

		// Token: 0x040022F6 RID: 8950
		public string defaultMusic = "music/pvp";

		// Token: 0x040022F7 RID: 8951
		public string bloodmoonMusic = "music/lunar_bloodmoon";

		// Token: 0x040022F8 RID: 8952
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Reuse)]
		public Dictionary<string, string> overrideMusics = new Dictionary<string, string>();
	}
}
