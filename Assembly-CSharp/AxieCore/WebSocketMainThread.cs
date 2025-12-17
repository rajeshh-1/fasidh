using System;
using Axie;
using UnityEngine;
using UnityEngine.Events;
using WebSocketSharp;

namespace AxieCore
{
	// Token: 0x020000B8 RID: 184
	public class WebSocketMainThread
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060005CB RID: 1483 RVA: 0x0000FA74 File Offset: 0x0000DC74
		// (remove) Token: 0x060005CC RID: 1484 RVA: 0x0000FAAC File Offset: 0x0000DCAC
		public event UnityAction onOpen;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060005CD RID: 1485 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		// (remove) Token: 0x060005CE RID: 1486 RVA: 0x0000FB1C File Offset: 0x0000DD1C
		public event UnityAction onClose;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060005CF RID: 1487 RVA: 0x0000FB54 File Offset: 0x0000DD54
		// (remove) Token: 0x060005D0 RID: 1488 RVA: 0x0000FB8C File Offset: 0x0000DD8C
		public event UnityAction<Exception> onError;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060005D1 RID: 1489 RVA: 0x0000FBC4 File Offset: 0x0000DDC4
		// (remove) Token: 0x060005D2 RID: 1490 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		private event UnityAction<string> onMessageRawString;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005D3 RID: 1491 RVA: 0x0000FC34 File Offset: 0x0000DE34
		// (remove) Token: 0x060005D4 RID: 1492 RVA: 0x0000FC6C File Offset: 0x0000DE6C
		private event UnityAction<byte[]> onMessageRawBytes;

		// Token: 0x060005D5 RID: 1493 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		public WebSocketMainThread(string url)
		{
			this.webSocket = new WebSocket(url, Array.Empty<string>());
			this.webSocket.OnError += this.OnWebSocketError;
			this.webSocket.OnMessage += this.OnWebSocketMessage;
			this.webSocket.OnOpen += this.OnWebSocketOpen;
			this.webSocket.OnClose += this.OnWebSocketClose;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0000FD24 File Offset: 0x0000DF24
		protected override void Finalize()
		{
			try
			{
				this.Clear();
				WebSocket webSocket = this.webSocket;
				if (webSocket != null)
				{
					webSocket.Close();
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0000FD64 File Offset: 0x0000DF64
		public void ConnectAsync()
		{
			WebSocket webSocket = this.webSocket;
			if (webSocket == null)
			{
				return;
			}
			webSocket.ConnectAsync();
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0000FD76 File Offset: 0x0000DF76
		public void CloseAsync()
		{
			WebSocket webSocket = this.webSocket;
			if (webSocket == null)
			{
				return;
			}
			webSocket.CloseAsync();
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0000FD88 File Offset: 0x0000DF88
		public void Clear()
		{
			if (this.webSocket == null)
			{
				return;
			}
			this.webSocket.OnError -= this.OnWebSocketError;
			this.webSocket.OnMessage -= this.OnWebSocketMessage;
			this.webSocket.OnOpen -= this.OnWebSocketOpen;
			this.webSocket.OnClose -= this.OnWebSocketClose;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0000FDFC File Offset: 0x0000DFFC
		public void SendAsync(string jsonString, Action<bool> onComplete)
		{
			try
			{
				WebSocket webSocket = this.webSocket;
				if (webSocket != null)
				{
					webSocket.SendAsync(jsonString, onComplete);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(string.Concat(new string[]
				{
					ex.Message,
					"\n",
					ex.StackTrace,
					"\n",
					ex.Source
				}));
				if (onComplete != null)
				{
					onComplete(false);
				}
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0000FE78 File Offset: 0x0000E078
		public void OnMessageRawString(UnityAction<string> onMessage)
		{
			this.onMessageRawString += onMessage;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0000FE81 File Offset: 0x0000E081
		public void OnMessageRawBytes(UnityAction<byte[]> onMessage)
		{
			this.onMessageRawBytes += onMessage;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0000FE8C File Offset: 0x0000E08C
		private void OnWebSocketMessage(object sender, MessageEventArgs args)
		{
			if (args.IsText)
			{
				if (!string.IsNullOrEmpty(args.Data))
				{
					Runner.CallOnMainThread(delegate
					{
						UnityAction<string> unityAction = this.onMessageRawString;
						if (unityAction == null)
						{
							return;
						}
						unityAction(args.Data);
					});
					return;
				}
			}
			else if (args.RawData != null && args.RawData.Length != 0)
			{
				Runner.CallOnMainThread(delegate
				{
					UnityAction<byte[]> unityAction = this.onMessageRawBytes;
					if (unityAction == null)
					{
						return;
					}
					unityAction(args.RawData);
				});
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0000FF0A File Offset: 0x0000E10A
		private void OnWebSocketError(object sender, ErrorEventArgs e)
		{
			Runner.CallOnMainThread(delegate
			{
				UnityAction<Exception> unityAction = this.onError;
				if (unityAction == null)
				{
					return;
				}
				unityAction(e.Exception);
			});
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0000FF2F File Offset: 0x0000E12F
		private void OnWebSocketOpen(object sender, EventArgs e)
		{
			Runner.CallOnMainThread(delegate
			{
				UnityAction unityAction = this.onOpen;
				if (unityAction == null)
				{
					return;
				}
				unityAction();
			});
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0000FF42 File Offset: 0x0000E142
		private void OnWebSocketClose(object sender, CloseEventArgs e)
		{
			Runner.CallOnMainThread(delegate
			{
				UnityAction unityAction = this.onClose;
				if (unityAction == null)
				{
					return;
				}
				unityAction();
			});
		}

		// Token: 0x04000327 RID: 807
		private readonly WebSocket webSocket;
	}
}
