using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

namespace UIManagement.Helper
{
	// Token: 0x020001E2 RID: 482
	public class SystemBroadcast : BaseUIView
	{
		// Token: 0x06000C06 RID: 3078 RVA: 0x000226C0 File Offset: 0x000208C0
		private void OnEnable()
		{
			this.prefabItem.gameObject.SetActive(false);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x000226D4 File Offset: 0x000208D4
		[Button]
		public void ShowBroadcast(BroadCastItemData data, int loopTime)
		{
			if (loopTime <= 0)
			{
				loopTime = 1;
			}
			for (int i = 0; i < loopTime; i++)
			{
				BroadcastTextItem broadcastTextItem = UnityEngine.Object.Instantiate<BroadcastTextItem>(this.prefabItem, this.container, false);
				broadcastTextItem.Init(data);
				this.items.Enqueue(broadcastTextItem);
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0002271C File Offset: 0x0002091C
		[Button]
		public void ShowBroadcast(string message, float duration, int loopTime)
		{
			if (loopTime <= 0)
			{
				loopTime = 1;
			}
			for (int i = 0; i < loopTime; i++)
			{
				BroadcastTextItem broadcastTextItem = UnityEngine.Object.Instantiate<BroadcastTextItem>(this.prefabItem, this.container, false);
				BroadCastTextItemData theData = new BroadCastTextItemData
				{
					message = message,
					duration = duration
				};
				broadcastTextItem.Init(theData);
				this.items.Enqueue(broadcastTextItem);
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00022778 File Offset: 0x00020978
		private void Update()
		{
			if (this.currentItem != null)
			{
				if (this.currentItem.IsRunning)
				{
					return;
				}
				UnityEngine.Object.Destroy(this.currentItem.gameObject);
				this.currentItem = null;
				return;
			}
			else
			{
				if (this.items.Count == 0)
				{
					base.Hide(ViewTransitionType.FadeOut, 0f);
					return;
				}
				this.currentItem = this.items.Dequeue();
				this.currentItem.Run();
				return;
			}
		}

		// Token: 0x04000745 RID: 1861
		[SerializeField]
		private BroadcastTextItem prefabItem;

		// Token: 0x04000746 RID: 1862
		[SerializeField]
		private Transform container;

		// Token: 0x04000747 RID: 1863
		private readonly Queue<BroadcastTextItem> items = new Queue<BroadcastTextItem>();

		// Token: 0x04000748 RID: 1864
		private BroadcastTextItem currentItem;
	}
}
