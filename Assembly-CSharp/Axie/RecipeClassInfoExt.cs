using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000E9A RID: 3738
	public static class RecipeClassInfoExt
	{
		// Token: 0x060079FE RID: 31230 RVA: 0x0010F150 File Offset: 0x0010D350
		public static Dictionary<AxieClass, float> Apply(this RecipeClassInfo info, params CraftingItemClassInfo[] typeInfos)
		{
			Dictionary<AxieClass, float> dictionary = new Dictionary<AxieClass, float>(info.all);
			CraftingItemClassInfo[] array = typeInfos;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (KeyValuePair<AxieClass, float> keyValuePair in array[i].allClass)
				{
					Dictionary<AxieClass, float> dictionary2 = dictionary;
					AxieClass key = keyValuePair.Key;
					dictionary2[key] += keyValuePair.Value;
				}
			}
			array = typeInfos;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (KeyValuePair<AxieClass, float> keyValuePair2 in array[i].allClass)
				{
					if (dictionary[keyValuePair2.Key] < 0f)
					{
						dictionary[keyValuePair2.Key] = 0f;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060079FF RID: 31231 RVA: 0x0010F258 File Offset: 0x0010D458
		public static Dictionary<AxieClass, float> Apply(this RecipeClassInfo info, params string[] utilitySlots)
		{
			DataSystem instance = Locator<DataSystem>.Instance;
			List<CraftingItemClassInfo> infos = instance.Get<CraftingItemClassInfos>(null).ToList<CraftingItemClassInfo>();
			if (utilitySlots.Length != 0)
			{
				infos = (from x in utilitySlots
				select infos.Find((CraftingItemClassInfo y) => y.id == x) into x
				where x != null
				select x).ToList<CraftingItemClassInfo>();
			}
			else
			{
				infos = new List<CraftingItemClassInfo>();
			}
			return info.Apply(infos.ToArray());
		}
	}
}
