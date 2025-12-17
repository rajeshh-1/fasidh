using System;
using Core;
using MobileConsole;

namespace Axie
{
	// Token: 0x020008AC RID: 2220
	[SettingCommand(name = "Log Settings")]
	public class LogSettings : Command
	{
		// Token: 0x06005F70 RID: 24432 RVA: 0x000B7A2C File Offset: 0x000B5C2C
		public override void InitDefaultVariableValue()
		{
			base.InitDefaultVariableValue();
			UnityLogSettings instance = UnityLogSettings.Instance;
			this.battle = instance.EnsureChannelSetting("AC").FilteredLogLevel;
		}

		// Token: 0x06005F71 RID: 24433 RVA: 0x000B7A5B File Offset: 0x000B5C5B
		public override void OnValueChanged(string varName)
		{
			base.OnValueChanged(varName);
			this.UpdateLogLevel();
		}

		// Token: 0x06005F72 RID: 24434 RVA: 0x000B7A6A File Offset: 0x000B5C6A
		public override void OnVariableValueLoaded()
		{
			this.UpdateLogLevel();
		}

		// Token: 0x06005F73 RID: 24435 RVA: 0x000B7A74 File Offset: 0x000B5C74
		private void UpdateLogLevel()
		{
			UnityLogSettings instance = UnityLogSettings.Instance;
			instance.EnsureChannelSetting("Battle").FilteredLogLevel = this.battle;
			instance.EnsureChannelSetting("WS").FilteredLogLevel = this.battle;
			instance.EnsureChannelSetting("AC").FilteredLogLevel = this.battle;
		}

		// Token: 0x04002084 RID: 8324
		public LogLevel battle;
	}
}
