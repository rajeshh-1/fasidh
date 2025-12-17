using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Axie
{
	// Token: 0x02000C65 RID: 3173
	public class RuneFilterByExcludeRegexes : DataFilterRule<RuneInfo>
	{
		// Token: 0x06007043 RID: 28739 RVA: 0x000F24F0 File Offset: 0x000F06F0
		public override bool IsMatch(RuneInfo info)
		{
			return this.excludeRegexes == null || !this.excludeRegexes.Any((string regex) => Regex.IsMatch(info.Id, regex));
		}

		// Token: 0x04002E5C RID: 11868
		public string[] excludeRegexes;
	}
}
