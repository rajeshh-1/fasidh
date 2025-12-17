using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Notice
{
	// Token: 0x020012FC RID: 4860
	public class NoticeBubble_Delegation : NoticeBubble
	{
		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x06008E07 RID: 36359 RVA: 0x00151690 File Offset: 0x0014F890
		// (set) Token: 0x06008E08 RID: 36360 RVA: 0x00151698 File Offset: 0x0014F898
		public string AxiePackedId
		{
			get
			{
				return this._axiePackedId;
			}
			set
			{
				this._axiePackedId = value;
				base.IsDirty = true;
			}
		}

		// Token: 0x1700184A RID: 6218
		// (get) Token: 0x06008E09 RID: 36361 RVA: 0x001516A8 File Offset: 0x0014F8A8
		// (set) Token: 0x06008E0A RID: 36362 RVA: 0x001516B0 File Offset: 0x0014F8B0
		public AxieData AxieData { get; private set; }

		// Token: 0x06008E0B RID: 36363 RVA: 0x00151674 File Offset: 0x0014F874
		private void OnEnable()
		{
			base.IsDirty = true;
		}

		// Token: 0x06008E0C RID: 36364 RVA: 0x001516B9 File Offset: 0x0014F8B9
		protected override void Awake()
		{
			base.Awake();
			this._delegating.SafeActive(false);
			this._delegated.SafeActive(false);
		}

		// Token: 0x06008E0D RID: 36365 RVA: 0x001516DC File Offset: 0x0014F8DC
		protected override void Execute()
		{
			base.CanShow = false;
			if (this._axiePackedId.IsNotOk())
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			this.AxieData = GameServerAPI.AxiesData.Find(this._axiePackedId);
			AxieData axieData = this.AxieData;
			if (((axieData != null) ? axieData.ownership : null) != null && TimestampUtils.Offset_Milisecs(TimestampUtils.FromSeconds(this.AxieData.ownership.ExpiredTime), DateTime.UtcNow) > 0.0)
			{
				if (this.AxieData.IsDelegated())
				{
					this._imgIcon.SafeSprite(this._sprDelegatee);
					this._delegated.SafeActive(true);
					this._delegating.SafeActive(false);
					base.Animate = true;
					flag = true;
				}
				else if (this.AxieData.IsDelegating())
				{
					flag2 = true;
					this._delegating.SafeActive(true);
					this._delegated.SafeActive(false);
					base.Animate = false;
				}
				base.StopCoroutine(this.UpdateTime());
				base.StartCoroutine(this.UpdateTime());
			}
			base.CanShow = (flag || flag2);
		}

		// Token: 0x06008E0E RID: 36366 RVA: 0x001517ED File Offset: 0x0014F9ED
		private IEnumerator UpdateTime()
		{
			if (this.AxieData == null || this.AxieData.ownership == null)
			{
				yield break;
			}
			WaitForSeconds wait = new WaitForSeconds(0.3f);
			DateTime expiredTime = TimestampUtils.FromSeconds(this.AxieData.ownership.ExpiredTime);
			this._timeBG.SafeActive(false);
			while (base.gameObject.activeInHierarchy)
			{
				yield return wait;
				DateTime utcNow = DateTime.UtcNow;
				int num = (int)TimestampUtils.Offset_Milisecs(expiredTime, utcNow);
				if (!this.AxieData.IsDelegated() || num <= 0)
				{
					break;
				}
				int num2 = (int)TimestampUtils.Offset_Days(expiredTime, utcNow);
				int num3 = (int)TimestampUtils.Offset_Hours(expiredTime, utcNow);
				foreach (NoticeBubble_Delegation.TimeSprite timeSprite in this._delegateeSprites)
				{
					if (num3 <= timeSprite.hours)
					{
						this._imgIcon.SafeSprite(timeSprite.sprite);
						break;
					}
				}
				if (num2 <= 0)
				{
					this._messageTime = TimestampUtils.Format_Remaining(expiredTime, utcNow, " ", 2);
					if (this._messageTime != this._txtTime.text)
					{
						this._txtTime.text = TimestampUtils.Format_Remaining(expiredTime, utcNow, " ", 2);
						this.RebuildLayout_ForChildren((RectTransform)this._timeBG.parent, null);
					}
					this._timeBG.SafeActive(true);
				}
			}
			yield break;
		}

		// Token: 0x04004424 RID: 17444
		[SerializeField]
		private RectTransform _delegating;

		// Token: 0x04004425 RID: 17445
		[SerializeField]
		private RectTransform _delegated;

		// Token: 0x04004426 RID: 17446
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x04004427 RID: 17447
		[SerializeField]
		private Sprite _sprDelegator;

		// Token: 0x04004428 RID: 17448
		[SerializeField]
		private Sprite _sprDelegatee;

		// Token: 0x04004429 RID: 17449
		[SerializeField]
		private RectTransform _timeBG;

		// Token: 0x0400442A RID: 17450
		[SerializeField]
		private TMP_Text _txtTime;

		// Token: 0x0400442B RID: 17451
		[SerializeField]
		private List<NoticeBubble_Delegation.TimeSprite> _delegateeSprites;

		// Token: 0x0400442C RID: 17452
		private string _axiePackedId;

		// Token: 0x0400442D RID: 17453
		private string _messageTime;

		// Token: 0x020012FD RID: 4861
		[Serializable]
		public class TimeSprite
		{
			// Token: 0x0400442F RID: 17455
			public int hours;

			// Token: 0x04004430 RID: 17456
			public Sprite sprite;
		}
	}
}
