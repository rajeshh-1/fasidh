using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000E97 RID: 3735
	public static class ItemPackInfoExt
	{
		// Token: 0x060079F2 RID: 31218 RVA: 0x0010EEC3 File Offset: 0x0010D0C3
		public static IEnumerable<ItemPackEntry> GetGuaranteedEntries(this ItemPackInfo info)
		{
			return (from entry in info.entries
			where entry.rate == 100
			select entry) ?? Enumerable.Empty<ItemPackEntry>();
		}

		// Token: 0x060079F3 RID: 31219 RVA: 0x0010EEF8 File Offset: 0x0010D0F8
		public static IEnumerable<ItemPackEntry> GetRandomEntries(this ItemPackInfo info)
		{
			return (from entry in info.entries
			where entry.rate < 100
			select entry) ?? Enumerable.Empty<ItemPackEntry>();
		}

		// Token: 0x060079F4 RID: 31220 RVA: 0x0010EF2D File Offset: 0x0010D12D
		public static IEnumerable<ItemPackEntry> GetDisplayableEntries(this ItemPackInfo info)
		{
			if (info.packType == PackType.Random)
			{
				return info.GetGuaranteedEntries();
			}
			return info.entries;
		}

		// Token: 0x060079F5 RID: 31221 RVA: 0x0010EF44 File Offset: 0x0010D144
		public static int CompareEntries(ItemPackEntry x, ItemPackEntry y)
		{
			ItemInfo itemInfo = x.Item();
			ItemInfo itemInfo2 = y.Item();
			int num = itemInfo.displayOrder.CompareTo(itemInfo2.displayOrder);
			if (num == 0)
			{
				num = string.Compare(itemInfo.LName(), itemInfo2.LName(), StringComparison.Ordinal);
			}
			if (num == 0)
			{
				num = x.minQuantity.CompareTo(y.minQuantity);
			}
			if (num == 0)
			{
				num = x.maxQuantity.CompareTo(y.maxQuantity);
			}
			return num;
		}

		// Token: 0x060079F6 RID: 31222 RVA: 0x0010EFB4 File Offset: 0x0010D1B4
		public static string Quantity(this ItemPackEntry entry)
		{
			if (entry.minQuantity == entry.maxQuantity)
			{
				string result;
				if (entry.minQuantity != 0)
				{
					if ((result = entry.minQuantity.Format()) == null)
					{
						return "";
					}
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
			return entry.minQuantity.Format() + " ~ " + entry.maxQuantity.Format();
		}

		// Token: 0x060079F7 RID: 31223 RVA: 0x0010F014 File Offset: 0x0010D214
		public static List<UserItem> ToUserItems(this IEnumerable<ItemPackEntry> entries)
		{
			List<UserItem> list = new List<UserItem>();
			foreach (ItemPackEntry itemPackEntry in entries)
			{
				list.Add(new UserItem
				{
					itemID = itemPackEntry.itemId,
					quantity = itemPackEntry.minQuantity
				});
			}
			return list;
		}

		// Token: 0x060079F8 RID: 31224 RVA: 0x0010F080 File Offset: 0x0010D280
		public static UserItem ToUserItem(this ItemPackEntry entry)
		{
			if (entry == null)
			{
				return null;
			}
			return new UserItem
			{
				itemID = entry.ItemId,
				quantity = entry.minQuantity
			};
		}
	}
}
