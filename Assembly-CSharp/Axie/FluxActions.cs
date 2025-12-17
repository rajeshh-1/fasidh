using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Core;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FF9 RID: 4089
	public class FluxActions
	{
		// Token: 0x06007FC7 RID: 32711 RVA: 0x0011FFC8 File Offset: 0x0011E1C8
		public static FluxAction GetSMProfile()
		{
			string url = HttpConstants.Current.accountApi2 + "/private/profiles/me";
			return new FluxAction(52)
			{
				url = url,
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FC8 RID: 32712 RVA: 0x00120010 File Offset: 0x0011E210
		public static FluxAction LoginByEmail(string email, string password, string captchaToken = null)
		{
			string url = HttpConstants.Current.accountApi2 + "/public/auth/login";
			FluxAction fluxAction = new FluxAction(55)
			{
				url = url,
				data = new
				{
					email = email.Trim().ToLower(),
					password = password.SHA256()
				},
				auth = AuthData.None(),
				method = HttpMethod.Post,
				next = FluxActions.PersistData(LoginStateReducer.StateName)
			};
			if (captchaToken != null)
			{
				fluxAction.extraHeaders = new Dictionary<string, string>
				{
					{
						"x-captcha",
						captchaToken
					}
				};
			}
			return fluxAction;
		}

		// Token: 0x06007FC9 RID: 32713 RVA: 0x0012009C File Offset: 0x0011E29C
		public static FluxAction LoginAnonymous(string captchaToken = null)
		{
			FluxAction fluxAction = new FluxAction(56)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/create-guest",
				auth = AuthData.None(),
				method = HttpMethod.Post,
				next = FluxActions.PersistData(LoginStateReducer.StateName)
			};
			if (captchaToken != null)
			{
				fluxAction.extraHeaders = new Dictionary<string, string>
				{
					{
						"x-captcha",
						captchaToken
					}
				};
			}
			return fluxAction;
		}

		// Token: 0x06007FCA RID: 32714 RVA: 0x00120108 File Offset: 0x0011E308
		public static FluxAction LogOut()
		{
			if (string.IsNullOrEmpty(GameServerAPI.LoginState.accessToken))
			{
				return FluxActions.Nothing();
			}
			string url = HttpConstants.Current.accountApi2 + "/private/auth/logout";
			return new FluxAction(58)
			{
				url = url,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FCB RID: 32715 RVA: 0x00120168 File Offset: 0x0011E368
		public static FluxAction ResendVerifyEmail(string email)
		{
			string url = HttpConstants.Current.accountApi2 + "/public/auth/resend-verify-register-email";
			return new FluxAction(65)
			{
				url = url,
				data = new
				{
					email = email.Trim().ToLower()
				},
				auth = AuthData.None(),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FCC RID: 32716 RVA: 0x001201C0 File Offset: 0x0011E3C0
		public static FluxAction AnonymousLinkEmail(string name, string email, string password)
		{
			return new FluxAction(60)
			{
				url = HttpConstants.Current.originApi + "/users/me/link-with",
				data = new
				{
					name = name.Trim(),
					email = email.Trim().ToLower(),
					password = password.SHA256(),
					service = "email"
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post,
				next = FluxActions.PersistData(LoginStateReducer.StateName)
			};
		}

		// Token: 0x06007FCD RID: 32717 RVA: 0x0012023C File Offset: 0x0011E43C
		public static FluxAction RefreshToken()
		{
			string refreshToken = GameServerAPI.LoginState.refreshToken;
			if (string.IsNullOrEmpty(refreshToken))
			{
				return FluxActions.Nothing();
			}
			string url = HttpConstants.Current.accountApi2 + "/public/auth/token/refresh";
			return new FluxAction(67)
			{
				url = url,
				data = new
				{
					refreshToken
				},
				auth = AuthData.None(),
				method = HttpMethod.Post,
				next = FluxActions.PersistData(LoginStateReducer.StateName)
			};
		}

		// Token: 0x06007FCE RID: 32718 RVA: 0x001202B4 File Offset: 0x0011E4B4
		public static FluxAction VerifyAccessToken(string accessToken)
		{
			string url = HttpConstants.Current.accountApi2 + "/private/profiles/me";
			return new FluxAction(52)
			{
				url = url,
				auth = AuthData.Token(accessToken),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FCF RID: 32719 RVA: 0x001202F8 File Offset: 0x0011E4F8
		public static FluxAction OverrideTokens(string acccessToken, string refreshToken)
		{
			FluxAction fluxAction = new FluxAction(59);
			fluxAction["accessToken"] = acccessToken.Trim();
			fluxAction.next = FluxActions.PersistData(LoginStateReducer.StateName);
			FluxAction fluxAction2 = fluxAction;
			if (!string.IsNullOrEmpty(refreshToken))
			{
				fluxAction2["refreshToken"] = refreshToken.Trim();
			}
			return fluxAction2;
		}

		// Token: 0x06007FD0 RID: 32720 RVA: 0x00120348 File Offset: 0x0011E548
		public static FluxAction Verirfy2FA(string OTP, string mfaToken)
		{
			string url = HttpConstants.Current.accountApi2 + "/public/users/me/settings/2fa/verify";
			return new FluxAction(69)
			{
				url = url,
				data = new
				{
					passCode = OTP
				},
				auth = AuthData.Token(mfaToken),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FD1 RID: 32721 RVA: 0x00120398 File Offset: 0x0011E598
		public static FluxAction RegisterStep1(string email, string password, string captchaToken = null)
		{
			FluxAction fluxAction = new FluxAction(54)
			{
				url = HttpConstants.Current.accountApi2 + "/public/auth/register",
				data = new
				{
					email = email.Trim().ToLower(),
					password = password.SHA256()
				},
				auth = AuthData.None(),
				method = HttpMethod.Post,
				next = FluxActions.PersistData(LoginStateReducer.StateName)
			};
			if (captchaToken != null)
			{
				fluxAction.extraHeaders = new Dictionary<string, string>
				{
					{
						"x-captcha",
						captchaToken
					}
				};
			}
			return fluxAction;
		}

		// Token: 0x06007FD2 RID: 32722 RVA: 0x00120420 File Offset: 0x0011E620
		public static FluxAction RegisterStep2(string email, string otp)
		{
			return new FluxAction(66)
			{
				url = HttpConstants.Current.accountApi2 + "/public/auth/verify-otp",
				data = new
				{
					email = email.Trim().ToLower(),
					otp = otp
				},
				auth = AuthData.None(),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FD3 RID: 32723 RVA: 0x00120477 File Offset: 0x0011E677
		public static FluxAction RegisterStep3(string email, string password)
		{
			return FluxActions.LoginByEmail(email, password, null);
		}

		// Token: 0x06007FD4 RID: 32724 RVA: 0x00120484 File Offset: 0x0011E684
		public static FluxAction GetMyAxies([ValueProvider("Axie.AxieType")] object axieType, int offset = 0, int limit = 100)
		{
			return FluxActions.GetMyAxies(axieType, offset, limit, 0, null, false, false, false, null, null, null);
		}

		// Token: 0x06007FD5 RID: 32725 RVA: 0x001204A4 File Offset: 0x0011E6A4
		public static FluxAction GetMyAxies(object axieType, int offset, int limit, int pureness, string name = null, bool hasRune = false, bool hasCharm = false, bool hasNoEquipment = false, List<string> cards = null, List<AxieClass> axieClasses = null, List<long> ids = null)
		{
			string @string = AxieTypeUtils.GetString(axieType);
			string text = string.Format("axieType={0}&offset={1}&limit={2}", @string, offset, limit);
			if (pureness > 0)
			{
				text += string.Format("&pureness={0}", pureness);
			}
			if (!string.IsNullOrEmpty(name))
			{
				text = text + "&name=" + name;
			}
			List<string> list = new List<string>
			{
				hasRune ? "rune" : null,
				hasCharm ? "charm" : null,
				hasNoEquipment ? "nothing" : null
			};
			list.RemoveAll((string x) => x == null);
			if (list.Count > 0)
			{
				text += FluxActions.EncodeUrlArray<string>("equipments", list.ToList<string>());
			}
			if (cards != null && cards.Count > 0)
			{
				text += FluxActions.EncodeUrlArray<string>("cards", cards.ToList<string>());
			}
			if (axieClasses != null && axieClasses.Count > 0)
			{
				text += FluxActions.EncodeUrlArray<string>("axieClasses", (from x in axieClasses
				select x.ToString()).ToList<string>());
			}
			if (ids != null && ids.Count > 0)
			{
				text += FluxActions.EncodeUrlArray<long>("ids", ids.ToList<long>());
			}
			FluxAction fluxAction = new FluxAction(70);
			fluxAction["axieType"] = axieType;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/fighters?" + text;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			return fluxAction;
		}

		// Token: 0x06007FD6 RID: 32726 RVA: 0x00120660 File Offset: 0x0011E860
		private static string EncodeUrlArray<T>(string name, IReadOnlyCollection<T> array)
		{
			if (array.Count != 0)
			{
				return (from p in array
				where p != null
				select p).Aggregate("", (string current, T p) => current + string.Format("&{0}={1}", name, p));
			}
			return string.Empty;
		}

		// Token: 0x06007FD7 RID: 32727 RVA: 0x001206C4 File Offset: 0x0011E8C4
		public static FluxAction GetMyAxie([ValueProvider("Axie.AxieType")] object axieType, long id)
		{
			string @string = AxieTypeUtils.GetString(axieType);
			FluxAction fluxAction = new FluxAction(71);
			fluxAction["axieType"] = axieType;
			fluxAction.url = string.Format("{0}/users/me/fighters/{1}?axieType={2}", HttpConstants.Current.originApi, id, @string);
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			return fluxAction;
		}

		// Token: 0x06007FD8 RID: 32728 RVA: 0x00120724 File Offset: 0x0011E924
		public static FluxAction GetAxie([ValueProvider("Axie.AxieType")] object axieType, long id, string userID)
		{
			string @string = AxieTypeUtils.GetString(axieType);
			FluxAction fluxAction = new FluxAction(72);
			fluxAction["axieType"] = axieType;
			fluxAction.url = string.Format("{0}/fighters/{1}?axieType={2}", HttpConstants.Current.originApi, id, @string);
			fluxAction.auth = AuthData.None();
			fluxAction.method = HttpMethod.Get;
			return fluxAction;
		}

		// Token: 0x06007FD9 RID: 32729 RVA: 0x00120780 File Offset: 0x0011E980
		public static FluxAction GetMyAxieConfigs(int offset = 0, int limit = 100)
		{
			return new FluxAction(77)
			{
				url = string.Format("{0}/users/me/fighters/configs?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FDA RID: 32730 RVA: 0x001207D4 File Offset: 0x0011E9D4
		public static FluxAction GetMyAxieConfig(string packedId)
		{
			ValueTuple<AxieType, long, string> valueTuple = packedId.UnpackId();
			AxieType item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			string @string = AxieTypeUtils.GetString(item);
			return new FluxAction(78)
			{
				url = string.Format("{0}/users/me/fighters/{1}/configs?axieType={2}", HttpConstants.Current.originApi, item2, @string),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FDB RID: 32731 RVA: 0x00120840 File Offset: 0x0011EA40
		public static FluxAction UpsertAxieConfig(string packedId, AxieConfig config)
		{
			ValueTuple<AxieType, long, string> valueTuple = packedId.UnpackId();
			AxieType item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			return FluxActions.UpsertAxieConfig(item, item2, config);
		}

		// Token: 0x06007FDC RID: 32732 RVA: 0x00120868 File Offset: 0x0011EA68
		public static FluxAction UpsertAxieConfig([ValueProvider("Axie.AxieType")] AxieType axieType, long id, AxieConfig config)
		{
			AxieConfig axieConfig = JObject.FromObject(config).ToObject<AxieConfig>();
			axieConfig.axieID = id;
			axieConfig.axieType = axieType;
			axieConfig.isCurrent = true;
			FluxAction fluxAction = new FluxAction(79);
			fluxAction["axieId"] = id;
			fluxAction["axieType"] = axieType;
			fluxAction.url = string.Format("{0}/users/me/fighters/{1}/configs?axieType={2}", HttpConstants.Current.originApi, id, axieType);
			fluxAction.data = axieConfig;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Post;
			return fluxAction;
		}

		// Token: 0x06007FDD RID: 32733 RVA: 0x00120904 File Offset: 0x0011EB04
		public static FluxAction ChallengeFriend(int teamID, string friendID)
		{
			return new FluxAction(108)
			{
				url = HttpConstants.Current.originApi + "/users/me/challenge",
				data = new
				{
					teamID,
					friendID
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FDE RID: 32734 RVA: 0x00120958 File Offset: 0x0011EB58
		public static FluxAction ConfirmChallenge(bool isAccept, int teamID)
		{
			return new FluxAction(109)
			{
				url = HttpConstants.Current.originApi + "/users/me/challenge/confirm",
				data = new
				{
					teamID,
					isAccept
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FDF RID: 32735 RVA: 0x001209AA File Offset: 0x0011EBAA
		public static FluxAction CancelChallenge()
		{
			return new FluxAction(110)
			{
				url = HttpConstants.Current.originApi + "/users/me/challenge",
				auth = AuthData.Token(""),
				method = HttpMethod.Delete
			};
		}

		// Token: 0x06007FE0 RID: 32736 RVA: 0x001209E4 File Offset: 0x0011EBE4
		public static FluxAction UnlockAllItemsForTest()
		{
			string userID = GameServerAPI.ProfileState.userID;
			var data = new
			{
				quantity = 20
			};
			return new FluxAction(29)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/" + userID + "/cheats/unlock-item",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE1 RID: 32737 RVA: 0x00120A4C File Offset: 0x0011EC4C
		public static FluxAction UnlockAllItemsOfSeason(int seasonID)
		{
			string userID = GameServerAPI.ProfileState.userID;
			var data = new
			{
				quantity = 20,
				seasonID = seasonID
			};
			return new FluxAction(29)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/" + userID + "/cheats/unlock-item",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE2 RID: 32738 RVA: 0x00120AB4 File Offset: 0x0011ECB4
		public static FluxAction UnlockListItemsForTest(List<string> itemIDs, int quantity)
		{
			string userID = GameServerAPI.ProfileState.userID;
			var data = new
			{
				quantity,
				itemIDs
			};
			return new FluxAction(29)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/" + userID + "/cheats/unlock-item",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE3 RID: 32739 RVA: 0x00120B1C File Offset: 0x0011ED1C
		public static FluxAction UnlockOneItemForTest(string itemID, int quantity)
		{
			string userID = GameServerAPI.ProfileState.userID;
			List<string> itemIDs = new List<string>
			{
				itemID
			};
			var data = new
			{
				quantity,
				itemIDs
			};
			return new FluxAction(29)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/" + userID + "/cheats/unlock-item",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE4 RID: 32740 RVA: 0x00120B90 File Offset: 0x0011ED90
		public static FluxAction UnlockAllNodesForTest()
		{
			string userID = GameServerAPI.ProfileState.userID;
			return new FluxAction(33)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/" + userID + "/cheats/unlock-pve",
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE5 RID: 32741 RVA: 0x00120BE8 File Offset: 0x0011EDE8
		public static FluxAction CraftItem(string itemId, int quantity)
		{
			return new FluxAction(47)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/craft",
				data = new
				{
					itemID = itemId,
					quantity = quantity
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE6 RID: 32742 RVA: 0x00120C3C File Offset: 0x0011EE3C
		public static FluxAction CraftRuneCharm(string recipeId, int quantity, List<string> utilitySlots)
		{
			return new FluxAction(48)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/craft",
				data = new
				{
					recipeID = recipeId,
					quantity = quantity,
					utilitySlots = utilitySlots
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE7 RID: 32743 RVA: 0x00120C90 File Offset: 0x0011EE90
		public static FluxAction Disenchant(Dictionary<string, int> listCharms, Dictionary<string, int> listRunes)
		{
			var charms = from x in listCharms
			select new
			{
				itemId = x.Key,
				quantity = x.Value
			};
			var runes = from x in listRunes
			select new
			{
				itemId = x.Key,
				quantity = x.Value
			};
			return new FluxAction(49)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/disenchant",
				data = new
				{
					charms,
					runes
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FE8 RID: 32744 RVA: 0x00120D2E File Offset: 0x0011EF2E
		public static FluxAction GetCraftingStats()
		{
			return new FluxAction(50)
			{
				url = HttpConstants.Current.originApi + "/users/me/crafting/stats",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FE9 RID: 32745 RVA: 0x00120D68 File Offset: 0x0011EF68
		public static FluxAction GetUserDailyReward(string eventId)
		{
			return new FluxAction(125)
			{
				url = HttpConstants.Current.originApi + "/users/me/events/" + eventId,
				auth = AuthData.Token(""),
				method = HttpMethod.Get,
				requestData = eventId
			};
		}

		// Token: 0x06007FEA RID: 32746 RVA: 0x00120DB5 File Offset: 0x0011EFB5
		public static FluxAction GetListDailyReward()
		{
			return new FluxAction(126)
			{
				url = HttpConstants.Current.originApi + "/events?limit=1&offset=0",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FEB RID: 32747 RVA: 0x00120DF0 File Offset: 0x0011EFF0
		public static FluxAction ClaimDailyReward(string idDay, string eventId)
		{
			return new FluxAction(127)
			{
				url = HttpConstants.Current.originApi + "/users/me/events/" + eventId + "/rewards",
				auth = AuthData.Token(""),
				method = HttpMethod.Post,
				requestData = eventId,
				data = new
				{
					id = idDay
				}
			};
		}

		// Token: 0x06007FEC RID: 32748 RVA: 0x00120E50 File Offset: 0x0011F050
		public static FluxAction ReclaimDailyReward(long timeDate, string eventId)
		{
			return new FluxAction(128)
			{
				url = HttpConstants.Current.originApi + "/rpc/events/reclaim",
				auth = AuthData.Token(""),
				method = HttpMethod.Post,
				requestData = eventId,
				data = new
				{
					eventID = eventId,
					date = timeDate
				}
			};
		}

		// Token: 0x06007FED RID: 32749 RVA: 0x00120EAC File Offset: 0x0011F0AC
		public static FluxAction GetMyPvPHistory(int page, int limit)
		{
			if (!HttpConstants.Current.battleLogsUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			string userID = GameServerAPI.LoginState.userID;
			FluxAction fluxAction = new FluxAction(12);
			fluxAction.url = string.Format("{0}?type=pvp&client_id={1}&page={2}&limit={3}", new object[]
			{
				HttpConstants.Current.battleLogsUrl,
				userID,
				page,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["page"] = page;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FEE RID: 32750 RVA: 0x00120F58 File Offset: 0x0011F158
		public static FluxAction GetMyPvEHistory(int page = 1, int limit = 20)
		{
			if (!HttpConstants.Current.battleLogsUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			string userID = GameServerAPI.LoginState.userID;
			FluxAction fluxAction = new FluxAction(13);
			fluxAction.url = string.Format("{0}?type=pve&client_id={1}&page={2}&limit={3}", new object[]
			{
				HttpConstants.Current.battleLogsUrl,
				userID,
				page,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["page"] = page;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FEF RID: 32751 RVA: 0x00121004 File Offset: 0x0011F204
		public static FluxAction GetUserPvPHistory(string userId, int page = 1, int limit = 20)
		{
			if (!HttpConstants.Current.battleLogsUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			FluxAction fluxAction = new FluxAction(14);
			fluxAction.url = string.Format("{0}?type=pvp&client_id={1}&page={2}&limit={3}", new object[]
			{
				HttpConstants.Current.battleLogsUrl,
				userId,
				page,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["page"] = page;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FF0 RID: 32752 RVA: 0x001210A4 File Offset: 0x0011F2A4
		public static FluxAction GetUserPvEHistory(string userId, int page = 1, int limit = 20)
		{
			if (!HttpConstants.Current.battleLogsUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			FluxAction fluxAction = new FluxAction(15);
			fluxAction.url = string.Format("{0}?type=pve&client_id={1}&page={2}&limit={3}", new object[]
			{
				HttpConstants.Current.battleLogsUrl,
				userId,
				page,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["page"] = page;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FF1 RID: 32753 RVA: 0x00121144 File Offset: 0x0011F344
		public static FluxAction GetUserPvPHistoryBattle(string battleUuid)
		{
			if (!HttpConstants.Current.battleLogsUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			return new FluxAction(16)
			{
				url = HttpConstants.Current.battleLogsUrl + "?type=pvp&battle_uuid=" + battleUuid,
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FF2 RID: 32754 RVA: 0x001211A1 File Offset: 0x0011F3A1
		public static FluxAction GetMyHistoryPvP_v2(int offset, int limit)
		{
			return FluxActions.GetHistoryPvP_v2(GameServerAPI.LoginState.userID, offset, limit);
		}

		// Token: 0x06007FF3 RID: 32755 RVA: 0x001211B4 File Offset: 0x0011F3B4
		public static FluxAction GetMyHistoryPvE_v2(int offset, int limit)
		{
			return FluxActions.GetHistoryPvE_v2(GameServerAPI.LoginState.userID, offset, limit);
		}

		// Token: 0x06007FF4 RID: 32756 RVA: 0x001211C8 File Offset: 0x0011F3C8
		public static FluxAction GetHistoryPvP_v2(string userId, int offset = 0, int limit = 20)
		{
			string text = HttpConstants.Current.battleLogsUrl;
			if (text.IsNotOk())
			{
				return FluxActions.Nothing();
			}
			text = text.Replace("/v1/", "/v2/");
			FluxAction fluxAction = new FluxAction(14);
			fluxAction.url = string.Format("{0}?type=pvp&client_id={1}&offset={2}&limit={3}", new object[]
			{
				text,
				userId,
				offset,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["offset"] = offset;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FF5 RID: 32757 RVA: 0x00121274 File Offset: 0x0011F474
		public static FluxAction GetHistoryPvE_v2(string userId, int offset = 0, int limit = 20)
		{
			string text = HttpConstants.Current.battleLogsUrl;
			if (text.IsNotOk())
			{
				return FluxActions.Nothing();
			}
			text = text.Replace("/v1/", "/v2/");
			FluxAction fluxAction = new FluxAction(15);
			fluxAction.url = string.Format("{0}?type=pve&client_id={1}&offset={2}&limit={3}", new object[]
			{
				text,
				userId,
				offset,
				limit
			});
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Get;
			fluxAction["offset"] = offset;
			fluxAction["limit"] = limit;
			return fluxAction;
		}

		// Token: 0x06007FF6 RID: 32758 RVA: 0x00121320 File Offset: 0x0011F520
		public static FluxAction GetUserLevelRewards(int offset = 0, int limit = 100)
		{
			return new FluxAction(36)
			{
				url = string.Format("{0}/users/me/levels/reward?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FF7 RID: 32759 RVA: 0x00121374 File Offset: 0x0011F574
		public static FluxAction ClaimUserLevelRewards(int level = 0)
		{
			object data = null;
			if (level > 0)
			{
				data = new
				{
					level
				};
			}
			return new FluxAction(37)
			{
				url = HttpConstants.Current.originApi + "/users/me/levels/reward",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FF8 RID: 32760 RVA: 0x001213D0 File Offset: 0x0011F5D0
		public static FluxAction GetMails(int offset = 0, int limit = 100)
		{
			return new FluxAction(90)
			{
				url = string.Format("{0}/users/me/mails?limit={1}&offset={2}", HttpConstants.Current.originApi, limit, offset),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06007FF9 RID: 32761 RVA: 0x00121424 File Offset: 0x0011F624
		public static FluxAction ReadMails(params long[] ids)
		{
			foreach (long num in ids)
			{
				if (num < 0L)
				{
					MailService.SetReadInjectedMail(num);
				}
			}
			List<long> list = new List<long>(ids);
			list.RemoveAll((long x) => x < 0L);
			if (list.Count == 0)
			{
				return FluxActions.Nothing();
			}
			var data = new
			{
				ids = list,
				isRead = true
			};
			return new FluxAction(91)
			{
				url = HttpConstants.Current.originApi + "/users/me/mails",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Put
			};
		}

		// Token: 0x06007FFA RID: 32762 RVA: 0x001214D8 File Offset: 0x0011F6D8
		public static FluxAction DeleteMails(params long[] ids)
		{
			List<long> list = new List<long>(ids);
			list.RemoveAll((long x) => x < 0L);
			if (list.Count == 0)
			{
				return FluxActions.Nothing();
			}
			var data = new
			{
				ids = list
			};
			return new FluxAction(92)
			{
				url = HttpConstants.Current.originApi + "/users/me/mails",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Delete
			};
		}

		// Token: 0x06007FFB RID: 32763 RVA: 0x00121568 File Offset: 0x0011F768
		public static FluxAction ClaimMails(params long[] ids)
		{
			List<long> list = new List<long>(ids);
			list.RemoveAll((long x) => x < 0L);
			if (list.Count == 0)
			{
				return FluxActions.Nothing();
			}
			var data = new
			{
				ids = list
			};
			return new FluxAction(93)
			{
				url = HttpConstants.Current.originApi + "/users/me/mails/rewards",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Patch
			};
		}

		// Token: 0x06007FFC RID: 32764 RVA: 0x001215F6 File Offset: 0x0011F7F6
		public static FluxAction CompleteStory(string storyId)
		{
			return FluxActions.Nothing();
		}

		// Token: 0x06007FFD RID: 32765 RVA: 0x001215F6 File Offset: 0x0011F7F6
		public static FluxAction CompleteTutorial(string itemIdNotTutorialId)
		{
			return FluxActions.Nothing();
		}

		// Token: 0x06007FFE RID: 32766 RVA: 0x00121600 File Offset: 0x0011F800
		public static FluxAction ConsumePotion(string itemID, int quantity, long? axieID, string axieType)
		{
			return new FluxAction(46)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/items/consume-potion",
				data = new
				{
					itemID = itemID,
					potionID = itemID,
					quantity = quantity,
					axieID = axieID,
					axieType = axieType
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06007FFF RID: 32767 RVA: 0x00121658 File Offset: 0x0011F858
		public static FluxAction CreateProfile(string name)
		{
			return new FluxAction(94)
			{
				url = HttpConstants.Current.originApi + "/users/me/profiles?withRanking=true",
				data = new
				{
					name
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008000 RID: 32768 RVA: 0x001216AC File Offset: 0x0011F8AC
		public static FluxAction UpdateAvatar(string avatar)
		{
			return new FluxAction(96)
			{
				url = HttpConstants.Current.originApi + "/users/me/profiles?withRanking=true",
				data = new
				{
					avatar
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Patch
			};
		}

		// Token: 0x06008001 RID: 32769 RVA: 0x00121700 File Offset: 0x0011F900
		public static FluxAction UpdateName(string name)
		{
			return new FluxAction(95)
			{
				url = HttpConstants.Current.originApi + "/users/me/profiles?withRanking=true",
				data = new
				{
					name
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Patch
			};
		}

		// Token: 0x06008002 RID: 32770 RVA: 0x00121754 File Offset: 0x0011F954
		public static FluxAction GetMyProfile()
		{
			return new FluxAction(97)
			{
				url = HttpConstants.Current.originApi + "/users/me/profiles?withRanking=true",
				auth = AuthData.SignatureHmac(HttpConstants.Current.hmacAccessKey, HttpConstants.Current.hmacNotSoSecretKey, GameServerAPI.LoginState.accessToken),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008003 RID: 32771 RVA: 0x001217B4 File Offset: 0x0011F9B4
		public static FluxAction GetProfile(string userID)
		{
			FluxAction fluxAction = new FluxAction(98);
			fluxAction["userID"] = userID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/" + userID + "/profiles?withRanking=true";
			fluxAction.auth = AuthData.None();
			fluxAction.method = HttpMethod.Get;
			return fluxAction;
		}

		// Token: 0x06008004 RID: 32772 RVA: 0x00121808 File Offset: 0x0011FA08
		public static FluxAction GetProfileBadges(string address)
		{
			if (!HttpConstants.Current.accessory.enable)
			{
				return FluxActions.Nothing();
			}
			if (!HttpConstants.Current.graphQLUrl.IsOk())
			{
				return FluxActions.Nothing();
			}
			if (!address.IsOk())
			{
				return FluxActions.Nothing();
			}
			var data = new
			{
				query = "query QueryBadge($ownerFilter: BadgeOwnerFilter) { badges(ownerFilter: $ownerFilter) { results { id description obtainedAt imageUrl name } } }",
				variables = new
				{
					ownerFilter = new
					{
						obtained = true,
						owner = address,
						unobtained = false
					}
				}
			};
			return new FluxAction(99)
			{
				url = HttpConstants.Current.graphQLUrl,
				method = HttpMethod.Post,
				data = data
			};
		}

		// Token: 0x06008005 RID: 32773 RVA: 0x0012188E File Offset: 0x0011FA8E
		public static FluxAction GetPvEProgression()
		{
			return new FluxAction(136)
			{
				url = HttpConstants.Current.originApi + "/users/me/pve-progression",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008006 RID: 32774 RVA: 0x001218CC File Offset: 0x0011FACC
		public static FluxAction PubNubPublishMessage(object message)
		{
			var data = new
			{
				message = new
				{
					msg = message
				},
				platform = HttpConstants.Current.pubnub.platform,
				provider = HttpConstants.Current.pubnub.provider
			};
			return new FluxAction(8)
			{
				url = HttpConstants.Current.pubnub.serviceUrl + "/private/message",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008007 RID: 32775 RVA: 0x00121948 File Offset: 0x0011FB48
		public static FluxAction PubNubAuthorize()
		{
			var data = new
			{
				HttpConstants.Current.pubnub.platform,
				HttpConstants.Current.pubnub.provider
			};
			return new FluxAction(6)
			{
				url = HttpConstants.Current.pubnub.serviceUrl + "/private/auth/authorize",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008008 RID: 32776 RVA: 0x001219BC File Offset: 0x0011FBBC
		public static FluxAction PubNubRefresh()
		{
			var data = new
			{
				HttpConstants.Current.pubnub.platform,
				HttpConstants.Current.pubnub.provider
			};
			return new FluxAction(7)
			{
				url = HttpConstants.Current.pubnub.serviceUrl + "/private/auth/refresh",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008009 RID: 32777 RVA: 0x00121A30 File Offset: 0x0011FC30
		public static FluxAction QueueTutorialPvE(int nodeID, int chapterID, int teamID)
		{
			return new FluxAction(101)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches/pve/tickets",
				data = new
				{
					teamID = teamID,
					nodeID = nodeID,
					chapterID = chapterID,
					isForerunner = true,
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800A RID: 32778 RVA: 0x00121A8C File Offset: 0x0011FC8C
		public static FluxAction QueuePvE(int nodeID, int level, int teamID)
		{
			return new FluxAction(100)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches/pve/tickets",
				data = new
				{
					teamID = teamID,
					nodeID = nodeID,
					level = level,
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				requestData = "pve",
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800B RID: 32779 RVA: 0x00121AF0 File Offset: 0x0011FCF0
		public static FluxAction QueueTutorialPvP(int teamID)
		{
			return new FluxAction(104)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches",
				data = new
				{
					teamID = teamID,
					gameMode = "tutorial",
					isForerunner = true,
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800C RID: 32780 RVA: 0x00121B4C File Offset: 0x0011FD4C
		public static FluxAction QueuePracticePvP(int teamID)
		{
			return new FluxAction(102)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches",
				data = new
				{
					teamID = teamID,
					gameMode = "practice",
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800D RID: 32781 RVA: 0x00121BA8 File Offset: 0x0011FDA8
		public static FluxAction QueueRankedPvP(int teamID)
		{
			return new FluxAction(103)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches",
				data = new
				{
					teamID = teamID,
					gameMode = "ranked",
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				requestData = "ranked",
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800E RID: 32782 RVA: 0x00121C10 File Offset: 0x0011FE10
		public static FluxAction QueueMode(string mode, int teamID)
		{
			return new FluxAction(105)
			{
				url = HttpConstants.Current.originApi + "/users/me/matches",
				data = new
				{
					teamID = teamID,
					gameMode = mode,
					deviceID = SystemInfo.deviceUniqueIdentifier
				},
				requestData = mode,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600800F RID: 32783 RVA: 0x00121C70 File Offset: 0x0011FE70
		public static FluxAction StartGauntletSession(int teamID)
		{
			return new FluxAction(106)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/matches/gauntlet",
				data = new
				{
					teamID
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008010 RID: 32784 RVA: 0x00121CC1 File Offset: 0x0011FEC1
		public static FluxAction AbandonPVE()
		{
			return new FluxAction(107)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/matches/pve/delete-current-session",
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008011 RID: 32785 RVA: 0x00121CFB File Offset: 0x0011FEFB
		[return: TupleElementNames(new string[]
		{
			"type",
			"nameOfList",
			"getAction"
		})]
		public static List<ValueTuple<System.Type, string, FluxAction>> userModels()
		{
			return new List<ValueTuple<System.Type, string, FluxAction>>
			{
				new ValueTuple<System.Type, string, FluxAction>(typeof(UserMail), "userMails", FluxActions.GetMails(0, 100))
			};
		}

		// Token: 0x06008012 RID: 32786 RVA: 0x00121D24 File Offset: 0x0011FF24
		public static Task<Dictionary<int, FluxAction>> GetAllUserItems(bool showRewards = true)
		{
			FluxActions.<GetAllUserItems>d__75 <GetAllUserItems>d__;
			<GetAllUserItems>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<GetAllUserItems>d__.<>1__state = -1;
			<GetAllUserItems>d__.<>t__builder.Start<FluxActions.<GetAllUserItems>d__75>(ref <GetAllUserItems>d__);
			return <GetAllUserItems>d__.<>t__builder.Task;
		}

		// Token: 0x06008013 RID: 32787 RVA: 0x00121D60 File Offset: 0x0011FF60
		public static FluxAction GetUserItems(int offset = 0, int limit = 500, bool showRewards = true)
		{
			return new FluxAction(38)
			{
				url = string.Format("{0}/users/me/items?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.Token(""),
				method = HttpMethod.Get,
				showRewards = showRewards
			};
		}

		// Token: 0x06008014 RID: 32788 RVA: 0x00121DB8 File Offset: 0x0011FFB8
		public static FluxAction GetUserItems(List<string> listUserItemId)
		{
			string str = listUserItemId.Aggregate(string.Empty, (string current, string itemId) => current + "&itemIDs=" + itemId);
			return new FluxAction(38)
			{
				url = HttpConstants.Current.originApi + "/users/me/items?limit=100" + str,
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008015 RID: 32789 RVA: 0x00121E29 File Offset: 0x00120029
		public static FluxAction ClaimAfkReward()
		{
			return new FluxAction(39)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/claim-afk-reward",
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008016 RID: 32790 RVA: 0x00121E64 File Offset: 0x00120064
		public static FluxAction ClaimMilestoneReward(int chapterID, int milestone)
		{
			return new FluxAction(40)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/claim-milestone-reward",
				data = new
				{
					chapterID,
					milestone
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008017 RID: 32791 RVA: 0x00121EB8 File Offset: 0x001200B8
		public static FluxAction ClaimSelectionPack(string itemId, [TupleElementNames(new string[]
		{
			"id",
			"quantity"
		})] List<ValueTuple<string, int>> selectedItems)
		{
			List<object> list = new List<object>();
			foreach (ValueTuple<string, int> valueTuple in selectedItems)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.Add(new
				{
					id = item,
					quantity = item2
				});
			}
			return new FluxAction(41)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/items/" + itemId + "/claim-selection-pack",
				data = new
				{
					items = list
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008018 RID: 32792 RVA: 0x00121F68 File Offset: 0x00120168
		public static FluxAction ClaimRandomPack(string itemId, int quantity)
		{
			return new FluxAction(42)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/items/" + itemId + "/claim-random-pack",
				data = new
				{
					quantity
				},
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008019 RID: 32793 RVA: 0x00121FC0 File Offset: 0x001201C0
		public static FluxAction ConvertItem(string fromItemId, int fromQuantity, string toItemId, string toPackId, [TupleElementNames(new string[]
		{
			"id",
			"quantity"
		})] List<ValueTuple<string, int>> selectedItems)
		{
			List<object> list = new List<object>();
			foreach (ValueTuple<string, int> valueTuple in selectedItems)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.Add(new
				{
					id = item,
					quantity = item2
				});
			}
			var data = new
			{
				fromItemID = fromItemId,
				toPackID = toPackId,
				fromQuantity = fromQuantity,
				selectedItems = list
			};
			return new FluxAction(44)
			{
				url = HttpConstants.Current.originApi + "/rpc/users/me/convert-items",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600801A RID: 32794 RVA: 0x00122074 File Offset: 0x00120274
		public static FluxAction GetShops(int offset = 0, int limit = 100)
		{
			return new FluxAction(73)
			{
				url = string.Format("{0}/shops?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.None(),
				method = HttpMethod.Get
			};
		}

		// Token: 0x0600801B RID: 32795 RVA: 0x001220C0 File Offset: 0x001202C0
		public static FluxAction GetMyProducts(string shop, string tab, int offset = 0, int limit = 100)
		{
			return new FluxAction(74)
			{
				url = string.Format("{0}/users/me/shops/{1}/tabs/{2}/products?limit={3}&offset={4}", new object[]
				{
					HttpConstants.Current.originApi,
					shop,
					tab,
					limit,
					offset
				}),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x0600801C RID: 32796 RVA: 0x0012212C File Offset: 0x0012032C
		public static FluxAction BuyProduct(string shop, string tab, string product, int quantity)
		{
			return new FluxAction(75)
			{
				url = string.Concat(new string[]
				{
					HttpConstants.Current.originApi,
					"/users/me/shops/",
					shop,
					"/tabs/",
					tab,
					"/products"
				}),
				auth = AuthData.Token(""),
				data = new
				{
					productID = product,
					quantity = quantity
				},
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600801D RID: 32797 RVA: 0x001221A4 File Offset: 0x001203A4
		public static FluxAction CreateTeam(TeamData teamData)
		{
			var fighters = (from x in teamData.fighters
			select new
			{
				x.id,
				x.axieType,
				x.position
			}).ToList();
			var data = new
			{
				teamData.name,
				fighters
			};
			return new FluxAction(83)
			{
				url = HttpConstants.Current.originApi + "/users/me/teams",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x0600801E RID: 32798 RVA: 0x00122230 File Offset: 0x00120430
		public static FluxAction UpdateTeam(TeamData teamData)
		{
			var fighters = (from x in teamData.fighters
			select new
			{
				x.id,
				x.axieType,
				x.position
			}).ToList();
			var data = new
			{
				teamData.name,
				fighters
			};
			return new FluxAction(84)
			{
				url = string.Format("{0}/users/me/teams/{1}", HttpConstants.Current.originApi, teamData.id),
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Put
			};
		}

		// Token: 0x0600801F RID: 32799 RVA: 0x001222C4 File Offset: 0x001204C4
		public static FluxAction DeleteTeam(int teamID)
		{
			FluxAction fluxAction = new FluxAction(85);
			fluxAction["teamID"] = teamID;
			fluxAction.url = string.Format("{0}/users/me/teams/{1}", HttpConstants.Current.originApi, teamID);
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Delete;
			return fluxAction;
		}

		// Token: 0x06008020 RID: 32800 RVA: 0x00122320 File Offset: 0x00120520
		public static Task<Dictionary<int, FluxAction>> GetAllTeams()
		{
			FluxActions.<GetAllTeams>d__89 <GetAllTeams>d__;
			<GetAllTeams>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<GetAllTeams>d__.<>1__state = -1;
			<GetAllTeams>d__.<>t__builder.Start<FluxActions.<GetAllTeams>d__89>(ref <GetAllTeams>d__);
			return <GetAllTeams>d__.<>t__builder.Task;
		}

		// Token: 0x06008021 RID: 32801 RVA: 0x0012235C File Offset: 0x0012055C
		public static FluxAction GetMyTeams(int offset = 0, int limit = 100)
		{
			return new FluxAction(88)
			{
				url = string.Format("{0}/users/me/teams?limit={1}&offset={2}", HttpConstants.Current.originApi, limit, offset),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008022 RID: 32802 RVA: 0x001223AD File Offset: 0x001205AD
		public static FluxAction GetMyTeam(int teamID)
		{
			return new FluxAction(89)
			{
				url = string.Format("{0}/users/me/teams/{1}", HttpConstants.Current.originApi, teamID),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008023 RID: 32803 RVA: 0x001223F0 File Offset: 0x001205F0
		public static FluxAction UpgradePartAxie(int axieId, PartType partType)
		{
			return new FluxAction(130)
			{
				url = HttpConstants.Current.originApi + "/users/me/starter-axies ",
				auth = AuthData.Token(""),
				method = HttpMethod.Put,
				data = new
				{
					axieID = axieId,
					partType = partType.ToString().ToLower()
				}
			};
		}

		// Token: 0x06008024 RID: 32804 RVA: 0x00122458 File Offset: 0x00120658
		public static FluxAction AwakenAxie(int axieId)
		{
			return new FluxAction(131)
			{
				url = HttpConstants.Current.originApi + "/users/me/starter-axies",
				auth = AuthData.Token(""),
				method = HttpMethod.Put,
				data = new
				{
					axieID = axieId
				}
			};
		}

		// Token: 0x06008025 RID: 32805 RVA: 0x001224AC File Offset: 0x001206AC
		public static FluxAction GetMilestoneAxie(int axieId)
		{
			return new FluxAction(132)
			{
				url = string.Format("{0}/users/me/starter-axies/{1}/milestone", HttpConstants.Current.originApi, axieId),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008026 RID: 32806 RVA: 0x001224FC File Offset: 0x001206FC
		public static FluxAction ClaimMilestoneAxie(int axieId)
		{
			return new FluxAction(133)
			{
				url = string.Format("{0}/rpc/users/me/starter-axies/{1}/claim-upgrade-milestone", HttpConstants.Current.originApi, axieId),
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008027 RID: 32807 RVA: 0x0012254C File Offset: 0x0012074C
		public static FluxAction GetBlockedUsers(int offset = 0, int limit = 100)
		{
			return new FluxAction(120)
			{
				url = string.Format("{0}/users/me/friends/block?limit={1}&offset={2}", HttpConstants.Current.originApi, limit, offset),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008028 RID: 32808 RVA: 0x0012259D File Offset: 0x0012079D
		public static FluxAction GetBlockedUser(string userID)
		{
			return new FluxAction(121)
			{
				url = HttpConstants.Current.originApi + "/users/me/friends/block?limit=100&offset=0&userID=" + userID,
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008029 RID: 32809 RVA: 0x001225D8 File Offset: 0x001207D8
		public static FluxAction BlockUser(string userID)
		{
			FluxAction fluxAction = new FluxAction(122);
			fluxAction["userID"] = userID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends/block";
			fluxAction.data = new
			{
				blockID = userID
			};
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Post;
			return fluxAction;
		}

		// Token: 0x0600802A RID: 32810 RVA: 0x00122638 File Offset: 0x00120838
		public static FluxAction UnblockUser(string userID)
		{
			FluxAction fluxAction = new FluxAction(123);
			fluxAction["userID"] = userID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends/unblock/" + userID;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Delete;
			return fluxAction;
		}

		// Token: 0x0600802B RID: 32811 RVA: 0x0012268A File Offset: 0x0012088A
		public static FluxAction PersistData(string stateName)
		{
			return new FluxAction(1, new Dictionary<string, object>
			{
				{
					"stateName",
					stateName
				}
			});
		}

		// Token: 0x0600802C RID: 32812 RVA: 0x001226A3 File Offset: 0x001208A3
		public static FluxAction RemoveData(string stateName)
		{
			return new FluxAction(2, new Dictionary<string, object>
			{
				{
					"stateName",
					stateName
				}
			});
		}

		// Token: 0x0600802D RID: 32813 RVA: 0x001226BC File Offset: 0x001208BC
		public static FluxAction RestoreData(string stateName, string text)
		{
			return new FluxAction(3, new Dictionary<string, object>
			{
				{
					stateName,
					text
				}
			});
		}

		// Token: 0x0600802E RID: 32814 RVA: 0x001226D1 File Offset: 0x001208D1
		public static FluxAction Nothing()
		{
			return new FluxAction(0);
		}

		// Token: 0x0600802F RID: 32815 RVA: 0x001226DC File Offset: 0x001208DC
		public static FluxAction GetUserState(string userID)
		{
			return new FluxAction(25)
			{
				url = HttpConstants.Current.originApi + "/users/" + userID + "/states",
				auth = AuthData.SignatureHmac(HttpConstants.Current.hmacAccessKey, HttpConstants.Current.hmacNotSoSecretKey, GameServerAPI.LoginState.accessToken),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008030 RID: 32816 RVA: 0x00122740 File Offset: 0x00120940
		public static FluxAction GetMyState()
		{
			return new FluxAction(26)
			{
				url = HttpConstants.Current.originApi + "/users/me/states",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008031 RID: 32817 RVA: 0x0012277A File Offset: 0x0012097A
		public static FluxAction GetRemoteConfig()
		{
			return new FluxAction(5)
			{
				url = HttpConstants.GetRemoteConfigUrl(),
				auth = AuthData.None(),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008032 RID: 32818 RVA: 0x0012279F File Offset: 0x0012099F
		public static FluxAction GetPlayerStats()
		{
			return new FluxAction(9)
			{
				url = HttpConstants.Current.originApi + "/users/me/items/player-stats?withGauntletStats=true&withHauntedStats=true&withPveStats=true",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008033 RID: 32819 RVA: 0x001227D9 File Offset: 0x001209D9
		public static FluxAction GetClientData()
		{
			return new FluxAction(10)
			{
				url = HttpConstants.Current.originApi + "/users/me/settings",
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008034 RID: 32820 RVA: 0x00122814 File Offset: 0x00120A14
		public static FluxAction SetClientData(ClientData data)
		{
			return new FluxAction(11)
			{
				url = HttpConstants.Current.originApi + "/users/me/settings",
				data = data,
				auth = AuthData.Token(""),
				method = HttpMethod.Post
			};
		}

		// Token: 0x06008035 RID: 32821 RVA: 0x00122860 File Offset: 0x00120A60
		public static FluxAction GetNews(int offset = 0, int limit = 50)
		{
			string text = Locator<L10NSystem>.Instance.CurrentLanguageCode.ToString();
			return new FluxAction(129)
			{
				url = string.Format("{0}/news?limit={1}&offset={2}&lang={3}", new object[]
				{
					HttpConstants.Current.cmsUrl,
					limit,
					offset,
					text
				}),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008036 RID: 32822 RVA: 0x001228E4 File Offset: 0x00120AE4
		public static Task<Dictionary<int, FluxAction>> RequestAll(int batch, int fromOffset, int total, int itemsPerRequest, Func<int, FluxAction> requestFunc)
		{
			FluxActions.<RequestAll>d__112 <RequestAll>d__;
			<RequestAll>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<RequestAll>d__.batch = batch;
			<RequestAll>d__.fromOffset = fromOffset;
			<RequestAll>d__.total = total;
			<RequestAll>d__.itemsPerRequest = itemsPerRequest;
			<RequestAll>d__.requestFunc = requestFunc;
			<RequestAll>d__.<>1__state = -1;
			<RequestAll>d__.<>t__builder.Start<FluxActions.<RequestAll>d__112>(ref <RequestAll>d__);
			return <RequestAll>d__.<>t__builder.Task;
		}

		// Token: 0x06008037 RID: 32823 RVA: 0x00122948 File Offset: 0x00120B48
		public static Task<Dictionary<int, FluxAction>> RequestAll(int concurrent, List<int> offsets, Func<int, FluxAction> requestFunc)
		{
			FluxActions.<RequestAll>d__113 <RequestAll>d__;
			<RequestAll>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<int, FluxAction>>.Create();
			<RequestAll>d__.concurrent = concurrent;
			<RequestAll>d__.offsets = offsets;
			<RequestAll>d__.requestFunc = requestFunc;
			<RequestAll>d__.<>1__state = -1;
			<RequestAll>d__.<>t__builder.Start<FluxActions.<RequestAll>d__113>(ref <RequestAll>d__);
			return <RequestAll>d__.<>t__builder.Task;
		}

		// Token: 0x06008038 RID: 32824 RVA: 0x0012299C File Offset: 0x00120B9C
		public static FluxAction SearchUser(string keyword, int offset = 0, int limit = 100)
		{
			return new FluxAction(111)
			{
				url = string.Format("{0}/users/profiles?keyword={1}&offset={2}&limit={3}", new object[]
				{
					HttpConstants.Current.originApi,
					keyword,
					offset,
					limit
				}),
				auth = AuthData.None(),
				method = HttpMethod.Get
			};
		}

		// Token: 0x06008039 RID: 32825 RVA: 0x00122A00 File Offset: 0x00120C00
		public static FluxAction GetFriends(int offset = 0, int limit = 100)
		{
			return new FluxAction(112)
			{
				url = string.Format("{0}/users/me/friends?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x0600803A RID: 32826 RVA: 0x00122A54 File Offset: 0x00120C54
		public static FluxAction GetFriendsWithState(int offset = 0, int limit = 100)
		{
			return new FluxAction(113)
			{
				url = string.Format("{0}/users/me/friends/states?offset={1}&limit={2}", HttpConstants.Current.originApi, offset, limit),
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x0600803B RID: 32827 RVA: 0x00122AA5 File Offset: 0x00120CA5
		public static FluxAction GetFriend(string friendID)
		{
			return new FluxAction(114)
			{
				url = HttpConstants.Current.originApi + "/users/me/friends/" + friendID,
				auth = AuthData.Token(""),
				method = HttpMethod.Get
			};
		}

		// Token: 0x0600803C RID: 32828 RVA: 0x00122AE0 File Offset: 0x00120CE0
		public static FluxAction AddFriend(string friendID)
		{
			FluxAction fluxAction = new FluxAction(115);
			fluxAction["friendID"] = friendID;
			fluxAction.data = new
			{
				friendID
			};
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends";
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Post;
			return fluxAction;
		}

		// Token: 0x0600803D RID: 32829 RVA: 0x00122B40 File Offset: 0x00120D40
		public static FluxAction AccceptFriend(string friendID)
		{
			FluxAction fluxAction = new FluxAction(116);
			fluxAction["friendID"] = friendID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends/" + friendID;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Put;
			return fluxAction;
		}

		// Token: 0x0600803E RID: 32830 RVA: 0x00122B94 File Offset: 0x00120D94
		public static FluxAction Unfriend(string friendID)
		{
			FluxAction fluxAction = new FluxAction(117);
			fluxAction["friendID"] = friendID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends/" + friendID;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Delete;
			return fluxAction;
		}

		// Token: 0x0600803F RID: 32831 RVA: 0x00122BE8 File Offset: 0x00120DE8
		public static FluxAction RejectFriend(string friendID)
		{
			FluxAction fluxAction = new FluxAction(118);
			fluxAction["friendID"] = friendID;
			fluxAction.url = HttpConstants.Current.originApi + "/users/me/friends/" + friendID;
			fluxAction.auth = AuthData.Token("");
			fluxAction.method = HttpMethod.Delete;
			return fluxAction;
		}

		// Token: 0x06008040 RID: 32832 RVA: 0x00122C3A File Offset: 0x00120E3A
		public static FluxAction RejectAllFriendRequests()
		{
			return new FluxAction(119)
			{
				url = HttpConstants.Current.originApi + "/users/me/friends/friend-requests",
				auth = AuthData.Token(""),
				method = HttpMethod.Delete
			};
		}

		// Token: 0x02000FFA RID: 4090
		public enum Type
		{
			// Token: 0x040039BE RID: 14782
			Nothing,
			// Token: 0x040039BF RID: 14783
			PersistData,
			// Token: 0x040039C0 RID: 14784
			RemoveData,
			// Token: 0x040039C1 RID: 14785
			RestoreData,
			// Token: 0x040039C2 RID: 14786
			List,
			// Token: 0x040039C3 RID: 14787
			GetRemoteConfig,
			// Token: 0x040039C4 RID: 14788
			PubNubAuthorize,
			// Token: 0x040039C5 RID: 14789
			PubNubRefreshToken,
			// Token: 0x040039C6 RID: 14790
			PubNubPublishMessage,
			// Token: 0x040039C7 RID: 14791
			GetPlayerStats,
			// Token: 0x040039C8 RID: 14792
			GetClientData,
			// Token: 0x040039C9 RID: 14793
			SetClientData,
			// Token: 0x040039CA RID: 14794
			GetMyPvPHistory,
			// Token: 0x040039CB RID: 14795
			GetMyPvEHistory,
			// Token: 0x040039CC RID: 14796
			GetUserPvPHistory,
			// Token: 0x040039CD RID: 14797
			GetUserPvEHistory,
			// Token: 0x040039CE RID: 14798
			GetUserPvPHistoryBattle,
			// Token: 0x040039CF RID: 14799
			GetLeaderboard,
			// Token: 0x040039D0 RID: 14800
			GetSeasonLeaderboard,
			// Token: 0x040039D1 RID: 14801
			GetCollectibleLeaderboard,
			// Token: 0x040039D2 RID: 14802
			GetSeasons,
			// Token: 0x040039D3 RID: 14803
			GetCurrentSeason,
			// Token: 0x040039D4 RID: 14804
			GetUserSeasons,
			// Token: 0x040039D5 RID: 14805
			GetUserSeasonRankRewards,
			// Token: 0x040039D6 RID: 14806
			ClaimAllRankReward,
			// Token: 0x040039D7 RID: 14807
			GetUserState,
			// Token: 0x040039D8 RID: 14808
			GetMyState,
			// Token: 0x040039D9 RID: 14809
			OnboardingItem,
			// Token: 0x040039DA RID: 14810
			UnlockItemsForTest,
			// Token: 0x040039DB RID: 14811
			UnlockAllItemsForTest,
			// Token: 0x040039DC RID: 14812
			CheatUserLevel,
			// Token: 0x040039DD RID: 14813
			GetUserNodes,
			// Token: 0x040039DE RID: 14814
			GetUserChapters,
			// Token: 0x040039DF RID: 14815
			UnlockAllNodesForTest,
			// Token: 0x040039E0 RID: 14816
			GetBlessings,
			// Token: 0x040039E1 RID: 14817
			GetUserBlessings,
			// Token: 0x040039E2 RID: 14818
			GetUserLevelRewards,
			// Token: 0x040039E3 RID: 14819
			ClaimUserLevelRewards,
			// Token: 0x040039E4 RID: 14820
			GetUserItems,
			// Token: 0x040039E5 RID: 14821
			ClaimAfkReward,
			// Token: 0x040039E6 RID: 14822
			ClaimMilestoneReward,
			// Token: 0x040039E7 RID: 14823
			ClaimSelectionPack,
			// Token: 0x040039E8 RID: 14824
			ClaimRandomPack,
			// Token: 0x040039E9 RID: 14825
			GetLastClaimAfk,
			// Token: 0x040039EA RID: 14826
			ConvertItem,
			// Token: 0x040039EB RID: 14827
			ConvertItemList,
			// Token: 0x040039EC RID: 14828
			ConsumePotion,
			// Token: 0x040039ED RID: 14829
			CraftItem,
			// Token: 0x040039EE RID: 14830
			CraftRuneCharm,
			// Token: 0x040039EF RID: 14831
			Disenchant,
			// Token: 0x040039F0 RID: 14832
			GetCraftingStats,
			// Token: 0x040039F1 RID: 14833
			SetPityPoints,
			// Token: 0x040039F2 RID: 14834
			GetSMProfile,
			// Token: 0x040039F3 RID: 14835
			RegisterByEmail,
			// Token: 0x040039F4 RID: 14836
			RegisterByEmailV2,
			// Token: 0x040039F5 RID: 14837
			LoginByEmail,
			// Token: 0x040039F6 RID: 14838
			LoginAnonymous,
			// Token: 0x040039F7 RID: 14839
			LoginBySocial,
			// Token: 0x040039F8 RID: 14840
			LogOut,
			// Token: 0x040039F9 RID: 14841
			OverrideTokens,
			// Token: 0x040039FA RID: 14842
			AnonymousLinkEmail,
			// Token: 0x040039FB RID: 14843
			LinkSocial,
			// Token: 0x040039FC RID: 14844
			ChangePassword,
			// Token: 0x040039FD RID: 14845
			RequestResetPassword,
			// Token: 0x040039FE RID: 14846
			ResetPassword,
			// Token: 0x040039FF RID: 14847
			RequestVerifyEmail,
			// Token: 0x04003A00 RID: 14848
			VerifyEmail,
			// Token: 0x04003A01 RID: 14849
			RefreshToken,
			// Token: 0x04003A02 RID: 14850
			VerifyAccessToken,
			// Token: 0x04003A03 RID: 14851
			Verify2FA,
			// Token: 0x04003A04 RID: 14852
			GetMyAxies,
			// Token: 0x04003A05 RID: 14853
			GetMyAxie,
			// Token: 0x04003A06 RID: 14854
			GetAxie,
			// Token: 0x04003A07 RID: 14855
			GetShops,
			// Token: 0x04003A08 RID: 14856
			GetMyProducts,
			// Token: 0x04003A09 RID: 14857
			BuyProduct,
			// Token: 0x04003A0A RID: 14858
			GetAccessoryConfigs,
			// Token: 0x04003A0B RID: 14859
			GetMyAxieConfigs,
			// Token: 0x04003A0C RID: 14860
			GetMyAxieConfig,
			// Token: 0x04003A0D RID: 14861
			UpsertAxieConfig,
			// Token: 0x04003A0E RID: 14862
			DeleteAxieConfig,
			// Token: 0x04003A0F RID: 14863
			ChangeCurrentAxieConfig,
			// Token: 0x04003A10 RID: 14864
			FirstStart,
			// Token: 0x04003A11 RID: 14865
			CreateTeam,
			// Token: 0x04003A12 RID: 14866
			UpdateTeam,
			// Token: 0x04003A13 RID: 14867
			DeleteTeam,
			// Token: 0x04003A14 RID: 14868
			CreateFakeTeam,
			// Token: 0x04003A15 RID: 14869
			UpdateFakeTeam,
			// Token: 0x04003A16 RID: 14870
			GetMyTeams,
			// Token: 0x04003A17 RID: 14871
			GetMyTeam,
			// Token: 0x04003A18 RID: 14872
			GetMails,
			// Token: 0x04003A19 RID: 14873
			ReadMails,
			// Token: 0x04003A1A RID: 14874
			DeleteMails,
			// Token: 0x04003A1B RID: 14875
			ClaimMails,
			// Token: 0x04003A1C RID: 14876
			CreateProfile,
			// Token: 0x04003A1D RID: 14877
			UpdateName,
			// Token: 0x04003A1E RID: 14878
			UpdateAvatar,
			// Token: 0x04003A1F RID: 14879
			GetMyProfile,
			// Token: 0x04003A20 RID: 14880
			GetProfile,
			// Token: 0x04003A21 RID: 14881
			GetProfileBadge,
			// Token: 0x04003A22 RID: 14882
			QueuePvE,
			// Token: 0x04003A23 RID: 14883
			QueueTutorialPvE,
			// Token: 0x04003A24 RID: 14884
			QueuePracticePvP,
			// Token: 0x04003A25 RID: 14885
			QueueRankedPvP,
			// Token: 0x04003A26 RID: 14886
			QueueTutorialPvP,
			// Token: 0x04003A27 RID: 14887
			QueueMode,
			// Token: 0x04003A28 RID: 14888
			StartGauntletSession,
			// Token: 0x04003A29 RID: 14889
			AbandonPvE,
			// Token: 0x04003A2A RID: 14890
			ChallengeFriend,
			// Token: 0x04003A2B RID: 14891
			ConfirmChallenge,
			// Token: 0x04003A2C RID: 14892
			CancelChallenge,
			// Token: 0x04003A2D RID: 14893
			SearchUser,
			// Token: 0x04003A2E RID: 14894
			GetFriends,
			// Token: 0x04003A2F RID: 14895
			GetFriendsWithState,
			// Token: 0x04003A30 RID: 14896
			GetFriend,
			// Token: 0x04003A31 RID: 14897
			AddFriend,
			// Token: 0x04003A32 RID: 14898
			AcceptFriend,
			// Token: 0x04003A33 RID: 14899
			Unfriend,
			// Token: 0x04003A34 RID: 14900
			RejectFriend,
			// Token: 0x04003A35 RID: 14901
			RejectAllFriendRequests,
			// Token: 0x04003A36 RID: 14902
			GetBlockedUsers,
			// Token: 0x04003A37 RID: 14903
			GetBlockedUser,
			// Token: 0x04003A38 RID: 14904
			BlockUser,
			// Token: 0x04003A39 RID: 14905
			UnblockUser,
			// Token: 0x04003A3A RID: 14906
			CheckServerAssetVersion,
			// Token: 0x04003A3B RID: 14907
			GetUserDailyReward,
			// Token: 0x04003A3C RID: 14908
			GetListDailyReward,
			// Token: 0x04003A3D RID: 14909
			ClaimDailyReward,
			// Token: 0x04003A3E RID: 14910
			ReclaimDailyReward,
			// Token: 0x04003A3F RID: 14911
			GetNews,
			// Token: 0x04003A40 RID: 14912
			UpgradePartAxie,
			// Token: 0x04003A41 RID: 14913
			AwakenAxie,
			// Token: 0x04003A42 RID: 14914
			GetMilestoneAxie,
			// Token: 0x04003A43 RID: 14915
			ClaimMilestoneAxie,
			// Token: 0x04003A44 RID: 14916
			LoginCaptchaCheck,
			// Token: 0x04003A45 RID: 14917
			LogincaptchaSubmit,
			// Token: 0x04003A46 RID: 14918
			GetPvEProgression
		}
	}
}
