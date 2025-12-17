using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Axie
{
	// Token: 0x02000BA1 RID: 2977
	public class CharmFilterByExcludeRegexes : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C81 RID: 27777 RVA: 0x000E4CD0 File Offset: 0x000E2ED0
		public override bool IsMatch(CharmInfo info)
		{
			return this.excludeRegexes == null || !this.excludeRegexes.Any((string regex) => Regex.IsMatch(info.Id, regex));
		}

		// Token: 0x04002BB6 RID: 11190
		public string[] excludeRegexes;
	}
}
