using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Axie.Shopping;
using Core;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C69 RID: 3177
	public class RuneUpgradeConfirmPopup : BaseUIView
	{
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x0600704C RID: 28748 RVA: 0x000F25CF File Offset: 0x000F07CF
		public Button BtnCancel
		{
			get
			{
				return this._linker.UnsafeGet<Button>(0);
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x0600704D RID: 28749 RVA: 0x000F25DD File Offset: 0x000F07DD
		public Button BtnUpgrade
		{
			get
			{
				return this._linker.UnsafeGet<Button>(1);
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x0600704E RID: 28750 RVA: 0x000F25EB File Offset: 0x000F07EB
		public TextMeshProUGUI TxtDescription
		{
			get
			{
				return this._linker.UnsafeGet<TextMeshProUGUI>(2);
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x0600704F RID: 28751 RVA: 0x000F25F9 File Offset: 0x000F07F9
		public PriceItemView PriceItemView
		{
			get
			{
				return this._linker.UnsafeGet<PriceItemView>(3);
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x06007050 RID: 28752 RVA: 0x000F2607 File Offset: 0x000F0807
		public RectTransform RequiredMaterials
		{
			get
			{
				return this._linker.UnsafeGet<RectTransform>(4);
			}
		}

		// Token: 0x06007051 RID: 28753 RVA: 0x000F2615 File Offset: 0x000F0815
		private void Awake()
		{
			this.BtnCancel.AddClickListener(new UnityAction(this.OnCancelClicked));
			this.BtnUpgrade.AddClickListener(new UnityAction(this.OnUpgradeClicked));
		}

		// Token: 0x06007052 RID: 28754 RVA: 0x000F2648 File Offset: 0x000F0848
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (RuneUpgradeConfirmPopup.ViewData)initData;
			RuneInfo runeInfo = Locators.DataSystem.Get<RuneInfos>(null).Get(this._viewData.upgradeInfo.upgradeToId);
			this.TxtDescription.text = I2L.SafeGet("upgrade_rune_confirm_desc", null, null).Replace("{from_num}", this._viewData.fromQuantity.ToString()).Replace("{from_rarity}", this._viewData.fromRuneInfo.GetRarityText()).Replace("{to_num}", this._viewData.toQuantity.ToString()).Replace("{to_rarity}", runeInfo.GetRarityText());
			if (this._viewData.requiredMaterials != null && this._viewData.requiredMaterials.Count > 0)
			{
				this.RequiredMaterials.SafeActive(true);
				Utils.ShowCachedViews<UserItem, PriceItemView>(this.PriceItemView, this._viewData.requiredMaterials, this._priceItemViews, delegate(PriceItemView view, UserItem item)
				{
					view.SetUserItem(item.ItemId, item.quantity, false);
				});
				this.RebuildLayout_ForChildren(this.RequiredMaterials, null);
				return;
			}
			this.RequiredMaterials.SafeActive(false);
		}

		// Token: 0x06007053 RID: 28755 RVA: 0x000F277F File Offset: 0x000F097F
		private void OnCancelClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(false);
		}

		// Token: 0x06007054 RID: 28756 RVA: 0x000F2793 File Offset: 0x000F0993
		private void OnUpgradeClicked()
		{
			base.HideAndDestroy();
			this._viewData.Complete(true);
		}

		// Token: 0x04002E61 RID: 11873
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002E62 RID: 11874
		private RuneUpgradeConfirmPopup.ViewData _viewData;

		// Token: 0x04002E63 RID: 11875
		private List<PriceItemView> _priceItemViews = new List<PriceItemView>();

		// Token: 0x02000C6A RID: 3178
		public class ViewData
		{
			// Token: 0x06007056 RID: 28758 RVA: 0x000F27BC File Offset: 0x000F09BC
			public Task<bool> WaitForResult()
			{
				RuneUpgradeConfirmPopup.ViewData.<WaitForResult>d__7 <WaitForResult>d__;
				<WaitForResult>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
				<WaitForResult>d__.<>4__this = this;
				<WaitForResult>d__.<>1__state = -1;
				<WaitForResult>d__.<>t__builder.Start<RuneUpgradeConfirmPopup.ViewData.<WaitForResult>d__7>(ref <WaitForResult>d__);
				return <WaitForResult>d__.<>t__builder.Task;
			}

			// Token: 0x06007057 RID: 28759 RVA: 0x000F27FF File Offset: 0x000F09FF
			public void Complete(bool result)
			{
				this.isCompleted = true;
				this.isAcceptance = result;
			}

			// Token: 0x04002E64 RID: 11876
			public RuneInfo fromRuneInfo;

			// Token: 0x04002E65 RID: 11877
			public UpgradeRuneInfo upgradeInfo;

			// Token: 0x04002E66 RID: 11878
			public int fromQuantity;

			// Token: 0x04002E67 RID: 11879
			public int toQuantity;

			// Token: 0x04002E68 RID: 11880
			private bool isCompleted;

			// Token: 0x04002E69 RID: 11881
			private bool isAcceptance;

			// Token: 0x04002E6A RID: 11882
			public List<UserItem> requiredMaterials;
		}
	}
}
