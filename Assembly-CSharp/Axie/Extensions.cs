using System;

namespace Axie
{
	// Token: 0x02000A73 RID: 2675
	public static class Extensions
	{
		// Token: 0x0600660F RID: 26127 RVA: 0x000CE62C File Offset: 0x000CC82C
		public static bool isInQueue(this RemoteStateData type)
		{
			return type != null && !string.IsNullOrEmpty(type.state) && type.state.StartsWith("queu");
		}

		// Token: 0x06006610 RID: 26128 RVA: 0x000CE650 File Offset: 0x000CC850
		public static bool isInGame(this RemoteStateData type)
		{
			return type != null && !string.IsNullOrEmpty(type.state) && type.state.StartsWith("in_game_");
		}

		// Token: 0x06006611 RID: 26129 RVA: 0x000CE674 File Offset: 0x000CC874
		public static bool isPvE(this RemoteStateData type)
		{
			return type != null && !string.IsNullOrEmpty(type.state) && type.state.EndsWith("_pve");
		}

		// Token: 0x06006612 RID: 26130 RVA: 0x000CE698 File Offset: 0x000CC898
		public static bool isPvP(this RemoteStateData type)
		{
			return type != null && !string.IsNullOrEmpty(type.state) && type.state.EndsWith("_pvp");
		}
	}
}
