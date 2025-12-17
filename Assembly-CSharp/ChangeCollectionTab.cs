using System;
using Axie;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class ChangeCollectionTab : MonoBehaviour
{
	// Token: 0x0600020E RID: 526 RVA: 0x00008948 File Offset: 0x00006B48
	public void OnClickCharm()
	{
		if (!this.CheckCurrentTab("NewUI/CharmCollection"))
		{
			return;
		}
		this.CloseCurrentPopup();
		UnitySingleton<UIManager>.instance.Show("NewUI/CharmCollection", LayerType.Panel, ViewTransitionType.Active, null, new CharmCollectionView.ViewData
		{
			viewMode = CharmCollectionView.ViewMode.Collection,
			transitionInName = "transition_switch"
		}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
	}

	// Token: 0x0600020F RID: 527 RVA: 0x000089A0 File Offset: 0x00006BA0
	public void OnClickCard()
	{
		if (!this.CheckCurrentTab("NewUI/CardCollection"))
		{
			return;
		}
		this.CloseCurrentPopup();
		UnitySingleton<UIManager>.instance.Show("NewUI/CardCollection", LayerType.Panel, ViewTransitionType.Active, null, new CardCollectionView.ViewData
		{
			myAxieOnly = false,
			transitionInName = "transition_switch"
		}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x000089F7 File Offset: 0x00006BF7
	public void OnClickRune()
	{
		if (!this.CheckCurrentTab("NewUI/RuneCollection"))
		{
			return;
		}
		this.CloseCurrentPopup();
		UnitySingleton<UIManager>.instance.ShowPanel("NewUI/RuneCollection", new RuneCollectionView.ViewData
		{
			transitionInName = "transition_switch"
		}, null, null);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00008A30 File Offset: 0x00006C30
	public void OnClickCosmetic()
	{
		if (!this.CheckCurrentTab("NewUI/CosmeticCollection"))
		{
			return;
		}
		this.CloseCurrentPopup();
		UnitySingleton<UIManager>.instance.Show("NewUI/CosmeticCollection", LayerType.Panel, ViewTransitionType.Active, null, new CosmeticsCollection.ViewData
		{
			transitionInName = "transition_switch"
		}, LayerQueueType.FreezeAllOthers, "", 0f, false, null);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00008A80 File Offset: 0x00006C80
	private bool CheckCurrentTab(string uiWillOpen)
	{
		BaseUIView currentView = UnitySingleton<UIManager>.instance.GetCurrentView();
		return !(currentView == null) && currentView.viewProperty.Name != uiWillOpen;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00008AB4 File Offset: 0x00006CB4
	private void CloseCurrentPopup()
	{
		BaseUIView currentView = UnitySingleton<UIManager>.instance.GetCurrentView();
		if (currentView == null)
		{
			return;
		}
		currentView.Hide();
	}
}
