using System;
using EasyButtons;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000DAD RID: 3501
	public class RpsTutorialServer : MonoBehaviour
	{
		// Token: 0x060077CF RID: 30671 RVA: 0x0010B828 File Offset: 0x00109A28
		private void OnDestroy()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x060077D0 RID: 30672 RVA: 0x0010B840 File Offset: 0x00109A40
		private void OnJsonResponseEvent(IResponseJson res)
		{
			switch (res.messageType)
			{
			case 131:
				this.jsonReceiver.OnJsonResponseEvent(res);
				this.jsonReceiver.OnJsonResponseEvent(new ResponseJson
				{
					messageType = 134,
					success = true
				});
				return;
			case 132:
			case 133:
				break;
			case 134:
				BattleConnector.instance.SendRequest(RequestJsons.RpsSelectOrder(true));
				break;
			case 135:
				this.gameStarted = true;
				return;
			default:
				return;
			}
		}

		// Token: 0x060077D1 RID: 30673 RVA: 0x0010B8C0 File Offset: 0x00109AC0
		public void SendRequest(RequestJson message)
		{
			WebSocketConnector.CreateRequesting(message);
			int messageType = message.messageType;
			if (messageType == 16)
			{
				JToken jtoken = message.data["action"];
				this.OnSelectRps((jtoken != null) ? jtoken.ToString() : null);
				return;
			}
			if (messageType != 17)
			{
				BattleConnector.instance.SendRequest(message);
				return;
			}
			this.OnSelectOrder();
		}

		// Token: 0x060077D2 RID: 30674 RVA: 0x0010B920 File Offset: 0x00109B20
		[Button]
		private void OnSelectRps(string yourChoice)
		{
			string text;
			if (!(yourChoice == "rock"))
			{
				if (!(yourChoice == "scissor"))
				{
					text = "rock";
				}
				else
				{
					text = "paper";
				}
			}
			else
			{
				text = "scissor";
			}
			string opponent_choice = text;
			RpsResult data = new RpsResult
			{
				result = "win",
				your_choice = yourChoice,
				opponent_choice = opponent_choice
			};
			Runner.RunAfterSeconds(0.5f, delegate
			{
				this.jsonReceiver.OnJsonResponseEvent(new ResponseJson
				{
					messageType = 133,
					success = true,
					jData = JObject.FromObject(data)
				});
			}, this);
			Runner.RunAfterSeconds(2.5f, delegate
			{
				this.StartCoroutine(base.<OnSelectRps>g__WaitGameStarted|1());
			}, this);
		}

		// Token: 0x060077D3 RID: 30675 RVA: 0x0010B9C2 File Offset: 0x00109BC2
		[Button]
		private void OnSelectOrder()
		{
			Runner.RunAfterSeconds(0.5f, delegate
			{
				this.jsonReceiver.OnJsonResponseEvent(new ResponseJson
				{
					messageType = 132,
					success = true
				});
			}, null);
		}

		// Token: 0x060077D4 RID: 30676 RVA: 0x0010B9DC File Offset: 0x00109BDC
		[Button]
		public void StartRun()
		{
			this.gameStarted = false;
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.jsonReceiver.OnJsonResponseEvent));
		}

		// Token: 0x040032AE RID: 12974
		public UIWebSocketJsonReceiver jsonReceiver;

		// Token: 0x040032AF RID: 12975
		private bool gameStarted;
	}
}
