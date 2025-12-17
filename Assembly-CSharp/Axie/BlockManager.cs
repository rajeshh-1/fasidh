using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200078E RID: 1934
	[RequireComponent(typeof(GraphicRaycaster))]
	public class BlockManager : MonoBehaviour
	{
		// Token: 0x06005A73 RID: 23155 RVA: 0x000A4236 File Offset: 0x000A2436
		private void Awake()
		{
			this.graphicRaycaster = base.GetComponent<GraphicRaycaster>();
		}

		// Token: 0x06005A74 RID: 23156 RVA: 0x000A4244 File Offset: 0x000A2444
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.BlockTouch, new Action<object>(this.OnBlockTouch));
			this.RegisterCardBattleListener(CardBattleEventID.UnblockTouch, new Action<object>(this.OnUnblockTouch));
		}

		// Token: 0x06005A75 RID: 23157 RVA: 0x000A4270 File Offset: 0x000A2470
		private void OnBlockTouch(object data)
		{
			string text = (string)data;
			this.graphicRaycaster.enabled = false;
			if (this.refCount.ContainsKey(text))
			{
				Dictionary<string, int> dictionary = this.refCount;
				string key = text;
				int num = dictionary[key];
				dictionary[key] = num + 1;
				return;
			}
			this.refCount.Add(text, 1);
		}

		// Token: 0x06005A76 RID: 23158 RVA: 0x000A42C8 File Offset: 0x000A24C8
		private void OnUnblockTouch(object data)
		{
			if (this.refCount.Count == 0)
			{
				return;
			}
			string text = (string)data;
			if (!this.refCount.ContainsKey(text))
			{
				return;
			}
			Dictionary<string, int> dictionary = this.refCount;
			string key = text;
			int num = dictionary[key];
			dictionary[key] = num - 1;
			if (this.refCount[text] <= 0)
			{
				this.refCount.Remove(text);
			}
			if (this.refCount.Count == 0)
			{
				this.graphicRaycaster.enabled = true;
			}
		}

		// Token: 0x04001B05 RID: 6917
		private Coroutine blockCoroutine;

		// Token: 0x04001B06 RID: 6918
		private GraphicRaycaster graphicRaycaster;

		// Token: 0x04001B07 RID: 6919
		private Dictionary<string, int> refCount = new Dictionary<string, int>();
	}
}
