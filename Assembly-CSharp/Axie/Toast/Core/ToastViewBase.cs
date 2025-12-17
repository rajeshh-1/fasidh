using System;

namespace Axie.Toast.Core
{
	// Token: 0x020012BE RID: 4798
	public abstract class ToastViewBase<T> : ToastView where T : class, IToastData
	{
		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06008CAA RID: 36010 RVA: 0x0014CD4C File Offset: 0x0014AF4C
		public override Type DataType
		{
			get
			{
				Type result;
				if ((result = this.type) == null)
				{
					result = (this.type = typeof(T));
				}
				return result;
			}
		}

		// Token: 0x06008CAB RID: 36011 RVA: 0x0014CD76 File Offset: 0x0014AF76
		public sealed override void FillData(IToastData _data)
		{
			this.data = (T)((object)_data);
			this.OnFilledData();
		}

		// Token: 0x06008CAC RID: 36012 RVA: 0x0014CD8A File Offset: 0x0014AF8A
		public sealed override void Show()
		{
			this.OnShow();
		}

		// Token: 0x06008CAD RID: 36013 RVA: 0x0014CD92 File Offset: 0x0014AF92
		public sealed override void Hide()
		{
			this.OnHide();
		}

		// Token: 0x06008CAE RID: 36014
		protected abstract void OnFilledData();

		// Token: 0x06008CAF RID: 36015 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnShow()
		{
		}

		// Token: 0x06008CB0 RID: 36016 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnHide()
		{
		}

		// Token: 0x0400432B RID: 17195
		protected T data;

		// Token: 0x0400432C RID: 17196
		private Type type;
	}
}
