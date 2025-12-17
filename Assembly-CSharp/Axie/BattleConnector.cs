using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using EasyButtons;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000F40 RID: 3904
	public class BattleConnector : WebSocketConnector
	{
		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x06007D02 RID: 32002 RVA: 0x00116ABB File Offset: 0x00114CBB
		// (set) Token: 0x06007D03 RID: 32003 RVA: 0x00116AC3 File Offset: 0x00114CC3
		public bool offlineMode { get; private set; }

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x06007D04 RID: 32004 RVA: 0x00116ACC File Offset: 0x00114CCC
		// (set) Token: 0x06007D05 RID: 32005 RVA: 0x00116AD4 File Offset: 0x00114CD4
		public bool duplicated { get; private set; }

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06007D06 RID: 32006 RVA: 0x00116ADD File Offset: 0x00114CDD
		// (set) Token: 0x06007D07 RID: 32007 RVA: 0x00116AE5 File Offset: 0x00114CE5
		public bool wasAuthorized { get; private set; }

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06007D08 RID: 32008 RVA: 0x00116AF0 File Offset: 0x00114CF0
		public static BattleConnector instance
		{
			get
			{
				if (!BattleConnector.battleConnector)
				{
					BattleConnector.battleConnector = UnityEngine.Object.FindObjectOfType<BattleConnector>();
				}
				if (!BattleConnector.battleConnector)
				{
					GameObject gameObject = new GameObject("BattleConnector");
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					BattleConnector.battleConnector = gameObject.AddComponent<BattleConnector>();
				}
				return BattleConnector.battleConnector;
			}
		}

		// Token: 0x06007D09 RID: 32009 RVA: 0x00116B40 File Offset: 0x00114D40
		private void Awake()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponse));
			WebSocketConnector.binaryResponseEvent.RemoveListener(new UnityAction<ResponseBinary>(this.OnBinaryResponse));
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponse));
			WebSocketConnector.binaryResponseEvent.AddListener(new UnityAction<ResponseBinary>(this.OnBinaryResponse));
		}

		// Token: 0x06007D0A RID: 32010 RVA: 0x00116BA5 File Offset: 0x00114DA5
		private void Start()
		{
			base.StartCoroutine(this.<Start>g__UpdateWatchdog|17_0());
		}

		// Token: 0x06007D0B RID: 32011 RVA: 0x00116BB4 File Offset: 0x00114DB4
		private void OnDisable()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponse));
			WebSocketConnector.binaryResponseEvent.RemoveListener(new UnityAction<ResponseBinary>(this.OnBinaryResponse));
			if (this.isConnected)
			{
				this.Disconnect(false);
			}
		}

		// Token: 0x06007D0C RID: 32012 RVA: 0x00116BF1 File Offset: 0x00114DF1
		public void SetOfflineMode(bool b)
		{
			this.offlineMode = b;
		}

		// Token: 0x06007D0D RID: 32013 RVA: 0x00116BFA File Offset: 0x00114DFA
		public bool IsConnected()
		{
			return this.isConnected && this.wasAuthorized;
		}

		// Token: 0x06007D0E RID: 32014 RVA: 0x00116C0C File Offset: 0x00114E0C
		public bool IsConnecting()
		{
			return this.isFetching || (this.isConnected && !this.wasAuthorized);
		}

		// Token: 0x06007D0F RID: 32015 RVA: 0x00116C2B File Offset: 0x00114E2B
		public override void Disconnect(bool reset = false)
		{
			base.Disconnect(reset);
			this.firstConnected = reset;
			this.wasAuthorized = false;
		}

		// Token: 0x06007D10 RID: 32016 RVA: 0x00116C44 File Offset: 0x00114E44
		private void OnJsonResponse(IResponseJson res)
		{
			int messageType = res.messageType;
			if (messageType != 1)
			{
				if (messageType != 129)
				{
					if (messageType != 130)
					{
						return;
					}
					this.duplicated = true;
					return;
				}
				else
				{
					this.SetOfflineMode(true);
					BattleConnector.instance.Disconnect(true);
				}
			}
			else
			{
				this.isFetching = false;
				if (res.success)
				{
					this.wasAuthorized = true;
					this.OnAuthorized();
					return;
				}
			}
		}

		// Token: 0x06007D11 RID: 32017 RVA: 0x00116CA4 File Offset: 0x00114EA4
		private IEnumerator SlowUpdate()
		{
			if (!this.isConnected)
			{
				if (this.isFetching)
				{
					long num = DateTime.UtcNow.ToUnixTimeMS();
					int num2 = 6000 * (1 + this.autoConnectTimes);
					if (num - this.lastTimeFetching > (long)num2)
					{
						this.isFetching = false;
					}
				}
				else if (this.autoConnectTimes < WebSocketConnector.MaxAutoConnectTimes)
				{
					this.wasAuthorized = false;
					base.Connect();
					yield return new WaitForSeconds((float)(this.autoConnectTimes + 1));
				}
				else if (this.autoConnectTimes == WebSocketConnector.MaxAutoConnectTimes)
				{
					this.autoConnectTimes++;
					bool waitRetry = true;
					UnityAction<UnityAction> unityAction = this.onRetryConfirm;
					if (unityAction != null)
					{
						unityAction(delegate
						{
							waitRetry = false;
						});
					}
					yield return new WaitUntil(() => !waitRetry);
					this.autoConnectTimes = 0;
				}
			}
			else if (!this.wasAuthorized)
			{
				if (this.isFetching)
				{
					if (DateTime.UtcNow.ToUnixTimeMS() - this.lastTimeFetching > 6000L)
					{
						this.isFetching = false;
					}
				}
				else
				{
					this.Authenticate();
				}
			}
			else if (!base.CheckConnectionAlive() && !this.duplicated)
			{
				bool waitRetry = true;
				UnityAction<UnityAction> unityAction2 = this.onRetryConfirm;
				if (unityAction2 != null)
				{
					unityAction2(delegate
					{
						BattleConnector.instance.Disconnect(true);
						waitRetry = false;
					});
				}
				yield return new WaitUntil(() => !waitRetry);
			}
			yield break;
		}

		// Token: 0x06007D12 RID: 32018 RVA: 0x00116CB4 File Offset: 0x00114EB4
		private void Authenticate()
		{
			string accessToken = GameServerAPI.LoginState.accessToken;
			if (!string.IsNullOrEmpty(accessToken))
			{
				this.isFetching = true;
				this.lastTimeFetching = DateTime.UtcNow.ToUnixTimeMS();
				string userID = GameServerAPI.LoginState.userID;
				base.SendRequest(RequestJsons.Authenticate(userID, accessToken));
			}
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x06007D13 RID: 32019 RVA: 0x00116D04 File Offset: 0x00114F04
		public int nextIndex
		{
			get
			{
				return this.orderedMessages.Count + this.startIndex + 1;
			}
		}

		// Token: 0x06007D14 RID: 32020 RVA: 0x00116D1C File Offset: 0x00114F1C
		private void OnBinaryResponse(IResponseBinary responseBinary)
		{
			ResponseBinary responseBinary2 = responseBinary as ResponseBinary;
			if (((responseBinary2 != null) ? responseBinary2.binaryMessage : null) == null)
			{
				return;
			}
			if (responseBinary2.binaryMessage.TheActionsMessageVariant != null)
			{
				return;
			}
			if (responseBinary2.binaryMessage.TheActionMessageVariant == null)
			{
				this.messageQueue.Enqueue(responseBinary2);
				return;
			}
			if (responseBinary2.messageIndex == this.nextIndex)
			{
				this.AddMessageToOrder(responseBinary2);
				this.ResolveUnOrderedMessages();
				return;
			}
			if (responseBinary2.messageIndex > this.nextIndex)
			{
				if (!this.unOrderedMessages.ContainsKey(responseBinary2.messageIndex))
				{
					this.unOrderedMessages.Add(responseBinary2.messageIndex, responseBinary2);
				}
				this.RequestMissingLog();
			}
		}

		// Token: 0x06007D15 RID: 32021 RVA: 0x00116DBD File Offset: 0x00114FBD
		public void BeginNewBattle(int indexStart)
		{
			this.startIndex = indexStart;
			this.messageQueue.Clear();
			this.orderedMessages.Clear();
			this.unOrderedMessages.Clear();
		}

		// Token: 0x06007D16 RID: 32022 RVA: 0x00116DE7 File Offset: 0x00114FE7
		private bool AddMessageToOrder(ResponseBinary message)
		{
			if (message.messageIndex != this.nextIndex)
			{
				return false;
			}
			this.orderedMessages.Add(message);
			this.messageQueue.Enqueue(message);
			return true;
		}

		// Token: 0x06007D17 RID: 32023 RVA: 0x00116E14 File Offset: 0x00115014
		[Button]
		public void SaveLogToFile()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ResponseBinary responseBinary in this.orderedMessages)
			{
				stringBuilder.AppendLine(string.Join<byte>(",", responseBinary.data));
			}
			File.WriteAllText("battle.log", stringBuilder.ToString());
		}

		// Token: 0x06007D18 RID: 32024 RVA: 0x00116E90 File Offset: 0x00115090
		private void ResolveUnOrderedMessages()
		{
			List<int> list = new List<int>();
			foreach (KeyValuePair<int, ResponseBinary> keyValuePair in this.unOrderedMessages)
			{
				if (this.AddMessageToOrder(keyValuePair.Value))
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (int key in list)
			{
				this.unOrderedMessages.Remove(key);
			}
		}

		// Token: 0x06007D19 RID: 32025 RVA: 0x00116F44 File Offset: 0x00115144
		private void OnAuthorized()
		{
			if (this.firstConnected)
			{
				this.firstConnected = false;
				return;
			}
			this.RequestMissingLog();
		}

		// Token: 0x06007D1A RID: 32026 RVA: 0x00116F5C File Offset: 0x0011515C
		public void RequestMissingLog()
		{
			if (BattleData.instance.liveMode == LiveMode.Live)
			{
				base.SendRequest(RequestJsons.GetLogs(this.nextIndex, 9999));
				return;
			}
			if (BattleData.instance.liveMode == LiveMode.LiveView)
			{
				base.SendRequest(RequestJsons.GetActionLogsForViewer(this.nextIndex, 9999));
			}
		}

		// Token: 0x06007D1C RID: 32028 RVA: 0x0011701B File Offset: 0x0011521B
		[CompilerGenerated]
		private IEnumerator <Start>g__UpdateWatchdog|17_0()
		{
			WaitForSecondsRealtime slowStep = new WaitForSecondsRealtime(2f);
			for (;;)
			{
				if (!this.offlineMode)
				{
					yield return this.SlowUpdate();
				}
				yield return slowStep;
			}
			yield break;
		}

		// Token: 0x040037BE RID: 14270
		public UnityAction<UnityAction> onRetryConfirm = delegate(UnityAction action)
		{
			if (action != null)
			{
				action();
			}
		};

		// Token: 0x040037BF RID: 14271
		private static BattleConnector battleConnector;

		// Token: 0x040037C3 RID: 14275
		private bool firstConnected = true;

		// Token: 0x040037C4 RID: 14276
		public Queue<ResponseBinary> messageQueue = new Queue<ResponseBinary>();

		// Token: 0x040037C5 RID: 14277
		public List<ResponseBinary> orderedMessages = new List<ResponseBinary>();

		// Token: 0x040037C6 RID: 14278
		public int startIndex = -1;

		// Token: 0x040037C7 RID: 14279
		public Dictionary<int, ResponseBinary> unOrderedMessages = new Dictionary<int, ResponseBinary>();
	}
}
