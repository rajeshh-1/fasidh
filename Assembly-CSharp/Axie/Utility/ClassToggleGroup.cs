using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Utility
{
	// Token: 0x02001230 RID: 4656
	public class ClassToggleGroup : MonoBehaviour
	{
		// Token: 0x06008A27 RID: 35367 RVA: 0x00143E23 File Offset: 0x00142023
		private void Awake()
		{
			this._zoomToggleAll = this._toggleAll.GetComponent<HoverZoom>();
		}

		// Token: 0x06008A28 RID: 35368 RVA: 0x00143E38 File Offset: 0x00142038
		private void Start()
		{
			List<AxieClass> list = Enum.GetValues(typeof(AxieClass)).Cast<AxieClass>().ToList<AxieClass>();
			list.Remove(AxieClass.None);
			list.Insert(0, AxieClass.None);
			for (int i = 0; i < list.Count; i++)
			{
				AxieClass axieClass = list[i];
				ClassToggle classToggle = this._toggles[i];
				Sprite sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", axieClass));
				string name = (list[i] != AxieClass.None) ? I2L.SafeGet("class_" + list[i].ToString().ToLower(), null, null) : I2L.neutral;
				classToggle.SetClass(axieClass);
				classToggle.SetName(name);
				classToggle.SetIcon(sprite);
				classToggle.Toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChanged));
			}
			this._toggleAll.SetName(I2L.all);
			this._toggleAll.Toggle.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleChange_All));
		}

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06008A29 RID: 35369 RVA: 0x00143F59 File Offset: 0x00142159
		public ClassToggle ToggleAll
		{
			get
			{
				return this._toggleAll;
			}
		}

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06008A2A RID: 35370 RVA: 0x00143F61 File Offset: 0x00142161
		public ClassToggle[] Classes
		{
			get
			{
				return this._toggles.ToArray();
			}
		}

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06008A2B RID: 35371 RVA: 0x00143F6E File Offset: 0x0014216E
		public bool IsOnAll
		{
			get
			{
				return this._toggleAll.Toggle.isOn;
			}
		}

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x06008A2C RID: 35372 RVA: 0x00143F80 File Offset: 0x00142180
		public UnityEvent<ClassToggle, List<ClassToggle>> ToggleChangedEvent { get; } = new UnityEvent<ClassToggle, List<ClassToggle>>();

		// Token: 0x06008A2D RID: 35373 RVA: 0x00143F88 File Offset: 0x00142188
		public void ResetToggles()
		{
			this._toggleAll.Toggle.SetIsOnWithoutNotify(true);
			foreach (ClassToggle classToggle in this._toggles)
			{
				classToggle.Toggle.SetIsOnWithoutNotify(false);
			}
		}

		// Token: 0x06008A2E RID: 35374 RVA: 0x00143FF0 File Offset: 0x001421F0
		private void OnToggleChange_All(bool isOn)
		{
			if (isOn)
			{
				foreach (ClassToggle classToggle in this._toggles)
				{
					classToggle.Toggle.SetIsOnWithoutNotify(!isOn);
				}
				this._toggleAll.Toggle.interactable = false;
				if (this._zoomToggleAll != null)
				{
					this._zoomToggleAll.enabled = false;
				}
			}
			this.OnFilterChanged();
		}

		// Token: 0x06008A2F RID: 35375 RVA: 0x00144080 File Offset: 0x00142280
		private void OnToggleChanged(bool isOn)
		{
			bool flag = this._toggles.Any((ClassToggle e) => e.Toggle.isOn);
			if (flag)
			{
				this._toggleAll.Toggle.SetIsOnWithoutNotify(!flag);
				this._toggleAll.Toggle.interactable = true;
				if (this._zoomToggleAll != null)
				{
					this._zoomToggleAll.enabled = true;
				}
			}
			this.OnFilterChanged();
		}

		// Token: 0x06008A30 RID: 35376 RVA: 0x00144100 File Offset: 0x00142300
		private void OnFilterChanged()
		{
			this.ToggleChangedEvent.Invoke(this._toggleAll, this._toggles);
		}

		// Token: 0x04004155 RID: 16725
		[SerializeField]
		private ClassToggle _toggleAll;

		// Token: 0x04004156 RID: 16726
		[SerializeField]
		private List<ClassToggle> _toggles = new List<ClassToggle>();

		// Token: 0x04004157 RID: 16727
		private HoverZoom _zoomToggleAll;
	}
}
