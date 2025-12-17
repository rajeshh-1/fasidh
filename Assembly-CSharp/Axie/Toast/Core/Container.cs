using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie.Toast.Core
{
	// Token: 0x020012B6 RID: 4790
	public abstract class Container : MonoBehaviour, IContainer
	{
		// Token: 0x17001807 RID: 6151
		// (get) Token: 0x06008C58 RID: 35928 RVA: 0x0014C5A4 File Offset: 0x0014A7A4
		public Type Type
		{
			get
			{
				Type result;
				if ((result = this.type) == null)
				{
					result = (this.type = base.GetType());
				}
				return result;
			}
		}

		// Token: 0x06008C59 RID: 35929 RVA: 0x0014C5CA File Offset: 0x0014A7CA
		public void SetMaxToast(int amount)
		{
			this.maxShowingToast = amount;
		}

		// Token: 0x06008C5A RID: 35930 RVA: 0x0014C5D4 File Offset: 0x0014A7D4
		public IToastView Obtain(Type dataType)
		{
			foreach (IToastView toastView in this.cachedViews)
			{
				if (toastView.DataType == dataType)
				{
					this.cachedViews.Remove(toastView);
					return toastView;
				}
			}
			return null;
		}

		// Token: 0x06008C5B RID: 35931 RVA: 0x0014C644 File Offset: 0x0014A844
		public void Show(IToastView view)
		{
			view.transform.SetParent(base.transform, false);
			this.showingViews.Add(view);
			this.OnShow(view);
		}

		// Token: 0x06008C5C RID: 35932 RVA: 0x0014C66B File Offset: 0x0014A86B
		public void Hide(IToastView view)
		{
			this.showingViews.Remove(view);
			this.cachedViews.Add(view);
			this.OnHide(view);
		}

		// Token: 0x06008C5D RID: 35933 RVA: 0x0014C68D File Offset: 0x0014A88D
		public bool CanShow(IToastData data)
		{
			return this.showingViews.Count < this.maxShowingToast;
		}

		// Token: 0x06008C5E RID: 35934
		protected abstract void OnShow(IToastView view);

		// Token: 0x06008C5F RID: 35935
		protected abstract void OnHide(IToastView view);

		// Token: 0x06008C61 RID: 35937 RVA: 0x0013FCEE File Offset: 0x0013DEEE
		Transform IContainer.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04004315 RID: 17173
		private List<IToastView> showingViews = new List<IToastView>();

		// Token: 0x04004316 RID: 17174
		private List<IToastView> cachedViews = new List<IToastView>();

		// Token: 0x04004317 RID: 17175
		private Type type;

		// Token: 0x04004318 RID: 17176
		private int maxShowingToast = 3;
	}
}
