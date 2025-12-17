using System;
using System.Collections.Generic;
using System.Linq;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200006C RID: 108
public class OpenSelectItemView : MonoBehaviour
{
	// Token: 0x06000239 RID: 569 RVA: 0x000092D7 File Offset: 0x000074D7
	private void Awake()
	{
		this.quantitySelector.onChange.AddListener(new UnityAction<int>(this.OnChangeSelectedQuantity));
	}

	// Token: 0x0600023A RID: 570 RVA: 0x000092F8 File Offset: 0x000074F8
	public void Setup(ItemPackInfo pack, int maxQuantity)
	{
		this.currentItemPack = pack;
		List<ItemPackEntry> list = this.currentItemPack.entries.ToList<ItemPackEntry>();
		if (list.Count > 0)
		{
			list.Sort(new Comparison<ItemPackEntry>(ItemPackInfoExt.CompareEntries));
			list.RemoveAll((ItemPackEntry item) => (item.startTime > DateTime.UtcNow || item.endTime < DateTime.UtcNow) && item.startTime != default(DateTime) && item.endTime != default(DateTime));
			Utils.ShowCachedViews<ItemPackEntry, PackItemView>(this.selectItemTemplate, list, this.listSelectItems, delegate(PackItemView view, ItemPackEntry packItem)
			{
				view.Setup(packItem.Item());
				view.SetSelected(false);
				view.SetQuantity(packItem.minQuantity);
			});
			this.listItemAmountData.Clear();
			Utils.ShowCachedViews<OpenSelectItemView.ItemAmountData, PackItemSelectedView>(this.selectedItemTemplate, this.listItemAmountData, this.listSelectedItems, delegate(PackItemSelectedView view, OpenSelectItemView.ItemAmountData itemData)
			{
				view.Setup(itemData.item);
				view.SetSelectedQuantity(itemData.amount);
			});
		}
		this.currentMaxQuantity = maxQuantity;
		if (this.currentSelectItem != null)
		{
			this.currentSelectItem.SetActive(false);
		}
		this.currentSelectItem = null;
		this.quantitySelector.SafeActive(false);
		this.UpdateQuantity();
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00009410 File Offset: 0x00007610
	private void OnChangeSelectedQuantity(int value)
	{
		if (this.currentSelectItem == null)
		{
			return;
		}
		OpenSelectItemView.ItemAmountData itemData = this.listItemAmountData.FirstOrDefault((OpenSelectItemView.ItemAmountData x) => x.item.id == this.currentSelectItem.item.id);
		if (itemData == null)
		{
			if (value == 0)
			{
				return;
			}
			itemData = new OpenSelectItemView.ItemAmountData(this.currentSelectItem.item, value);
			this.listItemAmountData.Add(itemData);
			Utils.ShowCachedViews<OpenSelectItemView.ItemAmountData, PackItemSelectedView>(this.selectedItemTemplate, this.listItemAmountData, this.listSelectedItems, delegate(PackItemSelectedView view, OpenSelectItemView.ItemAmountData data)
			{
				view.Setup(data.item);
				view.SetSelectedQuantity(data.amount);
				view.SetQuantity(this.currentItemPack.entries.Find((ItemPackEntry entry) => entry.itemId == data.item.id).minQuantity);
				view.OnRemoveItem = new Action<string>(this.OnClickRemoveSelectedItem);
			});
		}
		else
		{
			if (value == 0)
			{
				this.OnClickRemoveSelectedItem(this.currentSelectItem.item.id);
				return;
			}
			itemData.amount = value;
			this.listSelectedItems.Find((PackItemSelectedView view) => view.item.id == itemData.item.id).SetSelectedQuantity(itemData.amount);
		}
		this.currentSelectItem.SetSelected(true);
		this.UpdateQuantity();
	}

	// Token: 0x0600023C RID: 572 RVA: 0x00009510 File Offset: 0x00007710
	public void OnClickSelectItem(ItemView itemView)
	{
		if (this.currentSelectItem != null)
		{
			this.OnClickUnSelectedItem();
		}
		this.currentSelectItem = (PackItemView)itemView;
		this.quantitySelector.SafeActive(true);
		OpenSelectItemView.ItemAmountData itemAmountData = this.listItemAmountData.FirstOrDefault((OpenSelectItemView.ItemAmountData x) => x.item.id == this.currentSelectItem.item.id);
		int num = (itemAmountData != null) ? itemAmountData.amount : 0;
		int num2 = this.currentMaxQuantity - this.currentQuantity + num;
		this.quantitySelector.Setup(num, 0, num2, num2, false);
		this.currentSelectItem.SetActive(true);
		this.descriptionItemTxt.text = string.Concat(new string[]
		{
			"<color=#ffff00>",
			itemView.item.LName(),
			"</color>:\n<color=#FFFFFF>",
			itemView.item.LDesc(),
			"</color>"
		});
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000095E3 File Offset: 0x000077E3
	public void OnClickUnSelectedItem()
	{
		this.currentSelectItem.SetActive(false);
		this.currentSelectItem = null;
		this.quantitySelector.SafeActive(false);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x00009604 File Offset: 0x00007804
	private void OnClickRemoveSelectedItem(string itemId)
	{
		OpenSelectItemView.ItemAmountData itemAmountData = this.listItemAmountData.FirstOrDefault((OpenSelectItemView.ItemAmountData x) => x.item.id == itemId);
		if (itemAmountData == null)
		{
			return;
		}
		this.listItemAmountData.Remove(itemAmountData);
		this.UpdateQuantity();
		Utils.ShowCachedViews<OpenSelectItemView.ItemAmountData, PackItemSelectedView>(this.selectedItemTemplate, this.listItemAmountData, this.listSelectedItems, delegate(PackItemSelectedView view, OpenSelectItemView.ItemAmountData data)
		{
			view.Setup(data.item);
			view.SetQuantity(this.currentItemPack.entries.Find((ItemPackEntry entry) => entry.itemId == data.item.id).minQuantity);
			view.SetSelectedQuantity(data.amount);
		});
		PackItemView packItemView = this.listSelectItems.FirstOrDefault((PackItemView x) => x.item.id == itemId);
		if (packItemView == null)
		{
			return;
		}
		packItemView.SetSelected(false);
		if (this.currentSelectItem != null)
		{
			if (this.currentSelectItem.item.id == itemId)
			{
				this.quantitySelector.SetCurrentQuantity(0);
				return;
			}
			this.OnClickSelectItem(this.currentSelectItem);
		}
	}

	// Token: 0x0600023F RID: 575 RVA: 0x000096E4 File Offset: 0x000078E4
	public void OnClickOpenSelectedItems()
	{
		UnityEvent<Dictionary<string, int>> unityEvent = this.onOpenPackEvent;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke(this.listItemAmountData.ToDictionary((OpenSelectItemView.ItemAmountData x) => x.item.id, (OpenSelectItemView.ItemAmountData x) => x.amount));
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000974C File Offset: 0x0000794C
	private void UpdateQuantity()
	{
		this.currentQuantity = 0;
		foreach (OpenSelectItemView.ItemAmountData itemAmountData in this.listItemAmountData)
		{
			this.currentQuantity += itemAmountData.amount;
		}
		string text = I2L.total_pack_remain.Replace("{remain}", (this.currentMaxQuantity - this.currentQuantity).ToString()).Replace("{total}", this.currentMaxQuantity.ToString());
		this.titleTxt.SafeText(text);
	}

	// Token: 0x0400012C RID: 300
	[SerializeField]
	private PackItemView selectItemTemplate;

	// Token: 0x0400012D RID: 301
	private readonly List<PackItemView> listSelectItems = new List<PackItemView>();

	// Token: 0x0400012E RID: 302
	[SerializeField]
	private PackItemSelectedView selectedItemTemplate;

	// Token: 0x0400012F RID: 303
	private readonly List<PackItemSelectedView> listSelectedItems = new List<PackItemSelectedView>();

	// Token: 0x04000130 RID: 304
	private List<OpenSelectItemView.ItemAmountData> listItemAmountData = new List<OpenSelectItemView.ItemAmountData>();

	// Token: 0x04000131 RID: 305
	private int currentMaxQuantity;

	// Token: 0x04000132 RID: 306
	private int currentQuantity;

	// Token: 0x04000133 RID: 307
	[SerializeField]
	private TextMeshProUGUI titleTxt;

	// Token: 0x04000134 RID: 308
	[SerializeField]
	private QuantitySelector quantitySelector;

	// Token: 0x04000135 RID: 309
	[SerializeField]
	private TextMeshProUGUI descriptionItemTxt;

	// Token: 0x04000136 RID: 310
	private PackItemView currentSelectItem;

	// Token: 0x04000137 RID: 311
	private ItemPackInfo currentItemPack;

	// Token: 0x04000138 RID: 312
	public UnityEvent<Dictionary<string, int>> onOpenPackEvent;

	// Token: 0x0200006D RID: 109
	[Serializable]
	public class ItemAmountData
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00009843 File Offset: 0x00007A43
		public ItemAmountData(ItemInfo item, int amount)
		{
			this.item = item;
			this.amount = amount;
		}

		// Token: 0x04000139 RID: 313
		public ItemInfo item;

		// Token: 0x0400013A RID: 314
		public int amount;
	}
}
