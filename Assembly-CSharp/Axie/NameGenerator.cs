using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001186 RID: 4486
	public class NameGenerator
	{
		// Token: 0x06008669 RID: 34409 RVA: 0x001376DC File Offset: 0x001358DC
		public static string Get()
		{
			return NameGenerator.RandomWord(4);
		}

		// Token: 0x0600866A RID: 34410 RVA: 0x001376E4 File Offset: 0x001358E4
		public static string RandomWord(int length = 3)
		{
			string text = "";
			string[] array = new string[]
			{
				"a",
				"e",
				"i",
				"o",
				"u"
			};
			string[] array2 = new string[]
			{
				"b",
				"c",
				"d",
				"f",
				"g",
				"h",
				"j",
				"k",
				"l",
				"m",
				"n",
				"p",
				"r",
				"s",
				"t",
				"v",
				"w",
				"x",
				"y",
				"z"
			};
			for (int i = 0; i < length; i++)
			{
				text += array2[UnityEngine.Random.Range(0, array2.Length - 1)];
				text += array[UnityEngine.Random.Range(0, array.Length - 1)];
			}
			return text;
		}
	}
}
