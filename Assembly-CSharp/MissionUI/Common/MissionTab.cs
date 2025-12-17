using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MissionUI.Common
{
	// Token: 0x020000D6 RID: 214
	public class MissionTab : MonoBehaviour
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0001210E File Offset: 0x0001030E
		public MissionTabTimer Timer
		{
			get
			{
				return this.timer;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00012116 File Offset: 0x00010316
		public string Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001211E File Offset: 0x0001031E
		public bool IsSelected
		{
			get
			{
				return !this.button.interactable;
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001212E File Offset: 0x0001032E
		protected void Awake()
		{
			this.button.onClick.AddListener(delegate
			{
				this.onInternalClick.Invoke(this.id);
				UnityEvent<string> unityEvent = this.onClick;
				if (unityEvent == null)
				{
					return;
				}
				unityEvent.Invoke(this.id);
			});
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001214C File Offset: 0x0001034C
		public MissionTab SetId(string _id)
		{
			this.id = _id;
			return this;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00012156 File Offset: 0x00010356
		public MissionTab SetName(string name)
		{
			this.textName.text = name;
			return this;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00012165 File Offset: 0x00010365
		public virtual MissionTab SetSelected(bool value)
		{
			this.button.interactable = !value;
			return this;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00012177 File Offset: 0x00010377
		public MissionTab OnSelected(UnityAction<string> action)
		{
			UnityEvent<string> unityEvent = this.onClick;
			if (unityEvent != null)
			{
				unityEvent.AddListener(action);
			}
			return this;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001218C File Offset: 0x0001038C
		public MissionTab OnSelectedInternal(UnityAction<string> action)
		{
			this.onInternalClick.AddListener(action);
			return this;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001219B File Offset: 0x0001039B
		public MissionTab ShowBadge(bool value)
		{
			this.imageBadge.gameObject.SetActive(value);
			return this;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000121AF File Offset: 0x000103AF
		public MissionTab HideTimer()
		{
			MissionTabTimer missionTabTimer = this.timer;
			if (missionTabTimer != null)
			{
				missionTabTimer.gameObject.SetActive(false);
			}
			return this;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000121CC File Offset: 0x000103CC
		public MissionTab ResetState()
		{
			UnityEvent<string> unityEvent = this.onInternalClick;
			if (unityEvent != null)
			{
				unityEvent.RemoveAllListeners();
			}
			UnityEvent<string> unityEvent2 = this.onClick;
			if (unityEvent2 != null)
			{
				unityEvent2.RemoveAllListeners();
			}
			base.gameObject.SetActive(true);
			Image image = this.imageBadge;
			if (image != null)
			{
				image.gameObject.SetActive(false);
			}
			MissionTabTimer missionTabTimer = this.timer;
			if (missionTabTimer != null)
			{
				missionTabTimer.gameObject.SetActive(false);
			}
			MissionTabTimer missionTabTimer2 = this.timer;
			if (missionTabTimer2 != null)
			{
				missionTabTimer2.ResetState();
			}
			return this;
		}

		// Token: 0x040003C1 RID: 961
		[SerializeField]
		protected Button button;

		// Token: 0x040003C2 RID: 962
		[SerializeField]
		protected TMP_Text textName;

		// Token: 0x040003C3 RID: 963
		[SerializeField]
		protected Image imageBadge;

		// Token: 0x040003C4 RID: 964
		[SerializeField]
		protected MissionTabTimer timer;

		// Token: 0x040003C5 RID: 965
		[SerializeField]
		protected string id;

		// Token: 0x040003C6 RID: 966
		[SerializeField]
		protected UnityEvent<string> onClick;

		// Token: 0x040003C7 RID: 967
		protected UnityEvent<string> onInternalClick = new UnityEvent<string>();
	}
}
