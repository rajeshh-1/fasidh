using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

namespace Axie
{
	// Token: 0x0200102A RID: 4138
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{

	})]
	public class GameServerAPI : UnitySingleton<GameServerAPI>
	{
		// Token: 0x060080D8 RID: 32984 RVA: 0x00124CF8 File Offset: 0x00122EF8
		private static string GetPath(string url)
		{
			url = url.Replace("://", string.Empty);
			int startIndex = url.IndexOf('/');
			return url.Substring(startIndex);
		}

		// Token: 0x060080D9 RID: 32985 RVA: 0x00124D28 File Offset: 0x00122F28
		private static byte[] HmacSha256(string message, string key)
		{
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			HashAlgorithm hashAlgorithm = new HMACSHA256(asciiencoding.GetBytes(key));
			byte[] bytes = asciiencoding.GetBytes(message);
			return hashAlgorithm.ComputeHash(bytes);
		}

		// Token: 0x060080DA RID: 32986 RVA: 0x00124D58 File Offset: 0x00122F58
		private static void AddSignature(WebRequest request, string accessKey, string secretKey)
		{
			string text = DateTime.UtcNow.ToString("R");
			string path = GameServerAPI.GetPath(request.url);
			string str = request.method.ToLower() + " " + path;
			string text2 = Convert.ToBase64String(GameServerAPI.HmacSha256("date:" + text + "\n(request-line):" + str, secretKey));
			string value = string.Concat(new string[]
			{
				"SM-HMAC-SHA256 accessKey=\"",
				accessKey,
				"\",headers=\"date (request-line)\",signature=\"",
				text2,
				"\""
			});
			request.SetRequestHeader("Authorization", value);
			request.SetRequestHeader("X-Date", text);
		}

		// Token: 0x060080DB RID: 32987 RVA: 0x00124E00 File Offset: 0x00123000
		private static void AddSignatureHmac(WebRequest request, string accessKey, string secretKey, string token)
		{
			string text = DateTime.UtcNow.ToString("R");
			string path = GameServerAPI.GetPath(request.url);
			string str = request.method.ToLower() + " " + path;
			string text2 = Convert.ToBase64String(GameServerAPI.HmacSha256("date:" + text + "\n(request-line):" + str, secretKey));
			string value = string.Concat(new string[]
			{
				"SM-HMAC-SHA256 accessKey=\"",
				accessKey,
				"\",headers=\"date (request-line)\",signature=\"",
				text2,
				"\""
			});
			request.SetRequestHeader("X-Hmac-Authorization", value);
			request.SetRequestHeader("Authorization", "Bearer " + token);
			request.SetRequestHeader("X-Date", text);
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x060080DC RID: 32988 RVA: 0x00124EBD File Offset: 0x001230BD
		// (set) Token: 0x060080DD RID: 32989 RVA: 0x00124EC5 File Offset: 0x001230C5
		public bool isBeforeLoginLoaded { get; private set; }

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x060080DE RID: 32990 RVA: 0x00124ECE File Offset: 0x001230CE
		// (set) Token: 0x060080DF RID: 32991 RVA: 0x00124ED6 File Offset: 0x001230D6
		public bool isAfterLoginLoaded { get; private set; }

		// Token: 0x060080E0 RID: 32992 RVA: 0x00124EE0 File Offset: 0x001230E0
		protected override void InitManager()
		{
			this.beforeLoginReducers = new BaseReducer[]
			{
				new LoginStateReducer(),
				new ProfileStateReducer()
			};
			this.afterLoginReducers = new BaseReducer[]
			{
				new TeamsStateReducer(),
				new CraftingDataReducer(),
				new UserDataReducer(),
				new UserItemsReducer(),
				new UserMailsReducer(),
				new AxiesStateReducer(),
				new AxieConfigsReducer(),
				new SeasonLeaderboardStateReducer(),
				new LeaderboardStateReducer(),
				new FriendsStateReducer(),
				new FriendOnlineStateReducer(),
				new AddressBookStateReducer(),
				new RemoteConfigStateReducer(),
				new ClientDataReducer(),
				new ServerAssetStateReducer(),
				new DailyEventReducer(),
				new UserLevelRewardsReducer()
			};
			List<BaseReducer> list = new List<BaseReducer>();
			list.AddRange(this.beforeLoginReducers);
			list.AddRange(this.afterLoginReducers);
			UnitySingleton<DataStore>.instance.Initialize(new MyStateCollection(), GameServerAPI.middlewares, list.ToArray());
			DataStore.eventStateChange += GameServerAPI.StateChange;
		}

		// Token: 0x060080E1 RID: 32993 RVA: 0x00124FF0 File Offset: 0x001231F0
		public void RestoreBeforeLoginStates()
		{
			this.isBeforeLoginLoaded = false;
			DataStore.eventAllWorkDone += delegate()
			{
				this.isBeforeLoginLoaded = true;
			};
			bool flag = false;
			foreach (BaseReducer baseReducer in this.beforeLoginReducers)
			{
				flag |= GameServerAPI.RestoreState(baseReducer.GetName());
			}
			if (!flag)
			{
				this.isBeforeLoginLoaded = true;
			}
		}

		// Token: 0x060080E2 RID: 32994 RVA: 0x00125048 File Offset: 0x00123248
		public void RestoreAfterLoginStates()
		{
			this.isAfterLoginLoaded = false;
			DataStore.eventAllWorkDone += delegate()
			{
				this.isAfterLoginLoaded = true;
			};
			bool flag = false;
			foreach (BaseReducer baseReducer in this.afterLoginReducers)
			{
				flag |= GameServerAPI.RestoreState(baseReducer.GetName());
			}
			if (!flag)
			{
				this.isAfterLoginLoaded = true;
			}
		}

		// Token: 0x060080E3 RID: 32995 RVA: 0x001250A0 File Offset: 0x001232A0
		public void Logout(Action onComplete)
		{
			GameServerAPI.UnregisterStateChangeEventAll();
			GameServerAPI.UnregisterActionRequestEventAll();
			GameServerAPI.UnregisterActionResponsedEventAll();
			this.ClearAfterLoginStates();
			GameServerAPI.Dispatch(FluxActions.LogOut(), delegate(FluxAction _)
			{
				this.ClearBeforeStates();
				this.isAfterLoginLoaded = false;
				this.isBeforeLoginLoaded = false;
				Action onComplete2 = onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
			});
		}

		// Token: 0x060080E4 RID: 32996 RVA: 0x001250EC File Offset: 0x001232EC
		public void ClearAllStates()
		{
			this.ClearAfterLoginStates();
			this.ClearBeforeStates();
		}

		// Token: 0x060080E5 RID: 32997 RVA: 0x001250FC File Offset: 0x001232FC
		public void ClearBeforeStates()
		{
			BaseReducer[] array = this.beforeLoginReducers;
			for (int i = 0; i < array.Length; i++)
			{
				BaseReducer reducer = array[i];
				GameServerAPI.Dispatch(FluxActions.RemoveData(reducer.GetName()), delegate(FluxAction action)
				{
					GameServerAPI.Store.SetState(reducer.GetName(), reducer.GetDefault(), false);
				});
			}
		}

		// Token: 0x060080E6 RID: 32998 RVA: 0x00125150 File Offset: 0x00123350
		public void ClearAfterLoginStates()
		{
			BaseReducer[] array = this.afterLoginReducers;
			for (int i = 0; i < array.Length; i++)
			{
				BaseReducer reducer = array[i];
				GameServerAPI.Dispatch(FluxActions.RemoveData(reducer.GetName()), delegate(FluxAction action)
				{
					Log.Info("GameServerAPI", "Clear after login state: " + reducer.GetName(), null);
					GameServerAPI.Store.SetState(reducer.GetName(), reducer.GetDefault(), false);
				});
			}
		}

		// Token: 0x060080E7 RID: 32999 RVA: 0x001251A2 File Offset: 0x001233A2
		private void AddAccessToken(WebRequest wr, string token)
		{
			if (string.IsNullOrEmpty(token))
			{
				token = GameServerAPI.LoginState.accessToken;
			}
			wr.SetRequestHeader("Authorization", "Bearer " + token);
		}

		// Token: 0x060080E8 RID: 33000 RVA: 0x001251D0 File Offset: 0x001233D0
		public void GetAPI(string url, AuthData auth, UnityAction<ErrorMessage, string> onComplete, string traceTag = null, int timeout = 120)
		{
			this.Request(url, HttpMethod.Get, null, auth, onComplete, traceTag, timeout, null);
		}

		// Token: 0x060080E9 RID: 33001 RVA: 0x001251F0 File Offset: 0x001233F0
		public void PostAPI(string url, object data, AuthData auth, UnityAction<ErrorMessage, string> cb, string traceTag = null, int timeout = 120)
		{
			this.Request(url, HttpMethod.Post, data, auth, cb, traceTag, timeout, null);
		}

		// Token: 0x060080EA RID: 33002 RVA: 0x00125210 File Offset: 0x00123410
		private void Request(string url, HttpMethod method, object data, AuthData auth, UnityAction<ErrorMessage, string> callback, string traceTag = null, int timeout = 120, Dictionary<string, string> extraHeaders = null)
		{
			GameServerAPI.<>c__DisplayClass26_0 CS$<>8__locals1 = new GameServerAPI.<>c__DisplayClass26_0();
			CS$<>8__locals1.auth = auth;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.traceTag = traceTag;
			CS$<>8__locals1.callback = callback;
			CS$<>8__locals1.url = url;
			CS$<>8__locals1.extraHeaders = extraHeaders;
			CS$<>8__locals1.timeout = timeout;
			CS$<>8__locals1.method = method;
			CS$<>8__locals1.data = data;
			base.StartCoroutine(this.SendWebRequest(CS$<>8__locals1.<Request>g__CreateRequest|1(), new UnityAction<ErrorMessage, string>(CS$<>8__locals1.<Request>g__OnResponse|0), CS$<>8__locals1.traceTag));
		}

		// Token: 0x060080EB RID: 33003 RVA: 0x0012528C File Offset: 0x0012348C
		private IEnumerator SendWebRequest(WebRequest wr, UnityAction<ErrorMessage, string> onComplete, object traceTag = null)
		{
			yield return wr.SendWebRequest();
			DownloadHandler downloadHandler = wr.downloadHandler;
			string text = ((downloadHandler != null) ? downloadHandler.text : null) ?? "";
			if (text.Trim() == "null")
			{
				text = "";
			}
			if (!string.IsNullOrEmpty(text) && !JsonHelper.IsJObjectString(text) && !JsonHelper.IsJArrayString(text))
			{
				onComplete(ErrorMessage.ServerErrorMessage(wr.responseCode, "Invalid JSON format", "", null), null);
				wr.Dispose();
				yield break;
			}
			ResponseData responseData = JsonConvert.DeserializeObject<ResponseData>(text);
			int? num = (responseData != null) ? responseData.error : null;
			long errorCode = (num != null) ? ((long)num.GetValueOrDefault()) : wr.responseCode;
			string errorStatus = ((responseData != null) ? responseData.errorStatus : null) ?? string.Empty;
			string text2 = ((responseData != null) ? responseData.errorMessage : null) ?? wr.error;
			object errorDetail = ((responseData != null) ? responseData.errorDetail : null) ?? string.Empty;
			if (wr.responseCode >= 400L)
			{
				onComplete(ErrorMessage.ServerErrorMessage(errorCode, text2, errorStatus, errorDetail), null);
				SignalHub.Emit<RequestErrorSignal>(new RequestErrorSignal
				{
					requestUrl = wr.url,
					errorCode = wr.responseCode,
					errorMessage = wr.error
				});
				wr.Dispose();
				yield break;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				onComplete(ErrorMessage.ServerErrorMessage(errorCode, text2, errorStatus, errorDetail), null);
			}
			else
			{
				onComplete(null, text);
			}
			wr.Dispose();
			yield break;
		}

		// Token: 0x140002F0 RID: 752
		// (add) Token: 0x060080EC RID: 33004 RVA: 0x001252A4 File Offset: 0x001234A4
		// (remove) Token: 0x060080ED RID: 33005 RVA: 0x001252D8 File Offset: 0x001234D8
		public static event GameServerAPI.OnActionEvent eventActionRequest;

		// Token: 0x140002F1 RID: 753
		// (add) Token: 0x060080EE RID: 33006 RVA: 0x0012530C File Offset: 0x0012350C
		// (remove) Token: 0x060080EF RID: 33007 RVA: 0x00125340 File Offset: 0x00123540
		public static event GameServerAPI.OnActionEvent eventActionResponse;

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x060080F0 RID: 33008 RVA: 0x00125373 File Offset: 0x00123573
		public static MyStateCollection Store
		{
			get
			{
				return (MyStateCollection)DataStore.Store;
			}
		}

		// Token: 0x060080F1 RID: 33009 RVA: 0x00125380 File Offset: 0x00123580
		public static void RegisterStateChangeEvent<T>(Action<T, T> callback) where T : ResponseData
		{
			GameServerAPI.<>c__DisplayClass38_0<T> CS$<>8__locals1 = new GameServerAPI.<>c__DisplayClass38_0<T>();
			CS$<>8__locals1.callback = callback;
			Type typeFromHandle = typeof(T);
			if (!GameServerAPI.stateChangeListeners.ContainsKey(typeFromHandle))
			{
				GameServerAPI.stateChangeListeners.Add(typeFromHandle, new List<ValueTuple<object, Action<ResponseData, ResponseData>>>());
			}
			GameServerAPI.stateChangeListeners[typeFromHandle].Add(new ValueTuple<object, Action<ResponseData, ResponseData>>(CS$<>8__locals1.callback, new Action<ResponseData, ResponseData>(CS$<>8__locals1.<RegisterStateChangeEvent>g__wrap|0)));
		}

		// Token: 0x060080F2 RID: 33010 RVA: 0x001253EC File Offset: 0x001235EC
		public static void UnregisterStateChangeEvent<T>(Action<T, T> callback) where T : ResponseData
		{
			Type typeFromHandle = typeof(T);
			if (!GameServerAPI.stateChangeListeners.ContainsKey(typeFromHandle))
			{
				GameServerAPI.stateChangeListeners.Add(typeFromHandle, new List<ValueTuple<object, Action<ResponseData, ResponseData>>>());
			}
			GameServerAPI.stateChangeListeners[typeFromHandle].RemoveAll(([TupleElementNames(new string[]
			{
				"root",
				"wraper"
			})] ValueTuple<object, Action<ResponseData, ResponseData>> x) => (Action<T, T>)x.Item1 == callback);
		}

		// Token: 0x060080F3 RID: 33011 RVA: 0x0012544B File Offset: 0x0012364B
		public static void UnregisterStateChangeEventAll()
		{
			GameServerAPI.stateChangeListeners.Clear();
		}

		// Token: 0x060080F4 RID: 33012 RVA: 0x00125458 File Offset: 0x00123658
		public static void DispatchStateChanged(ResponseData data)
		{
			Type type = data.GetType();
			List<ValueTuple<object, Action<ResponseData, ResponseData>>> list;
			if (GameServerAPI.stateChangeListeners.TryGetValue(type, out list))
			{
				Log.Info("GameServerAPI", "Dispatch state changed <" + type.Name + ">", null);
				foreach (ValueTuple<object, Action<ResponseData, ResponseData>> valueTuple in list)
				{
					Action<ResponseData, ResponseData> item = valueTuple.Item2;
					if (item != null)
					{
						item(data, data);
					}
				}
			}
		}

		// Token: 0x060080F5 RID: 33013 RVA: 0x001254E8 File Offset: 0x001236E8
		public static void DispatchStateChanged(ResponseData oldData, ResponseData newData)
		{
			Type type = oldData.GetType();
			List<ValueTuple<object, Action<ResponseData, ResponseData>>> list;
			if (GameServerAPI.stateChangeListeners.TryGetValue(type, out list))
			{
				Log.Info("GameServerAPI", "Dispatch state changed <" + type.Name + ">", null);
				foreach (ValueTuple<object, Action<ResponseData, ResponseData>> valueTuple in list)
				{
					Action<ResponseData, ResponseData> item = valueTuple.Item2;
					if (item != null)
					{
						item(oldData, newData);
					}
				}
			}
		}

		// Token: 0x060080F6 RID: 33014 RVA: 0x00125578 File Offset: 0x00123778
		private static void StateChange(ResponseData oldData, ResponseData newData)
		{
			Type type = (oldData != null) ? oldData.GetType() : null;
			if (type == null)
			{
				type = ((newData != null) ? newData.GetType() : null);
			}
			if (type == null)
			{
				return;
			}
			if (GameServerAPI.stateChangeListeners.ContainsKey(type))
			{
				Log.Info("GameServerAPI", "Dispatch state changed <" + type.Name + ">", null);
				foreach (ValueTuple<object, Action<ResponseData, ResponseData>> valueTuple in new List<ValueTuple<object, Action<ResponseData, ResponseData>>>(GameServerAPI.stateChangeListeners[type]))
				{
					Action<ResponseData, ResponseData> item = valueTuple.Item2;
					if (item != null)
					{
						item(oldData, newData);
					}
				}
			}
		}

		// Token: 0x060080F7 RID: 33015 RVA: 0x00125634 File Offset: 0x00123834
		public static void RegisterActionResponsedEvent(GameServerAPI.OnActionEvent callback)
		{
			GameServerAPI.eventActionResponse += callback;
		}

		// Token: 0x060080F8 RID: 33016 RVA: 0x0012563C File Offset: 0x0012383C
		public static void UnregisterActionResponsedEvent(GameServerAPI.OnActionEvent callback)
		{
			GameServerAPI.eventActionResponse -= callback;
		}

		// Token: 0x060080F9 RID: 33017 RVA: 0x00125644 File Offset: 0x00123844
		public static void UnregisterActionResponsedEventAll()
		{
			if (GameServerAPI.eventActionResponse == null)
			{
				return;
			}
			Delegate[] invocationList = GameServerAPI.eventActionResponse.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				GameServerAPI.eventActionResponse -= (invocationList[i] as GameServerAPI.OnActionEvent);
			}
		}

		// Token: 0x060080FA RID: 33018 RVA: 0x0012567F File Offset: 0x0012387F
		public static void RegisterActionRequestEvent(GameServerAPI.OnActionEvent callback)
		{
			GameServerAPI.eventActionRequest += callback;
		}

		// Token: 0x060080FB RID: 33019 RVA: 0x00125687 File Offset: 0x00123887
		public static void UnregisterActionRequestEvent(GameServerAPI.OnActionEvent callback)
		{
			GameServerAPI.eventActionRequest -= callback;
		}

		// Token: 0x060080FC RID: 33020 RVA: 0x00125690 File Offset: 0x00123890
		public static void UnregisterActionRequestEventAll()
		{
			if (GameServerAPI.eventActionRequest == null)
			{
				return;
			}
			Delegate[] invocationList = GameServerAPI.eventActionRequest.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				GameServerAPI.eventActionRequest -= (invocationList[i] as GameServerAPI.OnActionEvent);
			}
		}

		// Token: 0x060080FD RID: 33021 RVA: 0x001256CC File Offset: 0x001238CC
		public static void DispatchList(Action<bool> callback, params FluxAction[] actions)
		{
			GameServerAPI.<>c__DisplayClass50_0 CS$<>8__locals1 = new GameServerAPI.<>c__DisplayClass50_0();
			CS$<>8__locals1.actions = actions;
			CS$<>8__locals1.callback = callback;
			if (CS$<>8__locals1.actions.Length != 0)
			{
				CS$<>8__locals1.success = true;
				CS$<>8__locals1.doneCount = 0;
				FluxAction[] actions2 = CS$<>8__locals1.actions;
				for (int i = 0; i < actions2.Length; i++)
				{
					GameServerAPI.Dispatch(actions2[i], new Action<FluxAction>(CS$<>8__locals1.<DispatchList>g__onComplete|0));
				}
				return;
			}
			Action<bool> callback2 = CS$<>8__locals1.callback;
			if (callback2 == null)
			{
				return;
			}
			callback2(true);
		}

		// Token: 0x060080FE RID: 33022 RVA: 0x00125740 File Offset: 0x00123940
		public static Task<bool> DispatchListAsync(params FluxAction[] actions)
		{
			GameServerAPI.<DispatchListAsync>d__51 <DispatchListAsync>d__;
			<DispatchListAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<DispatchListAsync>d__.actions = actions;
			<DispatchListAsync>d__.<>1__state = -1;
			<DispatchListAsync>d__.<>t__builder.Start<GameServerAPI.<DispatchListAsync>d__51>(ref <DispatchListAsync>d__);
			return <DispatchListAsync>d__.<>t__builder.Task;
		}

		// Token: 0x060080FF RID: 33023 RVA: 0x00125783 File Offset: 0x00123983
		public static void Dispatch(FluxAction action)
		{
			if (HttpConstants.Current.featureSetting.IsDisabledAPI(action.GetActionType()))
			{
				return;
			}
			UnitySingleton<DataStore>.instance.Dispatch(action, null);
		}

		// Token: 0x06008100 RID: 33024 RVA: 0x001257A9 File Offset: 0x001239A9
		public static void Dispatch(FluxAction action, Action<FluxAction> callback)
		{
			if (HttpConstants.Current.featureSetting.IsDisabledAPI(action.GetActionType()))
			{
				callback(FluxActions.Nothing());
				return;
			}
			UnitySingleton<DataStore>.instance.Dispatch(action, callback);
		}

		// Token: 0x06008101 RID: 33025 RVA: 0x001257DC File Offset: 0x001239DC
		public static Task<FluxAction> DispatchAsync(FluxAction action)
		{
			GameServerAPI.<DispatchAsync>d__54 <DispatchAsync>d__;
			<DispatchAsync>d__.<>t__builder = AsyncTaskMethodBuilder<FluxAction>.Create();
			<DispatchAsync>d__.action = action;
			<DispatchAsync>d__.<>1__state = -1;
			<DispatchAsync>d__.<>t__builder.Start<GameServerAPI.<DispatchAsync>d__54>(ref <DispatchAsync>d__);
			return <DispatchAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06008102 RID: 33026 RVA: 0x00125820 File Offset: 0x00123A20
		[return: TupleElementNames(new string[]
		{
			"data",
			"error"
		})]
		public static Task<ValueTuple<T, ErrorMessage>> DispatchAsync<T>(FluxAction action)
		{
			GameServerAPI.<DispatchAsync>d__55<T> <DispatchAsync>d__;
			<DispatchAsync>d__.<>t__builder = AsyncTaskMethodBuilder<ValueTuple<T, ErrorMessage>>.Create();
			<DispatchAsync>d__.action = action;
			<DispatchAsync>d__.<>1__state = -1;
			<DispatchAsync>d__.<>t__builder.Start<GameServerAPI.<DispatchAsync>d__55<T>>(ref <DispatchAsync>d__);
			return <DispatchAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06008103 RID: 33027 RVA: 0x00125864 File Offset: 0x00123A64
		private static bool RestoreState(string stateName)
		{
			bool result = false;
			try
			{
				string statePath = UnitySingleton<GameServerAPI>.instance.GetStatePath(stateName);
				if (File.Exists(statePath))
				{
					Log.Info("GameServerAPI", "Restoring state: " + stateName + " - " + statePath, null);
					string text = File.ReadAllText(statePath);
					text = GameServerAPI.Decrypt(text);
					GameServerAPI.Dispatch(FluxActions.RestoreData(stateName, text));
					result = true;
				}
			}
			catch (Exception arg)
			{
				Log.Error(string.Format("Can not restore {0}\n{1}", stateName, arg), null);
			}
			return result;
		}

		// Token: 0x06008104 RID: 33028 RVA: 0x001258E8 File Offset: 0x00123AE8
		private void FetchAction(FluxAction action, UnityAction<ErrorMessage, string> callback)
		{
			string traceTag = action.GetActionType().ToString();
			this.Request(action.url, action.method, action.data, action.auth, callback, traceTag, action.timeout, action.extraHeaders);
		}

		// Token: 0x06008105 RID: 33029 RVA: 0x00125938 File Offset: 0x00123B38
		private static void StoreList(StateCollection state, FluxAction action, Action<FluxAction> next)
		{
			FluxAction[] actions = (from x in action
			where x.Value is FluxAction
			select x.Value).Cast<FluxAction>().ToArray<FluxAction>();
			if (action.GetActionType() == FluxActions.Type.List)
			{
				GameServerAPI.DispatchList(delegate(bool success)
				{
					if (!success)
					{
						action.error = ErrorMessage.ServerErrorMessage(418L, "I'm a teapot", "", null);
					}
					next(action);
				}, actions);
				return;
			}
			next(action);
		}

		// Token: 0x06008106 RID: 33030 RVA: 0x001259E4 File Offset: 0x00123BE4
		private static void StoreApi(StateCollection state, FluxAction action, Action<FluxAction> next)
		{
			if (action.url != null)
			{
				GameServerAPI.OnActionEvent onActionEvent = GameServerAPI.eventActionRequest;
				if (onActionEvent != null)
				{
					onActionEvent(action);
				}
				UnitySingleton<GameServerAPI>.instance.FetchAction(action, delegate(ErrorMessage err, string data)
				{
					if (err != null)
					{
						action.error = err;
					}
					else
					{
						action.response = data;
					}
					next(action);
					GameServerAPI.OnActionEvent onActionEvent2 = GameServerAPI.eventActionResponse;
					if (onActionEvent2 == null)
					{
						return;
					}
					onActionEvent2(action);
				});
				return;
			}
			next(action);
		}

		// Token: 0x06008107 RID: 33031 RVA: 0x00125A58 File Offset: 0x00123C58
		private static void StorePersist(StateCollection state, FluxAction action, Action<FluxAction> next)
		{
			if (action.GetActionType() == FluxActions.Type.PersistData)
			{
				if (action.ContainsKey("stateName"))
				{
					string text = (string)action["stateName"];
					try
					{
						string text2 = JsonConvert.SerializeObject(state[text], Formatting.Indented);
						text2 = GameServerAPI.Encrypt(text2);
						string statePath = UnitySingleton<GameServerAPI>.instance.GetStatePath(text);
						if (!string.IsNullOrEmpty(statePath))
						{
							Log.Info("GameServerAPI", "Write data " + text, null);
							File.WriteAllText(statePath, text2);
						}
					}
					catch (Exception arg)
					{
						Log.Error(string.Format("Can not store {0}\n{1}", text, arg), null);
					}
				}
				next(action);
				return;
			}
			if (action.GetActionType() == FluxActions.Type.RemoveData)
			{
				string text3 = (string)action["stateName"];
				string statePath2 = UnitySingleton<GameServerAPI>.instance.GetStatePath(text3);
				Log.Info("GameServerAPI", "Remove data " + text3, null);
				if (!string.IsNullOrEmpty(statePath2) && File.Exists(statePath2))
				{
					File.Delete(statePath2);
				}
				next(action);
				return;
			}
			next(action);
		}

		// Token: 0x06008108 RID: 33032 RVA: 0x00125B6C File Offset: 0x00123D6C
		private string GetStatePath(string stateName)
		{
			foreach (BaseReducer baseReducer in this.beforeLoginReducers)
			{
				if (stateName == baseReducer.GetName())
				{
					return Path.Combine(Application.persistentDataPath, stateName ?? "");
				}
			}
			LoginData loginState = GameServerAPI.LoginState;
			if (string.IsNullOrEmpty((loginState != null) ? loginState.userID : null))
			{
				return string.Empty;
			}
			string text = Path.Combine(Application.persistentDataPath, GameServerAPI.LoginState.userID);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return Path.Combine(text, stateName);
		}

		// Token: 0x06008109 RID: 33033 RVA: 0x0009914E File Offset: 0x0009734E
		private static string Encrypt(string data)
		{
			return data;
		}

		// Token: 0x0600810A RID: 33034 RVA: 0x0009914E File Offset: 0x0009734E
		private static string Decrypt(string data)
		{
			return data;
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x0600810B RID: 33035 RVA: 0x00125BFE File Offset: 0x00123DFE
		public static LoginData LoginState
		{
			get
			{
				return GameServerAPI.Store.SafeGet(LoginStateReducer.StateName, null) as LoginData;
			}
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x0600810C RID: 33036 RVA: 0x00125C15 File Offset: 0x00123E15
		public static ProfileData ProfileState
		{
			get
			{
				return GameServerAPI.Store.SafeGet(ProfileStateReducer.StateName, null) as ProfileData;
			}
		}

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x0600810D RID: 33037 RVA: 0x00125C2C File Offset: 0x00123E2C
		public static TeamsData TeamsState
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<TeamsData>.StateName, null) as TeamsData;
			}
		}

		// Token: 0x1700167D RID: 5757
		// (get) Token: 0x0600810E RID: 33038 RVA: 0x00125C43 File Offset: 0x00123E43
		public static UserMailsData UserMails
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<UserMailsData>.StateName, null) as UserMailsData;
			}
		}

		// Token: 0x1700167E RID: 5758
		// (get) Token: 0x0600810F RID: 33039 RVA: 0x00125C5A File Offset: 0x00123E5A
		public static UserItemsData UserItems
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<UserItemsData>.StateName, null) as UserItemsData;
			}
		}

		// Token: 0x1700167F RID: 5759
		// (get) Token: 0x06008110 RID: 33040 RVA: 0x00125C71 File Offset: 0x00123E71
		public static AxiesData AxiesData
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<AxiesData>.StateName, null) as AxiesData;
			}
		}

		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06008111 RID: 33041 RVA: 0x00125C88 File Offset: 0x00123E88
		public static AxieConfigsData AxieConfigs
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<AxieConfigsData>.StateName, null) as AxieConfigsData;
			}
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06008112 RID: 33042 RVA: 0x00125C9F File Offset: 0x00123E9F
		public static AddressBookData AddressBookState
		{
			get
			{
				return GameServerAPI.Store.SafeGet(AddressBookStateReducer.StateName, null) as AddressBookData;
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x06008113 RID: 33043 RVA: 0x00125CB6 File Offset: 0x00123EB6
		public static FriendsData FriendsState
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<FriendsData>.StateName, null) as FriendsData;
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x06008114 RID: 33044 RVA: 0x00125CCD File Offset: 0x00123ECD
		public static FriendOnlinesData FriendOnlines
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<FriendOnlinesData>.StateName, null) as FriendOnlinesData;
			}
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06008115 RID: 33045 RVA: 0x00125CE4 File Offset: 0x00123EE4
		public static RemoteConfigData RemoteConfigData
		{
			get
			{
				return GameServerAPI.Store.SafeGet(RemoteConfigStateReducer.StateName, null) as RemoteConfigData;
			}
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06008116 RID: 33046 RVA: 0x00125CFB File Offset: 0x00123EFB
		public static CraftingStats CraftingStats
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<CraftingStats>.StateName, null) as CraftingStats;
			}
		}

		// Token: 0x17001686 RID: 5766
		// (get) Token: 0x06008117 RID: 33047 RVA: 0x00125D12 File Offset: 0x00123F12
		public static PlayerStats PlayerStats
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<PlayerStats>.StateName, null) as PlayerStats;
			}
		}

		// Token: 0x17001687 RID: 5767
		// (get) Token: 0x06008118 RID: 33048 RVA: 0x00125D29 File Offset: 0x00123F29
		public static ClientData ClientData
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<ClientData>.StateName, null) as ClientData;
			}
		}

		// Token: 0x17001688 RID: 5768
		// (get) Token: 0x06008119 RID: 33049 RVA: 0x00125D40 File Offset: 0x00123F40
		public static UserDailyEventResponseData DailyEventData
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<UserDailyEventResponseData>.StateName, null) as UserDailyEventResponseData;
			}
		}

		// Token: 0x17001689 RID: 5769
		// (get) Token: 0x0600811A RID: 33050 RVA: 0x00125D57 File Offset: 0x00123F57
		public static UserLevelRewardsData UserLevelRewards
		{
			get
			{
				return GameServerAPI.Store.SafeGet(TheReducer<UserLevelRewardsData>.StateName, null) as UserLevelRewardsData;
			}
		}

		// Token: 0x04003AE4 RID: 15076
		private const string cipherPassword = "3ru9asrsis05 - this password is useless!";

		// Token: 0x04003AE5 RID: 15077
		private BaseReducer[] afterLoginReducers;

		// Token: 0x04003AE6 RID: 15078
		private BaseReducer[] beforeLoginReducers;

		// Token: 0x04003AE7 RID: 15079
		private static readonly DataStore.MiddlewareCall[] middlewares = new DataStore.MiddlewareCall[]
		{
			new DataStore.MiddlewareCall(GameServerAPI.StoreList),
			new DataStore.MiddlewareCall(GameServerAPI.StoreApi),
			new DataStore.MiddlewareCall(GameServerAPI.StorePersist)
		};

		// Token: 0x04003AEA RID: 15082
		[TupleElementNames(new string[]
		{
			"root",
			"wraper"
		})]
		public static Dictionary<Type, List<ValueTuple<object, Action<ResponseData, ResponseData>>>> stateChangeListeners = new Dictionary<Type, List<ValueTuple<object, Action<ResponseData, ResponseData>>>>();

		// Token: 0x0200102B RID: 4139
		// (Invoke) Token: 0x06008120 RID: 33056
		public delegate void OnActionEvent(FluxAction fluxAction);
	}
}
