using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008B1 RID: 2225
	public class BattleNotification : MonoBehaviour
	{
		// Token: 0x06005F81 RID: 24449 RVA: 0x000B7D10 File Offset: 0x000B5F10
		private void Awake()
		{
			this.RegisterCardBattleListener(CardBattleEventID.BattleNotification, delegate(object p)
			{
				this.OnMessage(p.ToString());
			});
			base.StartCoroutine(this.SlowUpdate());
		}

		// Token: 0x06005F82 RID: 24450 RVA: 0x000B7D33 File Offset: 0x000B5F33
		[Button]
		public void OnMessage(string message)
		{
			if (this.messageQueue.Count > 0)
			{
				this.messageQueue.Enqueue(message);
				return;
			}
			this.ShowMessage(message);
		}

		// Token: 0x06005F83 RID: 24451 RVA: 0x000B7D57 File Offset: 0x000B5F57
		private IEnumerator SlowUpdate()
		{
			WaitForSeconds wait = new WaitForSeconds(0.25f);
			for (;;)
			{
				if (this.messageQueue.Count > 0 && Time.realtimeSinceStartup - this.lastShown > 0.5f)
				{
					this.ShowMessage(this.messageQueue.Dequeue());
				}
				yield return wait;
			}
			yield break;
		}

		// Token: 0x06005F84 RID: 24452 RVA: 0x000B7D66 File Offset: 0x000B5F66
		[Button]
		public void ShowMessage(string message)
		{
			this.textMessage.SafeText(message);
			this.Active();
			this.lastShown = Time.realtimeSinceStartup;
		}

		// Token: 0x06005F85 RID: 24453 RVA: 0x000B7D88 File Offset: 0x000B5F88
		private void Active()
		{
			this.tweeners.ForEach(delegate(Tweener x)
			{
				if (x != null)
				{
					x.Kill(false);
				}
			});
			this.tweeners.Clear();
			float num = (float)(this.parts.Count - 1) * this.stepPadding;
			for (int i = 0; i < this.parts.Count; i++)
			{
				this.tweeners.Add(this.parts[i].DOFade(1f, this.stepDuration).SetDelay((float)i * this.stepPadding));
			}
			this.tweeners.Add(this.textMessage.DOFade(1f, this.stepDuration).SetDelay(num));
			num += this.waitDuration;
			this.tweeners.Add(this.textMessage.DOFade(0f, this.stepDuration / 2f).SetDelay(num));
			for (int j = this.parts.Count - 1; j >= 0; j--)
			{
				int num2 = this.parts.Count - 1 - j;
				this.tweeners.Add(this.parts[j].DOFade(0f, this.stepDuration / 2f).SetDelay(num + (float)num2 * this.stepPadding));
			}
		}

		// Token: 0x0400208A RID: 8330
		public List<Image> parts;

		// Token: 0x0400208B RID: 8331
		public TextMeshProUGUI textMessage;

		// Token: 0x0400208C RID: 8332
		public float stepPadding = 0.075f;

		// Token: 0x0400208D RID: 8333
		public float stepDuration = 0.5f;

		// Token: 0x0400208E RID: 8334
		public float waitDuration = 1.25f;

		// Token: 0x0400208F RID: 8335
		private readonly Queue<string> messageQueue = new Queue<string>();

		// Token: 0x04002090 RID: 8336
		private readonly List<Tweener> tweeners = new List<Tweener>();

		// Token: 0x04002091 RID: 8337
		private float lastShown;
	}
}
