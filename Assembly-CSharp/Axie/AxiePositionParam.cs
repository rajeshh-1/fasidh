using System;

namespace Axie
{
	// Token: 0x02000BBF RID: 3007
	public class AxiePositionParam
	{
		// Token: 0x06006CF1 RID: 27889 RVA: 0x000E62EC File Offset: 0x000E44EC
		public AxiePositionParam(string axieId, int position)
		{
			this.axieId = axieId;
			this.position = position;
		}

		// Token: 0x04002C28 RID: 11304
		public string axieId;

		// Token: 0x04002C29 RID: 11305
		public int position;
	}
}
