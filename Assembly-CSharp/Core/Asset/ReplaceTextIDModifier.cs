using System;
using UnityEngine;

namespace Core.Asset
{
	// Token: 0x02001400 RID: 5120
	[Serializable]
	public class ReplaceTextIDModifier : IIDModifier
	{
		// Token: 0x060092B4 RID: 37556 RVA: 0x0015FB7A File Offset: 0x0015DD7A
		public void Modify(ref string id)
		{
			id = id.Replace(this._oldText, this._newText);
		}

		// Token: 0x0400477F RID: 18303
		[SerializeField]
		private string _oldText;

		// Token: 0x04004780 RID: 18304
		[SerializeField]
		private string _newText;
	}
}
