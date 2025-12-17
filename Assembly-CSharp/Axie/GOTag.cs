using System;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02001164 RID: 4452
	[DisallowMultipleComponent]
	public class GOTag : MonoBehaviour
	{
		// Token: 0x17001735 RID: 5941
		// (get) Token: 0x060085E6 RID: 34278 RVA: 0x00135E30 File Offset: 0x00134030
		private string[] featureValues
		{
			get
			{
				return FeatureInfo.featureValues;
			}
		}

		// Token: 0x17001736 RID: 5942
		// (get) Token: 0x060085E7 RID: 34279 RVA: 0x00135E38 File Offset: 0x00134038
		public string Id
		{
			get
			{
				GOTagType gotagType = this.tagType;
				if (gotagType == GOTagType.Custom)
				{
					return this.tag;
				}
				if (gotagType == GOTagType.Feature)
				{
					return this.featureId;
				}
				return null;
			}
		}

		// Token: 0x060085E8 RID: 34280 RVA: 0x00135E62 File Offset: 0x00134062
		private void Awake()
		{
			this.Init();
			GOTagManager.Register(this);
		}

		// Token: 0x060085E9 RID: 34281 RVA: 0x00135E70 File Offset: 0x00134070
		private void OnEnable()
		{
			GOTagManager.StateChange(this);
		}

		// Token: 0x060085EA RID: 34282 RVA: 0x00135E78 File Offset: 0x00134078
		private void OnDestroy()
		{
			if (Main.quitting)
			{
				return;
			}
			if (this.tagType == GOTagType.Feature)
			{
				GameServerAPI.UnregisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnChangeDataListItem));
			}
			GOTagManager.Unregister(this);
		}

		// Token: 0x060085EB RID: 34283 RVA: 0x00135EA4 File Offset: 0x001340A4
		private void Init()
		{
			this.originButton = base.GetComponent<Button>();
			if (this.grayScale == null)
			{
				this.grayScale = this.originButton.targetGraphic.gameObject.GetComponent<UIGrayScale>();
			}
			if (this.grayScale == null)
			{
				this.grayScale = this.originButton.targetGraphic.gameObject.AddComponent<UIGrayScale>();
			}
			if (this.tagType == GOTagType.Feature)
			{
				GameServerAPI.RegisterStateChangeEvent<UserItemsData>(new Action<UserItemsData, UserItemsData>(this.OnChangeDataListItem));
				FeatureInfos featureInfos = Locator<DataSystem>.Instance.Get<FeatureInfos>(null);
				this.featureInfo = featureInfos.Get(this.featureId);
				if (this.originButton == null)
				{
					return;
				}
				this.originClickedEvent = this.originButton.onClick;
				if (this.overrideClickedEvent != null)
				{
					return;
				}
				this.overrideClickedEvent = new Button.ButtonClickedEvent();
				this.overrideClickedEvent.AddListener(new UnityAction(this.OverrideFunction));
			}
		}

		// Token: 0x060085EC RID: 34284 RVA: 0x00135F88 File Offset: 0x00134188
		public void DisableButton(bool interactable)
		{
			if (this.originButton == null)
			{
				return;
			}
			this.originButton.enabled = interactable;
			if (this.grayScale != null)
			{
				this.grayScale.SetGrayscaleForce(1f);
			}
			if (interactable)
			{
				this.originButton.onClick = this.overrideClickedEvent;
			}
		}

		// Token: 0x060085ED RID: 34285 RVA: 0x00135FE2 File Offset: 0x001341E2
		public void EnableButton()
		{
			if (this.originButton == null)
			{
				return;
			}
			this.originButton.enabled = true;
			this.grayScale.SetGrayscaleForce(0f);
			this.originButton.onClick = this.originClickedEvent;
		}

		// Token: 0x060085EE RID: 34286 RVA: 0x00136020 File Offset: 0x00134220
		private void OnChangeDataListItem(UserItemsData oldData, UserItemsData newData)
		{
			Action<GOTag> onChangeDataItem = GOTagManager.OnChangeDataItem;
			if (onChangeDataItem == null)
			{
				return;
			}
			onChangeDataItem(this);
		}

		// Token: 0x060085EF RID: 34287 RVA: 0x00136032 File Offset: 0x00134232
		private void OverrideFunction()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, this.featureInfo.unlockGuide2L, true, null, true);
		}

		// Token: 0x04003F0E RID: 16142
		public GOTagType tagType;

		// Token: 0x04003F0F RID: 16143
		public string featureId;

		// Token: 0x04003F10 RID: 16144
		public string tag;

		// Token: 0x04003F11 RID: 16145
		private UIGrayScale grayScale;

		// Token: 0x04003F12 RID: 16146
		private Button.ButtonClickedEvent originClickedEvent;

		// Token: 0x04003F13 RID: 16147
		private Button.ButtonClickedEvent overrideClickedEvent;

		// Token: 0x04003F14 RID: 16148
		private FeatureInfo featureInfo;

		// Token: 0x04003F15 RID: 16149
		private Button originButton;
	}
}
