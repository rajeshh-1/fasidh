using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using Core;
using Home.HomePvE;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.RoguelikePVE
{
	// Token: 0x02000106 RID: 262
	public class RoguelikeNodeDetail : BaseUIView
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x0001578C File Offset: 0x0001398C
		private void Awake()
		{
			this.View.refChimera.SafeActive(false);
			this.View.refReward.SafeActive(false);
			this.View.btnStart.onClick.AddListener(new UnityAction(this.OnClick_Start));
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000157DC File Offset: 0x000139DC
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			if (initData != null)
			{
				RoguelikeNodeDetail.ViewData viewData = (RoguelikeNodeDetail.ViewData)initData;
				this._startCallback = viewData.startCallback;
				this.FillData(viewData.node);
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00015814 File Offset: 0x00013A14
		private void FillData(ChimeraNodeInfo node)
		{
			this.View.txtTitle.SafeText(node.Id);
			ItemPackInfo itemPackInfo = Locator<DataSystem>.Instance.Get<ItemPackInfos>(null).Get(node.winRewardPack);
			List<ItemPackEntry> datas = ((itemPackInfo != null) ? itemPackInfo.GetGuaranteedEntries().ToList<ItemPackEntry>() : null) ?? new List<ItemPackEntry>();
			Utils.ShowCachedViews<ItemPackEntry, ItemView_Icon>(this.View.refReward, datas, this._rewardViews, delegate(ItemView_Icon icon, ItemPackEntry item)
			{
				icon.Setup(item.Item());
			});
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001589E File Offset: 0x00013A9E
		private void OnClick_Start()
		{
			Action startCallback = this._startCallback;
			if (startCallback != null)
			{
				startCallback();
			}
			this.Hide();
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x000158B7 File Offset: 0x00013AB7
		public RoguelikeNodeDetail.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RoguelikeNodeDetail.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x0400045F RID: 1119
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04000460 RID: 1120
		private Action _startCallback;

		// Token: 0x04000461 RID: 1121
		private List<ChimeraAvatar> _chimeraViews = new List<ChimeraAvatar>();

		// Token: 0x04000462 RID: 1122
		private List<ItemView_Icon> _rewardViews = new List<ItemView_Icon>();

		// Token: 0x04000463 RID: 1123
		private RoguelikeNodeDetail.LinkerView _view;

		// Token: 0x02000107 RID: 263
		public class ViewData
		{
			// Token: 0x04000464 RID: 1124
			public ChimeraNodeInfo node;

			// Token: 0x04000465 RID: 1125
			public Action startCallback;
		}

		// Token: 0x02000108 RID: 264
		[Serializable]
		public class LinkerView
		{
			// Token: 0x0600079F RID: 1951 RVA: 0x000158F6 File Offset: 0x00013AF6
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17000360 RID: 864
			// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00015905 File Offset: 0x00013B05
			public TextMeshProUGUI txtTitle
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(0);
				}
			}

			// Token: 0x17000361 RID: 865
			// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00015913 File Offset: 0x00013B13
			public ItemView_Icon refReward
			{
				get
				{
					return this._linker.UnsafeGet<ItemView_Icon>(1);
				}
			}

			// Token: 0x17000362 RID: 866
			// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00015921 File Offset: 0x00013B21
			public ChimeraAvatar refChimera
			{
				get
				{
					return this._linker.UnsafeGet<ChimeraAvatar>(2);
				}
			}

			// Token: 0x17000363 RID: 867
			// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0001592F File Offset: 0x00013B2F
			public Button btnStart
			{
				get
				{
					return this._linker.UnsafeGet<Button>(3);
				}
			}

			// Token: 0x04000466 RID: 1126
			private ComponentLinker _linker;
		}
	}
}
