using System;
using System.Collections;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E11 RID: 3601
	public interface IDataList : IEnumerable
	{
		// Token: 0x060078DC RID: 30940
		void SetItems(IEnumerable<object> items);

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x060078DD RID: 30941
		Type DataType { get; }
	}
}
