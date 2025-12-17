using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000988 RID: 2440
	public class AxieGeneMap
	{
		// Token: 0x060062D8 RID: 25304 RVA: 0x000C3D8C File Offset: 0x000C1F8C
		public string GetBodyShape(int value)
		{
			string result;
			if (this.bodyShapes.TryGetValue(value, out result))
			{
				return result;
			}
			return "Normal";
		}

		// Token: 0x060062D9 RID: 25305 RVA: 0x000C3DB0 File Offset: 0x000C1FB0
		public string GetBodySkin(int value)
		{
			string result;
			if (this.bodySkins.TryGetValue(value, out result))
			{
				return result;
			}
			return string.Empty;
		}

		// Token: 0x060062DA RID: 25306 RVA: 0x000C3DD4 File Offset: 0x000C1FD4
		public string GetPartSkin(int value)
		{
			string result;
			if (this.partSkins.TryGetValue(value, out result))
			{
				return result;
			}
			return string.Empty;
		}

		// Token: 0x060062DB RID: 25307 RVA: 0x000C3DF8 File Offset: 0x000C1FF8
		public string GetBodyContribution(int value)
		{
			string result;
			if (this.bodyContributions.TryGetValue(value, out result))
			{
				return result;
			}
			return string.Empty;
		}

		// Token: 0x040024C9 RID: 9417
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public Dictionary<int, string> bodyShapes = new Dictionary<int, string>
		{
			{
				1,
				"Spiky"
			},
			{
				2,
				"Fuzzy"
			},
			{
				3,
				"Curly"
			},
			{
				256,
				"Sumo"
			},
			{
				257,
				"WetDog"
			},
			{
				384,
				"BigYak"
			}
		};

		// Token: 0x040024CA RID: 9418
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public Dictionary<int, string> bodySkins = new Dictionary<int, string>
		{
			{
				1,
				"Frosty"
			},
			{
				2,
				"Wavy"
			},
			{
				3,
				"Nightmare"
			}
		};

		// Token: 0x040024CB RID: 9419
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public Dictionary<int, string> partSkins = new Dictionary<int, string>
		{
			{
				1,
				"Mystic"
			},
			{
				2,
				"AgamoGenesis"
			},
			{
				3,
				"Japanese"
			},
			{
				4,
				"Xmas2018"
			},
			{
				5,
				"Xmas2019"
			},
			{
				6,
				"Summer2022"
			},
			{
				7,
				"Summer2022"
			},
			{
				8,
				"Summer2022"
			},
			{
				9,
				"Shiny2022"
			},
			{
				10,
				"Shiny2022"
			},
			{
				11,
				"Shiny2022"
			},
			{
				12,
				"Nightmare"
			},
			{
				13,
				"NightmareShiny"
			}
		};

		// Token: 0x040024CC RID: 9420
		[JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
		public Dictionary<int, string> bodyContributions = new Dictionary<int, string>
		{
			{
				1,
				"Origin"
			},
			{
				2,
				"MeoCorp"
			},
			{
				3,
				"MeoCorpII"
			}
		};
	}
}
