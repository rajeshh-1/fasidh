using System;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012B5 RID: 4789
	public interface IContainer
	{
		// Token: 0x17001805 RID: 6149
		// (get) Token: 0x06008C51 RID: 35921
		Transform transform { get; }

		// Token: 0x17001806 RID: 6150
		// (get) Token: 0x06008C52 RID: 35922
		Type Type { get; }

		// Token: 0x06008C53 RID: 35923
		void SetMaxToast(int amount);

		// Token: 0x06008C54 RID: 35924
		void Show(IToastView view);

		// Token: 0x06008C55 RID: 35925
		void Hide(IToastView view);

		// Token: 0x06008C56 RID: 35926
		IToastView Obtain(Type dataType);

		// Token: 0x06008C57 RID: 35927
		bool CanShow(IToastData data);
	}
}
