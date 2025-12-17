using System;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012BC RID: 4796
	public interface IToastView
	{
		// Token: 0x17001814 RID: 6164
		// (get) Token: 0x06008C95 RID: 35989
		// (set) Token: 0x06008C96 RID: 35990
		string TemplateName { get; set; }

		// Token: 0x17001815 RID: 6165
		// (get) Token: 0x06008C97 RID: 35991
		GameObject gameObject { get; }

		// Token: 0x17001816 RID: 6166
		// (get) Token: 0x06008C98 RID: 35992
		Transform transform { get; }

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x06008C99 RID: 35993
		Type DataType { get; }

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06008C9A RID: 35994
		// (set) Token: 0x06008C9B RID: 35995
		IContainer Container { get; set; }

		// Token: 0x06008C9C RID: 35996
		void FillData(IToastData data);

		// Token: 0x06008C9D RID: 35997
		void Show();

		// Token: 0x06008C9E RID: 35998
		void Hide();
	}
}
