using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000AF1 RID: 2801
	public class GenFontToolDialog : BaseUIView
	{
		// Token: 0x060068A9 RID: 26793 RVA: 0x000D8E28 File Offset: 0x000D7028
		public void GenText()
		{
			base.StartCoroutine(this.StartGenText());
		}

		// Token: 0x060068AA RID: 26794 RVA: 0x000D8E37 File Offset: 0x000D7037
		private IEnumerator StartGenText()
		{
			yield break;
		}

		// Token: 0x040029AE RID: 10670
		[SerializeField]
		private TMP_Text _fontRegular;

		// Token: 0x040029AF RID: 10671
		[SerializeField]
		private TMP_Text _fontBold;

		// Token: 0x040029B0 RID: 10672
		[SerializeField]
		private Transform _content;

		// Token: 0x040029B1 RID: 10673
		private List<List<TMP_Text>> _tmpTexts;
	}
}
