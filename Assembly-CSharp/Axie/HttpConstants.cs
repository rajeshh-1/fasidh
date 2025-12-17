using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000991 RID: 2449
	public class HttpConstants
	{
		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x060062F0 RID: 25328 RVA: 0x000C45C3 File Offset: 0x000C27C3
		// (set) Token: 0x060062F1 RID: 25329 RVA: 0x000C45D4 File Offset: 0x000C27D4
		public static string ProfileTag
		{
			get
			{
				return PlayerPrefs.GetString("ProfileTag").Trim();
			}
			set
			{
				PlayerPrefs.SetString("ProfileTag", value.Trim());
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x060062F2 RID: 25330 RVA: 0x000C45E6 File Offset: 0x000C27E6
		// (set) Token: 0x060062F3 RID: 25331 RVA: 0x000C45FC File Offset: 0x000C27FC
		public static Env Current
		{
			get
			{
				Env result;
				if ((result = HttpConstants.currentEnv) == null)
				{
					result = (HttpConstants.currentEnv = HttpConstants.Builtin);
				}
				return result;
			}
			set
			{
				HttpConstants.currentEnv = value;
			}
		}

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x060062F4 RID: 25332 RVA: 0x000C4604 File Offset: 0x000C2804
		private static Env Builtin
		{
			get
			{
				return HttpConstants.ProductionEnv;
			}
		}

		// Token: 0x060062F5 RID: 25333 RVA: 0x000C460B File Offset: 0x000C280B
		public static Env CloneBuiltin()
		{
			return JsonConvert.DeserializeObject<Env>(JsonConvert.SerializeObject(HttpConstants.Builtin));
		}

		// Token: 0x060062F6 RID: 25334 RVA: 0x000C461C File Offset: 0x000C281C
		public static string GetRemoteConfigUrl()
		{
			return Path.Combine(HttpConstants.RemoteConfigUrls[HttpConstants.RemoteConfigUrlIndex % HttpConstants.RemoteConfigUrls.Length], HttpConstants.Current.profile + HttpConstants.ProfileTag + ".json").NoCache();
		}

		// Token: 0x040024F5 RID: 9461
		private static readonly Env DevEnv = new Env
		{
			profile = "dev",
			accountApi2 = "https://athena-staging.skymavis.one/v2",
			originApi = "https://origin-staging.skymavis.one/v2",
			dataApi = "https://tracking-staging.skymavis.one",
			graphQLUrl = "https://graphql-gateway.axieinfinity.com/staging/graphql",
			cmsUrl = "https://contest-api-stag.skymavis.one/v1",
			battleLogsUrl = "https://origin-stg.skymavis.one/v1/users/me/battle-logs",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-stg-origin-battle-replay/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-stg-origin-battle-replay/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/sm-stg-origin-assets",
			addressableUrl = "https://storage.googleapis.com/sm-dev-origin-assets/addr",
			addressableV2Url = "https://storage.googleapis.com/sm-dev-origin-assets/addr2",
			remoteUrl = "https://storage.googleapis.com/sm-dev-origin-assets/remote",
			deeplinkUrl = "https://storage.googleapis.com/sm-stg-origin-assets/origin.html?",
			hmacAccessKey = "1ec7f2afae7c648b8d6e4d2855cad7ff",
			hmacNotSoSecretKey = "S72jNCzbRnNxl1AvugjzsTu3pBu8bsjPsAod1A8CPxY=",
			common = new Env.Common
			{
				checkMultipleInstances = false,
				accountDeletable = false,
				checkHubTokens = false,
				frcFetchTimeSpan = 0,
				consoleLogColor = new Color(0.5f, 1f, 0.5f)
			},
			pubnub = new Env.PubNub
			{
				publishKey = "",
				subscribeKey = "sub-c-3b09b7da-2f9b-433b-b76d-d30655fc1d7d",
				secretKey = "",
				serviceUrl = "https://mercury-stag.skymavis.one/communication/v1",
				platform = "origin",
				provider = "pubnub",
				logError = false,
				logException = false
			},
			analytic = new Env.Analytic
			{
				postUrl = "https://tracking-staging.skymavis.one/track",
				apiKey = "origin_client@staging",
				enableBacktraceFixer = false
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api-stag.skymavis.one",
				useMinMaxQuantity = true,
				useMissionTypeFromNotification = true
			},
			battle = new Env.Battle
			{
				chatEnable = true
			},
			axp = new Env.Axp
			{
				urlEvolveAxie = "https://dev-app-axie.skymavis.one/profile/inventory/axies/{id}/",
				urlAscendAxie = "https://dev-app-axie.skymavis.one/profile/inventory/axies/{id}/"
			},
			loginCaptcha = new Env.LoginCaptcha
			{
				host = "https://tracking-staging.skymavis.one",
				appKey = "8e50ef51-e7b2-4472-b985-8a70dea27568"
			}
		};

		// Token: 0x040024F6 RID: 9462
		private static readonly Env TestEnv = new Env
		{
			profile = "test",
			accountApi2 = "https://athena-staging.skymavis.one/v2",
			originApi = "https://origin-staging.skymavis.one/v2",
			dataApi = "https://tracking-staging.skymavis.one",
			graphQLUrl = "https://graphql-gateway.axieinfinity.com/staging/graphql",
			cmsUrl = "https://contest-api-stag.skymavis.one/v1",
			battleLogsUrl = "https://origin-stg.skymavis.one/v1/users/me/battle-logs",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-stg-origin-battle-replay/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-stg-origin-battle-replay/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/sm-stg-origin-assets",
			addressableUrl = "https://storage.googleapis.com/sm-stg-origin-assets/addr",
			addressableV2Url = "https://storage.googleapis.com/sm-stg-origin-assets/addr2",
			remoteUrl = "https://storage.googleapis.com/sm-stg-origin-assets/remote",
			deeplinkUrl = "https://storage.googleapis.com/sm-stg-origin-assets/origin.html?",
			hmacAccessKey = "1ec7f2afae7c648b8d6e4d2855cad7ff",
			hmacNotSoSecretKey = "S72jNCzbRnNxl1AvugjzsTu3pBu8bsjPsAod1A8CPxY=",
			common = new Env.Common
			{
				checkMultipleInstances = false,
				accountDeletable = false,
				checkHubTokens = false,
				frcFetchTimeSpan = 0,
				consoleLogColor = new Color(0.5f, 1f, 0.5f)
			},
			pubnub = new Env.PubNub
			{
				publishKey = "",
				subscribeKey = "sub-c-3b09b7da-2f9b-433b-b76d-d30655fc1d7d",
				secretKey = "",
				serviceUrl = "https://mercury-stag.skymavis.one/communication/v1",
				platform = "origin",
				provider = "pubnub",
				logError = false,
				logException = false
			},
			analytic = new Env.Analytic
			{
				postUrl = "https://tracking-staging.skymavis.one/track",
				apiKey = "origin_client@staging",
				enableBacktraceFixer = false
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api-stag.skymavis.one",
				useMinMaxQuantity = true,
				useMissionTypeFromNotification = true
			},
			battle = new Env.Battle
			{
				chatEnable = true
			},
			axp = new Env.Axp
			{
				urlEvolveAxie = "https://dev-app-axie.skymavis.one/profile/inventory/axies/{id}/",
				urlAscendAxie = "https://dev-app-axie.skymavis.one/profile/inventory/axies/{id}/"
			},
			loginCaptcha = new Env.LoginCaptcha
			{
				host = "https://tracking-staging.skymavis.one",
				appKey = "8e50ef51-e7b2-4472-b985-8a70dea27568"
			},
			unequipAllConfig = new UnequipAllConfig
			{
				configs = new List<UnequipAllConfig.Config>
				{
					new UnequipAllConfig.Config
					{
						id = "season_8.5",
						startTime = 0L,
						endTime = 1718164800L,
						title = "rune_charm_unequipped_notice_title",
						content = "rune_charm_unequipped_notice",
						actionBtnPath = "Panel:ShopView:origins_minishop:mini_shop_rune_charm"
					}
				}
			},
			bountyBoard = new BountyBoard
			{
				url = "https://app.axieinfinity.com/daily-bounty-board/",
				enable = true,
				enableNoti = true,
				baseTime = new DateTime(2024, 6, 10, 3, 0, 0),
				contents = new List<BountyBoard.Content>
				{
					new BountyBoard.Content
					{
						image = "bounty/bounty_step_1",
						text = "bounty_board_step_1"
					},
					new BountyBoard.Content
					{
						image = "bounty/bounty_step_2",
						imageScale = 1.5f,
						text = "bounty_board_step_2"
					},
					new BountyBoard.Content
					{
						image = "bounty/bounty_step_3",
						imageScale = 1.25f,
						text = "bounty_board_step_3"
					}
				}
			}
		};

		// Token: 0x040024F7 RID: 9463
		private static readonly Env ProductionEnv = new Env
		{
			profile = "production",
			accountApi2 = "https://athena.skymavis.com/v2",
			originApi = "https://game-api-origin.skymavis.com/v2",
			dataApi = "https://x.skymavis.com",
			graphQLUrl = "https://graphql-gateway.axieinfinity.com/graphql",
			cmsUrl = "https://contest-api.skymavis.com/v1",
			battleLogsUrl = "https://game-api-origin.skymavis.com/v1/users/me/battle-logs",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/origin-production",
			addressableUrl = "https://storage.googleapis.com/origin-production/addr",
			addressableV2Url = "https://storage.googleapis.com/origin-production/addr2",
			remoteUrl = "https://storage.googleapis.com/origin-production/remote",
			deeplinkUrl = "https://storage.googleapis.com/origin-production/origin.html?",
			hmacAccessKey = "1ee1a3999a2e6d609b69922d094023f9",
			hmacNotSoSecretKey = "lGl9O7Je+qrTHyKbyv13TW5C5Sba+0e9ojQNOZagajs=",
			common = new Env.Common(),
			analytic = new Env.Analytic
			{
				postUrl = "https://x.skymavis.com/track",
				apiKey = "ycNSGMKzEcXsMpSMzjmC6tVCbjbaQTks"
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api.skymavis.com"
			},
			battle = new Env.Battle()
		};

		// Token: 0x040024F8 RID: 9464
		private static readonly Env ProductionTestEnv = new Env
		{
			profile = "production-test",
			accountApi2 = "https://athena.skymavis.com/v2",
			originApi = "https://game-api-origin.skymavis.com/v2",
			dataApi = "https://x.skymavis.com",
			graphQLUrl = "https://graphql-gateway.axieinfinity.com/graphql",
			cmsUrl = "https://contest-api.skymavis.com/v1",
			battleLogsUrl = "https://x.skymavis.com/origin/battle-history",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v1/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v1/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/sm-stg-origin-assets",
			addressableUrl = "https://storage.googleapis.com/sm-stg-origin-assets/addr-prod-test",
			addressableV2Url = "https://storage.googleapis.com/sm-stg-origin-assets/addr2-prod-test",
			remoteUrl = "https://storage.googleapis.com/sm-stg-origin-assets/remote-prod-test",
			deeplinkUrl = "https://storage.googleapis.com/origin-production/origin.html?",
			hmacAccessKey = "1ee1a3999a2e6d609b69922d094023f9",
			hmacNotSoSecretKey = "lGl9O7Je+qrTHyKbyv13TW5C5Sba+0e9ojQNOZagajs=",
			analytic = new Env.Analytic
			{
				postUrl = "https://x.skymavis.com/track",
				apiKey = "ycNSGMKzEcXsMpSMzjmC6tVCbjbaQTks"
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api.skymavis.com"
			}
		};

		// Token: 0x040024F9 RID: 9465
		private static Env currentEnv;

		// Token: 0x040024FA RID: 9466
		public static int RemoteConfigUrlIndex = 0;

		// Token: 0x040024FB RID: 9467
		private static readonly string[] RemoteConfigUrls = new string[]
		{
			"https://storage.googleapis.com/sm-prod-origin-assets/origin/config",
			"https://storage.googleapis.com/origin-production/config",
			"https://storage.googleapis.com/sm-stg-origin-assets/config",
			"https://storage.googleapis.com/sm-dev-origin-assets/config"
		};

		// Token: 0x040024FC RID: 9468
		private static readonly Env StoreAndroidEnv = new Env
		{
			profile = "production-android-store",
			buildDistribution = "GooglePlay",
			accountApi2 = "https://athena.skymavis.com/v2",
			originApi = "https://game-api-origin.skymavis.com/v2",
			dataApi = "https://x.skymavis.com",
			cmsUrl = "https://contest-api.skymavis.com/v1",
			battleLogsUrl = "https://game-api-origin.skymavis.com/v1/users/me/battle-logs",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/origin-production",
			addressableUrl = "https://storage.googleapis.com/origin-production/addr",
			addressableV2Url = "https://storage.googleapis.com/origin-production/addr2",
			remoteUrl = "https://storage.googleapis.com/origin-production/remote",
			deeplinkUrl = "https://storage.googleapis.com/origin-production/origin.html?",
			hmacAccessKey = "1ee1a3999a2e6d609b69922d094023f9",
			hmacNotSoSecretKey = "lGl9O7Je+qrTHyKbyv13TW5C5Sba+0e9ojQNOZagajs=",
			postFixEnv = "_store",
			common = new Env.Common
			{
				accountDeletable = true,
				confirmDownload = true,
				enableBlessings = false
			},
			appDotAxie = new Env.AppDotAxie
			{
				enable = false
			},
			analytic = new Env.Analytic
			{
				postUrl = "https://x.skymavis.com/track",
				apiKey = "ycNSGMKzEcXsMpSMzjmC6tVCbjbaQTks"
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api.skymavis.com"
			},
			store = new Env.Store
			{
				enable = true,
				android = string.Empty,
				showGotoMarketInShop = false,
				tokens = new List<Env.Store.ConfigToken>
				{
					new Env.Store.ConfigToken
					{
						tokenStandard = "ERC20",
						canShow = false
					},
					new Env.Store.ConfigToken
					{
						tokenStandard = "ERC1155",
						canShow = false
					}
				}
			},
			currencyStores = new List<Env.CurrencyStore>
			{
				new Env.CurrencyStore
				{
					itemId = "scrap",
					uri = "Panel:NewUI/Disenchanting"
				}
			},
			metamorph = new MetamorphConfig
			{
				axieMarketplaceUrl = string.Empty
			}
		};

		// Token: 0x040024FD RID: 9469
		private static readonly Env StoreIOSEnv = new Env
		{
			profile = "production-ios-store",
			buildDistribution = "AppStore",
			accountApi2 = "https://athena.skymavis.com/v2",
			originApi = "https://game-api-origin.skymavis.com/v2",
			dataApi = "https://x.skymavis.com",
			cmsUrl = "https://contest-api.skymavis.com/v1",
			battleLogsUrl = "https://game-api-origin.skymavis.com/v1/users/me/battle-logs",
			pvpBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pvp_battle_replay",
			pveBattleLogUrl = "https://storage.googleapis.com/sm-prod-origin-battle-replay-v2/pve_battle_replay",
			assetUrl = "https://storage.googleapis.com/origin-production",
			addressableUrl = "https://storage.googleapis.com/origin-production/addr",
			addressableV2Url = "https://storage.googleapis.com/origin-production/addr2",
			remoteUrl = "https://storage.googleapis.com/origin-production/remote",
			deeplinkUrl = "https://storage.googleapis.com/origin-production/origin.html?",
			hmacAccessKey = "1ee1a3999a2e6d609b69922d094023f9",
			hmacNotSoSecretKey = "lGl9O7Je+qrTHyKbyv13TW5C5Sba+0e9ojQNOZagajs=",
			postFixEnv = "_store",
			common = new Env.Common
			{
				accountDeletable = true,
				confirmDownload = true,
				enableBlessings = false,
				showIDFAConsent = true
			},
			appDotAxie = new Env.AppDotAxie
			{
				enable = false
			},
			analytic = new Env.Analytic
			{
				postUrl = "https://x.skymavis.com/track",
				apiKey = "ycNSGMKzEcXsMpSMzjmC6tVCbjbaQTks"
			},
			mission = new Env.Mission
			{
				domainUrl = "https://mission-api.skymavis.com"
			},
			currencyStores = new List<Env.CurrencyStore>
			{
				new Env.CurrencyStore
				{
					itemId = "scrap",
					uri = "Panel:NewUI/Disenchanting"
				}
			},
			store = new Env.Store
			{
				enable = true,
				android = string.Empty,
				showGotoMarketInShop = false,
				tokens = new List<Env.Store.ConfigToken>
				{
					new Env.Store.ConfigToken
					{
						tokenStandard = "ERC20",
						canShow = false
					},
					new Env.Store.ConfigToken
					{
						tokenStandard = "ERC1155",
						canShow = false
					}
				}
			},
			metamorph = new MetamorphConfig
			{
				axieMarketplaceUrl = string.Empty
			}
		};
	}
}
