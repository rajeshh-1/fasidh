using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Core;
using Core.UIScrollView;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Newtonsoft.Json;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000FF0 RID: 4080
	public class StickerListView : BaseUIView
	{
		// Token: 0x06007FA5 RID: 32677 RVA: 0x0011F8AF File Offset: 0x0011DAAF
		private void Awake()
		{
			this.stickerPnlRect.SafeActive(false);
		}

		// Token: 0x06007FA6 RID: 32678 RVA: 0x0011F8C0 File Offset: 0x0011DAC0
		protected override void OnShown()
		{
			base.OnShown();
			this.stickerPnlRect.SafeActive(true);
			this.stickerPnlRect.position = new Vector2(this.rtHideMaker.position.x, this.stickerPnlRect.position.y);
			this.stickerPnlRect.DOMoveX(this.rtShowMaker.position.x, 0.2f, false);
			if (this.itemDatas.IsNullOrEmpty<StickerListView.ItemData>())
			{
				this.LoadStickers();
			}
			this.scrollView.DataSource = this.itemDatas;
			this.scrollView.FuncItemType = delegate(int i)
			{
				if (!this.itemDatas[i].IsSeparator)
				{
					return "sticker";
				}
				return "separator";
			};
			this.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.scrollView.ActionItemHide = new Action<ScrollViewItem>(this.OnItemHide);
			this.scrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x06007FA7 RID: 32679 RVA: 0x0011F9AC File Offset: 0x0011DBAC
		private void LoadStickers()
		{
			CommonData commonData = ClientData.CommonData;
			IEnumerable<StickerInfo> enumerable = from info in Locator<DataSystem>.Instance.Get<StickerInfos>(null)
			where GameServerAPI.UserItems.GetQuantity(info.ItemId) > 0 || info.unlocked
			select info;
			IEnumerable<StickerInfo> enumerable2 = from info in enumerable
			where commonData.IsFavoritItem(info.id)
			select info;
			IEnumerable<StickerInfo> enumerable3 = enumerable.Except(enumerable2);
			foreach (StickerInfo sticker in enumerable2)
			{
				this.itemDatas.Add(new StickerListView.ItemData
				{
					sticker = sticker
				});
			}
			if (this.itemDatas.Count > 0)
			{
				this.itemDatas.Add(new StickerListView.ItemData());
			}
			foreach (StickerInfo sticker2 in enumerable3)
			{
				this.itemDatas.Add(new StickerListView.ItemData
				{
					sticker = sticker2
				});
			}
		}

		// Token: 0x06007FA8 RID: 32680 RVA: 0x0011FAC8 File Offset: 0x0011DCC8
		private void OnItemDisplay(ScrollViewItem item)
		{
			int index = item.Index;
			StickerView component = item.GetComponent<StickerView>();
			StickerListView.ItemData itemData = this.itemDatas[index];
			if (!itemData.IsSeparator)
			{
				component.onClick = new Action<string>(this.OnClickSticker);
				component.Setup(itemData.sticker);
			}
		}

		// Token: 0x06007FA9 RID: 32681 RVA: 0x0011FB18 File Offset: 0x0011DD18
		private void OnItemHide(ScrollViewItem item)
		{
			StickerView component = item.GetComponent<StickerView>();
			if (component != null)
			{
				component.Release();
			}
		}

		// Token: 0x06007FAA RID: 32682 RVA: 0x0011FB3B File Offset: 0x0011DD3B
		public override void Hide()
		{
			this.stickerPnlRect.DOMoveX(this.rtHideMaker.position.x, 0.2f, false).OnComplete(delegate
			{
				base.Hide();
			});
		}

		// Token: 0x06007FAB RID: 32683 RVA: 0x0011FB70 File Offset: 0x0011DD70
		private void OnClickSticker(string path)
		{
			string param = JsonConvert.SerializeObject(new DirectMessage
			{
				ft = "stk",
				dt = path
			}).ToBase64();
			this.PostCardBattleEvent(CardBattleEventID.SendDirectMessage, param);
			SignalHub.Emit<UseStickerSignal>(new UseStickerSignal
			{
				path = path
			});
			Runner.StartCoroutine(this.SendStickerCooldown(), null);
			this.Hide();
		}

		// Token: 0x06007FAC RID: 32684 RVA: 0x0011FBCC File Offset: 0x0011DDCC
		private IEnumerator SendStickerCooldown()
		{
			if (HttpConstants.Current.common.stickerCooldownInSecond <= 0)
			{
				yield break;
			}
			this.canvasGroupStickers.alpha = 0.7f;
			this.canvasGroupStickers.interactable = false;
			yield return new WaitForSecondsRealtime((float)HttpConstants.Current.common.stickerCooldownInSecond);
			if (this.canvasGroupStickers != null)
			{
				this.canvasGroupStickers.alpha = 1f;
				this.canvasGroupStickers.interactable = true;
			}
			yield break;
		}

		// Token: 0x040039A5 RID: 14757
		[SerializeField]
		private RectTransform stickerPnlRect;

		// Token: 0x040039A6 RID: 14758
		[SerializeField]
		private RectTransform rtHideMaker;

		// Token: 0x040039A7 RID: 14759
		[SerializeField]
		private RectTransform rtShowMaker;

		// Token: 0x040039A8 RID: 14760
		[SerializeField]
		private CanvasGroup canvasGroupStickers;

		// Token: 0x040039A9 RID: 14761
		[SerializeField]
		private ScrollView scrollView;

		// Token: 0x040039AA RID: 14762
		private List<StickerListView.ItemData> itemDatas = new List<StickerListView.ItemData>();

		// Token: 0x02000FF1 RID: 4081
		private class ItemData
		{
			// Token: 0x17001670 RID: 5744
			// (get) Token: 0x06007FB0 RID: 32688 RVA: 0x0011FC0E File Offset: 0x0011DE0E
			public bool IsSeparator
			{
				get
				{
					return this.sticker == null;
				}
			}

			// Token: 0x040039AB RID: 14763
			public StickerInfo sticker;
		}
	}
}
