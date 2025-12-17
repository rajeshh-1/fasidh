using System;

namespace Axie
{
	// Token: 0x02000DD8 RID: 3544
	public class AxieCheckinCollectionInfo : IIdentifiable
	{
		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x06007883 RID: 30851 RVA: 0x0010D41A File Offset: 0x0010B61A
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x04003325 RID: 13093
		public string id;

		// Token: 0x04003326 RID: 13094
		public string axieCollection;

		// Token: 0x04003327 RID: 13095
		public int tier;

		// Token: 0x04003328 RID: 13096
		public int collectionId;
	}
}
