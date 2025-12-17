using System;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012BD RID: 4797
	public abstract class ToastView : MonoBehaviour, IToastView
	{
		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x06008C9F RID: 35999 RVA: 0x0014CD19 File Offset: 0x0014AF19
		// (set) Token: 0x06008CA0 RID: 36000 RVA: 0x0014CD21 File Offset: 0x0014AF21
		public string TemplateName { get; set; }

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06008CA1 RID: 36001 RVA: 0x0014CD2A File Offset: 0x0014AF2A
		public virtual Type DataType { get; }

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06008CA2 RID: 36002 RVA: 0x0014CD32 File Offset: 0x0014AF32
		// (set) Token: 0x06008CA3 RID: 36003 RVA: 0x0014CD3A File Offset: 0x0014AF3A
		public IContainer Container { get; set; }

		// Token: 0x06008CA4 RID: 36004 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void FillData(IToastData data)
		{
		}

		// Token: 0x06008CA5 RID: 36005 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Show()
		{
		}

		// Token: 0x06008CA6 RID: 36006 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Hide()
		{
		}

		// Token: 0x06008CA8 RID: 36008 RVA: 0x0014CD43 File Offset: 0x0014AF43
		GameObject IToastView.get_gameObject()
		{
			return base.gameObject;
		}

		// Token: 0x06008CA9 RID: 36009 RVA: 0x0013FCEE File Offset: 0x0013DEEE
		Transform IToastView.get_transform()
		{
			return base.transform;
		}
	}
}
