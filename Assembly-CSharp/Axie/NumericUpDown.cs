using System;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x020011EB RID: 4587
	public class NumericUpDown : MonoBehaviour
	{
		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x0600883A RID: 34874 RVA: 0x0013CF4D File Offset: 0x0013B14D
		// (set) Token: 0x0600883B RID: 34875 RVA: 0x0013CF58 File Offset: 0x0013B158
		public int Min
		{
			get
			{
				return this._min;
			}
			set
			{
				if (this._min != value)
				{
					this._min = value;
					this.MinChanged();
				}
				if (this._min > this._value)
				{
					this._value = this._min;
					this.ValueChanged();
					this.ValueChangedEvent.Invoke();
				}
			}
		}

		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x0600883C RID: 34876 RVA: 0x0013CFA6 File Offset: 0x0013B1A6
		// (set) Token: 0x0600883D RID: 34877 RVA: 0x0013CFB0 File Offset: 0x0013B1B0
		public int Max
		{
			get
			{
				return this._max;
			}
			set
			{
				if (this._max != value)
				{
					this._max = value;
					this.MaxChanged();
				}
				if (this._max < this._value)
				{
					this._value = this._max;
					this.ValueChanged();
					this.ValueChangedEvent.Invoke();
				}
			}
		}

		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x0600883E RID: 34878 RVA: 0x0013CFFE File Offset: 0x0013B1FE
		// (set) Token: 0x0600883F RID: 34879 RVA: 0x0013D006 File Offset: 0x0013B206
		public int Step
		{
			get
			{
				return this._step;
			}
			set
			{
				this._step = value;
				this.StepChanged();
			}
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x06008840 RID: 34880 RVA: 0x0013D015 File Offset: 0x0013B215
		// (set) Token: 0x06008841 RID: 34881 RVA: 0x0013D01D File Offset: 0x0013B21D
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
				this.ValueChanged();
				this.ValueChangedEvent.Invoke();
			}
		}

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x06008842 RID: 34882 RVA: 0x0013D037 File Offset: 0x0013B237
		public bool CanIncrease
		{
			get
			{
				return this._value < this._max;
			}
		}

		// Token: 0x1700176C RID: 5996
		// (get) Token: 0x06008843 RID: 34883 RVA: 0x0013D047 File Offset: 0x0013B247
		public bool CanDecrease
		{
			get
			{
				return this._value > this._min;
			}
		}

		// Token: 0x1700176D RID: 5997
		// (get) Token: 0x06008844 RID: 34884 RVA: 0x0013D057 File Offset: 0x0013B257
		public bool IsReachedMax
		{
			get
			{
				return this._value == this._max;
			}
		}

		// Token: 0x1700176E RID: 5998
		// (get) Token: 0x06008845 RID: 34885 RVA: 0x0013D067 File Offset: 0x0013B267
		public bool IsReachedMin
		{
			get
			{
				return this._value == this._min;
			}
		}

		// Token: 0x1700176F RID: 5999
		// (get) Token: 0x06008846 RID: 34886 RVA: 0x0013D077 File Offset: 0x0013B277
		// (set) Token: 0x06008847 RID: 34887 RVA: 0x0013D07F File Offset: 0x0013B27F
		public Action ReachedMaxEvent { get; set; }

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x06008848 RID: 34888 RVA: 0x0013D088 File Offset: 0x0013B288
		// (set) Token: 0x06008849 RID: 34889 RVA: 0x0013D090 File Offset: 0x0013B290
		public Action ReachedMinEvent { get; set; }

		// Token: 0x0600884A RID: 34890 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void ValueChanged()
		{
		}

		// Token: 0x0600884B RID: 34891 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void MinChanged()
		{
		}

		// Token: 0x0600884C RID: 34892 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void MaxChanged()
		{
		}

		// Token: 0x0600884D RID: 34893 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void StepChanged()
		{
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x0600884E RID: 34894 RVA: 0x0013D099 File Offset: 0x0013B299
		// (set) Token: 0x0600884F RID: 34895 RVA: 0x0013D0A1 File Offset: 0x0013B2A1
		public UnityEvent ValueChangedEvent { get; private set; } = new UnityEvent();

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x06008850 RID: 34896 RVA: 0x0013D0AA File Offset: 0x0013B2AA
		// (set) Token: 0x06008851 RID: 34897 RVA: 0x0013D0B2 File Offset: 0x0013B2B2
		public UnityEvent ValueIncreaseEvent { get; private set; } = new UnityEvent();

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x06008852 RID: 34898 RVA: 0x0013D0BB File Offset: 0x0013B2BB
		// (set) Token: 0x06008853 RID: 34899 RVA: 0x0013D0C3 File Offset: 0x0013B2C3
		public UnityEvent ValueDecreaseEvent { get; private set; } = new UnityEvent();

		// Token: 0x06008854 RID: 34900 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void Refresh()
		{
		}

		// Token: 0x06008855 RID: 34901 RVA: 0x0013D0CC File Offset: 0x0013B2CC
		public void Increase()
		{
			if (this.IsReachedMax)
			{
				return;
			}
			this._value += this._step;
			if (this._value > this._max)
			{
				this._value = this._max;
			}
			this.ValueChanged();
			this.ValueIncreaseEvent.Invoke();
			this.ValueChangedEvent.Invoke();
			if (this.IsReachedMax)
			{
				Action reachedMaxEvent = this.ReachedMaxEvent;
				if (reachedMaxEvent == null)
				{
					return;
				}
				reachedMaxEvent();
			}
		}

		// Token: 0x06008856 RID: 34902 RVA: 0x0013D144 File Offset: 0x0013B344
		public void Decrease()
		{
			if (this.IsReachedMin)
			{
				return;
			}
			this._value -= this._step;
			if (this._value < this._min)
			{
				this._value = this._min;
			}
			this.ValueChanged();
			this.ValueDecreaseEvent.Invoke();
			this.ValueChangedEvent.Invoke();
			if (this.IsReachedMin)
			{
				Action reachedMinEvent = this.ReachedMinEvent;
				if (reachedMinEvent == null)
				{
					return;
				}
				reachedMinEvent();
			}
		}

		// Token: 0x04004086 RID: 16518
		protected int _min;

		// Token: 0x04004087 RID: 16519
		protected int _max = 1;

		// Token: 0x04004088 RID: 16520
		protected int _value;

		// Token: 0x04004089 RID: 16521
		protected int _step = 1;
	}
}
