using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000ABA RID: 2746
	public class RarityFilterView : MonoBehaviour
	{
		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x060067B9 RID: 26553 RVA: 0x000D55FE File Offset: 0x000D37FE
		// (set) Token: 0x060067BA RID: 26554 RVA: 0x000D5606 File Offset: 0x000D3806
		public string rarity { get; private set; }

		// Token: 0x060067BB RID: 26555 RVA: 0x000D560F File Offset: 0x000D380F
		public int getQuantity()
		{
			if (this.state == RarityFilterView.State.Quantity)
			{
				return this.quantity;
			}
			if (this.state == RarityFilterView.State.None)
			{
				return 0;
			}
			return int.MaxValue;
		}

		// Token: 0x060067BC RID: 26556 RVA: 0x000D5630 File Offset: 0x000D3830
		public void Setup(string theRarity, int current, int max, RarityFilterView.State theState)
		{
			this.maxQuantity = max;
			this.rarity = theRarity;
			string text = I2L.SafeGet("rarity_" + this.rarity.ToLower(), this.rarity, null);
			this.rarityTxt.SafeText(text);
			Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite("rarity/" + this.rarity + ".png");
			this.rarityImg.SafeActive(sprite != null);
			this.rarityImg.SafeSprite(sprite);
			this.state = RarityFilterView.State.Quantity;
			this.quantity = current;
			this.UpdateUI();
			UnityEvent<string, int, int> onQuantityChange = this.OnQuantityChange;
			if (onQuantityChange == null)
			{
				return;
			}
			onQuantityChange.Invoke(this.rarity, 0, this.quantity);
		}

		// Token: 0x060067BD RID: 26557 RVA: 0x000D56E8 File Offset: 0x000D38E8
		public void OnClickIncrease()
		{
			if (this.quantity >= this.maxQuantity)
			{
				return;
			}
			int arg = this.quantity;
			this.quantity++;
			this.state = RarityFilterView.State.Quantity;
			this.UpdateUI();
			UnityEvent<string, int, int> onQuantityChange = this.OnQuantityChange;
			if (onQuantityChange == null)
			{
				return;
			}
			onQuantityChange.Invoke(this.rarity, arg, this.quantity);
		}

		// Token: 0x060067BE RID: 26558 RVA: 0x000D5744 File Offset: 0x000D3944
		public void OnClickDecrease()
		{
			if (this.quantity == 0)
			{
				return;
			}
			int arg = this.quantity;
			this.quantity--;
			this.state = RarityFilterView.State.Quantity;
			this.UpdateUI();
			UnityEvent<string, int, int> onQuantityChange = this.OnQuantityChange;
			if (onQuantityChange == null)
			{
				return;
			}
			onQuantityChange.Invoke(this.rarity, arg, this.quantity);
		}

		// Token: 0x060067BF RID: 26559 RVA: 0x000D5799 File Offset: 0x000D3999
		public void OnClickAll()
		{
			this.state = RarityFilterView.State.All;
			this.quantity = this.maxQuantity;
			this.UpdateUI();
			UnityEvent onStateChanged = this.OnStateChanged;
			if (onStateChanged == null)
			{
				return;
			}
			onStateChanged.Invoke();
		}

		// Token: 0x060067C0 RID: 26560 RVA: 0x000D57C4 File Offset: 0x000D39C4
		public void OnClickNone()
		{
			this.state = RarityFilterView.State.None;
			this.quantity = 0;
			this.UpdateUI();
			UnityEvent onStateChanged = this.OnStateChanged;
			if (onStateChanged == null)
			{
				return;
			}
			onStateChanged.Invoke();
		}

		// Token: 0x060067C1 RID: 26561 RVA: 0x000D57EC File Offset: 0x000D39EC
		private void UpdateUI()
		{
			this.currentQuantityTxt.SafeText(this.quantity);
			this.buttonDecrease.SafeInteractable(this.quantity > 0);
			this.buttonIncrease.SafeInteractable(this.quantity < this.maxQuantity);
			this.buttonNone.SafeInteractable(this.quantity > 0);
			this.buttonAll.SafeInteractable(this.quantity < this.maxQuantity);
			this.currentQuantityTxt.SafeAlpha((this.state == RarityFilterView.State.Quantity) ? 1f : 0.6f);
		}

		// Token: 0x040028D8 RID: 10456
		public UnityEvent<string, int, int> OnQuantityChange;

		// Token: 0x040028D9 RID: 10457
		public UnityEvent OnStateChanged;

		// Token: 0x040028DA RID: 10458
		[SerializeField]
		private Image rarityImg;

		// Token: 0x040028DB RID: 10459
		[SerializeField]
		private TextMeshProUGUI rarityTxt;

		// Token: 0x040028DC RID: 10460
		[SerializeField]
		private TextMeshProUGUI currentQuantityTxt;

		// Token: 0x040028DD RID: 10461
		[SerializeField]
		private Button buttonDecrease;

		// Token: 0x040028DE RID: 10462
		[SerializeField]
		private Button buttonIncrease;

		// Token: 0x040028DF RID: 10463
		[SerializeField]
		private Button buttonAll;

		// Token: 0x040028E0 RID: 10464
		[SerializeField]
		private Button buttonNone;

		// Token: 0x040028E2 RID: 10466
		private RarityFilterView.State state;

		// Token: 0x040028E3 RID: 10467
		private int quantity;

		// Token: 0x040028E4 RID: 10468
		private int maxQuantity;

		// Token: 0x02000ABB RID: 2747
		public enum State
		{
			// Token: 0x040028E6 RID: 10470
			Quantity,
			// Token: 0x040028E7 RID: 10471
			All,
			// Token: 0x040028E8 RID: 10472
			None
		}
	}
}
