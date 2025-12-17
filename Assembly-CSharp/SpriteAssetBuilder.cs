using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.U2D;

// Token: 0x02000096 RID: 150
public class SpriteAssetBuilder
{
	// Token: 0x060002DB RID: 731 RVA: 0x0000B140 File Offset: 0x00009340
	public static void UpdateSpriteAsset(TMP_SpriteAsset spriteAsset, Sprite[] sprites)
	{
		if (sprites.Length == 0)
		{
			Debug.Log("Sprite Asset <color=#FFFF80>[" + spriteAsset.name + "]</color>'s atlas texture does not appear to have any sprites defined in it. Use the Unity Sprite Editor to define sprites for this texture.", spriteAsset.spriteSheet);
			return;
		}
		List<TMP_SpriteGlyph> spriteGlyphTable = spriteAsset.spriteGlyphTable;
		uint[] array = (from x in spriteGlyphTable
		select x.index).ToArray<uint>();
		List<uint> list = new List<uint>();
		uint num = (array.Length != 0) ? array.Last<uint>() : 0U;
		int num2 = 0;
		for (uint num3 = 0U; num3 < num; num3 += 1U)
		{
			uint num4 = array[num2];
			if (num3 == num4)
			{
				num2++;
			}
			else
			{
				list.Add(num3);
			}
		}
		for (int i = 0; i < sprites.Length; i++)
		{
			Sprite sprite = sprites[i];
			TMP_SpriteGlyph tmp_SpriteGlyph = spriteGlyphTable.FirstOrDefault((TMP_SpriteGlyph x) => x.sprite == sprite);
			if (tmp_SpriteGlyph != null)
			{
				if ((float)tmp_SpriteGlyph.glyphRect.x != sprite.rect.x || (float)tmp_SpriteGlyph.glyphRect.y != sprite.rect.y || (float)tmp_SpriteGlyph.glyphRect.width != sprite.rect.width || (float)tmp_SpriteGlyph.glyphRect.height != sprite.rect.height)
				{
					tmp_SpriteGlyph.glyphRect = new GlyphRect(sprite.rect);
				}
			}
			else
			{
				TMP_SpriteCharacter tmp_SpriteCharacter;
				if (spriteAsset.spriteCharacterTable != null && spriteAsset.spriteCharacterTable.Count > 0)
				{
					tmp_SpriteCharacter = spriteAsset.spriteCharacterTable.FirstOrDefault((TMP_SpriteCharacter x) => x.name == sprite.name);
					tmp_SpriteGlyph = ((tmp_SpriteCharacter != null) ? spriteGlyphTable[(int)tmp_SpriteCharacter.glyphIndex] : null);
					if (tmp_SpriteGlyph != null)
					{
						tmp_SpriteGlyph.sprite = sprite;
						if ((float)tmp_SpriteGlyph.glyphRect.x != sprite.rect.x || (float)tmp_SpriteGlyph.glyphRect.y != sprite.rect.y || (float)tmp_SpriteGlyph.glyphRect.width != sprite.rect.width || (float)tmp_SpriteGlyph.glyphRect.height != sprite.rect.height)
						{
							tmp_SpriteGlyph.glyphRect = new GlyphRect(sprite.rect);
						}
					}
				}
				tmp_SpriteGlyph = new TMP_SpriteGlyph();
				if (list.Count > 0)
				{
					tmp_SpriteGlyph.index = list[0];
					list.RemoveAt(0);
				}
				else
				{
					tmp_SpriteGlyph.index = (uint)spriteGlyphTable.Count;
				}
				tmp_SpriteGlyph.metrics = new GlyphMetrics(sprite.rect.width, sprite.rect.height, -sprite.pivot.x, sprite.rect.height - sprite.pivot.y, sprite.rect.width);
				tmp_SpriteGlyph.glyphRect = new GlyphRect(sprite.rect);
				tmp_SpriteGlyph.scale = 1f;
				tmp_SpriteGlyph.sprite = sprite;
				spriteGlyphTable.Add(tmp_SpriteGlyph);
				tmp_SpriteCharacter = new TMP_SpriteCharacter(65534U, tmp_SpriteGlyph);
				tmp_SpriteCharacter.name = sprite.name;
				tmp_SpriteCharacter.scale = 1f;
				spriteAsset.spriteCharacterTable.Add(tmp_SpriteCharacter);
			}
		}
		for (int j = 0; j < spriteAsset.spriteCharacterTable.Count; j++)
		{
			TMP_SpriteCharacter tmp_SpriteCharacter2 = spriteAsset.spriteCharacterTable[j];
			if (tmp_SpriteCharacter2.unicode == 0U)
			{
				tmp_SpriteCharacter2.unicode = 65534U;
			}
		}
		spriteAsset.SortGlyphTable();
		spriteAsset.UpdateLookupTables();
		TMPro_EventManager.ON_SPRITE_ASSET_PROPERTY_CHANGED(true, spriteAsset);
	}

