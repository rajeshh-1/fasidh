using System;
using System.Collections.Generic;
using MobileConsole;

namespace Axie
{
	// Token: 0x020008AD RID: 2221
	[ExecutableCommand(name = "Unlock Items For Crafting")]
	public class UnlockItemsForCraftingDebugCommand : Command
	{
		// Token: 0x06005F75 RID: 24437 RVA: 0x000B7AD0 File Offset: 0x000B5CD0
		public override void Execute()
		{
			GameServerAPI.Dispatch(FluxActions.UnlockListItemsForTest(new List<string>
			{
				"moonshard",
				"slp",
				"crafting_exp",
				"ancient_crescent",
				"ancient_crescent_epic",
				"ancient_crescent_mystic",
				"moon_crystal",
				"lunar_blessing",
				"eclipse_stone"
			}, 1000000), delegate(FluxAction _)
			{
				new LoadUserDBJob().Start();
			});
			LogConsole.ToggleShow();
		}
	}
}
