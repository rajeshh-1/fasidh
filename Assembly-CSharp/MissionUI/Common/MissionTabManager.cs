using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace MissionUI.Common
{
	// Token: 0x020000D7 RID: 215
	public class MissionTabManager : MonoBehaviour
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00012283 File Offset: 0x00010483
		public MissionTab ActiveTab
		{
			get
			{
				return this.tabs.Find((MissionTab tab) => tab.IsSelected);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x000122AF File Offset: 0x000104AF
		public int ActiveTabIndex
		{
			get
			{
				return this.tabs.FindIndex((MissionTab tab) => tab.IsSelected);
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x000122DB File Offset: 0x000104DB
		public List<MissionTab> Tabs
		{
			get
			{
				return this.tabs;
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000122E3 File Offset: 0x000104E3
		private void Awake()
		{
			MissionTab missionTab = this.prefabTab;
			if (missionTab != null)
			{
				missionTab.gameObject.SetActive(false);
			}
			this.tabs.ForEach(delegate(MissionTab tab)
			{
				tab.OnSelectedInternal(new UnityAction<string>(this.OnTabChanged));
			});
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00012314 File Offset: 0x00010514
		public MissionTab CreateTab(string id)
		{
			MissionTab missionTab = UnityEngine.Object.Instantiate<MissionTab>(this.prefabTab, this.parentContent);
			missionTab.ResetState().SetId(id).OnSelectedInternal(new UnityAction<string>(this.OnTabChanged));
			this.tabs.Add(missionTab);
			return missionTab;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00012360 File Offset: 0x00010560
		public MissionTab GetTab(string id)
		{
			return this.tabs.Find((MissionTab tab) => tab.Id == id);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00012394 File Offset: 0x00010594
		public void SelectTab(int index, bool fireEvent = true)
		{
			if (this.tabs.Count == 0)
			{
				return;
			}
			index = Mathf.Clamp(index, 0, this.tabs.Count - 1);
			string id = this.tabs[index].Id;
			this.UpdateTabSelectingState(id);
			if (fireEvent)
			{
				this.FireTabChangedEvent(id);
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000123E8 File Offset: 0x000105E8
		public void ClearTabs()
		{
			this.tabs.ForEach(delegate(MissionTab tab)
			{
				UnityEngine.Object.Destroy(tab.gameObject);
			});
			this.tabs.Clear();
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001241F File Offset: 0x0001061F
		private void OnTabChanged(string tabId)
		{
			this.UpdateTabSelectingState(tabId);
			this.FireTabChangedEvent(tabId);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00012430 File Offset: 0x00010630
		private void UpdateTabSelectingState(string selectingId)
		{
			this.tabs.ForEach(delegate(MissionTab tab)
			{
				tab.SetSelected(tab.Id == selectingId);
			});
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00012461 File Offset: 0x00010661
		private void FireTabChangedEvent(string tabId)
		{
			Action<string> tabChanged = this.TabChanged;
			if (tabChanged == null)
			{
				return;
			}
			tabChanged(tabId);
		}

		// Token: 0x040003C8 RID: 968
		[SerializeField]
		private MissionTab prefabTab;

		// Token: 0x040003C9 RID: 969
		[SerializeField]
		private Transform parentContent;

		// Token: 0x040003CA RID: 970
		[SerializeField]
		private List<MissionTab> tabs;

		// Token: 0x040003CB RID: 971
		public Action<string> TabChanged;
	}
}
