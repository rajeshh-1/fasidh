using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axie
{
	// Token: 0x020011EA RID: 4586
	public class MyToggle : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x17001766 RID: 5990
		// (get) Token: 0x06008833 RID: 34867 RVA: 0x0013CE9F File Offset: 0x0013B09F
		// (set) Token: 0x06008834 RID: 34868 RVA: 0x0013CEA7 File Offset: 0x0013B0A7
		public bool isOn
		{
			get
			{
				return this._isOn;
			}
			set
			{
				if (this._isOn != value)
				{
					this._isOn = value;
					MyToggleEvent onChanged = this.OnChanged;
					if (onChanged != null)
					{
						onChanged.Invoke(this.isOn);
					}
				}
				this.OnValidate();
			}
		}

		// Token: 0x06008835 RID: 34869 RVA: 0x0013CED6 File Offset: 0x0013B0D6
		public void SetIsOnWithoutNotify(bool value)
		{
			this._isOn = value;
			this.OnValidate();
		}

		// Token: 0x06008836 RID: 34870 RVA: 0x0013CEE5 File Offset: 0x0013B0E5
		public virtual void OnValidate()
		{
			if (this.checkMarks != null && this.checkMarks.Length != 0)
			{
				this.checkMarks.ForEach(delegate(GameObject x)
				{
					x.SafeActive(this.isOn);
				});
			}
		}

		// Token: 0x06008837 RID: 34871 RVA: 0x0013CF10 File Offset: 0x0013B110
		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (!this.interactable)
			{
				return;
			}
			this.isOn = !this.isOn;
			this.OnValidate();
		}

		// Token: 0x04004082 RID: 16514
		public bool interactable = true;

		// Token: 0x04004083 RID: 16515
		[SerializeField]
		private bool _isOn;

		// Token: 0x04004084 RID: 16516
		public GameObject[] checkMarks;

		// Token: 0x04004085 RID: 16517
		public MyToggleEvent OnChanged;
	}
}
