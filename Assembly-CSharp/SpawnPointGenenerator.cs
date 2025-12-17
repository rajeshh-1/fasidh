using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000089 RID: 137
public class SpawnPointGenenerator
{
	// Token: 0x060002BF RID: 703 RVA: 0x0000AC28 File Offset: 0x00008E28
	private static void Init()
	{
		SpawnPointGenenerator.coords = new List<Vector2>();
		SpawnPointGenenerator.coords.Add(new Vector2(2f, 0f));
		SpawnPointGenenerator.coords.Add(new Vector2(1f, 1f));
		SpawnPointGenenerator.coords.Add(new Vector2(1f, -1f));
		SpawnPointGenenerator.coords.Add(new Vector2(0f, 2f));
		SpawnPointGenenerator.coords.Add(new Vector2(0f, 0f));
		SpawnPointGenenerator.coords.Add(new Vector2(0f, -2f));
		SpawnPointGenenerator.coords.Add(new Vector2(-1f, 1f));
		SpawnPointGenenerator.coords.Add(new Vector2(-1f, -1f));
		SpawnPointGenenerator.coords.Add(new Vector2(-2f, 0f));
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x0000AD20 File Offset: 0x00008F20
	private static int LeftToRight(int position)
	{
		switch (position)
		{
		case 1:
		case 9:
			return 10 - position;
		case 2:
		case 7:
			return 9 - position;
		case 3:
		case 8:
			return 11 - position;
		}
		return position;
	}

	// Token: 0x0400017F RID: 383
	private static List<Vector2> coords;
}
