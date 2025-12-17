using System;
using System.Collections.Generic;
using UIManagement;

namespace Axie
{
	// Token: 0x02000A33 RID: 2611
	public class AppDotAxieDialog : BaseUIView
	{
		// Token: 0x06006498 RID: 25752 RVA: 0x000CA690 File Offset: 0x000C8890
		protected override void OnShown()
		{
			Utils.ShowCachedViews<Env.AppDotAxie.Shortcut, ShortcutView>(this.template, HttpConstants.Current.appDotAxie.shortcuts, this.views, delegate(ShortcutView view, Env.AppDotAxie.Shortcut shortcut)
			{
				view.Setup(shortcut);
			});
		}

		// Token: 0x0400266C RID: 9836
		public ShortcutView template;

		// Token: 0x0400266D RID: 9837
		public List<ShortcutView> views = new List<ShortcutView>();
	}
}
