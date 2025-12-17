using System;

namespace Axie
{
	// Token: 0x02001178 RID: 4472
	public abstract class LocalNotificationTrigger
	{
		// Token: 0x06008631 RID: 34353
		protected abstract bool CanTrigger(LocalNotificationInfo config);

		// Token: 0x06008632 RID: 34354
		protected abstract void Trigger(LocalNotificationInfo config);

		// Token: 0x06008633 RID: 34355 RVA: 0x00136DBA File Offset: 0x00134FBA
		public bool TryTrigger(LocalNotificationInfo config)
		{
			if (this.CanTrigger(config))
			{
				this.Trigger(config);
				return true;
			}
			return false;
		}
	}
}
