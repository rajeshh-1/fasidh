using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Axie
{
	// Token: 0x02001165 RID: 4453
	public static class GOTagManager
	{
		// Token: 0x17001737 RID: 5943
		// (get) Token: 0x060085F1 RID: 34289 RVA: 0x00136052 File Offset: 0x00134252
		public static ReadOnlyCollection<GOTag> GOTags
		{
			get
			{
				return GOTagManager.goTags.AsReadOnly();
			}
		}

		// Token: 0x060085F2 RID: 34290 RVA: 0x0013605E File Offset: 0x0013425E
		public static void Register(GOTag tag)
		{
			if (tag == null)
			{
				return;
			}
			GOTagManager.goTags.Add(tag);
			Action<GOTag> onTagRegistered = GOTagManager.OnTagRegistered;
			if (onTagRegistered == null)
			{
				return;
			}
			onTagRegistered(tag);
		}

		// Token: 0x060085F3 RID: 34291 RVA: 0x00136085 File Offset: 0x00134285
		public static void StateChange(GOTag tag)
		{
			Action<GOTag> onTagStateChanged = GOTagManager.OnTagStateChanged;
			if (onTagStateChanged == null)
			{
				return;
			}
			onTagStateChanged(tag);
		}

		// Token: 0x060085F4 RID: 34292 RVA: 0x00136097 File Offset: 0x00134297
		public static void Unregister(GOTag tag)
		{
			GOTagManager.goTags.Remove(tag);
			Action<GOTag> onTagUnregistered = GOTagManager.OnTagUnregistered;
			if (onTagUnregistered == null)
			{
				return;
			}
			onTagUnregistered(tag);
		}

		// Token: 0x060085F5 RID: 34293 RVA: 0x00136020 File Offset: 0x00134220
		public static void ChangeDataItem(GOTag tag)
		{
			Action<GOTag> onChangeDataItem = GOTagManager.OnChangeDataItem;
			if (onChangeDataItem == null)
			{
				return;
			}
			onChangeDataItem(tag);
		}

		// Token: 0x04003F16 RID: 16150
		public static Action<GOTag> OnTagRegistered;

		// Token: 0x04003F17 RID: 16151
		public static Action<GOTag> OnTagUnregistered;

		// Token: 0x04003F18 RID: 16152
		public static Action<GOTag> OnTagStateChanged;

		// Token: 0x04003F19 RID: 16153
		public static Action<GOTag> OnChangeDataItem;

		// Token: 0x04003F1A RID: 16154
		private static List<GOTag> goTags = new List<GOTag>();
	}
}
