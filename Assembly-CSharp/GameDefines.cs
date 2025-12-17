using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Axie;
using Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class GameDefines
{
	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x060001F4 RID: 500 RVA: 0x00008324 File Offset: 0x00006524
	public static float CardFocusScale
	{
		get
		{
			if (!Application.isMobilePlatform)
			{
				return 1.7f;
			}
			return 2f;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060001F5 RID: 501 RVA: 0x00008338 File Offset: 0x00006538
	public static float CardFocusUp
	{
		get
		{
			return (float)(Application.isMobilePlatform ? 320 : 154);
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000834E File Offset: 0x0000654E
	public static float CardCastScale
	{
		get
		{
			if (!Application.isMobilePlatform)
			{
				return 0.8f;
			}
			return 1f;
		}
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x060001F7 RID: 503 RVA: 0x00008362 File Offset: 0x00006562
	public static string[] AxiePartNames
	{
		get
		{
			return GameDefines.cacheAxiePartNames.ToArray<string>();
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000836E File Offset: 0x0000656E
	public static List<PartType> AxieParts
	{
		get
		{
			return GameDefines.cacheAxieParts.ToList<PartType>();
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000837A File Offset: 0x0000657A
	public static string[] AxieClassNames
	{
		get
		{
			return GameDefines.cacheAxieClassNames.ToArray<string>();
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060001FA RID: 506 RVA: 0x00008386 File Offset: 0x00006586
	public static List<AxieClass> AxieClasses
	{
		get
		{
			return GameDefines.cacheAxieClasses.ToList<AxieClass>();
		}
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060001FB RID: 507 RVA: 0x00008394 File Offset: 0x00006594
	public static List<string> DisplayableAttributes
	{
		get
		{
			if (GameDefines.cacheAttributes != null)
			{
				return GameDefines.cacheAttributes.ToList<string>();
			}
			GameDefines.cacheAttributes = (from address in Locator<AssetDB>.Instance.GetAddresses("card-tag")
			select Path.GetFileNameWithoutExtension(address)).ToList<string>();
			return GameDefines.cacheAttributes;
		}
	}

	// Token: 0x060001FC RID: 508 RVA: 0x000083F5 File Offset: 0x000065F5
	public static string ConvertClassToFormatedString(AxieClass axieClass)
	{
		return string.Concat(new string[]
		{
			"<color=",
			GameDefines.GetColorHexFromClass(axieClass),
			">",
			GameDefines.AxieClassNames[(int)axieClass].ToTitleCase(),
			"</color>"
		});
	}

	// Token: 0x060001FD RID: 509 RVA: 0x00008434 File Offset: 0x00006634
	public static string GetColorHexFromClass(AxieClass axieClass)
	{
		string result;
		switch (axieClass)
		{
		case AxieClass.Beast:
			result = "#ffb812";
			break;
		case AxieClass.Bug:
			result = "#ff5341";
			break;
		case AxieClass.Bird:
			result = "#ff8bbd";
			break;
		case AxieClass.Plant:
			result = "#6cc000";
			break;
		case AxieClass.Aquatic:
			result = "#00b8ce";
			break;
		case AxieClass.Reptile:
			result = "#dc8be4";
			break;
		case AxieClass.Mech:
			result = "#beceff";
			break;
		case AxieClass.Dawn:
			result = "#c6bdd4";
			break;
		case AxieClass.Dusk:
			result = "#129092";
			break;
		default:
			result = "#111111";
			break;
		}
		return result;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x000084BC File Offset: 0x000066BC
	public static string GetColorHexAxieBgFromClass(AxieClass axieClass)
	{
		string result;
		switch (axieClass)
		{
		case AxieClass.Beast:
			result = "#DC4343";
			break;
		case AxieClass.Bug:
			result = "#B9BD00";
			break;
		case AxieClass.Bird:
			result = "#009AF1";
			break;
		case AxieClass.Plant:
			result = "#F18200";
			break;
		case AxieClass.Aquatic:
			result = "#FF79A9";
			break;
		case AxieClass.Reptile:
			result = "#00B2BD";
			break;
		case AxieClass.Mech:
			result = "#789EA0";
			break;
		case AxieClass.Dawn:
			result = "#F5D62E";
			break;
		case AxieClass.Dusk:
			result = "#0F4841";
			break;
		default:
			result = "#ffffff";
			break;
		}
		return result;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00008544 File Offset: 0x00006744
	public static string GetColorHexFromRarity(Rarity rarity)
	{
		if (GameDefines.rarityColors.ContainsKey(rarity))
		{
			return GameDefines.rarityColors[rarity];
		}
		return "#ffffff";
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00008564 File Offset: 0x00006764
	public static string GetColorHexFromCardAttribute(string cardAttribute)
	{
		if (GameDefines.cardTagColors.ContainsKey(cardAttribute))
		{
			return GameDefines.cardTagColors[cardAttribute];
		}
		return "#ffffff";
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00008584 File Offset: 0x00006784
	public static Color ColorFromClass(AxieClass axieClass)
	{
		if (axieClass >= AxieClass.Beast && axieClass < (AxieClass)ColorConstants.AxieClassColors.Length)
		{
			return ColorConstants.AxieClassColors[(int)axieClass];
		}
		return ColorConstants.AxieClassColors[9];
	}

	// Token: 0x06000202 RID: 514 RVA: 0x000085BC File Offset: 0x000067BC
	public static string CreateFakeAxieId()
	{
		return string.Concat(new string[]
		{
			1.ToString(),
			"_",
			DateTime.UtcNow.ToUnixTimeS().ToString(),
			"_",
			GameServerAPI.LoginState.userID
		});
	}

	// Token: 0x040000E6 RID: 230
	public const string dataSalt = "eohteaxDtVBDcDfdJVUC";

	// Token: 0x040000E7 RID: 231
	public const int SaveVersion = 1;

	// Token: 0x040000E8 RID: 232
	public const float CardBaseWidth = 160f;

	// Token: 0x040000E9 RID: 233
	public const float CardBaseHeight = 250f;

	// Token: 0x040000EA RID: 234
	public const float CardTooltipWidth = 350f;

	// Token: 0x040000EB RID: 235
	public const float TooltipCardScaleInCollection = 1.4f;

	// Token: 0x040000EC RID: 236
	public const float TooltipCardScaleInBattle = 1.2f;

	// Token: 0x040000ED RID: 237
	public const int requestTimeout = 20;

	// Token: 0x040000EE RID: 238
	public const string DateTimeFormat = "MMM dd, yyyy HH:mm";

	// Token: 0x040000EF RID: 239
	public const float CardFocusScaleRevert = 1f;

	// Token: 0x040000F0 RID: 240
	public static readonly JsonSerializerSettings serializerSettings = new JsonSerializerSettings
	{
		NullValueHandling = NullValueHandling.Ignore,
		ContractResolver = new GameDefines.MyContractResolver(),
		Converters = new List<JsonConverter>
		{
			new StringEnumConverter(),
			new Axie.ColorConverter()
		}
	};

	// Token: 0x040000F1 RID: 241
	private static readonly IEnumerable<string> cacheAxiePartNames = from x in Enum.GetNames(typeof(PartType))
	where x != "None"
	select x;

	// Token: 0x040000F2 RID: 242
	private static readonly IEnumerable<PartType> cacheAxieParts = from PartType x in Enum.GetValues(typeof(PartType))
	where x != PartType.None
	select x;

	// Token: 0x040000F3 RID: 243
	private static readonly IEnumerable<string> cacheAxieClassNames = from x in Enum.GetNames(typeof(AxieClass))
	where x != "None"
	select x;

	// Token: 0x040000F4 RID: 244
	private static readonly IEnumerable<AxieClass> cacheAxieClasses = from AxieClass x in Enum.GetValues(typeof(AxieClass))
	where x != AxieClass.None
	select x;

	// Token: 0x040000F5 RID: 245
	private static List<string> cacheAttributes;

	// Token: 0x040000F6 RID: 246
	private static Dictionary<Rarity, string> rarityColors = new Dictionary<Rarity, string>
	{
		{
			Rarity.Common,
			"#B5A5A5"
		},
		{
			Rarity.Rare,
			"#8CC906"
		},
		{
			Rarity.Epic,
			"#1AB3E3"
		},
		{
			Rarity.Mystic,
			"#C373E9"
		}
	};

	// Token: 0x040000F7 RID: 247
	private static Dictionary<string, string> cardTagColors = new Dictionary<string, string>
	{
		{
			"AttackMelee",
			"#FB4A09"
		},
		{
			"AttackRanged",
			"#FB4A09"
		},
		{
			"Banish",
			"#2F6EFF"
		},
		{
			"Ethereal",
			"#4BFBFF"
		},
		{
			"Innate",
			"#BFFF44"
		},
		{
			"Power",
			"#FDA509"
		},
		{
			"Retain",
			"#20F68B"
		},
		{
			"Secret",
			"#DF25FF"
		},
		{
			"Skill",
			"#1ED626"
		},
		{
			"Unplayable",
			"#FC1E44"
		},
		{
			"Exile",
			"#4A7BED"
		},
		{
			"Unstable",
			"#6085DB"
		},
		{
			"Fade",
			"#35D0D4"
		},
		{
			"Degrade",
			"#22A0A3"
		}
	};

	// Token: 0x040000F8 RID: 248
	public static readonly Dictionary<TextAnchor, Vector2> AnchorVectors = new Dictionary<TextAnchor, Vector2>
	{
		{
			TextAnchor.UpperLeft,
			new Vector2(-1f, 1f)
		},
		{
			TextAnchor.UpperCenter,
			new Vector2(0f, 1f)
		},
		{
			TextAnchor.UpperRight,
			new Vector2(1f, 1f)
		},
		{
			TextAnchor.MiddleLeft,
			new Vector2(-1f, 0f)
		},
		{
			TextAnchor.MiddleCenter,
			new Vector2(0f, 0f)
		},
		{
			TextAnchor.MiddleRight,
			new Vector2(1f, 0f)
		},
		{
			TextAnchor.LowerLeft,
			new Vector2(-1f, -1f)
		},
		{
			TextAnchor.LowerCenter,
			new Vector2(0f, -1f)
		},
		{
			TextAnchor.LowerRight,
			new Vector2(1f, -1f)
		}
	};

	// Token: 0x0200005E RID: 94
	private class MyContractResolver : DefaultContractResolver
	{
		// Token: 0x06000205 RID: 517 RVA: 0x00008900 File Offset: 0x00006B00
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			return base.CreateProperty(member, memberSerialization);
		}
	}
}
