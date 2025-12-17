using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F4E RID: 3918
	public class RequestJsons
	{
		// Token: 0x06007D43 RID: 32067 RVA: 0x00117388 File Offset: 0x00115588
		public static RequestJson ChooseGauntletBuff(string buff)
		{
			return new RequestJson(18)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_buff_input"),
					new JProperty("action", "choose_game_buffs"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier),
					new JProperty("buffs", new List<string>
					{
						buff
					})
				}
			};
		}

		// Token: 0x06007D44 RID: 32068 RVA: 0x00117428 File Offset: 0x00115628
		public static RequestJson RerollGauntletBuff()
		{
			return new RequestJson(18)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_buff_input"),
					new JProperty("action", "reroll_game_buffs"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D45 RID: 32069 RVA: 0x001174A4 File Offset: 0x001156A4
		public static RequestJson ChooseRoguelikeBuff(string buffId, long axieId, string axieType)
		{
			return new RequestJson(18)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_buff_input"),
					new JProperty("action", "choose_game_buffs"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier),
					new JProperty("buffs", new List<string>
					{
						buffId
					}),
					new JProperty("axie_id", axieId),
					new JProperty("axie_type", axieType)
				}
			};
		}

		// Token: 0x06007D46 RID: 32070 RVA: 0x00117574 File Offset: 0x00115774
		public static RequestJson GetBattleState()
		{
			return new RequestJson(12)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "get_battle_state"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D47 RID: 32071 RVA: 0x001175F0 File Offset: 0x001157F0
		public static RequestJson GetInitialBattleState()
		{
			return new RequestJson(13)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "get_initiate_log"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D48 RID: 32072 RVA: 0x0011766C File Offset: 0x0011586C
		public static RequestJson GetActionLogsForViewer(int nextMessageIndex, int size = 1)
		{
			return new RequestJson(28)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "get_action_logs_for_viewer"),
					new JProperty("from", nextMessageIndex),
					new JProperty("size", size),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D49 RID: 32073 RVA: 0x00117720 File Offset: 0x00115920
		public static RequestJson GetLogs(int nextMessageIndex, int size = 1)
		{
			return new RequestJson(27)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "get_action_logs"),
					new JProperty("from", nextMessageIndex),
					new JProperty("size", size),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4A RID: 32074 RVA: 0x001177D4 File Offset: 0x001159D4
		public static RequestJson Ready()
		{
			return new RequestJson(21)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "ready"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4B RID: 32075 RVA: 0x00117850 File Offset: 0x00115A50
		public static RequestJson BreakAfk(uint turnNumber)
		{
			return new RequestJson(30)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "break_afk"),
					new JProperty("turn_number", turnNumber),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4C RID: 32076 RVA: 0x00117904 File Offset: 0x00115B04
		public static RequestJson Surrender(uint turnNumber)
		{
			return new RequestJson(14)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "surrender"),
					new JProperty("turn_number", turnNumber),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4D RID: 32077 RVA: 0x001179B8 File Offset: 0x00115BB8
		public static RequestJson DirectMessage(string data, uint turnNumber)
		{
			return new RequestJson(31)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "direct_message"),
					new JProperty("turn_number", turnNumber),
					new JProperty("data", data),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4E RID: 32078 RVA: 0x00117A80 File Offset: 0x00115C80
		public static RequestJson CastCard(int cardUniqueId, uint turnNumber, int[] fighters, int[] positions)
		{
			return new RequestJson(22)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "play_card"),
					new JProperty("card_id", cardUniqueId),
					new JProperty("turn_number", turnNumber),
					new JProperty("target_indices", fighters),
					new JProperty("target_fighter_indices", fighters),
					new JProperty("target_positions", positions),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D4F RID: 32079 RVA: 0x00117B90 File Offset: 0x00115D90
		public static RequestJson SelectCardTarget(uint cardId, uint[] cards, uint turnNumber)
		{
			return new RequestJson(23)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "select_card_target"),
					new JProperty("turn_number", turnNumber),
					new JProperty("target_cards", cards),
					new JProperty("card_id", cardId),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D50 RID: 32080 RVA: 0x00117C74 File Offset: 0x00115E74
		public static RequestJson CancelPlayCard(uint cardId, uint turnNumber)
		{
			return new RequestJson(24)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "cancel_card_play"),
					new JProperty("turn_number", turnNumber),
					new JProperty("card_id", cardId),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D51 RID: 32081 RVA: 0x00117D40 File Offset: 0x00115F40
		public static RequestJson AnimateDone(uint turnNumber)
		{
			return new RequestJson(25)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "animate_done"),
					new JProperty("turn_number", turnNumber),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D52 RID: 32082 RVA: 0x00117DF4 File Offset: 0x00115FF4
		public static RequestJson LunarTribute(uint[] cards, uint turnNumber)
		{
			return new RequestJson(26)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "lunar_tribute"),
					new JProperty("card_ids", cards),
					new JProperty("turn_number", turnNumber),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D53 RID: 32083 RVA: 0x00117EBC File Offset: 0x001160BC
		public static RequestJson EndTurn(uint turnNumber)
		{
			return new RequestJson(29)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "game_input"),
					new JProperty("action", "player_input"),
					new JProperty("input", "end_turn"),
					new JProperty("turn_number", turnNumber),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D54 RID: 32084 RVA: 0x00117F70 File Offset: 0x00116170
		public static RequestJson Authenticate(string clientId, string authToken)
		{
			return new RequestJson(1)
			{
				data = 
				{
					new JProperty("module", "authenticate"),
					new JProperty("client_id", clientId),
					new JProperty("access_token", authToken)
				}
			};
		}

		// Token: 0x06007D55 RID: 32085 RVA: 0x00117FC9 File Offset: 0x001161C9
		public static RequestJson Ping()
		{
			return new RequestJson(2)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "ping")
				}
			};
		}

		// Token: 0x06007D56 RID: 32086 RVA: 0x00118008 File Offset: 0x00116208
		public static RequestJson UpdateBattleState(object state)
		{
			RequestJson requestJson = new RequestJson(20);
			string json = JsonConvert.SerializeObject(new Dictionary<string, object>
			{
				{
					"module",
					"client_input"
				},
				{
					"type",
					"game_input"
				},
				{
					"action",
					"update_battle_state"
				},
				{
					"state",
					state
				},
				{
					"turn_number",
					0
				},
				{
					"device_id",
					SystemInfo.deviceUniqueIdentifier
				}
			});
			requestJson.data = JObject.Parse(json);
			return requestJson;
		}

		// Token: 0x06007D57 RID: 32087 RVA: 0x00118090 File Offset: 0x00116290
		public static RequestJson Dequeue()
		{
			return new RequestJson(9)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "dequeue")
				}
			};
		}

		// Token: 0x06007D58 RID: 32088 RVA: 0x001180D0 File Offset: 0x001162D0
		public static RequestJson RequestLiveView(string clientId)
		{
			return new RequestJson(10)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "live_view"),
					new JProperty("action", "request_view"),
					new JProperty("client_id", clientId)
				}
			};
		}

		// Token: 0x06007D59 RID: 32089 RVA: 0x00118148 File Offset: 0x00116348
		public static RequestJson CancelLiveView()
		{
			return new RequestJson(11)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "live_view"),
					new JProperty("action", "cancel_view")
				}
			};
		}

		// Token: 0x06007D5A RID: 32090 RVA: 0x001181AC File Offset: 0x001163AC
		public static RequestJson StartPvE()
		{
			return new RequestJson(3)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "start_pve"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D5B RID: 32091 RVA: 0x00118210 File Offset: 0x00116410
		public static RequestJson StartPracticePvP()
		{
			return new RequestJson(4)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "start_practice_pvp"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D5C RID: 32092 RVA: 0x00118274 File Offset: 0x00116474
		public static RequestJson StartRankedPvP()
		{
			return new RequestJson(5)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "start_ranked_pvp"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D5D RID: 32093 RVA: 0x001182D8 File Offset: 0x001164D8
		public static RequestJson StartMode(string startMessage)
		{
			return new RequestJson(8)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", startMessage),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D5E RID: 32094 RVA: 0x00118338 File Offset: 0x00116538
		public static RequestJson StartTutorialPvP()
		{
			return new RequestJson(6)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "start_tutorial_pvp"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D5F RID: 32095 RVA: 0x0011839C File Offset: 0x0011659C
		public static RequestJson StartChallenge()
		{
			return new RequestJson(7)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "start_challenge"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D60 RID: 32096 RVA: 0x00118400 File Offset: 0x00116600
		public static RequestJson RpsReady()
		{
			return new RequestJson(15)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "rps_input"),
					new JProperty("action", "ready"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D61 RID: 32097 RVA: 0x0011847C File Offset: 0x0011667C
		public static RequestJson RpsSelectRps(string input)
		{
			return new RequestJson(16)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "rps_input"),
					new JProperty("action", input.ToLower()),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D62 RID: 32098 RVA: 0x001184FC File Offset: 0x001166FC
		public static RequestJson RpsSelectOrder(bool goFirst)
		{
			return new RequestJson(17)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "rps_input"),
					new JProperty("action", goFirst ? "go_first" : "go_second"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}

		// Token: 0x06007D63 RID: 32099 RVA: 0x00118584 File Offset: 0x00116784
		public static RequestJson RpsSelectNoPreference()
		{
			return new RequestJson(17)
			{
				data = 
				{
					new JProperty("module", "client_input"),
					new JProperty("type", "rps_input"),
					new JProperty("action", "no_preference"),
					new JProperty("device_id", SystemInfo.deviceUniqueIdentifier)
				}
			};
		}
	}
}
