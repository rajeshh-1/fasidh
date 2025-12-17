using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x02000069 RID: 105
public class OpenRandomItemView : MonoBehaviour
{
	// Token: 0x06000226 RID: 550 RVA: 0x00008EDB File Offset: 0x000070DB
	private void Awake()
	{
		this.quantitySelector.onChange.RemoveAllListeners();
		this.quantitySelector.onChange.AddListener(new UnityAction<int>(this.UpdateQuantity));
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00008F0C File Offset: 0x0000710C
	public void Setup(ItemPackInfo pack, int maxQuantity)
	{
		List<ItemPackEntry> list = pack.GetGuaranteedEntries().Distinct<ItemPackEntry>().ToList<ItemPackEntry>();
		list.RemoveAll((ItemPackEntry entry) => (entry.startTime > DateTime.UtcNow || entry.endTime < DateTime.UtcNow) && entry.startTime != default(DateTime) && entry.endTime != default(DateTime));
		bool flag = list.Count > 0;
		this.guarantineView.SafeActive(flag);
		this.guarantineItemTemplate.transform.parent.SafeActive(flag);
		if (flag)
		{
			list.Sort(new Comparison<ItemPackEntry>(ItemPackInfoExt.CompareEntries));
			Utils.ShowCachedViews<ItemPackEntry, ItemView>(this.guarantineItemTemplate, list, this.listGuarantineItems, delegate(ItemView view, ItemPackEntry entry)
			{
				view.Setup(entry.Item());
				view.SetQuantity(entry.Quantity());
			});
		}
		List<ItemPackEntry> list2 = pack.GetRandomEntries().ToList<ItemPackEntry>();
		list2.RemoveAll((ItemPackEntry item) => (item.startTime > DateTime.UtcNow || item.endTime < DateTime.UtcNow) && item.startTime != default(DateTime) && item.endTime != default(DateTime));
		bool flag2 = list2.Count > 0;
		this.randomView.SafeActive(flag2);
		this.randomItemTemplate.transform.parent.SafeActive(flag2);
		if (flag2)
		{
			list2.Sort(new Comparison<ItemPackEntry>(ItemPackInfoExt.CompareEntries));
			Utils.ShowCachedViews<ItemPackEntry, ItemView>(this.randomItemTemplate, list2, this.listRandomItems, delegate(ItemView view, ItemPackEntry item)
			{
				view.Setup(item.Item());
				view.SetQuantity(item.Quantity());
			});
		}
		this.contentNoHaveItem.SafeActive(!flag && !flag2);
		this.currentMaxQuantity = maxQuantity;
		this.quantitySelector.Setup(0, 0, this.currentMaxQuantity, this.currentMaxQuantity, false);
		this.UpdateQuantity(0);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x000090A4 File Offset: 0x000072A4
	private void UpdateQuantity(int newValue)
	{
		this.currentQuantity = newValue;
		this.currentQuantityTxt.text = newValue.ToString();
		string text = I2L.total_pack_remain.Replace("{remain}", (this.currentMaxQuantity - this.currentQuantity).ToString()).Replace("{total}", this.currentMaxQuantity.ToString());
		this.titleTxt.SafeText(text);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00009110 File Offset: 0x00007310
	public void OnClickOpenRandomPack()
	{
		UnityEvent<int> unityEvent = this.onOpenPackEvent;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke(this.currentQuantity);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00009128 File Offset: 0x00007328
	private void OnEnable()
	{
		base.StartCoroutine(this.RefreshContentScrollView());
	}

	// Token: 0x0600022B RID: 555 RVA: 0x00009137 File Offset: 0x00007337
	private IEnumerator RefreshContentScrollView()
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(this.contentRect);
		yield return null;
		LayoutRebuilder.MarkLayoutForRebuild(this.contentRect);
		yield break;
	}

	// Token: 0x04000116 RID: 278
	[SerializeField]
	private RectTransform guarantineView;

	// Token: 0x04000117 RID: 279
	[SerializeField]
	private ItemView guarantineItemTemplate;

	// Token: 0x04000118 RID: 280
	private readonly List<ItemView> listGuarantineItems = new List<ItemView>();

	// Token: 0x04000119 RID: 281
	[SerializeField]
	private RectTransform randomView;

	// Token: 0x0400011A RID: 282
	[SerializeField]
	private ItemView randomItemTemplate;

	// Token: 0x0400011B RID: 283
	private readonly List<ItemView> listRandomItems = new List<ItemView>();

	// Token: 0x0400011C RID: 284
	private int currentMaxQuantity;

	// Token: 0x0400011D RID: 285
	private int currentQuantity;

	// Token: 0x0400011E RID: 286
	[SerializeField]
	private TMP_InputField currentQuantityTxt;

	// Token: 0x0400011F RID: 287
	[SerializeField]
	private TextMeshProUGUI titleTxt;

	// Token: 0x04000120 RID: 288
	[SerializeField]
	private RectTransform contentRect;

	// Token: 0x04000121 RID: 289
	[SerializeField]
	private QuantitySelector quantitySelector;

	// Token: 0x04000122 RID: 290
	[SerializeField]
	private GameObject contentNoHaveItem;

	// Token: 0x04000123 RID: 291
	public UnityEvent<int> onOpenPackEvent;
}
