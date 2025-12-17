using System;
using EasyButtons;
using Newtonsoft.Json;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000799 RID: 1945
	public class InGameChatView : BaseUIView
	{
		// Token: 0x06005AA7 RID: 23207 RVA: 0x000A5195 File Offset: 0x000A3395
		private void Awake()
		{
			this.prefabMessage.SafeActive(false);
		}

		// Token: 0x06005AA8 RID: 23208 RVA: 0x000A51A3 File Offset: 0x000A33A3
		protected override void OnBeforeShow(object initData)
		{
			if (!this.initialized)
			{
				if (initData != null)
				{
					this.firstMessage = initData.ToString();
				}
				this.initialized = true;
			}
		}

		// Token: 0x06005AA9 RID: 23209 RVA: 0x000A51C4 File Offset: 0x000A33C4
		private void OnEnable()
		{
			this.RegisterCardBattleListener(CardBattleEventID.ReceiveDirectMessage, new Action<object>(this.OnReceiveMessage));
			this.inputField.SetTextWithoutNotify("");
			this.FocusInput();
			if (!string.IsNullOrEmpty(this.firstMessage))
			{
				this.OnMessage(this.firstMessage, false);
				this.firstMessage = null;
			}
		}

		// Token: 0x06005AAA RID: 23210 RVA: 0x000A521C File Offset: 0x000A341C
		private void FocusInput()
		{
			Runner.RunAfterFrames(2, delegate
			{
				EventSystem.current.SetSelectedGameObject(this.inputField.gameObject, null);
				this.inputField.OnPointerClick(new PointerEventData(EventSystem.current));
			}, this);
		}

		// Token: 0x06005AAB RID: 23211 RVA: 0x000A5232 File Offset: 0x000A3432
		private void OnDisable()
		{
			this.inputField.SetTextWithoutNotify("");
			this.RemoveCardBattleListener(CardBattleEventID.ReceiveDirectMessage, new Action<object>(this.OnReceiveMessage));
		}

		// Token: 0x06005AAC RID: 23212 RVA: 0x000A5258 File Offset: 0x000A3458
		private void OnReceiveMessage(object p)
		{
			DirectMessageData directMessageData = (DirectMessageData)p;
			DirectMessage directMessage = JsonConvert.DeserializeObject<DirectMessage>(directMessageData.message.FromBase64());
			if (directMessage == null)
			{
				return;
			}
			if (directMessage.ft == "chat")
			{
				this.OnMessage(directMessage.dt, directMessageData.isLeft);
			}
		}

		// Token: 0x06005AAD RID: 23213 RVA: 0x000A52A8 File Offset: 0x000A34A8
		[Button]
		private void OnMessage(string message, bool isYour)
		{
			TextMeshProUGUI textMeshProUGUI = UnityEngine.Object.Instantiate<TextMeshProUGUI>(this.prefabMessage, Vector3.zero, Quaternion.identity, this.messageParent);
			textMeshProUGUI.SafeActive(true);
			textMeshProUGUI.SafeText(message);
			textMeshProUGUI.horizontalAlignment = (isYour ? HorizontalAlignmentOptions.Left : HorizontalAlignmentOptions.Right);
			textMeshProUGUI.transform.SetAsLastSibling();
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.messageParent);
			LayoutRebuilder.MarkLayoutForRebuild(this.messageParent);
			this.ScrollToBottom();
		}

		// Token: 0x06005AAE RID: 23214 RVA: 0x000A5311 File Offset: 0x000A3511
		private void ScrollToBottom()
		{
			this.scrollRect.verticalNormalizedPosition = 0f;
			Runner.RunInterval(0.2f, 6, delegate(int t)
			{
				this.scrollRect.verticalNormalizedPosition = 0f;
			}, this);
		}

		// Token: 0x06005AAF RID: 23215 RVA: 0x000A533C File Offset: 0x000A353C
		[Button]
		public void OnSend()
		{
			string text = this.inputField.text;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			string param = JsonConvert.SerializeObject(new DirectMessage
			{
				ft = "chat",
				dt = text
			}).ToBase64();
			this.PostCardBattleEvent(CardBattleEventID.SendDirectMessage, param);
			this.inputField.SetTextWithoutNotify("");
			this.FocusInput();
		}

		// Token: 0x04001B44 RID: 6980
		public TMP_InputField inputField;

		// Token: 0x04001B45 RID: 6981
		public RectTransform messageParent;

		// Token: 0x04001B46 RID: 6982
		public TextMeshProUGUI prefabMessage;

		// Token: 0x04001B47 RID: 6983
		public ScrollRect scrollRect;

		// Token: 0x04001B48 RID: 6984
		private string firstMessage;

		// Token: 0x04001B49 RID: 6985
		private bool initialized;
	}
}
