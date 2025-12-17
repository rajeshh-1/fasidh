using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DB5 RID: 3509
	public class TimeIcon : MonoBehaviour
	{
		// Token: 0x060077FB RID: 30715 RVA: 0x0010BE81 File Offset: 0x0010A081
		private void Awake()
		{
			this._icons.Sort((TimeIcon.IconData a, TimeIcon.IconData b) => a.hour.CompareTo(b.hour));
		}

		// Token: 0x060077FC RID: 30716 RVA: 0x0010BEB0 File Offset: 0x0010A0B0
		public void SetHour(double hour)
		{
			if ((int)this._hour == (int)hour)
			{
				return;
			}
			this._hour = hour;
			this._imgIcon.SafeActive(hour > 0.0);
			if (this._icons.Count > 0)
			{
				Sprite sprite = this._icons[this._icons.Count - 1].sprite;
				for (int i = 0; i < this._icons.Count; i++)
				{
					TimeIcon.IconData iconData = this._icons[i];
					if (hour <= (double)iconData.hour)
					{
						sprite = iconData.sprite;
						break;
					}
				}
				if (this._imgIcon != null)
				{
					this._imgIcon.sprite = sprite;
				}
			}
		}

		// Token: 0x040032CA RID: 13002
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x040032CB RID: 13003
		[SerializeField]
		private List<TimeIcon.IconData> _icons = new List<TimeIcon.IconData>();

		// Token: 0x040032CC RID: 13004
		private double _hour = -1.0;

		// Token: 0x02000DB6 RID: 3510
		[Serializable]
		public class IconData
		{
			// Token: 0x040032CD RID: 13005
			public int hour;

			// Token: 0x040032CE RID: 13006
			public Sprite sprite;
		}
	}
}
