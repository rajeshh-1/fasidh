using System;
using System.Collections;
using System.Collections.Generic;
using AxieCore.Singleton;
using Origin.State;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020008A5 RID: 2213
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash",
		"CardBattle"
	})]
	public class DirectConnectGameServer : UnitySingleton<DirectConnectGameServer>
	{
		// Token: 0x06005F54 RID: 24404 RVA: 0x000B737E File Offset: 0x000B557E
		private void Start()
		{
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x06005F55 RID: 24405 RVA: 0x000B7396 File Offset: 0x000B5596
		private void OnDestroy()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x06005F56 RID: 24406 RVA: 0x000B73B0 File Offset: 0x000B55B0
		public void Connect(string url, GameMode _mode, RPS _rps, bool _goFirst)
		{
			this.mode = _mode;
			this.rps = _rps;
			this.goFirst = _goFirst;
			UnitySingleton<UIManager>.instance.ShowLoading(base.gameObject.name, -1f, null);
			RemoteStateData state = new RemoteStateData
			{
				lastTimeOnline = DateTime.UtcNow.ToUnixTimeS(),
				lastUpdate = DateTime.UtcNow.ToUnixTimeS(),
				playerID = GameServerAPI.LoginState.userID,
				previousState = "idle",
				state = "queued",
				data = new RemoteStateData.StateData
				{
					challengee = null,
					challenger = null,
					connection = url,
					friendID = null,
					mode = this.mode.stateMode
				}
			};
			UnitySingleton<DirectConnectGameServer>.instance.StartCoroutine(this.QueueBattle(state));
		}

		// Token: 0x06005F57 RID: 24407 RVA: 0x000B7485 File Offset: 0x000B5685
		private IEnumerator QueueBattle(RemoteStateData state)
		{
			BattleConnector connector = BattleConnector.instance;
			connector.url = state.data.connection;
			connector.SetOfflineMode(false);
			connector.Connect();
			yield return new WaitUntil(() => connector.IsConnected());
			RequestJson startMessage = LoadingController.GetStartMessage(state);
			connector.SendRequest(startMessage);
			yield break;
		}

		// Token: 0x06005F58 RID: 24408 RVA: 0x000B7494 File Offset: 0x000B5694
		private void OnJsonResponseEvent(IResponseJson res)
		{
			if (this.sentRequests.ContainsKey(res.requestId))
			{
				this.sentRequests[res.requestId].responed = true;
			}
			int messageType = res.messageType;
			if (messageType != 12)
			{
				switch (messageType)
				{
				case 131:
					Debug.Log("[sim] rps_started");
					BattleConnector.instance.SendRequest(RequestJsons.RpsReady());
					return;
				case 132:
					Debug.Log("[sim] rps_go");
					BattleConnector.instance.SendRequest(RequestJsons.RpsSelectRps(this.rps.ToString()));
					return;
				case 133:
					Debug.Log("[sim] rps_result");
					return;
				case 134:
					Debug.Log("[sim] rps choose_order_go");
					BattleConnector.instance.SendRequest(RequestJsons.RpsSelectOrder(this.goFirst));
					return;
				case 135:
					Debug.Log("[sim] game_started");
					BattleConnector.instance.SendRequest(RequestJsons.GetBattleState());
					return;
				default:
					return;
				}
			}
			else
			{
				if (res.success)
				{
					Debug.Log("[sim] get_battle_state success");
					this.battleGameInfo = BattleGameInfo.FromJObject(res.jData);
					this.battleState = this.battleGameInfo.battleState;
					this.PrepareBattleStage();
					return;
				}
				Debug.LogError("Fail to get_battle_state");
				return;
			}
		}

		// Token: 0x06005F59 RID: 24409 RVA: 0x000B75D0 File Offset: 0x000B57D0
		private void PrepareBattleStage()
		{
			this.battleStage = new PvEBattleStage(this.battleGameInfo);
			LoadingController.battleStage = this.battleStage;
			UnitySingleton<StageManager>.instance.ClearAllStage();
			UnitySingleton<StageManager>.instance.PushStage(this.battleStage);
			base.StartCoroutine(this.FinishLoadBattleData());
		}

		// Token: 0x06005F5A RID: 24410 RVA: 0x000B7620 File Offset: 0x000B5820
		private IEnumerator FinishLoadBattleData()
		{
			yield return LoadingController.PreloadBattle();
			AsyncOperation op = Main.PreloadScene("CardBattle");
			op.allowSceneActivation = true;
			yield return new WaitUntil(() => op.isDone);
			UnitySingleton<UIManager>.instance.HideLoading(base.gameObject.name);
			yield break;
		}

		// Token: 0x0400206F RID: 8303
		private GameMode mode;

		// Token: 0x04002070 RID: 8304
		private RPS rps;

		// Token: 0x04002071 RID: 8305
		private bool goFirst;

		// Token: 0x04002072 RID: 8306
		private BattleStage battleStage;

		// Token: 0x04002073 RID: 8307
		private BattleGameInfo battleGameInfo;

		// Token: 0x04002074 RID: 8308
		private BattleState battleState;

		// Token: 0x04002075 RID: 8309
		private readonly Dictionary<long, DirectConnectGameServer.Request> sentRequests = new Dictionary<long, DirectConnectGameServer.Request>();

		// Token: 0x020008A6 RID: 2214
		private class Request
		{
			// Token: 0x04002076 RID: 8310
			public RequestJson request;

			// Token: 0x04002077 RID: 8311
			public bool responed;
		}
	}
}
