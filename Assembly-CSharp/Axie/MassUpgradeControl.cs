using System;
using System.Collections.Generic;
using Axie.Crafting;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000CBA RID: 3258
	public class MassUpgradeControl : MonoBehaviour
	{
		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x06007237 RID: 29239 RVA: 0x000FA9DF File Offset: 0x000F8BDF
		public UnityEvent UpgradeAllEvent { get; } = new UnityEvent();

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x06007238 RID: 29240 RVA: 0x000FA9E7 File Offset: 0x000F8BE7
		public UnityEvent DeselectAllEvent { get; } = new UnityEvent();

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x06007239 RID: 29241 RVA: 0x000FA9EF File Offset: 0x000F8BEF
		public UnityEvent SelectSuitableEvent { get; } = new UnityEvent();

		// Token: 0x0600723A RID: 29242 RVA: 0x000FA9F8 File Offset: 0x000F8BF8
		private void Awake()
		{
			this.View.BtnUpgradeAll.SetClickListener(delegate
			{
				this.UpgradeAllEvent.Invoke();
			});
			this.View.BtnDeselectAll.SetClickListener(delegate
			{
				this.DeselectAllEvent.Invoke();
			});
			this.View.BtnSelectSuitable.SetClickListener(delegate
			{
				this.SelectSuitableEvent.Invoke();
			});
		}

		// Token: 0x0600723B RID: 29243 RVA: 0x000FAA59 File Offset: 0x000F8C59
		public void Select(RuneInfo runeInfo)
		{
			if (!this.SelectedRunes.Contains(runeInfo))
			{
				this.SelectedRunes.Add(runeInfo);
				this.Calculate();
			}
		}

		// Token: 0x0600723C RID: 29244 RVA: 0x000FAA7B File Offset: 0x000F8C7B
		public void Deselect(RuneInfo runeInfo)
		{
			if (this.SelectedRunes.Contains(runeInfo))
			{
				this.SelectedRunes.Remove(runeInfo);
				this.Calculate();
			}
		}

		// Token: 0x0600723D RID: 29245 RVA: 0x000FAAA0 File Offset: 0x000F8CA0
		private void Calculate()
		{
			this.View.TxtSelected.SafeText(string.Format("{0} runes is selected", this.SelectedRunes.Count));
			List<UserItem> list = new List<UserItem>();
			foreach (RuneInfo info in this.SelectedRunes)
			{
				List<UserItem> upgradeRequiredMaterials = info.GetUpgradeInfo().GetUpgradeRequiredMaterials();
				list.AddRange(upgradeRequiredMaterials);
			}
			Utils.ShowCachedViews<UserItem, GainedItemView>(this.View.RequiredItem, list, this._requiredItemViews, delegate(GainedItemView view, UserItem item)
			{
				UserItem userItem = GameServerAPI.UserItems.Find(item.ItemId);
				int num = (userItem != null) ? userItem.quantity : 0;
				int quantity = num - item.quantity;
				view.Setup(item.Item(), num, quantity);
			});
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600723E RID: 29246 RVA: 0x000FAB64 File Offset: 0x000F8D64
		public MassUpgradeControl.LinkerView View
		{
			get
			{
				if (this._view == null)
				{
					this._view = new MassUpgradeControl.LinkerView(this._linker);
				}
				return this._view;
			}
		}

		// Token: 0x04002FC9 RID: 12233
		[SerializeField]
		private ComponentLinker _linker;

		// Token: 0x04002FCD RID: 12237
		public List<RuneInfo> SelectedRunes = new List<RuneInfo>();

		// Token: 0x04002FCE RID: 12238
		private List<GainedItemView> _requiredItemViews = new List<GainedItemView>();

		// Token: 0x04002FCF RID: 12239
		private MassUpgradeControl.LinkerView _view;

		// Token: 0x02000CBB RID: 3259
		[Serializable]
		public class LinkerView
		{
			// Token: 0x06007243 RID: 29251 RVA: 0x000FABEB File Offset: 0x000F8DEB
			public LinkerView(ComponentLinker linker)
			{
				this._linker = linker;
			}

			// Token: 0x17001350 RID: 4944
			// (get) Token: 0x06007244 RID: 29252 RVA: 0x000FABFA File Offset: 0x000F8DFA
			public Button BtnSelectSuitable
			{
				get
				{
					return this._linker.UnsafeGet<Button>(0);
				}
			}

			// Token: 0x17001351 RID: 4945
			// (get) Token: 0x06007245 RID: 29253 RVA: 0x000FAC08 File Offset: 0x000F8E08
			public Button BtnDeselectAll
			{
				get
				{
					return this._linker.UnsafeGet<Button>(1);
				}
			}

			// Token: 0x17001352 RID: 4946
			// (get) Token: 0x06007246 RID: 29254 RVA: 0x000FAC16 File Offset: 0x000F8E16
			public Button BtnUpgradeAll
			{
				get
				{
					return this._linker.UnsafeGet<Button>(2);
				}
			}

			// Token: 0x17001353 RID: 4947
			// (get) Token: 0x06007247 RID: 29255 RVA: 0x000FAC24 File Offset: 0x000F8E24
			public TextMeshProUGUI TxtSelected
			{
				get
				{
					return this._linker.UnsafeGet<TextMeshProUGUI>(3);
				}
			}

			// Token: 0x17001354 RID: 4948
			// (get) Token: 0x06007248 RID: 29256 RVA: 0x000FAC32 File Offset: 0x000F8E32
			public GainedItemView RequiredItem
			{
				get
				{
					return this._linker.UnsafeGet<GainedItemView>(4);
				}
			}

			// Token: 0x04002FD0 RID: 12240
			private ComponentLinker _linker;
		}
	}
}
