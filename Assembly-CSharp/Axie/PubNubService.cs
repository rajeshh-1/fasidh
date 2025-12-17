using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Axie.Toast.Core;
using Axie.Toast.Origin;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PubNubAPI;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x0200118A RID: 4490
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class PubNubService : UnitySingleton<PubNubService>
	{
		// Token: 0x0600867C RID: 34428 RVA: 0x00137A3A File Offset: 0x00135C3A
		private IEnumerator LoopGetToken()
		{
			WaitForSeconds wait = new WaitForSeconds(10f);
			for (;;)
			{
				if (this.pubNubToken != null)
				{
					DateTime utcNow = DateTime.UtcNow;
					if ((this.pubNubToken.expires_at.FromUnixTimeS() - utcNow).TotalSeconds <= (double)HttpConstants.Current.pubnub.beforeRefresh)
					{
						PubNubService.RefreshToken(delegate(PubNubToken token)
						{
							if (token == null)
							{
								return;
							}
							this.pubNubToken = token;
							try
							{
								this.pubNub.SetToken(this.pubNubToken.token);
								if (HttpConstants.Current.pubnub.subcribeAfterRefresh)
								{
									this.pubNub.Subscribe().Channels(this.pubNubToken.channels).Execute();
								}
								Debug.Log("[pn] refreshed");
							}
							catch (Exception exception)
							{
								if (HttpConstants.Current.pubnub.logException)
								{
									Debug.LogException(exception);
								}
							}
						});
					}
				}
				yield return wait;
			}
			yield break;
		}

		// Token: 0x0600867D RID: 34429 RVA: 0x00137A4C File Offset: 0x00135C4C
		private static void LogToken(PubNubToken token)
		{
			if (!HttpConstants.Current.pubnub.logToken)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("pn_log_token: \ntoken start >>>");
			stringBuilder.AppendLine(token.expires_at.ToString());
			DateTime dateTime = token.expires_at.FromUnixTimeS();
			stringBuilder.AppendLine(dateTime.ToLongDateString() + dateTime.ToLongTimeString());
			DateTime utcNow = DateTime.UtcNow;
			stringBuilder.AppendLine("seconds remain: " + (token.expires_at.FromUnixTimeS() - utcNow).TotalSeconds.ToString());
			stringBuilder.AppendLine("token end <<<<");
			Debug.LogException(new Exception(stringBuilder.ToString()));
		}

		// Token: 0x0600867E RID: 34430 RVA: 0x00137B08 File Offset: 0x00135D08
		private static void Authorize(Action<PubNubToken> onComplete)
		{
			GameServerAPI.Dispatch(FluxActions.PubNubAuthorize(), delegate(FluxAction action)
			{
				if (action.error == null)
				{
					if (HttpConstants.Current.pubnub.logToken)
					{
						Debug.LogException(new Exception("pn_authorize: \n" + action.response));
					}
					PubNubToken pubNubToken = JsonConvert.DeserializeObject<PubNubToken>(action.response);
					if (pubNubToken != null && !pubNubToken.token.IsNullOrEmpty())
					{
						if (pubNubToken.channels.Count((string x) => !x.IsNullOrEmpty()) > 0)
						{
							PubNubService.LogToken(pubNubToken);
							Action<PubNubToken> onComplete2 = onComplete;
							if (onComplete2 == null)
							{
								return;
							}
							onComplete2(pubNubToken);
							return;
						}
					}
					if (HttpConstants.Current.pubnub.logError)
					{
						Debug.LogException(new Exception("pn_authorize_invalid_token: \n" + action.response));
					}
					Action<PubNubToken> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(null);
					return;
				}
				else
				{
					if (HttpConstants.Current.pubnub.logError)
					{
						Debug.LogException(new Exception("pn_authorize_response: \n" + action.response));
						if (action.error != null)
						{
							Debug.LogException(new Exception("pn_authorize_response_error: \n" + JsonConvert.SerializeObject(action.error)));
						}
					}
					Action<PubNubToken> onComplete4 = onComplete;
					if (onComplete4 == null)
					{
						return;
					}
					onComplete4(null);
					return;
				}
			});
		}

		// Token: 0x0600867F RID: 34431 RVA: 0x00137B38 File Offset: 0x00135D38
		private static void RefreshToken(Action<PubNubToken> onComplete)
		{
			GameServerAPI.Dispatch(FluxActions.PubNubRefresh(), delegate(FluxAction action)
			{
				if (action.error == null)
				{
					if (HttpConstants.Current.pubnub.logToken)
					{
						Debug.LogException(new Exception("pn_refresh: \n" + action.response));
					}
					PubNubToken pubNubToken = JsonConvert.DeserializeObject<PubNubToken>(action.response);
					if (pubNubToken != null && !pubNubToken.token.IsNullOrEmpty())
					{
						if (pubNubToken.channels.Count((string x) => !x.IsNullOrEmpty()) > 0)
						{
							PubNubService.LogToken(pubNubToken);
							Action<PubNubToken> onComplete2 = onComplete;
							if (onComplete2 == null)
							{
								return;
							}
							onComplete2(pubNubToken);
							return;
						}
					}
					if (HttpConstants.Current.pubnub.logError)
					{
						Debug.LogException(new Exception("pn_refresh_invalid_token: \n" + action.response));
					}
					Action<PubNubToken> onComplete3 = onComplete;
					if (onComplete3 == null)
					{
						return;
					}
					onComplete3(null);
					return;
				}
				else
				{
					if (HttpConstants.Current.pubnub.logError)
					{
						Debug.LogException(new Exception("pn_refresh_response: \n" + action.response));
						if (action.error != null)
						{
							Debug.LogException(new Exception("pn_refresh_response_error: \n" + JsonConvert.SerializeObject(action.error)));
						}
					}
					Action<PubNubToken> onComplete4 = onComplete;
					if (onComplete4 == null)
					{
						return;
					}
					onComplete4(null);
					return;
				}
			});
		}

		// Token: 0x06008680 RID: 34432 RVA: 0x00137B68 File Offset: 0x00135D68
		public void RegisterCallback(Action<PubNubMessage> callback)
		{
			this.onReceiveMessage = (Action<PubNubMessage>)Delegate.Combine(this.onReceiveMessage, callback);
		}

		// Token: 0x06008681 RID: 34433 RVA: 0x00137B81 File Offset: 0x00135D81
		public void UnregisterCallback(Action<PubNubMessage> callback)
		{
			this.onReceiveMessage = (Action<PubNubMessage>)Delegate.Remove(this.onReceiveMessage, callback);
		}

		// Token: 0x06008682 RID: 34434 RVA: 0x00137B9A File Offset: 0x00135D9A
		private void Dispatch(PubNubMessage message)
		{
			Action<PubNubMessage> action = this.onReceiveMessage;
			if (action == null)
			{
				return;
			}
			action(message);
		}

		// Token: 0x17001746 RID: 5958
		// (get) Token: 0x06008683 RID: 34435 RVA: 0x00137BAD File Offset: 0x00135DAD
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("Pubnub");
			}
		}

		// Token: 0x06008684 RID: 34436 RVA: 0x00137BBC File Offset: 0x00135DBC
		public void InitializePubNub()
		{
			if (GameServerAPI.LoginState == null || string.IsNullOrEmpty(GameServerAPI.LoginState.userID))
			{
				return;
			}
			if (this.pubNubUserId != GameServerAPI.LoginState.userID)
			{
				this.pubNub = null;
				this.pubNubToken = null;
			}
			if (this.pubNub != null)
			{
				return;
			}
			if (string.IsNullOrEmpty(HttpConstants.Current.pubnub.subscribeKey))
			{
				return;
			}
			base.StopCoroutine("LoopGetToken");
			PubNubService.Authorize(delegate(PubNubToken token)
			{
				if (token != null)
				{
					this.pubNubToken = token;
					this.OnAuthorized();
					base.StartCoroutine("LoopGetToken");
					return;
				}
				Log.Warning("Pubnub", "Can not authorize", null);
			});
		}

		// Token: 0x06008685 RID: 34437 RVA: 0x00137C44 File Offset: 0x00135E44
		private void OnAuthorized()
		{
			this.pubNubUserId = GameServerAPI.LoginState.userID;
			PNConfiguration pnConfiguration = new PNConfiguration
			{
				SubscribeKey = HttpConstants.Current.pubnub.subscribeKey,
				PublishKey = HttpConstants.Current.pubnub.publishKey,
				SecretKey = HttpConstants.Current.pubnub.secretKey,
				LogVerbosity = PNLogVerbosity.BODY,
				UserId = GameServerAPI.LoginState.userID
			};
			this.pubNub = new PubNub(pnConfiguration, base.gameObject);
			this.pubNub.SubscribeCallback += PubNubService.SubscribeCallback;
			try
			{
				this.pubNub.SetToken(this.pubNubToken.token);
				this.pubNub.Subscribe().Channels(this.pubNubToken.channels).Execute();
			}
			catch (Exception exception)
			{
				if (HttpConstants.Current.pubnub.logException)
				{
					Debug.LogException(exception);
				}
			}
		}

		// Token: 0x06008686 RID: 34438 RVA: 0x00137D48 File Offset: 0x00135F48
		public static void SubscribeCallback(object _, EventArgs e)
		{
			if (HttpConstants.Current.pubnub.logAllCallback)
			{
				Debug.LogException(new Exception("pn_callback: \n" + JsonConvert.SerializeObject(e)));
			}
			SubscribeEventEventArgs subscribeEventEventArgs = e as SubscribeEventEventArgs;
			if (subscribeEventEventArgs == null)
			{
				return;
			}
			PNStatus status = subscribeEventEventArgs.Status;
			if (status != null && status.Category == PNStatusCategory.PNConnectedCategory)
			{
				PubNubService.SendPresence();
			}
			if (subscribeEventEventArgs.MessageResult == null)
			{
				return;
			}
			PubNubService.ProcessJson(JsonConvert.SerializeObject(subscribeEventEventArgs.MessageResult.Payload));
		}

		// Token: 0x06008687 RID: 34439 RVA: 0x00137DC4 File Offset: 0x00135FC4
		public static void ProcessJson(string json)
		{
			PubNubMessage pubNubMessage = JsonConvert.DeserializeObject<PubNubMessage>(json);
			if (pubNubMessage == null)
			{
				return;
			}
			string type = pubNubMessage.type;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num <= 2378345959U)
			{
				if (num <= 2302678694U)
				{
					if (num != 2078793722U)
					{
						if (num == 2302678694U)
						{
							if (type == "push_data")
							{
								PubNubService.PushData(pubNubMessage);
							}
						}
					}
					else if (type == "friend_requested")
					{
						PubNubService.FriendRequested(pubNubMessage);
					}
				}
				else if (num != 2362658692U)
				{
					if (num == 2378345959U)
					{
						if (type == "unfriended")
						{
							PubNubService.Unfriended(pubNubMessage);
						}
					}
				}
				else if (type == "presence")
				{
					PubNubService.OnGotPresence(pubNubMessage);
				}
			}
			else if (num <= 3330817454U)
			{
				if (num != 2615133067U)
				{
					if (num == 3330817454U)
					{
						if (type == "challenged")
						{
							PubNubService.Challenged(pubNubMessage);
						}
					}
				}
				else if (type == "mission_update")
				{
					PubNubService.MissionUpdated(pubNubMessage);
				}
			}
			else if (num != 3757188479U)
			{
				if (num != 3883534395U)
				{
					if (num == 4243586567U)
					{
						if (type == "friend_accepted")
						{
							PubNubService.FriendAccepted(pubNubMessage);
						}
					}
				}
				else if (type == "pull_data")
				{
					PubNubService.PullData(pubNubMessage);
				}
			}
			else if (type == "axie_transferred")
			{
				PubNubService.AxieTransferred(pubNubMessage);
			}
			if (pubNubMessage.type.IsOk())
			{
				UnitySingleton<PubNubService>.instance.PlaySfx(pubNubMessage.type);
			}
			UnitySingleton<PubNubService>.instance.Dispatch(pubNubMessage);
		}

		// Token: 0x06008688 RID: 34440 RVA: 0x00137F74 File Offset: 0x00136174
		private static void PullData(PubNubMessage message)
		{
			PubNubService.<>c__DisplayClass17_0 CS$<>8__locals1 = new PubNubService.<>c__DisplayClass17_0();
			PubNubMessage.PullData pullData;
			if (message == null)
			{
				pullData = null;
			}
			else
			{
				JObject payload = message.payload;
				pullData = ((payload != null) ? payload.ToObject<PubNubMessage.PullData>() : null);
			}
			PubNubMessage.PullData pullData2 = pullData;
			if (pullData2 == null)
			{
				return;
			}
			if (pullData2.types == null || pullData2.types.Count == 0)
			{
				HomeJobSystem.AddJob(new Action(PubNubService.<PullData>g__forceToSplash|17_0), HomeJobPriority.System);
				return;
			}
			List<string> types = pullData2.types;
			CS$<>8__locals1.actions = new List<FluxAction>();
			using (List<string>.Enumerator enumerator = types.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string type = enumerator.Current;
					FluxAction item = FluxActions.userModels().Find(([TupleElementNames(new string[]
					{
						"type",
						"nameOfList",
						"getAction"
					})] ValueTuple<Type, string, FluxAction> x) => x.Item2 == type).Item3;
					if (item != null)
					{
						CS$<>8__locals1.actions.Add(item);
					}
				}
			}
			if (CS$<>8__locals1.actions.Count == 0)
			{
				HomeJobSystem.AddJob(new Action(CS$<>8__locals1.<PullData>g__run|2), HomeJobPriority.System);
				return;
			}
			if (types.Contains("userItems"))
			{
				HomeJobSystem.AddJob(new Action(PubNubService.<PullData>g__fetchAllItems|17_1), HomeJobPriority.System);
			}
		}

		// Token: 0x06008689 RID: 34441 RVA: 0x00138098 File Offset: 0x00136298
		private static void PushData(PubNubMessage message)
		{
			PubNubService.<>c__DisplayClass18_0 CS$<>8__locals1 = new PubNubService.<>c__DisplayClass18_0();
			PubNubService.<>c__DisplayClass18_0 CS$<>8__locals2 = CS$<>8__locals1;
			PubNubMessage.PushData pushData;
			if (message == null)
			{
				pushData = null;
			}
			else
			{
				JObject payload = message.payload;
				pushData = ((payload != null) ? payload.ToObject<PubNubMessage.PushData>() : null);
			}
			CS$<>8__locals2.pushData = pushData;
			if (CS$<>8__locals1.pushData == null)
			{
				return;
			}
			PubNubService.ProcessMessageNow(CS$<>8__locals1.pushData);
			HomeJobSystem.AddJob(delegate()
			{
				PubNubService.ProcessMessageAtHome(CS$<>8__locals1.pushData);
			}, HomeJobPriority.System);
		}

		// Token: 0x0600868A RID: 34442 RVA: 0x001380F0 File Offset: 0x001362F0
		private static void ProcessMessageNow(PubNubMessage.PushData pushData)
		{
			string context = pushData.context;
			if (!(context == "xp_battle") && !(context == "xp_potion"))
			{
				if (!(context == "axie_delegation"))
				{
					if (!(context == "axie_evolution"))
					{
						return;
					}
					PubNubMessage.AxieEvolution axieEvolution = pushData.data.ToObject<PubNubMessage.AxieEvolution>();
					if (axieEvolution != null)
					{
						PubNubService.AxieEvolution(axieEvolution);
					}
				}
				else
				{
					PubNubMessage.AxieDelegation axieDelegation = pushData.data.ToObject<PubNubMessage.AxieDelegation>();
					if (axieDelegation != null)
					{
						PubNubService.AxieDelegation(axieDelegation);
						return;
					}
				}
			}
			else
			{
				PubNubMessage.XPData xpdata = pushData.data.ToObject<PubNubMessage.XPData>();
				if (xpdata != null)
				{
					GameServerAPI.Dispatch(FluxActions.GetMyAxie(1, (long)xpdata.axieID));
					ToastManager.Queue(new XPToast(xpdata));
					return;
				}
			}
		}

		// Token: 0x0600868B RID: 34443 RVA: 0x00138198 File Offset: 0x00136398
		private static void ProcessMessageAtHome(PubNubMessage.PushData pushData)
		{
			string text = string.Empty;
			if (pushData.context.IsOk())
			{
				string context = pushData.context;
				string text2;
				if (!(context == "deposit"))
				{
					if (!(context == "withdraw"))
					{
						if (!(context == "levelup"))
						{
							if (!(context == "crafting_levelup"))
							{
								text2 = string.Empty;
							}
							else
							{
								text2 = I2L.noti_reward_crafting_levelup;
							}
						}
						else
						{
							text2 = I2L.noti_reward_levelup;
						}
					}
					else
					{
						text2 = I2L.noti_reward_withdraw;
					}
				}
				else
				{
					text2 = I2L.noti_reward_deposit;
				}
				text = text2;
			}
			if (!text.IsOk())
			{
				text = I2L.SafeGet("noti_reward_" + pushData.context, null, null);
			}
			if (text.IsOk())
			{
				ToastManager.Queue(new NotificationToast(text, 4f));
			}
			if (pushData.context == "deposit")
			{
				UserDataChanges userData = pushData.userData;
				bool flag;
				if (userData == null)
				{
					flag = false;
				}
				else
				{
					List<UserItem> userItems = userData.userItems;
					int? num = (userItems != null) ? new int?(userItems.Count) : null;
					int num2 = 0;
					flag = (num.GetValueOrDefault() > num2 & num != null);
				}
				if (flag)
				{
					UserDataChanges userData2 = pushData.userData;
					if (userData2 != null)
					{
						userData2.userItems.Clear();
					}
					PubNubService.FetchUserItemsAndCheckRewards();
				}
			}
			else if (pushData.context == "force_change_profile_name")
			{
				if (pushData.data != null)
				{
					ProfileData profileState = GameServerAPI.ProfileState;
					PubNubMessage.ChangeNameData changeNameData = pushData.data.ToObject<PubNubMessage.ChangeNameData>();
					if (changeNameData != null)
					{
						profileState.name = (((changeNameData != null) ? changeNameData.name : null) ?? profileState.name);
						GameServerAPI.Store.SetState(ProfileStateReducer.StateName, profileState, true);
					}
				}
			}
			else if (pushData.context == "blessing")
			{
				JObject jobject = pushData.data ?? pushData.payload;
				PubNubMessage.BlessingData blessingData = (jobject != null) ? jobject.ToObject<PubNubMessage.BlessingData>() : null;
				if (blessingData != null)
				{
					UserBlessingData userBlessingData = Locator<DataSystem>.Instance.Get<UserBlessingData>(null);
					UserBlessing userBlessing;
					if (userBlessingData.TryGet(blessingData.blessingID, out userBlessing))
					{
						userBlessing.stack = blessingData.stack;
						userBlessingData.MarkDirty();
					}
					else
					{
						Locator<GameAPIService>.Instance.GetUserBlessingData();
					}
				}
			}
			if (pushData.userData != null)
			{
				UserDataReducer.ProcessUserDataChanges(new FluxAction(0)
				{
					response = JsonConvert.SerializeObject(pushData.userData),
					showRewards = (pushData.showType != "nothing")
				});
			}
		}

		// Token: 0x0600868C RID: 34444 RVA: 0x001383EC File Offset: 0x001365EC
		private static void FetchUserItemsAndCheckRewards()
		{
			PubNubService.<FetchUserItemsAndCheckRewards>d__21 <FetchUserItemsAndCheckRewards>d__;
			<FetchUserItemsAndCheckRewards>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<FetchUserItemsAndCheckRewards>d__.<>1__state = -1;
			<FetchUserItemsAndCheckRewards>d__.<>t__builder.Start<PubNubService.<FetchUserItemsAndCheckRewards>d__21>(ref <FetchUserItemsAndCheckRewards>d__);
		}

		// Token: 0x0600868D RID: 34445 RVA: 0x0013841B File Offset: 0x0013661B
		private static void Challenged(PubNubMessage _)
		{
			HomeJobSystem.AddJob(new Action(PubNubService.<Challenged>g__run|22_0), HomeJobPriority.System);
		}

		// Token: 0x0600868E RID: 34446 RVA: 0x00138430 File Offset: 0x00136630
		private static void FriendRequested(PubNubMessage _)
		{
			HomeJobSystem.AddJob(new Action(PubNubService.<FriendRequested>g__run|23_0), HomeJobPriority.System);
		}

		// Token: 0x0600868F RID: 34447 RVA: 0x00138445 File Offset: 0x00136645
		private static void FriendAccepted(PubNubMessage _)
		{
			HomeJobSystem.AddJob(new Action(PubNubService.<FriendAccepted>g__run|24_0), HomeJobPriority.System);
		}

		// Token: 0x06008690 RID: 34448 RVA: 0x0013845A File Offset: 0x0013665A
		private static void Unfriended(PubNubMessage _)
		{
			HomeJobSystem.AddJob(new Action(PubNubService.<Unfriended>g__run|25_0), HomeJobPriority.System);
		}

		// Token: 0x06008691 RID: 34449 RVA: 0x00138470 File Offset: 0x00136670
		private static void AxieTransferred(PubNubMessage message)
		{
			PubNubService.<>c__DisplayClass26_0 CS$<>8__locals1 = new PubNubService.<>c__DisplayClass26_0();
			PubNubService.<>c__DisplayClass26_0 CS$<>8__locals2 = CS$<>8__locals1;
			PubNubMessage.AxieTransferred data;
			if (message == null)
			{
				data = null;
			}
			else
			{
				JObject payload = message.payload;
				data = ((payload != null) ? payload.ToObject<PubNubMessage.AxieTransferred>() : null);
			}
			CS$<>8__locals2.data = data;
			if (CS$<>8__locals1.data == null)
			{
				return;
			}
			HomeJobSystem.AddJob(new Action(CS$<>8__locals1.<AxieTransferred>g__run|0), HomeJobPriority.System);
		}

		// Token: 0x06008692 RID: 34450 RVA: 0x001384C0 File Offset: 0x001366C0
		public static void AxieDelegation(PubNubMessage.AxieDelegation data)
		{
			PubNubService.<>c__DisplayClass27_0 CS$<>8__locals1 = new PubNubService.<>c__DisplayClass27_0();
			CS$<>8__locals1.data = data;
			if (CS$<>8__locals1.data == null)
			{
				return;
			}
			HomeJobSystem.AddJob(new Action(CS$<>8__locals1.<AxieDelegation>g__run|0), HomeJobPriority.System);
		}

		// Token: 0x06008693 RID: 34451 RVA: 0x001384F8 File Offset: 0x001366F8
		public static void AxieEvolution(PubNubMessage.AxieEvolution data)
		{
			long axieID = data.axieID;
			if (axieID == 0L)
			{
				return;
			}
			GameServerAPI.Dispatch(FluxActions.GetMyAxie(1, axieID));
			if (GameServerAPI.AxiesData.FindRoninById(axieID) != null)
			{
				GameServerAPI.Dispatch(FluxActions.GetMyAxieConfigs(0, 100));
			}
		}

		// Token: 0x06008694 RID: 34452 RVA: 0x0013853C File Offset: 0x0013673C
		private static void TryDeleteTeams(IEnumerable<TeamData> teams)
		{
			PubNubService.<TryDeleteTeams>d__29 <TryDeleteTeams>d__;
			<TryDeleteTeams>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<TryDeleteTeams>d__.teams = teams;
			<TryDeleteTeams>d__.<>1__state = -1;
			<TryDeleteTeams>d__.<>t__builder.Start<PubNubService.<TryDeleteTeams>d__29>(ref <TryDeleteTeams>d__);
		}

		// Token: 0x06008695 RID: 34453 RVA: 0x00138574 File Offset: 0x00136774
		private static void MissionUpdated(PubNubMessage message)
		{
			JObject payload = message.payload;
			PubNubService.PubNubMission pubNubMission = (payload != null) ? payload.ToObject<PubNubService.PubNubMission>() : null;
			if (pubNubMission == null)
			{
				return;
			}
			if (pubNubMission.context == "completed_quest")
			{
				PubNubService.MissionUpdateQuest(pubNubMission);
				return;
			}
			if (pubNubMission.context == "new_quest")
			{
				PubNubService.MissionNewQuest(pubNubMission);
			}
		}

		// Token: 0x06008696 RID: 34454 RVA: 0x001385CC File Offset: 0x001367CC
		private static void MissionUpdateQuest(PubNubService.PubNubMission message)
		{
			JObject payload = message.payload;
			PubNubService.PubNubMission.MissionUpdate missionUpdate = (payload != null) ? payload.ToObject<PubNubService.PubNubMission.MissionUpdate>() : null;
			UserMissionData userMissionData = Locator<DataSystem>.Instance.Get<UserMissionData>(null);
			if (missionUpdate == null || userMissionData == null)
			{
				return;
			}
			foreach (KeyValuePair<string, int> keyValuePair in missionUpdate.questProgress)
			{
				string[] array = keyValuePair.Key.Split('_', StringSplitOptions.None);
				if (array.Length == 2 && keyValuePair.Value > 0)
				{
					string text = array[0];
					Mission mission = userMissionData.Get(text);
					Mission.Quest quest = (mission != null) ? mission.GetQuest(keyValuePair.Key) : null;
					if (quest != null && quest.UpdateProgress(keyValuePair.Value))
					{
						SignalHub.Emit<MissionDataUpdated>(new MissionDataUpdated
						{
							missionId = text
						});
						ToastManager.Queue(new SimpleToast(5f, quest.Name.Replace("{quantity}", quest.total.ToString())));
					}
				}
			}
		}

		// Token: 0x06008697 RID: 34455 RVA: 0x001386DC File Offset: 0x001368DC
		private static void MissionNewQuest(PubNubService.PubNubMission message)
		{
			JObject payload = message.payload;
			PubNubService.PubNubMission.NewMission newMission = (payload != null) ? payload.ToObject<PubNubService.PubNubMission.NewMission>() : null;
			UserMissionData userMissionData = Locator<DataSystem>.Instance.Get<UserMissionData>(null);
			if (newMission == null || newMission.quests == null || userMissionData == null)
			{
				return;
			}
			Mission mission = userMissionData.Get(newMission.missionID);
			if (mission == null)
			{
				return;
			}
			mission.quests.AddRange(newMission.quests);
			mission.SortQuestsAndMilestones();
			SignalHub.Emit<MissionDataUpdated>(new MissionDataUpdated
			{
				missionId = mission.id
			});
		}

		// Token: 0x06008698 RID: 34456 RVA: 0x00138755 File Offset: 0x00136955
		private static void SendPresence()
		{
			GameServerAPI.Dispatch(FluxActions.PubNubPublishMessage(new PubNubMessage
			{
				type = "presence",
				payload = new JObject
				{
					{
						"device_id",
						PubNubService.deviceId
					}
				}
			}));
		}

		// Token: 0x06008699 RID: 34457 RVA: 0x00138791 File Offset: 0x00136991
		private static void OnGotPresence(PubNubMessage message)
		{
			if (((message != null) ? message.payload : null) == null)
			{
				return;
			}
			string deviceId = PubNubService.deviceId;
			JToken jtoken = message.payload["device_id"];
			if (deviceId != ((jtoken != null) ? jtoken.ToString() : null))
			{
				PubNubService.ForceSingleDevice();
			}
		}

		// Token: 0x0600869A RID: 34458 RVA: 0x001387CF File Offset: 0x001369CF
		private static void ForceSingleDevice()
		{
			if (UnitySingleton<MatchMaker>.InstanceExists)
			{
				MatchMaker.Pause(UnitySingleton<PubNubService>.instance);
			}
			HomeJobSystem.AddJob(new Action(PubNubService.<ForceSingleDevice>g__run|36_0), HomeJobPriority.System);
			PubNubService.<ForceSingleDevice>g__run|36_0();
		}

		// Token: 0x0600869B RID: 34459 RVA: 0x001387FC File Offset: 0x001369FC
		private void PlaySfx(string msgType)
		{
			string text = this.dictSfx.SafeGet(msgType, null);
			if (text.IsOk())
			{
				UnitySingleton<AudioManager>.instance.PlaySfxSound(text, null);
			}
		}

		// Token: 0x17001747 RID: 5959
		// (get) Token: 0x0600869C RID: 34460 RVA: 0x0013882B File Offset: 0x00136A2B
		private static string deviceId
		{
			get
			{
				if (!Application.isEditor)
				{
					return SystemInfo.deviceUniqueIdentifier + "_editor";
				}
				return SystemInfo.deviceUniqueIdentifier;
			}
		}

		// Token: 0x060086A0 RID: 34464 RVA: 0x001389A3 File Offset: 0x00136BA3
		[CompilerGenerated]
		internal static void <PullData>g__forceToSplash|17_0()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.noti_asset_changed + "\n" + I2L.restart_to_apply_changes, false, new UnityAction(Main.Quit), true);
		}

		// Token: 0x060086A1 RID: 34465 RVA: 0x001389D8 File Offset: 0x00136BD8
		[CompilerGenerated]
		internal static void <PullData>g__fetchAllItems|17_1()
		{
			PubNubService.<<PullData>g__fetchAllItems|17_1>d <<PullData>g__fetchAllItems|17_1>d;
			<<PullData>g__fetchAllItems|17_1>d.<>t__builder = AsyncVoidMethodBuilder.Create();
			<<PullData>g__fetchAllItems|17_1>d.<>1__state = -1;
			<<PullData>g__fetchAllItems|17_1>d.<>t__builder.Start<PubNubService.<<PullData>g__fetchAllItems|17_1>d>(ref <<PullData>g__fetchAllItems|17_1>d);
		}

		// Token: 0x060086A2 RID: 34466 RVA: 0x00138A07 File Offset: 0x00136C07
		[CompilerGenerated]
		internal static void <Challenged>g__run|22_0()
		{
			UnitySingleton<MatchMaker>.instance.GetMyState();
		}

		// Token: 0x060086A3 RID: 34467 RVA: 0x00138A13 File Offset: 0x00136C13
		[CompilerGenerated]
		internal static void <FriendRequested>g__run|23_0()
		{
			HomeCentreView.RequestReloadFriendData();
			if (!string.IsNullOrEmpty(I2L.noti_new_friend_requested))
			{
				ToastManager.Queue(new NotificationToast(I2L.noti_new_friend_requested, 4f));
			}
		}

		// Token: 0x060086A4 RID: 34468 RVA: 0x00138A3A File Offset: 0x00136C3A
		[CompilerGenerated]
		internal static void <FriendAccepted>g__run|24_0()
		{
			HomeCentreView.RequestReloadFriendData();
			if (!string.IsNullOrEmpty(I2L.noti_new_friend_accepted))
			{
				ToastManager.Queue(new NotificationToast(I2L.noti_new_friend_accepted, 4f));
			}
		}

		// Token: 0x060086A5 RID: 34469 RVA: 0x00138A61 File Offset: 0x00136C61
		[CompilerGenerated]
		internal static void <Unfriended>g__run|25_0()
		{
			HomeCentreView.RequestReloadFriendData();
		}

		// Token: 0x060086A6 RID: 34470 RVA: 0x00138A68 File Offset: 0x00136C68
		[CompilerGenerated]
		internal static void <ForceSingleDevice>g__run|36_0()
		{
			BattleConnector.instance.SetOfflineMode(true);
			BattleConnector.instance.Disconnect(false);
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.duplicate_login + "\n" + I2L.exit, false, new UnityAction(Main.Quit), true);
			Time.timeScale = 0f;
		}

		// Token: 0x04003F4D RID: 16205
		private Action<PubNubMessage> onReceiveMessage;

		// Token: 0x04003F4E RID: 16206
		private string pubNubUserId;

		// Token: 0x04003F4F RID: 16207
		private PubNub pubNub;

		// Token: 0x04003F50 RID: 16208
		private PubNubToken pubNubToken;

		// Token: 0x04003F51 RID: 16209
		private readonly Dictionary<string, string> dictSfx = new Dictionary<string, string>
		{
			{
				"friend_requested",
				"positive_click"
			},
			{
				"friend_accepted",
				"positive_click"
			},
			{
				"challenged",
				"positive_click"
			},
			{
				"axie_transferred",
				"positive_click"
			},
			{
				"push_data",
				"positive_click"
			},
			{
				"pull_data",
				"positive_click"
			},
			{
				"presence",
				"positive_click"
			}
		};

		// Token: 0x0200118B RID: 4491
		public class PubNubMission
		{
			// Token: 0x04003F52 RID: 16210
			public string context;

			// Token: 0x04003F53 RID: 16211
			public JObject payload;

			// Token: 0x0200118C RID: 4492
			public class MissionUpdate
			{
				// Token: 0x04003F54 RID: 16212
				public Dictionary<string, int> questProgress = new Dictionary<string, int>();
			}

			// Token: 0x0200118D RID: 4493
			public class NewMission
			{
				// Token: 0x04003F55 RID: 16213
				public string missionID;

				// Token: 0x04003F56 RID: 16214
				public List<Mission.Quest> quests = new List<Mission.Quest>();
			}
		}
	}
}
