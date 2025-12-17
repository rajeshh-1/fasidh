using System;

namespace Axie
{
	// Token: 0x0200103D RID: 4157
	public class MyStateCollection : StateCollection
	{
		// Token: 0x0600814E RID: 33102 RVA: 0x001268EE File Offset: 0x00124AEE
		public override StateCollection CreateNew()
		{
			return new MyStateCollection();
		}
	}
}
