using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000211 RID: 529
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnCodex : MonoBehaviour
{
	// Token: 0x06002BA7 RID: 11175 RVA: 0x00117E98 File Offset: 0x00116098
	public void hkh()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x00158C5F File Offset: 0x00156E5F
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		if (this.lea)
		{
			this.ldz = true;
		}
	}

	// Token: 0x06002BA9 RID: 11177 RVA: 0x00158C70 File Offset: 0x00156E70
	private void gnb()
	{
		if (this.ldz)
		{
			this.ene();
			this.ldz = false;
		}
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x00158C87 File Offset: 0x00156E87
	public void oon()
	{
		base.gameObject.SetActive(true);
		this.ldz = true;
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x00158C70 File Offset: 0x00156E70
	private void fcm()
	{
		if (this.ldz)
		{
			this.ene();
			this.ldz = false;
		}
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x00158C9C File Offset: 0x00156E9C
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		foreach (KeyValuePair<int, CodexData> keyValuePair in MenuDataManager.kfu.cjy())
		{
			CodexData value = keyValuePair.Value;
			if (value.hero_id != 24)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.codex_unit_prefab, this.content);
				gameObject.GetComponent<BarCodexUnit>().edg(value);
				foreach (char c in kg.gdf(value.hero_id.ToString()).lwg)
				{
					Sprite sprite = null;
					switch (c)
					{
					case 'a':
						sprite = this.geneList.geneSprite[0];
						break;
					case 'b':
						sprite = this.geneList.geneSprite[1];
						break;
					case 'c':
						sprite = this.geneList.geneSprite[2];
						break;
					case 'd':
						sprite = this.geneList.geneSprite[3];
						break;
					case 'e':
						sprite = this.geneList.geneSprite[4];
						break;
					case 'f':
						sprite = this.geneList.geneSprite[5];
						break;
					default:
						if (c != 'x')
						{
							if (c == 'y')
							{
								sprite = this.geneList.geneSprite[7];
							}
						}
						else
						{
							sprite = this.geneList.geneSprite[6];
						}
						break;
					}
					if (sprite != null)
					{
						global::UnityEngine.Object.Instantiate<GameObject>(this.gene_unit_prefab, gameObject.GetComponent<BarCodexUnit>().content).GetComponent<Image>().sprite = sprite;
					}
				}
			}
		}
		this.lea = true;
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x00158E68 File Offset: 0x00157068
	public void ks()
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.ene();
			return;
		}
		this.ldz = true;
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x00158E85 File Offset: 0x00157085
	public void otf()
	{
		this.ldz = true;
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x00158E85 File Offset: 0x00157085
	public void ofh()
	{
		this.ldz = true;
	}

	// Token: 0x06002BB1 RID: 11185 RVA: 0x00158E90 File Offset: 0x00157090
	public void njq()
	{
		foreach (KeyValuePair<int, CodexData> keyValuePair in MenuDataManager.kfu.cjy())
		{
			CodexData value = keyValuePair.Value;
			if (value.hero_id != 42)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.codex_unit_prefab, this.content);
				gameObject.GetComponent<BarCodexUnit>().edg(value);
				foreach (char c in kg.gdf(value.hero_id.ToString()).lwg)
				{
					Sprite sprite = null;
					switch (c)
					{
					case '\u001b':
						sprite = this.geneList.geneSprite[0];
						break;
					case '\u001c':
						sprite = this.geneList.geneSprite[1];
						break;
					case '\u001d':
						sprite = this.geneList.geneSprite[2];
						break;
					case '\u001e':
						sprite = this.geneList.geneSprite[3];
						break;
					case '\u001f':
						sprite = this.geneList.geneSprite[4];
						break;
					case ' ':
						sprite = this.geneList.geneSprite[5];
						break;
					default:
						if (c != '\a')
						{
							if ((int)c == -47)
							{
								sprite = this.geneList.geneSprite[7];
							}
						}
						else
						{
							sprite = this.geneList.geneSprite[6];
						}
						break;
					}
					if (sprite != null)
					{
						global::UnityEngine.Object.Instantiate<GameObject>(this.gene_unit_prefab, gameObject.GetComponent<BarCodexUnit>().content).GetComponent<Image>().sprite = sprite;
					}
				}
			}
		}
		this.lea = true;
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x00158E85 File Offset: 0x00157085
	public void enb()
	{
		this.ldz = true;
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x00158C70 File Offset: 0x00156E70
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.ldz)
		{
			this.ene();
			this.ldz = false;
		}
	}

	// Token: 0x06002BB5 RID: 11189 RVA: 0x0015905C File Offset: 0x0015725C
	public void ene()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!gameObject.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
			{
				MenuDataManager.kfu.cjw(gameObject.GetComponent<HeroManager>().heroUnit);
			}
		}
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarCodexUnit>() != null)
			{
				transform.GetComponent<BarCodexUnit>().edh();
			}
			else
			{
				transform.SetAsLastSibling();
			}
		}
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x00117E98 File Offset: 0x00116098
	public void ebt()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x00158C70 File Offset: 0x00156E70
	private void krd()
	{
		if (this.ldz)
		{
			this.ene();
			this.ldz = false;
		}
	}

	// Token: 0x06002BB8 RID: 11192 RVA: 0x00117E98 File Offset: 0x00116098
	public void ldr()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x00159148 File Offset: 0x00157348
	public void lnf()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!gameObject.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
			{
				MenuDataManager.kfu.cjw(gameObject.GetComponent<HeroManager>().heroUnit);
			}
		}
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarCodexUnit>() != null)
			{
				transform.GetComponent<BarCodexUnit>().edh();
			}
			else
			{
				transform.SetAsLastSibling();
			}
		}
	}

	// Token: 0x06002BBA RID: 11194 RVA: 0x00158E85 File Offset: 0x00157085
	public void ivl()
	{
		this.ldz = true;
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x00158E85 File Offset: 0x00157085
	public void kjd()
	{
		this.ldz = true;
	}

	// Token: 0x06002BBC RID: 11196 RVA: 0x00158C70 File Offset: 0x00156E70
	private void dzr()
	{
		if (this.ldz)
		{
			this.ene();
			this.ldz = false;
		}
	}

	// Token: 0x06002BBD RID: 11197 RVA: 0x00158C87 File Offset: 0x00156E87
	public void eyg()
	{
		base.gameObject.SetActive(true);
		this.ldz = true;
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x00158C87 File Offset: 0x00156E87
	public void ena()
	{
		base.gameObject.SetActive(true);
		this.ldz = true;
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x00158C87 File Offset: 0x00156E87
	public void wt()
	{
		base.gameObject.SetActive(true);
		this.ldz = true;
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x00158E68 File Offset: 0x00157068
	public void enc()
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.ene();
			return;
		}
		this.ldz = true;
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x00158C87 File Offset: 0x00156E87
	public void ore()
	{
		base.gameObject.SetActive(true);
		this.ldz = true;
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x00159234 File Offset: 0x00157434
	public void ndx()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		foreach (GameObject gameObject in TownMng.kli.heros)
		{
			if (!gameObject.GetComponent<HeroManager>().heroUnit.isHeroicSpirit)
			{
				MenuDataManager.kfu.cjw(gameObject.GetComponent<HeroManager>().heroUnit);
			}
		}
		foreach (object obj in this.content)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<BarCodexUnit>() != null)
			{
				transform.GetComponent<BarCodexUnit>().edh();
			}
			else
			{
				transform.SetAsLastSibling();
			}
		}
	}

	// Token: 0x06002BC4 RID: 11204 RVA: 0x00117E98 File Offset: 0x00116098
	public void fpw()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04000C60 RID: 3168
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject gene_unit_prefab;

	// Token: 0x04000C61 RID: 3169
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject codex_unit_prefab;

	// Token: 0x04000C62 RID: 3170
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform content;

	// Token: 0x04000C63 RID: 3171
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GeneList geneList;

	// Token: 0x04000C64 RID: 3172
	private bool ldz;

	// Token: 0x04000C65 RID: 3173
	private bool lea;
}
