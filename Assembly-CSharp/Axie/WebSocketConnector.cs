using System;
using System.Collections.Generic;
using AxieCore;
using Core;
using Newtonsoft.Json;
using Origin.State;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000F51 RID: 3921
	public class WebSocketConnector : MonoBehaviour
	{
		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06007D80 RID: 32128 RVA: 0x001188A9 File Offset: 0x00116AA9
		private static LogChannel Logger
		{
			get
			{
				return Log.Get("WS");
			}
		}

		// Token: 0x06007D81 RID: 32129 RVA: 0x001188B8 File Offset: 0x00116AB8
		protected void Update()
		{
			while (this.pendingResponses.Count > 0)
			{
				IResponse response = this.pendingResponses.Dequeue();
				if (response.ResponseType() == "ResponseJson")
				{
					ResponseJson responseJson = (ResponseJson)response;
					if (responseJson.messageType != 2)
					{
						WebSocketConnector.jsonResponseEvent.Invoke(responseJson);
					}
				}
				else
				{
					WebSocketConnector.binaryResponseEvent.Invoke(response as ResponseBinary);
				}
			}
		}

		// Token: 0x06007D82 RID: 32130 RVA: 0x00118920 File Offset: 0x00116B20
		protected bool CheckConnectionAlive()
		{
			long num = DateTime.UtcNow.ToUnixTimeMS();
			if (this.webSocket != null)
			{
				if (this.lastCheckAliveTimeMS + (long)WebSocketConnector.kPingInterval < num)
				{
					this.SendRequest(RequestJsons.Ping());
					this.lastCheckAliveTimeMS = num;
				}
			}
			else
			{
				this.lastAlive = false;
			}
			bool flag = this.lastCheckAliveTimeMS - this.lastAliveTimeMS >= (long)WebSocketConnector.kPingTimeout;
			return GlobalFlags.NetworkAvailable = (this.isConnected && this.lastAlive && !flag);
		}

		// Token: 0x06007D83 RID: 32131 RVA: 0x001189A4 File Offset: 0x00116BA4
		public void Connect()
		{
			this.autoConnectTimes++;
			if (this.webSocket == null)
			{
				this.webSocket = new WebSocketMainThread(this.url);
				this.webSocket.onOpen += delegate()
				{
					WebSocketConnector.Logger.Info("Opened", null);
					this.lastAlive = true;
					this.lastAliveTimeMS = DateTime.UtcNow.ToUnixTimeMS();
					this.isFetching = false;
					this.isConnected = true;
					this.autoConnectTimes = 0;
				};
				this.webSocket.OnMessageRawString(new UnityAction<string>(this.OnMessageRawString));
				this.webSocket.OnMessageRawBytes(new UnityAction<byte[]>(this.OnMessageRawBytes));
				this.webSocket.onError += delegate(Exception e)
				{
					WebSocketConnector.Logger.Error("WS", "Error: " + ((e != null) ? e.Message : null));
					if (e != null)
					{
						Log.Error(e.StackTrace, null);
					}
				};
				this.webSocket.onClose += delegate()
				{
					WebSocketConnector.Logger.Info("WS", "Closed");
					this.isFetching = false;
					this.isConnected = false;
					WebSocketMainThread webSocketMainThread = this.webSocket;
					if (webSocketMainThread != null)
					{
						webSocketMainThread.Clear();
					}
					this.webSocket = null;
				};
			}
			this.isFetching = true;
			this.lastTimeFetching = DateTime.UtcNow.ToUnixTimeMS();
			this.webSocket.ConnectAsync();
		}

		// Token: 0x06007D84 RID: 32132 RVA: 0x00118A84 File Offset: 0x00116C84
		public virtual void Disconnect(bool reset = false)
		{
			if (this.webSocket != null)
			{
				WebSocketMainThread webSocketMainThread = this.webSocket;
				if (webSocketMainThread != null)
				{
					webSocketMainThread.CloseAsync();
				}
				WebSocketMainThread webSocketMainThread2 = this.webSocket;
				if (webSocketMainThread2 != null)
				{
					webSocketMainThread2.Clear();
				}
			}
			this.isFetching = false;
			this.isConnected = false;
			this.webSocket = null;
		}

		// Token: 0x06007D85 RID: 32133 RVA: 0x00118AD0 File Offset: 0x00116CD0
		public RequestingJson SendRequest(RequestJson message)
		{
			if (this.webSocket == null)
			{
				return null;
			}
			RequestingJson requestingJson = WebSocketConnector.CreateRequesting(message);
			string jsonString = JsonConvert.SerializeObject(requestingJson);
			int messageType = message.messageType;
			WebSocketMainThread webSocketMainThread = this.webSocket;
			if (webSocketMainThread == null)
			{
				return requestingJson;
			}
			webSocketMainThread.SendAsync(jsonString, null);
			return requestingJson;
		}

		// Token: 0x06007D86 RID: 32134 RVA: 0x00118B0F File Offset: 0x00116D0F
		public static RequestingJson CreateRequesting(RequestJson message)
		{
			return new RequestingJson(message.messageType, message.data);
		}

		// Token: 0x06007D87 RID: 32135 RVA: 0x00118B24 File Offset: 0x00116D24
		private void OnMessageRawString(string data)
		{
			this.lastAliveTimeMS = DateTime.UtcNow.ToUnixTimeMS();
			this.lastCheckAliveTimeMS = this.lastAliveTimeMS;
			ResponseJson responseJson = ResponseJson.Create(data);
			if (responseJson == null)
			{
				return;
			}
			if (responseJson.messageType == 2)
			{
				return;
			}
			this.OnMessageReceived(responseJson);
		}

		// Token: 0x06007D88 RID: 32136 RVA: 0x00118B6C File Offset: 0x00116D6C
		private void OnMessageRawBytes(byte[] data)
		{
			this.lastAliveTimeMS = DateTime.UtcNow.ToUnixTimeMS();
			this.lastCheckAliveTimeMS = this.lastAliveTimeMS;
			ResponseBinary responseBinary = ResponseBinary.Create(data);
			if (responseBinary == null)
			{
				return;
			}
			BinaryMessage binaryMessage = responseBinary.binaryMessage;
			this.OnMessageReceived(responseBinary);
		}

		// Token: 0x06007D89 RID: 32137 RVA: 0x00118BAE File Offset: 0x00116DAE
		private void OnMessageReceived(IResponse message)
		{
			if (message == null)
			{
				return;
			}
			this.pendingResponses.Enqueue(message);
			this.lastAlive = true;
			this.lastAliveTimeMS = DateTime.UtcNow.ToUnixTimeMS();
			this.lastCheckAliveTimeMS = this.lastAliveTimeMS;
		}

		// Token: 0x04003816 RID: 14358
		public string url;

		// Token: 0x04003817 RID: 14359
		public WebSocketMainThread webSocket;

		// Token: 0x04003818 RID: 14360
		public static int kPingInterval = 4000;

		// Token: 0x04003819 RID: 14361
		public static int kPingTimeout = WebSocketConnector.kPingInterval * 4;

		// Token: 0x0400381A RID: 14362
		public static int MaxAutoConnectTimes = 2;

		// Token: 0x0400381B RID: 14363
		public int autoConnectTimes;

		// Token: 0x0400381C RID: 14364
		private readonly Queue<IResponse> pendingResponses = new Queue<IResponse>();

		// Token: 0x0400381D RID: 14365
		protected bool isConnected;

		// Token: 0x0400381E RID: 14366
		protected bool isFetching;

		// Token: 0x0400381F RID: 14367
		private bool lastAlive;

		// Token: 0x04003820 RID: 14368
		private long lastAliveTimeMS;

		// Token: 0x04003821 RID: 14369
		private long lastCheckAliveTimeMS;

		// Token: 0x04003822 RID: 14370
		protected long lastTimeFetching;

		// Token: 0x04003823 RID: 14371
		public static readonly ResponseBinaryEvent binaryResponseEvent = new ResponseBinaryEvent();

		// Token: 0x04003824 RID: 14372
		public static readonly ResponseJsonEvent jsonResponseEvent = new ResponseJsonEvent();

		// Token: 0x04003825 RID: 14373
		public static readonly RequestJsonEvent jsonRequestEvent = new RequestJsonEvent();
	}
}
