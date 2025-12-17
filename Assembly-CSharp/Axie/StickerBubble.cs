using System;
using System.Linq;
using AxieCore.Singleton;
using Core;
using DG.Tweening;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000FEC RID: 4076
	public class StickerBubble : MonoBehaviour
	{
		// Token: 0x06007F94 RID: 32660 RVA: 0x0011F4E6 File Offset: 0x0011D6E6
		private void Start()
		{
			this.RegisterCardBattleListener(CardBattleEventID.ReceiveDirectMessage, delegate(object p)
			{
				this.OnReceiveMessage((DirectMessageData)p);
			});
			this.UpdateLiveViewRT();
		}

		// Token: 0x06007F95 RID: 32661 RVA: 0x0011F504 File Offset: 0x0011D704
		private void OnReceiveMessage(DirectMessageData data)
		{
			if (data.isLeft != this.isLeft)
			{
				return;
			}
			if (!this.CanShowOpponentSticker(data))
			{
				return;
			}
			string value = data.message.FromBase64();
			DirectMessage message = JsonConvert.DeserializeObject<DirectMessage>(value);
			if (message.ft == "stk")
			{
				StickerInfo stickerInfo = Locator<DataSystem>.Instance.Get<StickerInfos>(null).FirstOrDefault((StickerInfo x) => x.image == message.dt);
				if (stickerInfo != null && stickerInfo.prefab.IsOk())
				{
					string prefab2 = stickerInfo.prefab;
					this.rawImage.gameObject.SetActive(false);
					UnitySingleton<MasterAssetDB>.instance.LoadAsync<GameObject>(prefab2, delegate(string address, GameObject prefab)
					{
						if (prefab != null)
						{
							GameObject go = UnityEngine.Object.Instantiate<GameObject>(prefab, this.rawImage.transform.parent);
							go.transform.localScale = this.rawImage.transform.localScale;
							this.Show(delegate
							{
								UnityEngine.Object.Destroy(go);
							});
							return;
						}
						this.LoadSprite(message.dt);
					}, null);
					return;
				}
				this.LoadSprite(message.dt);
			}
		}

		// Token: 0x06007F96 RID: 32662 RVA: 0x0011F5D5 File Offset: 0x0011D7D5
		private void LoadSprite(string path)
		{
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(path, delegate(string _, Sprite sprite)
			{
				this.rawImage.gameObject.SetActive(true);
				this.rawImage.sprite = sprite;
				if (sprite == null)
				{
					return;
				}
				this.rawImage.GetComponent<AspectRatioFitter>().aspectRatio = sprite.rect.width / sprite.rect.height;
				this.Show(null);
			}, null);
		}

		// Token: 0x06007F97 RID: 32663 RVA: 0x0011F5F0 File Offset: 0x0011D7F0
		private void Show(Action completedCallback = null)
		{
			this.lastStickerShownTime = this.CurrentTimeMilliseconds();
			Sequence sequence = this.sequence;
			if (sequence != null)
			{
				sequence.Kill(true);
			}
			this.sequence = DOTween.Sequence();
			this.sequence.Append(this.canvasGroup.DOFade(1f, 0.2f));
			this.sequence.AppendInterval(3f);
			this.sequence.Append(this.canvasGroup.DOFade(0f, 0.2f));
			this.sequence.OnComplete(delegate
			{
				Action completedCallback2 = completedCallback;
				if (completedCallback2 == null)
				{
					return;
				}
				completedCallback2();
			});
		}

		// Token: 0x06007F98 RID: 32664 RVA: 0x0011F6A0 File Offset: 0x0011D8A0
		private bool CanShowOpponentSticker(DirectMessageData data)
		{
			if (BattleData.instance.liveMode == LiveMode.LiveView || data.isLeft)
			{
				return true;
			}
			if (!UserSettings.ShowOpponentSticker)
			{
				return false;
			}
			int stickerCooldownInSecond = HttpConstants.Current.common.stickerCooldownInSecond;
			return stickerCooldownInSecond <= 0 || this.CurrentTimeMilliseconds() - this.lastStickerShownTime >= (long)(stickerCooldownInSecond * 1000);
		}

		// Token: 0x06007F99 RID: 32665 RVA: 0x0011F700 File Offset: 0x0011D900
		private long CurrentTimeMilliseconds()
		{
			return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		}

		// Token: 0x06007F9A RID: 32666 RVA: 0x0011F71C File Offset: 0x0011D91C
		private void UpdateLiveViewRT()
		{
			if (BattleData.instance.liveMode == LiveMode.LiveView && this.liveViewRT != null)
			{
				RectTransform component = base.GetComponent<RectTransform>();
				component.anchoredPosition = this.liveViewRT.anchoredPosition;
				component.sizeDelta = this.liveViewRT.sizeDelta;
			}
		}

		// Token: 0x0400399B RID: 14747
		public bool isLeft;

		// Token: 0x0400399C RID: 14748
		public Image rawImage;

		// Token: 0x0400399D RID: 14749
		public CanvasGroup canvasGroup;

		// Token: 0x0400399E RID: 14750
		public RectTransform liveViewRT;

		// Token: 0x0400399F RID: 14751
		private Sequence sequence;

		// Token: 0x040039A0 RID: 14752
		private long lastStickerShownTime;
	}
}
