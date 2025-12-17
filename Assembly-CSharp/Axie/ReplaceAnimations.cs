using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000684 RID: 1668
	public class ReplaceAnimations : MonoBehaviour
	{
		// Token: 0x0600548B RID: 21643 RVA: 0x0008B654 File Offset: 0x00089854
		public void Run()
		{
			this.dict.Clear();
			string text = this.abilitiesFile.text;
			foreach (string text2 in this.csvFile.text.Split('\n', StringSplitOptions.None))
			{
				if (!string.IsNullOrEmpty(text2.Trim()))
				{
					string[] array2 = text2.Split(',', StringSplitOptions.None);
					if (!(array2[1].Trim() == "N/A"))
					{
						this.dict.Add(array2[0], array2[1]);
						text = text.Replace("\"" + array2[0].Trim() + "\"", "\"" + array2[1].Trim() + "\"");
					}
				}
			}
			File.WriteAllText("abilities.json", text);
		}

		// Token: 0x040017A4 RID: 6052
		public TextAsset csvFile;

		// Token: 0x040017A5 RID: 6053
		public TextAsset abilitiesFile;

		// Token: 0x040017A6 RID: 6054
		private readonly Dictionary<string, string> dict = new Dictionary<string, string>();
	}
}
