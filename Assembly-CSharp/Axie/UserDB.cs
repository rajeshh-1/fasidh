using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Axie
{
	// Token: 0x020010E1 RID: 4321
	public class UserDB
	{
		// Token: 0x060083DD RID: 33757 RVA: 0x00130704 File Offset: 0x0012E904
		[return: TupleElementNames(new string[]
		{
			"add",
			"update",
			"delete",
			"old",
			"neww"
		})]
		public static ValueTuple<List<T>, List<ValueTuple<T, T>>, List<T>> CompareList<T>(IList<T> oldList, IList<T> newList) where T : IUserData
		{
			List<T> list = new List<T>();
			List<ValueTuple<T, T>> list2 = new List<ValueTuple<T, T>>();
			List<T> list3 = new List<T>();
			oldList = (from x in oldList
			group x by x.Id into x
			select x.FirstOrDefault<T>()).ToList<T>();
			newList = (from x in newList
			group x by x.Id into x
			select x.FirstOrDefault<T>()).ToList<T>();
			Dictionary<string, T> dictionary = oldList.ToDictionary((T x) => x.Id, (T x) => x);
			Dictionary<string, T> dictionary2 = newList.ToDictionary((T x) => x.Id, (T x) => x);
			foreach (KeyValuePair<string, T> keyValuePair in dictionary)
			{
				string key = keyValuePair.Key;
				T value = keyValuePair.Value;
				if (dictionary2.ContainsKey(key))
				{
					T item = dictionary2[key];
					if (!item.Equals(value))
					{
						list2.Add(new ValueTuple<T, T>(value, item));
					}
				}
				else
				{
					list3.Add(value);
				}
			}
			foreach (KeyValuePair<string, T> keyValuePair2 in dictionary2)
			{
				string key2 = keyValuePair2.Key;
				T value2 = keyValuePair2.Value;
				if (!dictionary.ContainsKey(key2))
				{
					list.Add(value2);
				}
			}
			return new ValueTuple<List<T>, List<ValueTuple<T, T>>, List<T>>(list, list2, list3);
		}
	}
}
