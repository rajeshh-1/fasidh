using System;
using System.Collections.Generic;

namespace Home.RoguelikePVE
{
	// Token: 0x0200011B RID: 283
	public class RoguelikeConfig
	{
		// Token: 0x17000395 RID: 917
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0001635F File Offset: 0x0001455F
		public static string RiddleStatusCode_Prefix
		{
			get
			{
				return "Pve_Chimera_Card_Riddler_";
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00016366 File Offset: 0x00014566
		public static string RiddleStatusCode_Final
		{
			get
			{
				return "PveRiddle";
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001636D File Offset: 0x0001456D
		public static List<string> PrefixRiddlerFighterIds
		{
			get
			{
				return new List<string>
				{
					"DryadMage:"
				};
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00016380 File Offset: 0x00014580
		public static bool IsRiddlerFighter(string packedId)
		{
			foreach (string value in RoguelikeConfig.PrefixRiddlerFighterIds)
			{
				if (packedId.StartsWith(value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000163DC File Offset: 0x000145DC
		public static List<RiddlerFighterData> Datas
		{
			get
			{
				return new List<RiddlerFighterData>
				{
					new RiddlerFighterData
					{
						Index = 0,
						code = "Pve_Chimera_Card_Riddler_1",
						i2l_title_key = "pve_riddle_title_1",
						i2l_message_key = "pve_riddle_card_hint_1"
					},
					new RiddlerFighterData
					{
						Index = 1,
						code = "Pve_Chimera_Card_Riddler_2",
						i2l_title_key = "pve_riddle_title_2",
						i2l_message_key = "pve_riddle_card_hint_2"
					},
					new RiddlerFighterData
					{
						Index = 2,
						code = "PveRiddle",
						i2l_title_key = "pve_riddle_title_3",
						i2l_message_key = "pve_riddle_card_hint_3"
					}
				};
			}
		}

		// Token: 0x04000497 RID: 1175
		public static string RiddleStatusCode_1 = "Pve_Chimera_Card_Riddler_1";

		// Token: 0x04000498 RID: 1176
		public static string RiddleStatusCode_2 = "Pve_Chimera_Card_Riddler_2";
	}
}
