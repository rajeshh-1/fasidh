using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Axie.Shopping;
using AxieCore.Singleton;
using Core;
using Core.UIScrollView;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C72 RID: 3186
	public class RuneUpgradeView : BaseUIView
	{
		// Token: 0x0600707A RID: 28794 RVA: 0x000F2C44 File Offset: 0x000F0E44
		private void Awake()
		{
			this.View.BtnClose.AddClickListener(new UnityAction(base.HideAndDestroy));
			this.View.BtnGuide.AddClickListener(new UnityAction(this.OnGuideClicked));
			this.View.BtnUpgrade.AddClickListener(new UnityAction(this.OnUpgradeClicked));
			this.View.BtnGuide.SafeActive(false);
		}

		// Token: 0x0600707B RID: 28795 RVA: 0x000F2CB8 File Offset: 0x000F0EB8
		protected override void OnBeforeShow(object initData)
		{
			base.OnBeforeShow(initData);
			this._viewData = (RuneUpgradeView.ViewData)initData;
			UpgradeRuneInfos upgradeRuneInfos = Locators.DataSystem.Get<UpgradeRuneInfos>(null);
			this._upgradeInfo = upgradeRuneInfos.Get(this._viewData.runeInfo.upgradeRefId);
			this._fromQuantities.Clear();
			this.CalculateRuneFrom();
			this.UpdateRuneViewFrom();
			this.UpdateRuneViewTo();
			this.UpdateNotice();
			this.UpdateButtonState();
		}

		// Token: 0x0600707C RID: 28796 RVA: 0x000F2D2C File Offset: 0x000F0F2C
		private void CalculateRuneFrom()
		{
			RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
			string upgradeRefId = this._viewData.runeInfo.upgradeRefId;
			List<RuneInfo> source;
			runeInfos.TryGetRunesWithUpgradeRef(upgradeRefId, out source);
			this._fromRuneInfos = (from info in source
			where !info.IsBlockingScholar()
			select info).OrderBy(delegate(RuneInfo info)
			{
				int num3 = 0;
				bool isNft = info.Item().isNft;
				bool flag = !info.disenchantable;
				bool flag2 = !isNft && !flag;
				return num3 + (flag ? 1 : 0) + (flag2 ? 10 : 0) + (isNft ? 100 : 0);
			}).ToList<RuneInfo>();
			int num = this._upgradeInfo.copyRequired;
			UserItemsData userItems = GameServerAPI.UserItems;
			this._fromRuneInfos.ForEach(delegate(RuneInfo info)
			{
				this._runeQuantities[info.Id] = 0;
			});
			foreach (RuneInfo runeInfo in this._fromRuneInfos)
			{
				int quantity = userItems.GetQuantity(runeInfo.itemId);
				int num2 = this._runeQuantities[runeInfo.Id] = Mathf.Min(quantity, num);
				if (num2 > 0)
				{
					num -= num2;
					if (num == 0)
					{
						break;
					}
				}
			}
			RuneInfo runeInfo2 = this._fromRuneInfos.First<RuneInfo>();
			RuneInfo runeInfo3 = runeInfos.Get(this._upgradeInfo.upgradeToId);
			this.View.TxtItemName.SafeText(this._viewData.runeInfo.Item().LName());
			this.View.TxtRarityFrom.SafeText(runeInfo2.GetRarityText());
			this.View.TxtRarityTo.SafeText(runeInfo3.GetRarityText());
		}

		// Token: 0x0600707D RID: 28797 RVA: 0x000F2ED4 File Offset: 0x000F10D4
		private void CalculateToQuantity()
		{
			int maxUpgradedRune = HttpConstants.Current.common.maxUpgradedRune;
			int num = this._runeQuantities.Values.Sum();
			int copyRequired = this._upgradeInfo.copyRequired;
			int a = num / copyRequired;
			this._toQuantity = Mathf.Min(a, maxUpgradedRune);
			this._reachedLimit = num - maxUpgradedRune * copyRequired;
		}

		// Token: 0x0600707E RID: 28798 RVA: 0x000F2F2C File Offset: 0x000F112C
		private void UpdateRuneViewFrom()
		{
			this.View.ScrollViewFrom.FuncItemType = ((int _) => "cell");
			this.View.ScrollViewFrom.ActionItemCreate = new Action<ScrollViewItem>(this.OnRuneFromItemCreated);
			this.View.ScrollViewFrom.ActionItemDisplay = new Action<ScrollViewItem>(this.OnRuneFromItemDisplayed);
			this.View.ScrollViewFrom.DataSource = this._fromRuneInfos;
			this.View.ScrollViewFrom.Rebuild(RebuildType.All);
		}

		// Token: 0x0600707F RID: 28799 RVA: 0x000F2FC8 File Offset: 0x000F11C8
		private void UpdateRuneViewTo()
		{
			DataDict<RuneInfo> dataDict = Locators.DataSystem.Get<RuneInfos>(null);
			UpgradeRuneInfo upgradeInfo = this._viewData.runeInfo.GetUpgradeInfo();
			RuneInfo runeInfo = dataDict.Get(upgradeInfo.upgradeToId);
			this.View.RuneViewTo.Setup(runeInfo);
			this.View.ImgRuneBorderTo.material = runeInfo.GetUpgradeMaterial("border");
			this.View.ImgBG.material = runeInfo.GetUpgradeMaterial("bg");
			this.View.ImgRuneBGTo.material = runeInfo.GetUpgradeMaterial("cell");
			this.View.ImgBG.SafeActive(HttpConstants.Current.common.enableUglyBGOverlayInRuneUpgrade);
		}

		// Token: 0x06007080 RID: 28800 RVA: 0x000F3080 File Offset: 0x000F1280
		private void UpdateNotice()
		{
			this.View.TfNotice.gameObject.SetActive(false);
			if (DateTime.UtcNow < this._upgradeInfo.unlockAt)
			{
				this.View.TfNotice.gameObject.SetActive(true);
				this.View.TxtNotice.text = I2L.SafeGet("upgrade_rune_unlock_at", null, null).Replace("{time}", this._upgradeInfo.unlockAt.ToString());
				return;
			}
			RuneInfo runeInfo = this._fromRuneInfos.FirstOrDefault((RuneInfo info) => info.Item().isNft);
			int num;
			if (runeInfo != null && this._runeQuantities.TryGetValue(runeInfo.Id, out num) && num > 0)
			{
				this.View.TfNotice.gameObject.SetActive(true);
				this.View.TxtNotice.text = I2L.SafeGet("upgrade_rune_notice", null, null).Replace("{num}", num.ToString());
				return;
			}
		}

		// Token: 0x06007081 RID: 28801 RVA: 0x000F3194 File Offset: 0x000F1394
		private void UpdateButtonState()
		{
			int num = this._inputList.Sum((List<UserItem> e) => e.Sum((UserItem e1) => e1.quantity));
			bool flag = this._requiredMaterials.All((UserItem e) => GameServerAPI.UserItems.GetQuantity(e.ItemId) >= e.quantity);
			bool flag2 = DateTime.UtcNow >= this._upgradeInfo.unlockAt;
			int copyRequired = this._upgradeInfo.copyRequired;
			this.View.TxtFrom.text = I2L.SafeGet("upgrade_rune_from_desc", null, null).Replace("{number1}", string.Format("{0}", copyRequired)).Replace("{number2}", string.Format("{0}", num)).Replace("{number3}", string.Format("{0}", this._toQuantity));
			this.View.BtnUpgrade.interactable = (this._toQuantity > 0 && flag && flag2);
			this.View.ImgDisableOverlay.SafeActive(this._toQuantity == 0);
			this.View.TxtToQuantity.SafeText(string.Format("{0}", this._toQuantity));
			List<string> itemIds = (from e in this._requiredMaterials
			select e.ItemId).ToList<string>();
			Utils.ShowCachedViews<UserItem, PriceItemView>(this.View.PriceItem, this._requiredMaterials, this._priceItemViews, delegate(PriceItemView view, UserItem item)
			{
				int quantity = GameServerAPI.UserItems.GetQuantity(item.ItemId);
				string quantityText = Utils.FormatQuantity(item.quantity, quantity >= item.quantity);
				view.SetUserItem(item.ItemId, item.quantity, false);
				view.SetQuantityText(quantityText);
			});
			this.View.PriceItem.transform.parent.SafeActive(this._requiredMaterials.Count > 0);
			this.RebuildLayout_ForChildren(this.View.BtnUpgrade.transform.ToRectTransform(), null);
			this.UpdateBankroll(itemIds);
		}

		// Token: 0x06007082 RID: 28802 RVA: 0x000F339C File Offset: 0x000F159C
		private void OnRuneFromItemCreated(ScrollViewItem itemView)
		{
			SimpleRuneView runeView = itemView.GetComponent<SimpleRuneView>();
			RuneUpgradeView.RuneViewControl control = RuneUpgradeView.RuneViewControl.Parse(runeView.Linker);
			control.NumberUpDown.ValueChangedEvent.AddListener(delegate
			{
				this.From_ValueChanged(runeView.RuneInfo, control);
			});
			control.BtnUnequip.SetClickListener(delegate
			{
				this.OnClick_Unequip(runeView);
			});
			this._fromQuantities.Add(control.NumberUpDown);
		}

		// Token: 0x06007083 RID: 28803 RVA: 0x000F342C File Offset: 0x000F162C
		private void From_ValueChanged(RuneInfo runeInfo, RuneUpgradeView.RuneViewControl control)
		{
			QuantityUpDown numberUpDown = control.NumberUpDown;
			Component imgDisableOverlay = control.ImgDisableOverlay;
			numberUpDown.Text.SafeText(string.Format("{0}", numberUpDown.Value));
			imgDisableOverlay.SafeActive(numberUpDown.Value == 0);
			this._runeQuantities[runeInfo.Id] = numberUpDown.Value;
			this.CalculateInputItems(-1);
			this.UpdateButtonState();
			this.UpdateNotice();
			if (this._reachedLimit > 0)
			{
				numberUpDown.Decrease();
			}
			if (this._reachedLimit >= 0)
			{
				using (List<QuantityUpDown>.Enumerator enumerator = this._fromQuantities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						QuantityUpDown quantityUpDown = enumerator.Current;
						quantityUpDown.ButtonIncrease.SafeInteractable(false);
						quantityUpDown.ButtonMax.SafeInteractable(false);
					}
					return;
				}
			}
			foreach (QuantityUpDown quantityUpDown2 in this._fromQuantities)
			{
				quantityUpDown2.Refresh();
			}
		}

		// Token: 0x06007084 RID: 28804 RVA: 0x000F354C File Offset: 0x000F174C
		private void OnClick_Unequip(SimpleRuneView runeView)
		{
			UnitySingleton<UIManager>.instance.Show("NewUI/AxieUnequipRunePopup", LayerType.Popup, ViewTransitionType.Active, null, new AxieUnequipRunePopup.ViewData
			{
				runeInfo = runeView.RuneInfo
			}, LayerQueueType.Normal, "", 0.8f, false, delegate(IBaseUIView _)
			{
				this.View.ScrollViewFrom.Rebuild(RebuildType.All);
			});
		}

		// Token: 0x06007085 RID: 28805 RVA: 0x000F3594 File Offset: 0x000F1794
		private void OnRuneFromItemDisplayed(ScrollViewItem itemView)
		{
			RuneInfo runeInfo = this._fromRuneInfos[itemView.Index];
			SimpleRuneView component = itemView.GetComponent<SimpleRuneView>();
			component.Setup(runeInfo);
			ValueTuple<int, int, int> quantities = runeInfo.GetQuantities();
			int item = quantities.Item1;
			int item2 = quantities.Item2;
			RuneUpgradeView.RuneViewControl runeViewControl = RuneUpgradeView.RuneViewControl.Parse(component.Linker);
			runeViewControl.NumberUpDown.Min = 0;
			runeViewControl.NumberUpDown.Max = item2;
			runeViewControl.NumberUpDown.Value = 0;
			string text = I2L.SafeGet("avail_number_short_color", null, null).Replace("{number}", string.Format("{0}/{1}", item2, item));
			runeViewControl.TxtAvail.SafeText(text);
			runeViewControl.BtnUnequip.SafeActive(item2 < item);
		}

		// Token: 0x06007086 RID: 28806 RVA: 0x000F3648 File Offset: 0x000F1848
		private void UpdateBankroll(List<string> itemIds)
		{
			this.View.PoolBankroll.Clear();
			foreach (string itemId in itemIds)
			{
				new BankrollView(this.View.PoolBankroll.Get<ComponentLinker>(), itemId);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.View.PoolBankroll.Root as RectTransform);
		}

		// Token: 0x06007087 RID: 28807 RVA: 0x000F36D0 File Offset: 0x000F18D0
		private void CalculateInputItems(int limitResult = -1)
		{
			RuneInfos runeInfos = Locators.DataSystem.Get<RuneInfos>(null);
			UpgradeRuneInfos upgradeRuneInfos = Locators.DataSystem.Get<UpgradeRuneInfos>(null);
			List<ValueTuple<string, string>> list = new List<ValueTuple<string, string>>();
			List<List<ValueTuple<string, string>>> list2 = new List<List<ValueTuple<string, string>>>();
			this._inputList.Clear();
			using (Dictionary<string, int>.Enumerator enumerator = this._runeQuantities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, int> keyValuePair = enumerator.Current;
					string upgradeRefId = runeInfos.Get(keyValuePair.Key).upgradeRefId;
					for (int i = 0; i < keyValuePair.Value; i++)
					{
						list.Add(new ValueTuple<string, string>
						{
							Item1 = upgradeRefId,
							Item2 = keyValuePair.Key
						});
					}
				}
				goto IL_138;
			}
			IL_B4:
			string item = list[0].Item1;
			int copyRequired = upgradeRuneInfos.Get(item).copyRequired;
			int num = 0;
			int num2 = 0;
			while (num2 < copyRequired && num2 < list.Count && list[num2].Item1 == item)
			{
				num++;
				num2++;
			}
			if (num == copyRequired)
			{
				List<ValueTuple<string, string>> range = list.GetRange(0, copyRequired);
				list2.Add(range);
				list.RemoveRange(0, copyRequired);
			}
			else
			{
				list.RemoveRange(0, num);
			}
			IL_138:
			if (list.Count <= 0)
			{
				using (List<List<ValueTuple<string, string>>>.Enumerator enumerator2 = list2.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						List<UserItem> item2 = (from e in enumerator2.Current
						group e by e.Item2).ToDictionary(([TupleElementNames(new string[]
						{
							"upgradeRefId",
							"itemId"
						})] IGrouping<string, ValueTuple<string, string>> e) => e.Key, ([TupleElementNames(new string[]
						{
							"upgradeRefId",
							"itemId"
						})] IGrouping<string, ValueTuple<string, string>> e) => e.Count<ValueTuple<string, string>>()).ToList<KeyValuePair<string, int>>().ConvertAll<UserItem>((KeyValuePair<string, int> e) => new UserItem
						{
							itemID = e.Key,
							quantity = e.Value
						});
						if (limitResult == -1 || this._inputList.Count < limitResult)
						{
							this._inputList.Add(item2);
						}
					}
				}
				this.CalculateToQuantity();
				this.CalculatePrices();
				return;
			}
			goto IL_B4;
		}

		// Token: 0x06007088 RID: 28808 RVA: 0x000F392C File Offset: 0x000F1B2C
		private void CalculatePrices()
		{
			this._requiredMaterials.Clear();
			foreach (UserItem userItem in this._upgradeInfo.GetUpgradeRequiredMaterials())
			{
				this._requiredMaterials.Add(new UserItem
				{
					itemID = userItem.ItemId,
					quantity = userItem.quantity * this._toQuantity
				});
			}
		}

		// Token: 0x06007089 RID: 28809 RVA: 0x000F39B8 File Offset: 0x000F1BB8
		private void OnUpgradeClicked()
		{
			RuneUpgradeView.<OnUpgradeClicked>d__26 <OnUpgradeClicked>d__;
			<OnUpgradeClicked>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnUpgradeClicked>d__.<>4__this = this;
			<OnUpgradeClicked>d__.<>1__state = -1;
			<OnUpgradeClicked>d__.<>t__builder.Start<RuneUpgradeView.<OnUpgradeClicked>d__26>(ref <OnUpgradeClicked>d__);
		}

		// Token: 0x0600708A RID: 28810 RVA: 0x000F39F0 File Offset: 0x000F1BF0
		private Task ShowRewardVFX(List<UserItem> items)
		{
			RuneUpgradeView.<ShowRewardVFX>d__27 <ShowRewardVFX>d__;
			<ShowRewardVFX>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ShowRewardVFX>d__.items = items;
			<ShowRewardVFX>d__.<>1__state = -1;
			<ShowRewardVFX>d__.<>t__builder.Start<RuneUpgradeView.<ShowRewardVFX>d__27>(ref <ShowRewardVFX>d__);
			return <ShowRewardVFX>d__.<>t__builder.Task;
		}

		// Token: 0x0600708B RID: 28811 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnGuideClicked()
		{
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x0600708C RID: 28812 RVA: 0x000F3A33 File Offset: 0x000F1C33
		public RuneUpgradeView.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new RuneUpgradeView.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04002E7A RID: 11898
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002E7B RID: 11899
		private RuneUpgradeView.ViewData _viewData;

		// Token: 0x04002E7C RID: 11900
		private List<RuneInfo> _fromRuneInfos;

		// Token: 0x04002E7D RID: 11901
		private Dictionary<string, int> _runeQuantities = new Dictionary<string, int>();

		// Token: 0x04002E7E RID: 11902
		private UpgradeRuneInfo _upgradeInfo;

		// Token: 0x04002E7F RID: 11903
		private List<PriceItemView> _priceItemViews = new List<PriceItemView>();

		// Token: 0x04002E80 RID: 11904
		private List<List<UserItem>> _inputList = new List<List<UserItem>>();

		// Token: 0x04002E81 RID: 11905
		private List<UserItem> _requiredMaterials = new List<UserItem>();

		// Token: 0x04002E82 RID: 11906
		private int _reachedLimit;

		// Token: 0x04002E83 RID: 11907
		private int _toQuantity;

		// Token: 0x04002E84 RID: 11908
		private List<QuantityUpDown> _fromQuantities = new List<QuantityUpDown>();

		// Token: 0x04002E85 RID: 11909
		private RuneUpgradeView.LinkerView _view;

		// Token: 0x02000C73 RID: 3187
		public class ViewData
		{
			// Token: 0x04002E86 RID: 11910
			public RuneInfo runeInfo;
		}

		// Token: 0x02000C74 RID: 3188
		public class RuneViewControl
		{
			// Token: 0x06007092 RID: 28818 RVA: 0x000F3ABA File Offset: 0x000F1CBA
			public static RuneUpgradeView.RuneViewControl Parse(ComponentLinker linker)
			{
				return new RuneUpgradeView.RuneViewControl
				{
					_linker = linker
				};
			}

			// Token: 0x1700132A RID: 4906
			// (get) Token: 0x06007093 RID: 28819 RVA: 0x000F3AC8 File Offset: 0x000F1CC8
			public QuantityUpDown NumberUpDown
			{
				get
				{
					return this._linker.Get<QuantityUpDown>("NumberUpDown");
				}
			}

			// Token: 0x1700132B RID: 4907
			// (get) Token: 0x06007094 RID: 28820 RVA: 0x000F3ADA File Offset: 0x000F1CDA
			public TMP_Text TxtAvail
			{
				get
				{
					return this._linker.Get<TMP_Text>("TxtAvail");
				}
			}

			// Token: 0x1700132C RID: 4908
			// (get) Token: 0x06007095 RID: 28821 RVA: 0x000F3AEC File Offset: 0x000F1CEC
			public Button BtnUnequip
			{
				get
				{
					return this._linker.Get<Button>("BtnUnequip");
				}
			}

			// Token: 0x1700132D RID: 4909
			// (get) Token: 0x06007096 RID: 28822 RVA: 0x000F3AFE File Offset: 0x000F1CFE
			public Image ImgDisableOverlay
			{
				get
				{
					return this._linker.Get<Image>("ImgDisableOverlay");
				}
			}

			// Token: 0x04002E87 RID: 11911
			private ComponentLinker _linker;
		}

		// Token: 0x02000C75 RID: 3189
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06007098 RID: 28824 RVA: 0x000F3B10 File Offset: 0x000F1D10
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x1700132E RID: 4910
			// (get) Token: 0x06007099 RID: 28825 RVA: 0x000F3B1F File Offset: 0x000F1D1F
			public Button BtnUpgrade
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x1700132F RID: 4911
			// (get) Token: 0x0600709A RID: 28826 RVA: 0x000F3B2D File Offset: 0x000F1D2D
			public Button BtnGuide
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x17001330 RID: 4912
			// (get) Token: 0x0600709B RID: 28827 RVA: 0x000F3B3B File Offset: 0x000F1D3B
			public Button BtnClose
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x17001331 RID: 4913
			// (get) Token: 0x0600709C RID: 28828 RVA: 0x000F3B49 File Offset: 0x000F1D49
			public MonoBehaviourPool PoolBankroll
			{
				get
				{
					return this._linker.UnsafeGet<MonoBehaviourPool>(3);
				}
			}

			// Token: 0x17001332 RID: 4914
			// (get) Token: 0x0600709D RID: 28829 RVA: 0x000F3B57 File Offset: 0x000F1D57
			public TextMeshProUGUI TxtFrom
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(4);
				}
			}

			// Token: 0x17001333 RID: 4915
			// (get) Token: 0x0600709E RID: 28830 RVA: 0x000F3B65 File Offset: 0x000F1D65
			public TextMeshProUGUI TxtUpgrade
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(5);
				}
			}

			// Token: 0x17001334 RID: 4916
			// (get) Token: 0x0600709F RID: 28831 RVA: 0x000F3B73 File Offset: 0x000F1D73
			public RectTransform TfNotice
			{
				get
				{
					return this._linker.UnsafeGet<RectTransform>(6);
				}
			}

			// Token: 0x17001335 RID: 4917
			// (get) Token: 0x060070A0 RID: 28832 RVA: 0x000F3B81 File Offset: 0x000F1D81
			public TextMeshProUGUI TxtNotice
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(7);
				}
			}

			// Token: 0x17001336 RID: 4918
			// (get) Token: 0x060070A1 RID: 28833 RVA: 0x000F3B8F File Offset: 0x000F1D8F
			public ScrollView ScrollViewFrom
			{
				get
				{
					return this._linker.UnsafeGet<ScrollView>(8);
				}
			}

			// Token: 0x17001337 RID: 4919
			// (get) Token: 0x060070A2 RID: 28834 RVA: 0x000F3B9D File Offset: 0x000F1D9D
			public SimpleRuneView RuneViewTo
			{
				get
				{
					return this._linker.UnsafeGet<SimpleRuneView>(9);
				}
			}

			// Token: 0x17001338 RID: 4920
			// (get) Token: 0x060070A3 RID: 28835 RVA: 0x000F3BAC File Offset: 0x000F1DAC
			public Image ImgRuneBorderTo
			{
				get
				{
					return this._linker.UnsafeGet<Image>(10);
				}
			}

			// Token: 0x17001339 RID: 4921
			// (get) Token: 0x060070A4 RID: 28836 RVA: 0x000F3BBB File Offset: 0x000F1DBB
			public Image ImgRuneBGTo
			{
				get
				{
					return this._linker.UnsafeGet<Image>(11);
				}
			}

			// Token: 0x1700133A RID: 4922
			// (get) Token: 0x060070A5 RID: 28837 RVA: 0x000F3BCA File Offset: 0x000F1DCA
			public Image ImgBG
			{
				get
				{
					return this._linker.UnsafeGet<Image>(12);
				}
			}

			// Token: 0x1700133B RID: 4923
			// (get) Token: 0x060070A6 RID: 28838 RVA: 0x000F3BD9 File Offset: 0x000F1DD9
			public TextMeshProUGUI TxtToQuantity
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(13);
				}
			}

			// Token: 0x1700133C RID: 4924
			// (get) Token: 0x060070A7 RID: 28839 RVA: 0x000F3BE8 File Offset: 0x000F1DE8
			public TextMeshProUGUI TxtItemName
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(14);
				}
			}

			// Token: 0x1700133D RID: 4925
			// (get) Token: 0x060070A8 RID: 28840 RVA: 0x000F3BF7 File Offset: 0x000F1DF7
			public TextMeshProUGUI TxtRarityFrom
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(15);
				}
			}

			// Token: 0x1700133E RID: 4926
			// (get) Token: 0x060070A9 RID: 28841 RVA: 0x000F3C06 File Offset: 0x000F1E06
			public TextMeshProUGUI TxtRarityTo
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(16);
				}
			}

			// Token: 0x1700133F RID: 4927
			// (get) Token: 0x060070AA RID: 28842 RVA: 0x000F3C15 File Offset: 0x000F1E15
			public PriceItemView PriceItem
			{
				get
				{
					return this._linker.UnsafeGet<PriceItemView>(17);
				}
			}

			// Token: 0x17001340 RID: 4928
			// (get) Token: 0x060070AB RID: 28843 RVA: 0x000F3C24 File Offset: 0x000F1E24
			public Image ImgDisableOverlay
			{
				get
				{
					return this._linker.UnsafeGet<Image>(18);
				}
			}

			// Token: 0x04002E88 RID: 11912
			private ComponentLinker _linker;
		}
	}
}
