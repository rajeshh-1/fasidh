using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000EA5 RID: 3749
	public static class RecipeTypeInfoExt
	{
		// Token: 0x06007A1D RID: 31261 RVA: 0x0010F784 File Offset: 0x0010D984
		public static Dictionary<string, float> Apply(this RecipeTypeInfo info, params CraftingItemTypeInfo[] typeInfos)
		{
			Dictionary<string, float> dictionary = new Dictionary<string, float>(info.all);
			CraftingItemTypeInfo[] array = typeInfos;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (KeyValuePair<string, float> keyValuePair in array[i].all)
				{
					Dictionary<string, float> dictionary2 = dictionary;
					string key = keyValuePair.Key;
					dictionary2[key] += keyValuePair.Value;
				}
			}
			array = typeInfos;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (KeyValuePair<string, float> keyValuePair2 in array[i].all)
				{
					if (dictionary[keyValuePair2.Key] < 0f)
					{
						dictionary[keyValuePair2.Key] = 0f;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06007A1E RID: 31262 RVA: 0x0010F88C File Offset: 0x0010DA8C
		public static Dictionary<string, float> Apply(this RecipeTypeInfo info, params string[] utilitySlots)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			List<CraftingItemTypeInfo> infos = instance.Get<CraftingItemTypeInfos>(null).ToList<CraftingItemTypeInfo>();
			if (utilitySlots.Length != 0)
			{
				infos = (from x in utilitySlots
				select infos.Find((CraftingItemTypeInfo y) => y.id == x) into x
				where x != null
				select x).ToList<CraftingItemTypeInfo>();
			}
			else
			{
				infos = new List<CraftingItemTypeInfo>();
			}
			return info.Apply(infos.ToArray());
		}
	}
}