	// Token: 0x060002DC RID: 732 RVA: 0x0000B584 File Offset: 0x00009784
	public static TMP_SpriteAsset CreateSpriteAsset(Texture2D target, Sprite[] sprites)
	{
		TMP_SpriteAsset tmp_SpriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
		tmp_SpriteAsset.spriteInfoList = new List<TMP_Sprite>();
		tmp_SpriteAsset.hashCode = TMP_TextUtilities.GetSimpleHashCode(tmp_SpriteAsset.name);
		List<TMP_SpriteGlyph> value = new List<TMP_SpriteGlyph>();
		List<TMP_SpriteCharacter> value2 = new List<TMP_SpriteCharacter>();
		if (target.GetType() == typeof(Texture2D))
		{
			tmp_SpriteAsset.spriteSheet = target;
			SpriteAssetBuilder.PopulateSpriteTables(target, ref value2, ref value, sprites);
			Type typeFromHandle = typeof(TMP_SpriteAsset);
			typeFromHandle.GetProperty("spriteCharacterTable").SetValue(tmp_SpriteAsset, value2);
			typeFromHandle.GetProperty("spriteGlyphTable").SetValue(tmp_SpriteAsset, value);
			SpriteAssetBuilder.AddDefaultMaterial(tmp_SpriteAsset);
		}
		else
		{
			target.GetType() == typeof(SpriteAtlas);
		}
		tmp_SpriteAsset.UpdateLookupTables();
		SpriteAssetBuilder.UpdateSpriteInfo(tmp_SpriteAsset, sprites);
		SpriteAssetBuilder.UpdateSpriteAsset(tmp_SpriteAsset, sprites);
		return tmp_SpriteAsset;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0000B64C File Offset: 0x0000984C
	private static void PopulateSpriteTables(Texture source, ref List<TMP_SpriteCharacter> spriteCharacterTable, ref List<TMP_SpriteGlyph> spriteGlyphTable, Sprite[] sprites)
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			Sprite sprite = sprites[i];
			TMP_SpriteGlyph tmp_SpriteGlyph = new TMP_SpriteGlyph();
			tmp_SpriteGlyph.index = (uint)i;
			tmp_SpriteGlyph.metrics = new GlyphMetrics(sprite.rect.width, sprite.rect.height, -sprite.pivot.x, sprite.rect.height - sprite.pivot.y, sprite.rect.width);
			tmp_SpriteGlyph.glyphRect = new GlyphRect(sprite.rect);
			tmp_SpriteGlyph.scale = 1f;
			tmp_SpriteGlyph.sprite = sprite;
			spriteGlyphTable.Add(tmp_SpriteGlyph);
			TMP_SpriteCharacter tmp_SpriteCharacter = new TMP_SpriteCharacter(65534U, tmp_SpriteGlyph);
			tmp_SpriteCharacter.name = sprite.name;
			tmp_SpriteCharacter.scale = 1f;
			spriteCharacterTable.Add(tmp_SpriteCharacter);
		}
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0000B734 File Offset: 0x00009934
	private static void PopulateSpriteTables(SpriteAtlas spriteAtlas, ref List<TMP_SpriteCharacter> spriteCharacterTable, ref List<TMP_SpriteGlyph> spriteGlyphTable)
	{
		Sprite[] array = new Sprite[spriteAtlas.spriteCount];
		spriteAtlas.GetSprites(array);
		for (int i = 0; i < array.Length; i++)
		{
			Sprite sprite = array[i];
			TMP_SpriteGlyph tmp_SpriteGlyph = new TMP_SpriteGlyph();
			tmp_SpriteGlyph.index = (uint)i;
			tmp_SpriteGlyph.metrics = new GlyphMetrics(sprite.textureRect.width, sprite.textureRect.height, -sprite.pivot.x, sprite.textureRect.height - sprite.pivot.y, sprite.textureRect.width);
			tmp_SpriteGlyph.glyphRect = new GlyphRect(sprite.textureRect);
			tmp_SpriteGlyph.scale = 1f;
			tmp_SpriteGlyph.sprite = sprite;
			spriteGlyphTable.Add(tmp_SpriteGlyph);
			TMP_SpriteCharacter tmp_SpriteCharacter = new TMP_SpriteCharacter(65534U, tmp_SpriteGlyph);
			tmp_SpriteCharacter.name = sprite.name;
			tmp_SpriteCharacter.scale = 1f;
			spriteCharacterTable.Add(tmp_SpriteCharacter);
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0000B834 File Offset: 0x00009A34
	private static void AddDefaultMaterial(TMP_SpriteAsset spriteAsset)
	{
		Material material = new Material(Shader.Find("TextMeshPro/Sprite"));
		material.SetTexture(ShaderUtilities.ID_MainTex, spriteAsset.spriteSheet);
		spriteAsset.material = material;
		material.hideFlags = HideFlags.HideInHierarchy;
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0000B870 File Offset: 0x00009A70
	private static List<TMP_Sprite> UpdateSpriteInfo(TMP_SpriteAsset spriteAsset, Sprite[] sprites)
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			Sprite sprite = sprites[i];
			int num = -1;
			if (spriteAsset.spriteInfoList.Count > i && spriteAsset.spriteInfoList[i].sprite != null)
			{
				num = spriteAsset.spriteInfoList.FindIndex((TMP_Sprite item) => item.sprite.GetInstanceID() == sprite.GetInstanceID());
			}
			TMP_Sprite tmp_Sprite = (num == -1) ? new TMP_Sprite() : spriteAsset.spriteInfoList[num];
			Rect rect = sprite.rect;
			tmp_Sprite.x = rect.x;
			tmp_Sprite.y = rect.y;
			tmp_Sprite.width = rect.width;
			tmp_Sprite.height = rect.height;
			Vector2 vector = new Vector2(0f - sprite.bounds.min.x / (sprite.bounds.extents.x * 2f), 0f - sprite.bounds.min.y / (sprite.bounds.extents.y * 2f));
			tmp_Sprite.pivot = new Vector2(0f - vector.x * rect.width, rect.height - vector.y * rect.height);
			if (num == -1)
			{
				int[] array = (from item in spriteAsset.spriteInfoList
				select item.id).ToArray<int>();
				int id = 0;
				int num2 = 0;
				while (num2 < array.Length && array[0] == 0)
				{
					if (num2 > 0 && array[num2] - array[num2 - 1] > 1)
					{
						id = array[num2 - 1] + 1;
						break;
					}
					id = num2 + 1;
					num2++;
				}
				tmp_Sprite.sprite = sprite;
				tmp_Sprite.name = sprite.name;
				tmp_Sprite.hashCode = TMP_TextUtilities.GetSimpleHashCode(tmp_Sprite.name);
				tmp_Sprite.id = id;
				tmp_Sprite.xAdvance = rect.width;
				tmp_Sprite.scale = 1f;
				tmp_Sprite.xOffset = tmp_Sprite.pivot.x;
				tmp_Sprite.yOffset = tmp_Sprite.pivot.y;
				spriteAsset.spriteInfoList.Add(tmp_Sprite);
				spriteAsset.spriteInfoList = (from s in spriteAsset.spriteInfoList
				orderby s.id
				select s).ToList<TMP_Sprite>();
			}
			else
			{
				spriteAsset.spriteInfoList[num] = tmp_Sprite;
			}
		}
		return spriteAsset.spriteInfoList;
	}
}
