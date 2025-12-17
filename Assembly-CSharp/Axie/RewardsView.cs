using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CC3 RID: 3267
	public class RewardsView : BaseUIView
	{
		// Token: 0x06007261 RID: 29281 RVA: 0x000FAF84 File Offset: 0x000F9184
		public static void ShowPopup(RewardsView.ViewData viewData)
		{
			UnitySingleton<UIManager>.instance.Show("Home/Rewards", LayerType.Popup, ViewTransitionType.Active, null, viewData, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x06007262 RID: 29282 RVA: 0x000FAFB4 File Offset: 0x000F91B4
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (RewardsView.ViewData)initData;
			this.imageTitle.SafeActive(string.IsNullOrEmpty(this.viewData.title));
			this.tmpTitle.SafeActive(!string.IsNullOrEmpty(this.viewData.title));
			this.tmpTitle.SafeText(this.viewData.title);
			this.tmpDescription.SafeText(this.viewData.description);
			this.tmpClose.SafeText(this.viewData.closeText);
			this.tmpClose.SafeActive(!string.IsNullOrEmpty(this.viewData.closeText));
			this.buttonClose.SafeEnable(!string.IsNullOrEmpty(this.viewData.closeText));
			this.tmpAction.SafeText(this.viewData.actionButtonText);
			this.buttonAction.SafeActive(!string.IsNullOrEmpty(this.viewData.actionButtonText));
			List<UserItem> list = new List<UserItem>(this.viewData.items);
			list.RemoveAll((UserItem r) => r.itemID.StartsWith("axie"));
			this.listView.Setup((from x in list
			where x.quantity > 0
			select x).ToList<UserItem>(), false);
			this.axieViewTemplate.SafeActive(false);
			ItemInfos items = Locator<DataSystem>.Instance.Get<ItemInfos>(null);
			List<ItemInfo> list2 = (from x in this.viewData.items
			where x.itemID.StartsWith("axie")
			select items.FirstOrDefault((ItemInfo y) => y.id == x.itemID) into x
			where x != null
			select x).ToList<ItemInfo>();
			this.buttonTeamGuide.SafeActive(list2.Count > 0);
			this.gridLayout.padding.bottom = ((list2.Count > 0) ? 230 : 10);
			foreach (AxieItemView axieItemView in this.axieViews)
			{
				axieItemView.gameObject.SafeActive(false);
			}
			if (list2.Count > 0)
			{
				Utils.ShowCachedViews<ItemInfo, AxieItemView>(this.axieViewTemplate, list2, this.axieViews, delegate(AxieItemView v, ItemInfo i)
				{
					v.Setup(i);
				});
			}
			LayoutRebuilder.MarkLayoutForRebuild(this.gridLayout.GetComponent<RectTransform>());
		}

		// Token: 0x06007263 RID: 29283 RVA: 0x000FB27C File Offset: 0x000F947C
		protected override void OnShown()
		{
			RectTransform rect = this.gridLayout.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
			Runner.RunInterval(0.25f, 4, delegate(int i)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
			}, this);
		}

		// Token: 0x06007264 RID: 29284 RVA: 0x000FB2C3 File Offset: 0x000F94C3
		protected override void OnHided()
		{
			Action onHide = this.viewData.onHide;
			if (onHide == null)
			{
				return;
			}
			onHide();
		}

		// Token: 0x06007265 RID: 29285 RVA: 0x000FB2DA File Offset: 0x000F94DA
		public void OnClickAction()
		{
			Action actionButtonCallback = this.viewData.actionButtonCallback;
			if (actionButtonCallback != null)
			{
				actionButtonCallback();
			}
			this.Hide();
		}

		// Token: 0x04002FE1 RID: 12257
		public Image imageTitle;

		// Token: 0x04002FE2 RID: 12258
		public TextMeshProUGUI tmpTitle;

		// Token: 0x04002FE3 RID: 12259
		public TextMeshProUGUI tmpDescription;

		// Token: 0x04002FE4 RID: 12260
		public TextMeshProUGUI tmpAction;

		// Token: 0x04002FE5 RID: 12261
		public TextMeshProUGUI tmpClose;

		// Token: 0x04002FE6 RID: 12262
		public Button buttonAction;

		// Token: 0x04002FE7 RID: 12263
		public Button buttonClose;

		// Token: 0x04002FE8 RID: 12264
		public Button buttonTeamGuide;

		// Token: 0x04002FE9 RID: 12265
		public ListUserItemView listView;

		// Token: 0x04002FEA RID: 12266
		public GridLayoutGroup gridLayout;

		// Token: 0x04002FEB RID: 12267
		public AxieItemView axieViewTemplate;

		// Token: 0x04002FEC RID: 12268
		private List<AxieItemView> axieViews = new List<AxieItemView>();

		// Token: 0x04002FED RID: 12269
		private RewardsView.ViewData viewData;

		// Token: 0x02000CC4 RID: 3268
		public class ViewData
		{
			// Token: 0x04002FEE RID: 12270
			public string title;

			// Token: 0x04002FEF RID: 12271
			public string description = I2L.reward_received;

			// Token: 0x04002FF0 RID: 12272
			public List<UserItem> items = new List<UserItem>();

			// Token: 0x04002FF1 RID: 12273
			public Action onHide;

			// Token: 0x04002FF2 RID: 12274
			public string closeText = I2L.tap_to_close;

			// Token: 0x04002FF3 RID: 12275
			public string actionButtonText;

			// Token: 0x04002FF4 RID: 12276
			public Action actionButtonCallback;
		}
	}
}
