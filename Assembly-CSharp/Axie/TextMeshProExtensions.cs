using System;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200122E RID: 4654
	public static class TextMeshProExtensions
	{
		// Token: 0x06008A1E RID: 35358 RVA: 0x00143D44 File Offset: 0x00141F44
		public static void SetPunchableText(this TextMeshProUGUI text, string str, bool punchUp)
		{
			if (text == null)
			{
				return;
			}
			PuchableText puchableText = text.GetComponent<PuchableText>();
			if (puchableText == null)
			{
				puchableText = text.gameObject.AddComponent<PuchableText>();
			}
			puchableText.punch = (punchUp ? Mathf.Abs(puchableText.punch) : (-Mathf.Abs(puchableText.punch)));
			puchableText.SetPunchableText(str);
		}

		// Token: 0x06008A1F RID: 35359 RVA: 0x00143DA0 File Offset: 0x00141FA0
		public static void SetPunchableText(this TextMeshProUGUI text, int number)
		{
			if (text == null)
			{
				return;
			}
			bool punchUp = true;
			text.SetPunchableText(number.ToString() ?? "", punchUp);
		}
	}
}
