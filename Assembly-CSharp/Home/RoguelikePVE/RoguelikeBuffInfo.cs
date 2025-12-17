using System;
using System.Collections.Generic;
using Axie;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x02000117 RID: 279
	public class RoguelikeBuffInfo : BaseUIView
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x00015E98 File Offset: 0x00014098
		public static void ShowPopup(string packedId, List<string> buffIds)
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeBuffInfo", LayerType.Popup, ViewTransitionType.Active, null, new RoguelikeBuffInfo.ViewData
			{
				packedId = packedId,
				buffIds = buffIds
			}, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00015ED8 File Offset: 0x000140D8
		private void Awake()
		{
			this.View.scrollView.FuncItemType = ((int _) => "item");
			this.View.scrollView.ActionItemDisplay = new Action<ScrollViewItem>(this.OnItemDisplay);
			this.View.scrollView.ActionItemSelection = new Action<ScrollViewItem>(this.OnItemSelected);
			this.View.scrollView.OnRebuilt = new Action<RebuildType>(this.OnRebuilt);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00015F68 File Offset: 0x00014168
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			RoguelikeBuffInfo.ViewData viewData = initData as RoguelikeBuffInfo.ViewData;
			if (viewData != null)
			{
				this.FillAxie(viewData.packedId);
				this.FillBuff(viewData.buffIds);
				this.View.txtEmpty.SafeActive(this._statuses.Count == 0);
			}
			this.ShowHideDetail(false);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00015FC4 File Offset: 0x000141C4
		private void FillAxie(string packedId)
		{
			AxieData axieData = GameServerAPI.AxiesData.Find(packedId);
			if (axieData != null)
			{
				this.View.txtTitle.SafeText(axieData.Name());
				ValueTuple<int, int> memberHp = RoguelikeLobby.GetMemberHp(axieData.id, packedId);
				int item = memberHp.Item1;
				int item2 = memberHp.Item2;
				float num = (float)item / (float)item2;
				FighterHpBar.ColorRange hpColors = AxieUtils.GetHpColors(num);
				AxieMember.LinkerView view = this.View.axieMember.View;
				view.axieFigure.RenderAsync(axieData);
				view.hpProgress.fillAmount = num;
				view.hpGradient.color1 = hpColors.fromColor;
				view.hpGradient.color2 = hpColors.toColor;
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0001606C File Offset: 0x0001426C
		private void FillBuff(List<string> buffIds)
		{
			this._statuses.Clear();
			StatusInfos statusInfos = Locators.DataSystem.Get<StatusInfos>(null);
			foreach (string id in buffIds)
			{
				StatusInfo item;
				if (statusInfos.TryGet(id, out item))
				{
					this._statuses.Add(item);
				}
			}
			this.View.scrollView.DataSource = this._statuses;
			this.View.scrollView.Rebuild(RebuildType.All);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00016108 File Offset: 0x00014308
		private void OnRebuilt(RebuildType rebuildType)
		{
			if (this.View.scrollView.ActiveItems.Count > 0)
			{
				ScrollViewItem viewItem = this.View.scrollView.ActiveItems.Find((ScrollViewItem e) => e.Index == 0);
				this.OnItemSelected(viewItem);
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001616C File Offset: 0x0001436C
		private void OnItemDisplay(ScrollViewItem viewItem)
		{
			StatusInfo statusInfo = this._statuses[viewItem.Index];
			ComponentLinker component = viewItem.GetComponent<ComponentLinker>();
			Button button = component.Get<Button>("Button");
			Image image = component.Get<Image>("Image");
			button.interactable = (viewItem.Index != this._selectedIndex);
			image.LoadSpriteAsync(statusInfo.image, null);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000161CA File Offset: 0x000143CA
		private void OnItemSelected(ScrollViewItem viewItem)
		{
			this._selectedIndex = viewItem.Index;
			this.View.scrollView.ReloadActiveItems();
			this.UpdateDetail();
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000161EE File Offset: 0x000143EE
		private void ShowHideDetail(bool isShow)
		{
			this.View.imgBuffDetail.SafeActive(isShow);
			this.View.txtBuffDetailName.SafeActive(isShow);
			this.View.txtBuffDetailDesc.SafeActive(isShow);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00016224 File Offset: 0x00014424
		private void UpdateDetail()
		{
			StatusInfo statusInfo = this._statuses[this._selectedIndex];
			this.View.imgBuffDetail.LoadSpriteAsync(statusInfo.image, null);
			this.View.txtBuffDetailName.text = statusInfo.LName();
			this.View.txtBuffDetailDesc.text = statusInfo.LDesc().Replace("ffdd00", "BA4300");
			this.ShowHideDetail(true);
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0001629C File Offset: 0x0001449C
		public RoguelikeBuffInfo.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeBuffInfo.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x0400048D RID: 1165
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x0400048E RID: 1166
		private List<StatusInfo> _statuses = new List<StatusInfo>();

		// Token: 0x0400048F RID: 1167
		private int _selectedIndex = -1;

		// Token: 0x04000490 RID: 1168
		private RoguelikeBuffInfo.LinkerView _view;

		// Token: 0x02000118 RID: 280
		private class ViewData
		{
			// Token: 0x04000491 RID: 1169
			public string packedId;

			// Token: 0x04000492 RID: 1170
			public List<string> buffIds;
		}

		// Token: 0x02000119 RID: 281
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06000800 RID: 2048 RVA: 0x000162D7 File Offset: 0x000144D7
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700038E RID: 910
			// (get) Token: 0x06000801 RID: 2049 RVA: 0x000162E6 File Offset: 0x000144E6
			public ScrollView scrollView
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(0);
				}
			}

			// Token: 0x1700038F RID: 911
			// (get) Token: 0x06000802 RID: 2050 RVA: 0x000162F4 File Offset: 0x000144F4
			public Image imgBuffDetail
			{
				get
				{
					return this._linker.UnsafeGet<Image>(1);
				}
			}

			// Token: 0x17000390 RID: 912
			// (get) Token: 0x06000803 RID: 2051 RVA: 0x00016302 File Offset: 0x00014502
			public TextMeshProUGUI txtBuffDetailName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(2);
				}
			}

			// Token: 0x17000391 RID: 913
			// (get) Token: 0x06000804 RID: 2052 RVA: 0x00016310 File Offset: 0x00014510
			public TextMeshProUGUI txtBuffDetailDesc
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x17000392 RID: 914
			// (get) Token: 0x06000805 RID: 2053 RVA: 0x0001631E File Offset: 0x0001451E
			public AxieMember axieMember
			{
				get
				{
					return this._linker.UnsafeGet<AxieMember>(4);
				}
			}

			// Token: 0x17000393 RID: 915
			// (get) Token: 0x06000806 RID: 2054 RVA: 0x0001632C File Offset: 0x0001452C
			public TextMeshProUGUI txtTitle
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(5);
				}
			}

			// Token: 0x17000394 RID: 916
			// (get) Token: 0x06000807 RID: 2055 RVA: 0x0001633A File Offset: 0x0001453A
			public TextMeshProUGUI txtEmpty
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(6);
				}
			}

			// Token: 0x04000493 RID: 1171
			private ComponentLinker _linker;
		}
	}
}
