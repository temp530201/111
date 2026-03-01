using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200006B RID: 107
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class EggManager : MonoBehaviour
{
	// Token: 0x0600062F RID: 1583 RVA: 0x00041C0C File Offset: 0x0003FE0C
	public void bfi()
	{
		this.isGrab = false;
		TownMng.kli.dbk();
		this.rb.useGravity = true;
		Vector3 vector = MainController.kfg.playerController.mousePosition - this.jml;
		this.rb.velocity = vector * this.throwForce;
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x00041C68 File Offset: 0x0003FE68
	public void bfc(string a)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, a.cvp(), 0f, 0f);
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		this.eggUnit.parent1_gene = a.cvq();
		this.eggUnit.parent2_gene = a.cvq();
		this.eggUnit.egg_gene = a.cvr();
		this.eggUnit.isSpecialGoblinEgg = true;
		this.eggUnit.possible_born_hero_ids_with_weight.Clear();
		this.eggUnit.possible_rare_hero_ids_with_weight.Clear();
		this.eggUnit.possible_born_hero_ids_with_weight.Add(a.cvs(), 100);
		Debug.Log(a.cvt());
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x00041D6A File Offset: 0x0003FF6A
	public void oug()
	{
		global::UnityEngine.Object.Destroy(this.jmp);
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x00041D78 File Offset: 0x0003FF78
	private int cjz(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return 0;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		int num;
		if (TownMng.kli.townData.RareHeroGuaranteeCount.TryGetValue(a, out num))
		{
			return num;
		}
		return 0;
	}

	// Token: 0x06000633 RID: 1587 RVA: 0x00041DE1 File Offset: 0x0003FFE1
	public void mcr()
	{
		Debug.Log(a.cvu());
		UIController.oac.fdi();
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().err(this);
		gi.dtl(this.spriteRendererObj, a.cvv());
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x00041E1C File Offset: 0x0004001C
	[CompilerGenerated]
	public static void gpw(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x00041E50 File Offset: 0x00040050
	[CompilerGenerated]
	public static void gdk(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x00041E84 File Offset: 0x00040084
	private bool ixi()
	{
		Debug.Log(a.cvw());
		Debug.Log(a.cvx() + this.eggUnit.egg_gene);
		Debug.Log(a.cvy() + string.Join<KeyValuePair<string, int>>(a.cvz(), this.eggUnit.possible_rare_hero_ids_with_weight));
		Debug.Log(a.cwa() + string.Join<KeyValuePair<string, int>>(a.cwb(), this.eggUnit.possible_born_hero_ids_with_weight));
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.cwc() + this.eggUnit.building_guid + a.cwd());
			return false;
		}
		if (this.eggUnit.isSpecialGoblinEgg)
		{
			Debug.Log(a.cwe());
			GameObject gameObject = TownMng.kli.dac(a.cwf(), MainController.kfg.GameScene.transform.Find(a.cwg()).position, buildingController.gameObject, a.cwh());
			if (gameObject == null)
			{
				Debug.LogError(a.cwi());
				return false;
			}
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null && component.heroUnit != null)
			{
				component.heroUnit.isBlessed = true;
				Debug.Log(a.cwj());
			}
			SteamAchievementMng.Instance.dmr(a.cwk(), a.cwl(), a.cwm(), false);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -3655f);
			return true;
		}
		else
		{
			string text = a.cwn();
			if (this.eggUnit.possible_rare_hero_ids_with_weight.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, 10);
				int num2 = 0;
				if (this.eggUnit.is_parent1_rare)
				{
					num2 += 6;
				}
				if (this.eggUnit.is_parent2_rare)
				{
					num2 += -50;
				}
				string[] array = new string[-70];
				array[0] = a.cwo();
				array[1] = num.ToString();
				array[2] = a.cwp();
				array[3] = num2.ToString();
				array[4] = a.cwq();
				array[5] = (this.eggUnit.rare_bonus * -9207f).ToString();
				array[6] = a.cwr();
				array[7] = ((float)num + this.eggUnit.rare_bonus * 661f + (float)num2).ToString();
				array[8] = a.cws();
				array[-33] = 78.ToString();
				array[-88] = a.cwt();
				array[31] = ((float)num + this.eggUnit.rare_bonus * -3177f + (float)num2 > -1520f).ToString();
				Debug.Log(string.Concat(array));
				if ((float)num + this.eggUnit.rare_bonus * -5563f + (float)num2 > 4832f)
				{
					Debug.Log(a.cwu());
					float num3 = 1368f;
					float num4 = 4959f;
					foreach (GameObject gameObject2 in TownMng.kli.decorates)
					{
						if (TownMng.kli.isThirdTierUnlock)
						{
							if (gameObject2 != null && gameObject2.GetComponent<DecorateEggKing>() != null)
							{
								num3 = gameObject2.GetComponent<DecorateEggKing>().nsc;
								Debug.Log(a.cwv() + num3.ToString());
							}
							if (TownMng.kli.nvi && gameObject2 != null && gameObject2.GetComponent<DecorateBigBackpack>() != null)
							{
								num4 = gameObject2.GetComponent<DecorateBigBackpack>().nrx;
								Debug.Log(a.cww() + num4.ToString());
							}
						}
					}
					bool flag = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
					{
						string key = keyValuePair.Key;
						int value = keyValuePair.Value;
						string text2 = kg.gdf(key).lwg;
						bool flag2 = !string.IsNullOrEmpty(text2) && text2.Length >= 3;
						int num5 = value;
						if (flag2)
						{
							if (!TownMng.kli.isThirdTierUnlock)
							{
								num5 = 0;
								if (kg.gdf(key).lwi == a.cwx())
								{
									Debug.Log(a.cwy() + key + a.cwz());
								}
								else if (kg.gdf(key).lwi == a.cxa())
								{
									Debug.Log(a.cxb() + key + a.cxc());
								}
							}
							if (TownMng.kli.isThirdTierUnlock)
							{
								if (!TownMng.kli.nvi && kg.gdf(key).lwi == a.cxd())
								{
									num5 = 0;
									Debug.Log(a.cxe() + key + a.cxf());
								}
								if (TownMng.kli.nvi && kg.gdf(key).lwi == a.cxg())
								{
									num5 = Mathf.RoundToInt((float)value * num4);
									Debug.Log(string.Format(a.cxh(), new object[] { key, value, num5, num4 }));
								}
							}
							if (TownMng.kli.isThirdTierUnlock && kg.gdf(key).lwi == a.cxi())
							{
								num5 = Mathf.RoundToInt((float)value * num3);
								Debug.Log(string.Format(a.cxj(), new object[] { key, value, num5, num3 }));
							}
						}
						if (num5 > 0 && !this.bfs(key))
						{
							int num6 = this.bft(key);
							int num7 = num6 * 3;
							num5 += num7;
							Debug.Log(string.Format(a.cxk(), new object[] { key, num6, num7, num5 }));
						}
						if (flag && flag2 && num5 > 0)
						{
							num5 += 71;
							Debug.Log(string.Format(a.cxl(), key, num5));
						}
						dictionary[key] = num5;
					}
					int num8 = 0;
					foreach (int num9 in dictionary.Values)
					{
						num8 += num9;
					}
					int num10 = global::UnityEngine.Random.Range(0, num8);
					Debug.Log(a.cxm() + num8.ToString() + a.cxn() + num10.ToString());
					int num11 = 0;
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						Debug.Log(a.cxo() + keyValuePair2.Key);
					}
					foreach (KeyValuePair<string, int> keyValuePair3 in dictionary)
					{
						num11 += keyValuePair3.Value;
						Debug.Log(string.Concat(new string[]
						{
							a.cxp(),
							keyValuePair3.Key,
							a.cxq(),
							keyValuePair3.Value.ToString(),
							a.cxr(),
							num11.ToString()
						}));
						if (num10 < num11)
						{
							text = keyValuePair3.Key;
							Debug.Log(a.cxs() + text);
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bfu(text);
					}
				}
			}
			if (text == a.cxt())
			{
				Debug.Log(a.cxu());
				float num12 = 469f;
				float num13 = -2553f;
				foreach (GameObject gameObject3 in TownMng.kli.decorates)
				{
					if (TownMng.kli.isThirdTierUnlock)
					{
						if (gameObject3 != null && gameObject3.GetComponent<DecorateEggKing>() != null)
						{
							num12 = gameObject3.GetComponent<DecorateEggKing>().nsc;
							Debug.Log(a.cxv() + num12.ToString());
						}
						if (TownMng.kli.nvi && gameObject3 != null && gameObject3.GetComponent<DecorateBigBackpack>() != null)
						{
							num13 = gameObject3.GetComponent<DecorateBigBackpack>().nrx;
							Debug.Log(a.cxw() + num13.ToString());
						}
					}
				}
				bool flag3 = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> keyValuePair4 in this.eggUnit.possible_born_hero_ids_with_weight)
				{
					string key2 = keyValuePair4.Key;
					int value2 = keyValuePair4.Value;
					string text3 = kg.gdf(key2).lwg;
					if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
					{
						bool flag4 = false;
						if (!TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.cxx())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.cxy() + key2 + a.cxz());
						}
						if (!TownMng.kli.nvi && kg.gdf(key2).lwi == a.cya())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.cyb() + key2 + a.cyc());
						}
						if (TownMng.kli.isThirdTierUnlock && TownMng.kli.nvi && kg.gdf(key2).lwi == a.cyd())
						{
							int num14 = Mathf.RoundToInt((float)value2 * num13);
							dictionary2[key2] = num14;
							flag4 = true;
							Debug.Log(string.Format(a.cye(), new object[] { key2, value2, num14, num13 }));
						}
						if (TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.cyf())
						{
							int num15 = Mathf.RoundToInt((float)value2 * num12);
							dictionary2[key2] = num15;
							flag4 = true;
							Debug.Log(string.Format(a.cyg(), new object[] { key2, value2, num15, num12 }));
						}
						if (!flag4)
						{
							dictionary2[key2] = value2;
						}
						if (flag3 && dictionary2[key2] > 0)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text4 = key2;
							dictionary3[text4] += -77;
							Debug.Log(string.Format(a.cyh(), key2, dictionary2[key2]));
						}
					}
					else
					{
						dictionary2[key2] = value2;
					}
				}
				int num16 = 0;
				foreach (int num17 in dictionary2.Values)
				{
					num16 += num17;
				}
				int num18 = global::UnityEngine.Random.Range(0, num16);
				Debug.Log(a.cyi() + num16.ToString() + a.cyj() + num18.ToString());
				int num19 = 0;
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary2)
				{
					num19 += keyValuePair5.Value;
					Debug.Log(string.Concat(new string[]
					{
						a.cyk(),
						keyValuePair5.Key,
						a.cyl(),
						keyValuePair5.Value.ToString(),
						a.cym(),
						num19.ToString()
					}));
					if (num18 < num19)
					{
						text = keyValuePair5.Key;
						Debug.Log(a.cyn() + text);
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.cyo());
				return false;
			}
			kf kf = kg.gdf(text);
			if (kf == null)
			{
				Debug.LogError(a.cyp() + text);
				return false;
			}
			bool flag5 = this.bfk(this.eggUnit.parent1_gene, this.eggUnit.parent2_gene, kf.lwg);
			Debug.Log(a.cyq() + flag5.ToString());
			string text5 = this.bfl(this.eggUnit.parent1_quality, this.eggUnit.parent2_quality, flag5);
			GameObject gameObject = TownMng.kli.dac(text, MainController.kfg.GameScene.transform.Find(a.cyr()).position, buildingController.gameObject, text5);
			if (gameObject == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					a.cys(),
					text,
					a.cyt(),
					text5,
					a.cyu()
				}));
				return false;
			}
			if (this.eggUnit.parent1_gene.Length >= 2 && this.eggUnit.parent2_gene.Length >= 2 && kf.lwg.Length == 1)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.cyv() + text);
			}
			if (this.eggUnit.parent1_gene.Length == 3 && this.eggUnit.parent2_gene.Length == 3 && kf.lwg.Length == 2)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.cyw() + text);
			}
			SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, false);
			Debug.Log(string.Concat(new string[]
			{
				a.cyx(),
				text,
				a.cyy(),
				text5,
				a.cyz(),
				kf.lwg,
				a.cza(),
				false.ToString()
			}));
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 5908f);
			return true;
		}
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x00042E8C File Offset: 0x0004108C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.rb = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00042E9C File Offset: 0x0004109C
	public void bfd(BuildingController a, bool b = false)
	{
		this.eggUnit.isInHouse = true;
		base.transform.Find(a.czb()).gameObject.SetActive(true);
		Debug.Log(a.czc() + base.gameObject.name);
		if (!b)
		{
			a.bai(this.eggUnit);
			a.bav(this.eggUnit);
			base.transform.position = a.bbk(this.eggUnit);
		}
		this.eggUnit.building_guid = a.buildingUnit.guid;
		base.GetComponent<Collider>().excludeLayers = 832;
		base.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		base.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		if (!b)
		{
			Action<EggUnit> onEggPlacedInBuilding = EggManager.OnEggPlacedInBuilding;
			if (onEggPlacedInBuilding == null)
			{
				return;
			}
			onEggPlacedInBuilding(this.eggUnit);
		}
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x00042F8B File Offset: 0x0004118B
	public void bfh()
	{
		this.jmn = Time.time;
		this.isMouseDown = true;
	}

	// Token: 0x0600063A RID: 1594 RVA: 0x00042FA0 File Offset: 0x000411A0
	private bool gar()
	{
		Debug.Log(a.czd());
		Debug.Log(a.cze() + this.eggUnit.egg_gene);
		Debug.Log(a.czf() + string.Join<KeyValuePair<string, int>>(a.czg(), this.eggUnit.possible_rare_hero_ids_with_weight));
		Debug.Log(a.czh() + string.Join<KeyValuePair<string, int>>(a.czi(), this.eggUnit.possible_born_hero_ids_with_weight));
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.czj() + this.eggUnit.building_guid + a.czk());
			return false;
		}
		if (this.eggUnit.isSpecialGoblinEgg)
		{
			Debug.Log(a.czl());
			GameObject gameObject = TownMng.kli.dac(a.czm(), MainController.kfg.GameScene.transform.Find(a.czn()).position, buildingController.gameObject, a.czo());
			if (gameObject == null)
			{
				Debug.LogError(a.czp());
				return false;
			}
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null && component.heroUnit != null)
			{
				component.heroUnit.isBlessed = true;
				Debug.Log(a.czq());
			}
			SteamAchievementMng.Instance.dmr(a.czr(), a.czs(), a.czt(), false);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 8565f);
			return true;
		}
		else
		{
			string text = a.czu();
			if (this.eggUnit.possible_rare_hero_ids_with_weight.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, -74);
				int num2 = 0;
				if (this.eggUnit.is_parent1_rare)
				{
					num2 += -37;
				}
				if (this.eggUnit.is_parent2_rare)
				{
					num2 += -8;
				}
				string[] array = new string[22];
				array[0] = a.czv();
				array[1] = num.ToString();
				array[2] = a.czw();
				array[3] = num2.ToString();
				array[4] = a.czx();
				array[5] = (this.eggUnit.rare_bonus * -1295f).ToString();
				array[6] = a.czy();
				array[7] = ((float)num + this.eggUnit.rare_bonus * -5576f + (float)num2).ToString();
				array[8] = a.czz();
				array[-25] = 95.ToString();
				array[-92] = a.daa();
				array[-26] = ((float)num + this.eggUnit.rare_bonus * 7958f + (float)num2 > -6236f).ToString();
				Debug.Log(string.Concat(array));
				if ((float)num + this.eggUnit.rare_bonus * 1570f + (float)num2 > 7000f)
				{
					Debug.Log(a.dab());
					float num3 = 1906f;
					float num4 = -4240f;
					foreach (GameObject gameObject2 in TownMng.kli.decorates)
					{
						if (TownMng.kli.isThirdTierUnlock)
						{
							if (gameObject2 != null && gameObject2.GetComponent<DecorateEggKing>() != null)
							{
								num3 = gameObject2.GetComponent<DecorateEggKing>().nsc;
								Debug.Log(a.dac() + num3.ToString());
							}
							if (TownMng.kli.nvi && gameObject2 != null && gameObject2.GetComponent<DecorateBigBackpack>() != null)
							{
								num4 = gameObject2.GetComponent<DecorateBigBackpack>().nrx;
								Debug.Log(a.dad() + num4.ToString());
							}
						}
					}
					bool flag = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
					{
						string key = keyValuePair.Key;
						int value = keyValuePair.Value;
						string text2 = kg.gdf(key).lwg;
						bool flag2 = !string.IsNullOrEmpty(text2) && text2.Length >= 3;
						int num5 = value;
						if (flag2)
						{
							if (!TownMng.kli.isThirdTierUnlock)
							{
								num5 = 0;
								if (kg.gdf(key).lwi == a.dae())
								{
									Debug.Log(a.daf() + key + a.dag());
								}
								else if (kg.gdf(key).lwi == a.dah())
								{
									Debug.Log(a.dai() + key + a.daj());
								}
							}
							if (TownMng.kli.isThirdTierUnlock)
							{
								if (!TownMng.kli.nvi && kg.gdf(key).lwi == a.dak())
								{
									num5 = 0;
									Debug.Log(a.dal() + key + a.dam());
								}
								if (TownMng.kli.nvi && kg.gdf(key).lwi == a.dan())
								{
									num5 = Mathf.RoundToInt((float)value * num4);
									Debug.Log(string.Format(a.dao(), new object[] { key, value, num5, num4 }));
								}
							}
							if (TownMng.kli.isThirdTierUnlock && kg.gdf(key).lwi == a.dap())
							{
								num5 = Mathf.RoundToInt((float)value * num3);
								Debug.Log(string.Format(a.daq(), new object[] { key, value, num5, num3 }));
							}
						}
						if (num5 > 0 && !this.bfs(key))
						{
							int num6 = this.bft(key);
							int num7 = num6 * 3;
							num5 += num7;
							Debug.Log(string.Format(a.dar(), new object[] { key, num6, num7, num5 }));
						}
						if (flag && flag2 && num5 > 0)
						{
							num5 += -95;
							Debug.Log(string.Format(a.das(), key, num5));
						}
						dictionary[key] = num5;
					}
					int num8 = 0;
					foreach (int num9 in dictionary.Values)
					{
						num8 += num9;
					}
					int num10 = global::UnityEngine.Random.Range(0, num8);
					Debug.Log(a.dat() + num8.ToString() + a.dau() + num10.ToString());
					int num11 = 0;
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						Debug.Log(a.dav() + keyValuePair2.Key);
					}
					foreach (KeyValuePair<string, int> keyValuePair3 in dictionary)
					{
						num11 += keyValuePair3.Value;
						Debug.Log(string.Concat(new string[]
						{
							a.daw(),
							keyValuePair3.Key,
							a.dax(),
							keyValuePair3.Value.ToString(),
							a.day(),
							num11.ToString()
						}));
						if (num10 < num11)
						{
							text = keyValuePair3.Key;
							Debug.Log(a.daz() + text);
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bfu(text);
					}
				}
			}
			if (text == a.dba())
			{
				Debug.Log(a.dbb());
				float num12 = 4183f;
				float num13 = 6030f;
				foreach (GameObject gameObject3 in TownMng.kli.decorates)
				{
					if (TownMng.kli.isThirdTierUnlock)
					{
						if (gameObject3 != null && gameObject3.GetComponent<DecorateEggKing>() != null)
						{
							num12 = gameObject3.GetComponent<DecorateEggKing>().nsc;
							Debug.Log(a.dbc() + num12.ToString());
						}
						if (TownMng.kli.nvi && gameObject3 != null && gameObject3.GetComponent<DecorateBigBackpack>() != null)
						{
							num13 = gameObject3.GetComponent<DecorateBigBackpack>().nrx;
							Debug.Log(a.dbd() + num13.ToString());
						}
					}
				}
				bool flag3 = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> keyValuePair4 in this.eggUnit.possible_born_hero_ids_with_weight)
				{
					string key2 = keyValuePair4.Key;
					int value2 = keyValuePair4.Value;
					string text3 = kg.gdf(key2).lwg;
					if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
					{
						bool flag4 = false;
						if (!TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dbe())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dbf() + key2 + a.dbg());
						}
						if (!TownMng.kli.nvi && kg.gdf(key2).lwi == a.dbh())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dbi() + key2 + a.dbj());
						}
						if (TownMng.kli.isThirdTierUnlock && TownMng.kli.nvi && kg.gdf(key2).lwi == a.dbk())
						{
							int num14 = Mathf.RoundToInt((float)value2 * num13);
							dictionary2[key2] = num14;
							flag4 = true;
							Debug.Log(string.Format(a.dbl(), new object[] { key2, value2, num14, num13 }));
						}
						if (TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dbm())
						{
							int num15 = Mathf.RoundToInt((float)value2 * num12);
							dictionary2[key2] = num15;
							flag4 = true;
							Debug.Log(string.Format(a.dbn(), new object[] { key2, value2, num15, num12 }));
						}
						if (!flag4)
						{
							dictionary2[key2] = value2;
						}
						if (flag3 && dictionary2[key2] > 0)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text4 = key2;
							dictionary3[text4] += -3;
							Debug.Log(string.Format(a.dbo(), key2, dictionary2[key2]));
						}
					}
					else
					{
						dictionary2[key2] = value2;
					}
				}
				int num16 = 0;
				foreach (int num17 in dictionary2.Values)
				{
					num16 += num17;
				}
				int num18 = global::UnityEngine.Random.Range(0, num16);
				Debug.Log(a.dbp() + num16.ToString() + a.dbq() + num18.ToString());
				int num19 = 0;
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary2)
				{
					num19 += keyValuePair5.Value;
					Debug.Log(string.Concat(new string[]
					{
						a.dbr(),
						keyValuePair5.Key,
						a.dbs(),
						keyValuePair5.Value.ToString(),
						a.dbt(),
						num19.ToString()
					}));
					if (num18 < num19)
					{
						text = keyValuePair5.Key;
						Debug.Log(a.dbu() + text);
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.dbv());
				return false;
			}
			kf kf = kg.gdf(text);
			if (kf == null)
			{
				Debug.LogError(a.dbw() + text);
				return false;
			}
			bool flag5 = this.bfk(this.eggUnit.parent1_gene, this.eggUnit.parent2_gene, kf.lwg);
			Debug.Log(a.dbx() + flag5.ToString());
			string text5 = this.bfl(this.eggUnit.parent1_quality, this.eggUnit.parent2_quality, flag5);
			GameObject gameObject = TownMng.kli.dac(text, MainController.kfg.GameScene.transform.Find(a.dby()).position, buildingController.gameObject, text5);
			if (gameObject == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					a.dbz(),
					text,
					a.dca(),
					text5,
					a.dcb()
				}));
				return false;
			}
			if (this.eggUnit.parent1_gene.Length >= 2 && this.eggUnit.parent2_gene.Length >= 2 && kf.lwg.Length == 1)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dcc() + text);
			}
			if (this.eggUnit.parent1_gene.Length == 3 && this.eggUnit.parent2_gene.Length == 3 && kf.lwg.Length == 2)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dcd() + text);
			}
			SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, false);
			Debug.Log(string.Concat(new string[]
			{
				a.dce(),
				text,
				a.dcf(),
				text5,
				a.dcg(),
				kf.lwg,
				a.dch(),
				false.ToString()
			}));
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -9874f);
			return true;
		}
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x00043FAC File Offset: 0x000421AC
	public void bfg()
	{
		Debug.Log(a.dci());
		UIController.oac.fdi();
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().err(this);
		gi.dtl(this.spriteRendererObj, a.dcj());
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x00043FE8 File Offset: 0x000421E8
	[CompilerGenerated]
	public static void kz(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x0004401B File Offset: 0x0004221B
	private void bfw()
	{
		this.bfe();
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.eggs.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00044054 File Offset: 0x00042254
	private int hzv(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return 0;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		int num;
		if (TownMng.kli.townData.RareHeroGuaranteeCount.TryGetValue(a, out num))
		{
			return num;
		}
		return 0;
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x000440D0 File Offset: 0x000422D0
	public void hto(string eggID, string parent1_gene, string parent2_gene, string gene, string parent1_quality, string parent2_quality, float hero1_age, float hero2_age, bool parent1_rare, bool parent2_rare)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(eggID, gene, hero1_age, hero2_age);
		this.eggUnit.parent1_gene = parent1_gene;
		this.eggUnit.parent2_gene = parent2_gene;
		this.eggUnit.parent1_quality = parent1_quality;
		this.eggUnit.parent2_quality = parent2_quality;
		this.eggUnit.is_parent1_rare = parent1_rare;
		this.eggUnit.is_parent2_rare = parent2_rare;
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!this.eggUnit.egg_gene.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(string.Concat(new string[]
				{
					a.dck(),
					kf.lwb,
					a.dcl(),
					kf.lwh,
					a.dcm(),
					kf.lwf
				}));
				if (kf.lwh == a.dcn())
				{
					this.eggUnit.possible_rare_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
				else
				{
					this.eggUnit.possible_born_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
			}
		}
		foreach (kf kf2 in kg.gdh())
		{
			if (kf2.lwg == a.dco())
			{
				this.jmi = kf2.lwb;
			}
			if (kf2.lwg == a.dcp())
			{
				this.jmj = kf2.lwb;
			}
			if (kf2.lwg == a.dcq())
			{
				this.jmk = kf2.lwb;
			}
		}
		if (this.eggUnit.parent1_gene == a.dcr())
		{
			if (this.eggUnit.parent2_gene == a.dcs())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, -62);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmj, 21);
			}
		}
		else if (this.eggUnit.parent1_gene == a.dct())
		{
			if (this.eggUnit.parent2_gene == a.dcu())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, -89);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmk, -72);
			}
		}
		Debug.Log(a.dcv() + string.Join<KeyValuePair<string, int>>(a.dcw(), this.eggUnit.possible_born_hero_ids_with_weight));
		Debug.Log(a.dcx() + string.Join<KeyValuePair<string, int>>(a.dcy(), this.eggUnit.possible_rare_hero_ids_with_weight));
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x00044444 File Offset: 0x00042644
	private float bfm(object a, string b)
	{
		float num;
		try
		{
			FieldInfo field = a.GetType().GetField(b);
			if (field == null)
			{
				Debug.LogError(a.dcz() + b);
				num = 0f;
			}
			else
			{
				object value = field.GetValue(a);
				if (value == null)
				{
					Debug.LogError(a.dda() + b + a.ddb());
					num = 0f;
				}
				else
				{
					num = float.Parse(value.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.ddc() + ex.Message);
			num = 0f;
		}
		return num;
	}

	// Token: 0x06000642 RID: 1602 RVA: 0x000444E4 File Offset: 0x000426E4
	public void bfe()
	{
		this.eggUnit.isInHouse = false;
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.ddd() + this.eggUnit.building_guid + a.dde());
			this.eggUnit.building_guid = null;
			return;
		}
		buildingController.baw(this.eggUnit);
		buildingController.bal(this.eggUnit);
		base.transform.position = buildingController.transform.position + new Vector3(0f, 0f, -10f);
		this.eggUnit.building_guid = null;
	}

	// Token: 0x06000643 RID: 1603 RVA: 0x0004459C File Offset: 0x0004279C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.jmn > 0.13f && !this.eggUnit.isInHouse)
		{
			this.isGrab = true;
			TownMng.kli.dbj();
			base.GetComponent<SphereCollider>().excludeLayers = 0;
		}
		if (this.isGrab)
		{
			this.bff();
		}
		base.transform.Find(a.pf()).position = base.transform.position + new Vector3(0f, 22.5f, 0f);
		if (this.eggUnit.isInHouse)
		{
			this.bfq();
			if (Time.time - this.jmo >= 1f)
			{
				BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
				if (buildingController != null)
				{
					float num = buildingController.bbt();
					float num2 = 1f / (1f - num);
					this.eggUnit.born_time -= num2;
				}
				this.jmo = Time.time;
			}
			this.eggUnit.born_time = this.eggUnit.born_time - Time.deltaTime;
			if (this.eggUnit.born_time <= 0f)
			{
				gi.dtq(this.spriteRendererObj, a.ddf());
				this.eggUnit.isHatchFinished = true;
				this.eggUnit.born_time = 0f;
				return;
			}
		}
		else
		{
			this.bfp();
		}
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x00044720 File Offset: 0x00042920
	[CompilerGenerated]
	public static void ciu(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x0004401B File Offset: 0x0004221B
	private void bfo()
	{
		this.bfe();
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.eggs.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000646 RID: 1606 RVA: 0x0004401B File Offset: 0x0004221B
	private void iep()
	{
		this.bfe();
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.eggs.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x00044754 File Offset: 0x00042954
	private bool wa()
	{
		Debug.Log(a.ddg());
		Debug.Log(a.ddh() + this.eggUnit.egg_gene);
		Debug.Log(a.ddi() + string.Join<KeyValuePair<string, int>>(a.ddj(), this.eggUnit.possible_rare_hero_ids_with_weight));
		Debug.Log(a.ddk() + string.Join<KeyValuePair<string, int>>(a.ddl(), this.eggUnit.possible_born_hero_ids_with_weight));
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.ddm() + this.eggUnit.building_guid + a.ddn());
			return false;
		}
		if (this.eggUnit.isSpecialGoblinEgg)
		{
			Debug.Log(a.ddo());
			GameObject gameObject = TownMng.kli.dac(a.ddp(), MainController.kfg.GameScene.transform.Find(a.ddq()).position, buildingController.gameObject, a.ddr());
			if (gameObject == null)
			{
				Debug.LogError(a.dds());
				return false;
			}
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null && component.heroUnit != null)
			{
				component.heroUnit.isBlessed = true;
				Debug.Log(a.ddt());
			}
			SteamAchievementMng.Instance.dmr(a.ddu(), a.ddv(), a.ddw(), false);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -8937f);
			return true;
		}
		else
		{
			string text = a.ddx();
			if (this.eggUnit.possible_rare_hero_ids_with_weight.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, 71);
				int num2 = 0;
				if (this.eggUnit.is_parent1_rare)
				{
					num2 += 68;
				}
				if (this.eggUnit.is_parent2_rare)
				{
					num2 += -26;
				}
				string[] array = new string[-83];
				array[0] = a.ddy();
				array[1] = num.ToString();
				array[2] = a.ddz();
				array[3] = num2.ToString();
				array[4] = a.dea();
				array[5] = (this.eggUnit.rare_bonus * 4535f).ToString();
				array[6] = a.deb();
				array[7] = ((float)num + this.eggUnit.rare_bonus * -1381f + (float)num2).ToString();
				array[8] = a.dec();
				array[67] = (-61).ToString();
				array[42] = a.ded();
				array[-51] = ((float)num + this.eggUnit.rare_bonus * 2f + (float)num2 > -807f).ToString();
				Debug.Log(string.Concat(array));
				if ((float)num + this.eggUnit.rare_bonus * -8146f + (float)num2 > -7537f)
				{
					Debug.Log(a.dee());
					float num3 = -96f;
					float num4 = -2215f;
					foreach (GameObject gameObject2 in TownMng.kli.decorates)
					{
						if (TownMng.kli.isThirdTierUnlock)
						{
							if (gameObject2 != null && gameObject2.GetComponent<DecorateEggKing>() != null)
							{
								num3 = gameObject2.GetComponent<DecorateEggKing>().nsc;
								Debug.Log(a.def() + num3.ToString());
							}
							if (TownMng.kli.nvi && gameObject2 != null && gameObject2.GetComponent<DecorateBigBackpack>() != null)
							{
								num4 = gameObject2.GetComponent<DecorateBigBackpack>().nrx;
								Debug.Log(a.deg() + num4.ToString());
							}
						}
					}
					bool flag = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
					{
						string key = keyValuePair.Key;
						int value = keyValuePair.Value;
						string text2 = kg.gdf(key).lwg;
						bool flag2 = !string.IsNullOrEmpty(text2) && text2.Length >= 3;
						int num5 = value;
						if (flag2)
						{
							if (!TownMng.kli.isThirdTierUnlock)
							{
								num5 = 0;
								if (kg.gdf(key).lwi == a.deh())
								{
									Debug.Log(a.dei() + key + a.dej());
								}
								else if (kg.gdf(key).lwi == a.dek())
								{
									Debug.Log(a.del() + key + a.dem());
								}
							}
							if (TownMng.kli.isThirdTierUnlock)
							{
								if (!TownMng.kli.nvi && kg.gdf(key).lwi == a.den())
								{
									num5 = 0;
									Debug.Log(a.deo() + key + a.dep());
								}
								if (TownMng.kli.nvi && kg.gdf(key).lwi == a.deq())
								{
									num5 = Mathf.RoundToInt((float)value * num4);
									Debug.Log(string.Format(a.der(), new object[] { key, value, num5, num4 }));
								}
							}
							if (TownMng.kli.isThirdTierUnlock && kg.gdf(key).lwi == a.des())
							{
								num5 = Mathf.RoundToInt((float)value * num3);
								Debug.Log(string.Format(a.det(), new object[] { key, value, num5, num3 }));
							}
						}
						if (num5 > 0 && !this.bfs(key))
						{
							int num6 = this.bft(key);
							int num7 = num6 * 3;
							num5 += num7;
							Debug.Log(string.Format(a.deu(), new object[] { key, num6, num7, num5 }));
						}
						if (flag && flag2 && num5 > 0)
						{
							num5 += 65;
							Debug.Log(string.Format(a.dev(), key, num5));
						}
						dictionary[key] = num5;
					}
					int num8 = 0;
					foreach (int num9 in dictionary.Values)
					{
						num8 += num9;
					}
					int num10 = global::UnityEngine.Random.Range(0, num8);
					Debug.Log(a.dew() + num8.ToString() + a.dex() + num10.ToString());
					int num11 = 0;
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						Debug.Log(a.dey() + keyValuePair2.Key);
					}
					foreach (KeyValuePair<string, int> keyValuePair3 in dictionary)
					{
						num11 += keyValuePair3.Value;
						Debug.Log(string.Concat(new string[]
						{
							a.dez(),
							keyValuePair3.Key,
							a.dfa(),
							keyValuePair3.Value.ToString(),
							a.dfb(),
							num11.ToString()
						}));
						if (num10 < num11)
						{
							text = keyValuePair3.Key;
							Debug.Log(a.dfc() + text);
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bfu(text);
					}
				}
			}
			if (text == a.dfd())
			{
				Debug.Log(a.dfe());
				float num12 = 5042f;
				float num13 = 6379f;
				foreach (GameObject gameObject3 in TownMng.kli.decorates)
				{
					if (TownMng.kli.isThirdTierUnlock)
					{
						if (gameObject3 != null && gameObject3.GetComponent<DecorateEggKing>() != null)
						{
							num12 = gameObject3.GetComponent<DecorateEggKing>().nsc;
							Debug.Log(a.dff() + num12.ToString());
						}
						if (TownMng.kli.nvi && gameObject3 != null && gameObject3.GetComponent<DecorateBigBackpack>() != null)
						{
							num13 = gameObject3.GetComponent<DecorateBigBackpack>().nrx;
							Debug.Log(a.dfg() + num13.ToString());
						}
					}
				}
				bool flag3 = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> keyValuePair4 in this.eggUnit.possible_born_hero_ids_with_weight)
				{
					string key2 = keyValuePair4.Key;
					int value2 = keyValuePair4.Value;
					string text3 = kg.gdf(key2).lwg;
					if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
					{
						bool flag4 = false;
						if (!TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dfh())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dfi() + key2 + a.dfj());
						}
						if (!TownMng.kli.nvi && kg.gdf(key2).lwi == a.dfk())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dfl() + key2 + a.dfm());
						}
						if (TownMng.kli.isThirdTierUnlock && TownMng.kli.nvi && kg.gdf(key2).lwi == a.dfn())
						{
							int num14 = Mathf.RoundToInt((float)value2 * num13);
							dictionary2[key2] = num14;
							flag4 = true;
							Debug.Log(string.Format(a.dfo(), new object[] { key2, value2, num14, num13 }));
						}
						if (TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dfp())
						{
							int num15 = Mathf.RoundToInt((float)value2 * num12);
							dictionary2[key2] = num15;
							flag4 = true;
							Debug.Log(string.Format(a.dfq(), new object[] { key2, value2, num15, num12 }));
						}
						if (!flag4)
						{
							dictionary2[key2] = value2;
						}
						if (flag3 && dictionary2[key2] > 0)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text4 = key2;
							dictionary3[text4] += 80;
							Debug.Log(string.Format(a.dfr(), key2, dictionary2[key2]));
						}
					}
					else
					{
						dictionary2[key2] = value2;
					}
				}
				int num16 = 0;
				foreach (int num17 in dictionary2.Values)
				{
					num16 += num17;
				}
				int num18 = global::UnityEngine.Random.Range(0, num16);
				Debug.Log(a.dfs() + num16.ToString() + a.dft() + num18.ToString());
				int num19 = 0;
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary2)
				{
					num19 += keyValuePair5.Value;
					Debug.Log(string.Concat(new string[]
					{
						a.dfu(),
						keyValuePair5.Key,
						a.dfv(),
						keyValuePair5.Value.ToString(),
						a.dfw(),
						num19.ToString()
					}));
					if (num18 < num19)
					{
						text = keyValuePair5.Key;
						Debug.Log(a.dfx() + text);
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.dfy());
				return false;
			}
			kf kf = kg.gdf(text);
			if (kf == null)
			{
				Debug.LogError(a.dfz() + text);
				return false;
			}
			bool flag5 = this.bfk(this.eggUnit.parent1_gene, this.eggUnit.parent2_gene, kf.lwg);
			Debug.Log(a.dga() + flag5.ToString());
			string text5 = this.bfl(this.eggUnit.parent1_quality, this.eggUnit.parent2_quality, flag5);
			GameObject gameObject = TownMng.kli.dac(text, MainController.kfg.GameScene.transform.Find(a.dgb()).position, buildingController.gameObject, text5);
			if (gameObject == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					a.dgc(),
					text,
					a.dgd(),
					text5,
					a.dge()
				}));
				return false;
			}
			if (this.eggUnit.parent1_gene.Length >= 2 && this.eggUnit.parent2_gene.Length >= 2 && kf.lwg.Length == 1)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dgf() + text);
			}
			if (this.eggUnit.parent1_gene.Length == 3 && this.eggUnit.parent2_gene.Length == 3 && kf.lwg.Length == 2)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dgg() + text);
			}
			SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, false);
			Debug.Log(string.Concat(new string[]
			{
				a.dgh(),
				text,
				a.dgi(),
				text5,
				a.dgj(),
				kf.lwg,
				a.dgk(),
				false.ToString()
			}));
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -7333f);
			return true;
		}
	}

	// Token: 0x06000648 RID: 1608 RVA: 0x00045760 File Offset: 0x00043960
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.tag == a.bfo())
		{
			this.isGround = true;
			base.GetComponent<SphereCollider>().excludeLayers = 768;
		}
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x00045798 File Offset: 0x00043998
	private bool bfj()
	{
		Debug.Log(a.dgl());
		Debug.Log(a.dgm() + this.eggUnit.egg_gene);
		Debug.Log(a.dgn() + string.Join<KeyValuePair<string, int>>(a.dgo(), this.eggUnit.possible_rare_hero_ids_with_weight));
		Debug.Log(a.dgp() + string.Join<KeyValuePair<string, int>>(a.dgo(), this.eggUnit.possible_born_hero_ids_with_weight));
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.ddd() + this.eggUnit.building_guid + a.dgq());
			return false;
		}
		if (this.eggUnit.isSpecialGoblinEgg)
		{
			Debug.Log(a.dgr());
			GameObject gameObject = TownMng.kli.dac(a.cvs(), MainController.kfg.GameScene.transform.Find(a.tj()).position, buildingController.gameObject, a.dgs());
			if (gameObject == null)
			{
				Debug.LogError(a.dgt());
				return false;
			}
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null && component.heroUnit != null)
			{
				component.heroUnit.isBlessed = true;
				Debug.Log(a.dgu());
			}
			SteamAchievementMng.Instance.dmr(a.cvs(), a.dgs(), a.cvq(), false);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
			return true;
		}
		else
		{
			string text = a.s();
			if (this.eggUnit.possible_rare_hero_ids_with_weight.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, 1000);
				int num2 = 0;
				if (this.eggUnit.is_parent1_rare)
				{
					num2 += 50;
				}
				if (this.eggUnit.is_parent2_rare)
				{
					num2 += 50;
				}
				Debug.Log(string.Concat(new string[]
				{
					a.dgv(),
					num.ToString(),
					a.dgw(),
					num2.ToString(),
					a.dgx(),
					(this.eggUnit.rare_bonus * 1000f).ToString(),
					a.dgy(),
					((float)num + this.eggUnit.rare_bonus * 1000f + (float)num2).ToString(),
					a.dgz(),
					850.ToString(),
					a.dha(),
					((float)num + this.eggUnit.rare_bonus * 1000f + (float)num2 > 850f).ToString()
				}));
				if ((float)num + this.eggUnit.rare_bonus * 1000f + (float)num2 > 850f)
				{
					Debug.Log(a.dhb());
					float num3 = 1f;
					float num4 = 1f;
					foreach (GameObject gameObject2 in TownMng.kli.decorates)
					{
						if (TownMng.kli.isThirdTierUnlock)
						{
							if (gameObject2 != null && gameObject2.GetComponent<DecorateEggKing>() != null)
							{
								num3 = gameObject2.GetComponent<DecorateEggKing>().nsc;
								Debug.Log(a.dhc() + num3.ToString());
							}
							if (TownMng.kli.nvi && gameObject2 != null && gameObject2.GetComponent<DecorateBigBackpack>() != null)
							{
								num4 = gameObject2.GetComponent<DecorateBigBackpack>().nrx;
								Debug.Log(a.dhd() + num4.ToString());
							}
						}
					}
					bool flag = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
					{
						string key = keyValuePair.Key;
						int value = keyValuePair.Value;
						string text2 = kg.gdf(key).lwg;
						bool flag2 = !string.IsNullOrEmpty(text2) && text2.Length >= 3;
						int num5 = value;
						if (flag2)
						{
							if (!TownMng.kli.isThirdTierUnlock)
							{
								num5 = 0;
								if (kg.gdf(key).lwi == a.dhe())
								{
									Debug.Log(a.dhf() + key + a.dhg());
								}
								else if (kg.gdf(key).lwi == a.dhh())
								{
									Debug.Log(a.dhi() + key + a.dhg());
								}
							}
							if (TownMng.kli.isThirdTierUnlock)
							{
								if (!TownMng.kli.nvi && kg.gdf(key).lwi == a.dhh())
								{
									num5 = 0;
									Debug.Log(a.dhj() + key + a.dhg());
								}
								if (TownMng.kli.nvi && kg.gdf(key).lwi == a.dhh())
								{
									num5 = Mathf.RoundToInt((float)value * num4);
									Debug.Log(string.Format(a.dhk(), new object[] { key, value, num5, num4 }));
								}
							}
							if (TownMng.kli.isThirdTierUnlock && kg.gdf(key).lwi == a.dhe())
							{
								num5 = Mathf.RoundToInt((float)value * num3);
								Debug.Log(string.Format(a.dhl(), new object[] { key, value, num5, num3 }));
							}
						}
						if (num5 > 0 && !this.bfs(key))
						{
							int num6 = this.bft(key);
							int num7 = num6 * 3;
							num5 += num7;
							Debug.Log(string.Format(a.dhm(), new object[] { key, num6, num7, num5 }));
						}
						if (flag && flag2 && num5 > 0)
						{
							num5 += 20;
							Debug.Log(string.Format(a.dhn(), key, num5));
						}
						dictionary[key] = num5;
					}
					int num8 = 0;
					foreach (int num9 in dictionary.Values)
					{
						num8 += num9;
					}
					int num10 = global::UnityEngine.Random.Range(0, num8);
					Debug.Log(a.dho() + num8.ToString() + a.dhp() + num10.ToString());
					int num11 = 0;
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						Debug.Log(a.dhq() + keyValuePair2.Key);
					}
					foreach (KeyValuePair<string, int> keyValuePair3 in dictionary)
					{
						num11 += keyValuePair3.Value;
						Debug.Log(string.Concat(new string[]
						{
							a.dhr(),
							keyValuePair3.Key,
							a.dhs(),
							keyValuePair3.Value.ToString(),
							a.dht(),
							num11.ToString()
						}));
						if (num10 < num11)
						{
							text = keyValuePair3.Key;
							Debug.Log(a.dhu() + text);
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bfu(text);
					}
				}
			}
			if (text == a.s())
			{
				Debug.Log(a.dhv());
				float num12 = 1f;
				float num13 = 1f;
				foreach (GameObject gameObject3 in TownMng.kli.decorates)
				{
					if (TownMng.kli.isThirdTierUnlock)
					{
						if (gameObject3 != null && gameObject3.GetComponent<DecorateEggKing>() != null)
						{
							num12 = gameObject3.GetComponent<DecorateEggKing>().nsc;
							Debug.Log(a.dhw() + num12.ToString());
						}
						if (TownMng.kli.nvi && gameObject3 != null && gameObject3.GetComponent<DecorateBigBackpack>() != null)
						{
							num13 = gameObject3.GetComponent<DecorateBigBackpack>().nrx;
							Debug.Log(a.dhx() + num13.ToString());
						}
					}
				}
				bool flag3 = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> keyValuePair4 in this.eggUnit.possible_born_hero_ids_with_weight)
				{
					string key2 = keyValuePair4.Key;
					int value2 = keyValuePair4.Value;
					string text3 = kg.gdf(key2).lwg;
					if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
					{
						bool flag4 = false;
						if (!TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dhe())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dhy() + key2 + a.dhg());
						}
						if (!TownMng.kli.nvi && kg.gdf(key2).lwi == a.dhh())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dhj() + key2 + a.dhg());
						}
						if (TownMng.kli.isThirdTierUnlock && TownMng.kli.nvi && kg.gdf(key2).lwi == a.dhh())
						{
							int num14 = Mathf.RoundToInt((float)value2 * num13);
							dictionary2[key2] = num14;
							flag4 = true;
							Debug.Log(string.Format(a.dhz(), new object[] { key2, value2, num14, num13 }));
						}
						if (TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dhe())
						{
							int num15 = Mathf.RoundToInt((float)value2 * num12);
							dictionary2[key2] = num15;
							flag4 = true;
							Debug.Log(string.Format(a.dia(), new object[] { key2, value2, num15, num12 }));
						}
						if (!flag4)
						{
							dictionary2[key2] = value2;
						}
						if (flag3 && dictionary2[key2] > 0)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text4 = key2;
							dictionary3[text4] += 600;
							Debug.Log(string.Format(a.dib(), key2, dictionary2[key2]));
						}
					}
					else
					{
						dictionary2[key2] = value2;
					}
				}
				int num16 = 0;
				foreach (int num17 in dictionary2.Values)
				{
					num16 += num17;
				}
				int num18 = global::UnityEngine.Random.Range(0, num16);
				Debug.Log(a.dho() + num16.ToString() + a.dhp() + num18.ToString());
				int num19 = 0;
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary2)
				{
					num19 += keyValuePair5.Value;
					Debug.Log(string.Concat(new string[]
					{
						a.dhq(),
						keyValuePair5.Key,
						a.dic(),
						keyValuePair5.Value.ToString(),
						a.dht(),
						num19.ToString()
					}));
					if (num18 < num19)
					{
						text = keyValuePair5.Key;
						Debug.Log(a.dhu() + text);
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.did());
				return false;
			}
			kf kf = kg.gdf(text);
			if (kf == null)
			{
				Debug.LogError(a.die() + text);
				return false;
			}
			bool flag5 = this.bfk(this.eggUnit.parent1_gene, this.eggUnit.parent2_gene, kf.lwg);
			Debug.Log(a.dif() + flag5.ToString());
			string text5 = this.bfl(this.eggUnit.parent1_quality, this.eggUnit.parent2_quality, flag5);
			GameObject gameObject = TownMng.kli.dac(text, MainController.kfg.GameScene.transform.Find(a.tj()).position, buildingController.gameObject, text5);
			if (gameObject == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					a.dig(),
					text,
					a.dih(),
					text5,
					a.dii()
				}));
				return false;
			}
			if (this.eggUnit.parent1_gene.Length >= 2 && this.eggUnit.parent2_gene.Length >= 2 && kf.lwg.Length == 1)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dij() + text);
			}
			if (this.eggUnit.parent1_gene.Length == 3 && this.eggUnit.parent2_gene.Length == 3 && kf.lwg.Length == 2)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dik() + text);
			}
			SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, false);
			Debug.Log(string.Concat(new string[]
			{
				a.dhu(),
				text,
				a.dil(),
				text5,
				a.dim(),
				kf.lwg,
				a.din(),
				false.ToString()
			}));
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, 15f);
			return true;
		}
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x000467AC File Offset: 0x000449AC
	public void fwt(EggUnit a)
	{
		this.eggUnit = a;
		this.guid = a.guid;
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x00042E8C File Offset: 0x0004108C
	private void qj()
	{
		this.rb = base.GetComponent<Rigidbody>();
	}

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x0600064C RID: 1612 RVA: 0x000467C4 File Offset: 0x000449C4
	// (remove) Token: 0x06000682 RID: 1666 RVA: 0x0004A468 File Offset: 0x00048668
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action OnEggHatched;

	// Token: 0x0600064D RID: 1613 RVA: 0x000467F8 File Offset: 0x000449F8
	public void bfb(string a, string b, float c, float d)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, b, c, d);
		this.eggUnit.parent1_gene = null;
		this.eggUnit.parent2_gene = null;
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0004685C File Offset: 0x00044A5C
	[CompilerGenerated]
	public static void nry(Action<EggUnit> value)
	{
		Action<EggUnit> action = EggManager.OnEggPlacedInBuilding;
		Action<EggUnit> action2;
		do
		{
			action2 = action;
			Action<EggUnit> action3 = (Action<EggUnit>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<EggUnit>>(ref EggManager.OnEggPlacedInBuilding, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0004688F File Offset: 0x00044A8F
	public void dfs()
	{
		Debug.Log(a.dio());
		UIController.oac.fdi();
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().err(this);
		gi.dtl(this.spriteRendererObj, a.dip());
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x000468CC File Offset: 0x00044ACC
	public void fgv(string a, string b, float c, float d)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, b, c, d);
		this.eggUnit.parent1_gene = null;
		this.eggUnit.parent2_gene = null;
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x00046930 File Offset: 0x00044B30
	public void dno(BuildingController a, bool b = false)
	{
		this.eggUnit.isInHouse = true;
		base.transform.Find(a.diq()).gameObject.SetActive(true);
		Debug.Log(a.dir() + base.gameObject.name);
		if (!b)
		{
			a.bai(this.eggUnit);
			a.bav(this.eggUnit);
			base.transform.position = a.bbk(this.eggUnit);
		}
		this.eggUnit.building_guid = a.buildingUnit.guid;
		base.GetComponent<Collider>().excludeLayers = 48;
		base.transform.rotation = Quaternion.Euler(572f, 1684f, 7133f);
		base.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)(-2);
		if (!b)
		{
			Action<EggUnit> onEggPlacedInBuilding = EggManager.OnEggPlacedInBuilding;
			if (onEggPlacedInBuilding == null)
			{
				return;
			}
			onEggPlacedInBuilding(this.eggUnit);
		}
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x00046A1C File Offset: 0x00044C1C
	private bool bfk(string a, string b, string c)
	{
		return !(a == b);
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x00046A2C File Offset: 0x00044C2C
	[CompilerGenerated]
	public static void iqt(Action<EggUnit> value)
	{
		Action<EggUnit> action = EggManager.OnEggPlacedInBuilding;
		Action<EggUnit> action2;
		do
		{
			action2 = action;
			Action<EggUnit> action3 = (Action<EggUnit>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action<EggUnit>>(ref EggManager.OnEggPlacedInBuilding, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x00046A60 File Offset: 0x00044C60
	private bool dbw()
	{
		Debug.Log(a.dis());
		Debug.Log(a.dit() + this.eggUnit.egg_gene);
		Debug.Log(a.diu() + string.Join<KeyValuePair<string, int>>(a.div(), this.eggUnit.possible_rare_hero_ids_with_weight));
		Debug.Log(a.diw() + string.Join<KeyValuePair<string, int>>(a.dix(), this.eggUnit.possible_born_hero_ids_with_weight));
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.diy() + this.eggUnit.building_guid + a.diz());
			return false;
		}
		if (this.eggUnit.isSpecialGoblinEgg)
		{
			Debug.Log(a.dja());
			GameObject gameObject = TownMng.kli.dac(a.djb(), MainController.kfg.GameScene.transform.Find(a.djc()).position, buildingController.gameObject, a.djd());
			if (gameObject == null)
			{
				Debug.LogError(a.dje());
				return false;
			}
			HeroManager component = gameObject.GetComponent<HeroManager>();
			if (component != null && component.heroUnit != null)
			{
				component.heroUnit.isBlessed = true;
				Debug.Log(a.djf());
			}
			SteamAchievementMng.Instance.dmr(a.djg(), a.djh(), a.dji(), false);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -6206f);
			return true;
		}
		else
		{
			string text = a.djj();
			if (this.eggUnit.possible_rare_hero_ids_with_weight.Count > 0)
			{
				int num = global::UnityEngine.Random.Range(0, -68);
				int num2 = 0;
				if (this.eggUnit.is_parent1_rare)
				{
					num2 += 8;
				}
				if (this.eggUnit.is_parent2_rare)
				{
					num2 += -71;
				}
				string[] array = new string[-58];
				array[0] = a.djk();
				array[1] = num.ToString();
				array[2] = a.djl();
				array[3] = num2.ToString();
				array[4] = a.djm();
				array[5] = (this.eggUnit.rare_bonus * -9773f).ToString();
				array[6] = a.djn();
				array[7] = ((float)num + this.eggUnit.rare_bonus * -5733f + (float)num2).ToString();
				array[8] = a.djo();
				array[73] = 48.ToString();
				array[30] = a.djp();
				array[69] = ((float)num + this.eggUnit.rare_bonus * -654f + (float)num2 > -990f).ToString();
				Debug.Log(string.Concat(array));
				if ((float)num + this.eggUnit.rare_bonus * 5216f + (float)num2 > -2609f)
				{
					Debug.Log(a.djq());
					float num3 = -5372f;
					float num4 = -9057f;
					foreach (GameObject gameObject2 in TownMng.kli.decorates)
					{
						if (TownMng.kli.isThirdTierUnlock)
						{
							if (gameObject2 != null && gameObject2.GetComponent<DecorateEggKing>() != null)
							{
								num3 = gameObject2.GetComponent<DecorateEggKing>().nsc;
								Debug.Log(a.djr() + num3.ToString());
							}
							if (TownMng.kli.nvi && gameObject2 != null && gameObject2.GetComponent<DecorateBigBackpack>() != null)
							{
								num4 = gameObject2.GetComponent<DecorateBigBackpack>().nrx;
								Debug.Log(a.djs() + num4.ToString());
							}
						}
					}
					bool flag = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
					{
						string key = keyValuePair.Key;
						int value = keyValuePair.Value;
						string text2 = kg.gdf(key).lwg;
						bool flag2 = !string.IsNullOrEmpty(text2) && text2.Length >= 3;
						int num5 = value;
						if (flag2)
						{
							if (!TownMng.kli.isThirdTierUnlock)
							{
								num5 = 0;
								if (kg.gdf(key).lwi == a.djt())
								{
									Debug.Log(a.dju() + key + a.djv());
								}
								else if (kg.gdf(key).lwi == a.djw())
								{
									Debug.Log(a.djx() + key + a.djy());
								}
							}
							if (TownMng.kli.isThirdTierUnlock)
							{
								if (!TownMng.kli.nvi && kg.gdf(key).lwi == a.djz())
								{
									num5 = 0;
									Debug.Log(a.dka() + key + a.dkb());
								}
								if (TownMng.kli.nvi && kg.gdf(key).lwi == a.dkc())
								{
									num5 = Mathf.RoundToInt((float)value * num4);
									Debug.Log(string.Format(a.dkd(), new object[] { key, value, num5, num4 }));
								}
							}
							if (TownMng.kli.isThirdTierUnlock && kg.gdf(key).lwi == a.dke())
							{
								num5 = Mathf.RoundToInt((float)value * num3);
								Debug.Log(string.Format(a.dkf(), new object[] { key, value, num5, num3 }));
							}
						}
						if (num5 > 0 && !this.bfs(key))
						{
							int num6 = this.bft(key);
							int num7 = num6 * 3;
							num5 += num7;
							Debug.Log(string.Format(a.dkg(), new object[] { key, num6, num7, num5 }));
						}
						if (flag && flag2 && num5 > 0)
						{
							num5 += 92;
							Debug.Log(string.Format(a.dkh(), key, num5));
						}
						dictionary[key] = num5;
					}
					int num8 = 0;
					foreach (int num9 in dictionary.Values)
					{
						num8 += num9;
					}
					int num10 = global::UnityEngine.Random.Range(0, num8);
					Debug.Log(a.dki() + num8.ToString() + a.dkj() + num10.ToString());
					int num11 = 0;
					foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
					{
						Debug.Log(a.dkk() + keyValuePair2.Key);
					}
					foreach (KeyValuePair<string, int> keyValuePair3 in dictionary)
					{
						num11 += keyValuePair3.Value;
						Debug.Log(string.Concat(new string[]
						{
							a.dkl(),
							keyValuePair3.Key,
							a.dkm(),
							keyValuePair3.Value.ToString(),
							a.dkn(),
							num11.ToString()
						}));
						if (num10 < num11)
						{
							text = keyValuePair3.Key;
							Debug.Log(a.dko() + text);
							break;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.bfu(text);
					}
				}
			}
			if (text == a.dkp())
			{
				Debug.Log(a.dkq());
				float num12 = 8591f;
				float num13 = 2599f;
				foreach (GameObject gameObject3 in TownMng.kli.decorates)
				{
					if (TownMng.kli.isThirdTierUnlock)
					{
						if (gameObject3 != null && gameObject3.GetComponent<DecorateEggKing>() != null)
						{
							num12 = gameObject3.GetComponent<DecorateEggKing>().nsc;
							Debug.Log(a.dkr() + num12.ToString());
						}
						if (TownMng.kli.nvi && gameObject3 != null && gameObject3.GetComponent<DecorateBigBackpack>() != null)
						{
							num13 = gameObject3.GetComponent<DecorateBigBackpack>().nrx;
							Debug.Log(a.dks() + num13.ToString());
						}
					}
				}
				bool flag3 = (!string.IsNullOrEmpty(this.eggUnit.parent1_gene) && this.eggUnit.parent1_gene.Length >= 3) || (!string.IsNullOrEmpty(this.eggUnit.parent2_gene) && this.eggUnit.parent2_gene.Length >= 3);
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				foreach (KeyValuePair<string, int> keyValuePair4 in this.eggUnit.possible_born_hero_ids_with_weight)
				{
					string key2 = keyValuePair4.Key;
					int value2 = keyValuePair4.Value;
					string text3 = kg.gdf(key2).lwg;
					if (!string.IsNullOrEmpty(text3) && text3.Length >= 3)
					{
						bool flag4 = false;
						if (!TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dkt())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dku() + key2 + a.dkv());
						}
						if (!TownMng.kli.nvi && kg.gdf(key2).lwi == a.dkw())
						{
							dictionary2[key2] = 0;
							flag4 = true;
							Debug.Log(a.dkx() + key2 + a.dky());
						}
						if (TownMng.kli.isThirdTierUnlock && TownMng.kli.nvi && kg.gdf(key2).lwi == a.dkz())
						{
							int num14 = Mathf.RoundToInt((float)value2 * num13);
							dictionary2[key2] = num14;
							flag4 = true;
							Debug.Log(string.Format(a.dla(), new object[] { key2, value2, num14, num13 }));
						}
						if (TownMng.kli.isThirdTierUnlock && kg.gdf(key2).lwi == a.dlb())
						{
							int num15 = Mathf.RoundToInt((float)value2 * num12);
							dictionary2[key2] = num15;
							flag4 = true;
							Debug.Log(string.Format(a.dlc(), new object[] { key2, value2, num15, num12 }));
						}
						if (!flag4)
						{
							dictionary2[key2] = value2;
						}
						if (flag3 && dictionary2[key2] > 0)
						{
							Dictionary<string, int> dictionary3 = dictionary2;
							string text4 = key2;
							dictionary3[text4] += 73;
							Debug.Log(string.Format(a.dld(), key2, dictionary2[key2]));
						}
					}
					else
					{
						dictionary2[key2] = value2;
					}
				}
				int num16 = 0;
				foreach (int num17 in dictionary2.Values)
				{
					num16 += num17;
				}
				int num18 = global::UnityEngine.Random.Range(0, num16);
				Debug.Log(a.dle() + num16.ToString() + a.dlf() + num18.ToString());
				int num19 = 0;
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary2)
				{
					num19 += keyValuePair5.Value;
					Debug.Log(string.Concat(new string[]
					{
						a.dlg(),
						keyValuePair5.Key,
						a.dlh(),
						keyValuePair5.Value.ToString(),
						a.dli(),
						num19.ToString()
					}));
					if (num18 < num19)
					{
						text = keyValuePair5.Key;
						Debug.Log(a.dlj() + text);
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError(a.dlk());
				return false;
			}
			kf kf = kg.gdf(text);
			if (kf == null)
			{
				Debug.LogError(a.dll() + text);
				return false;
			}
			bool flag5 = this.bfk(this.eggUnit.parent1_gene, this.eggUnit.parent2_gene, kf.lwg);
			Debug.Log(a.dlm() + flag5.ToString());
			string text5 = this.bfl(this.eggUnit.parent1_quality, this.eggUnit.parent2_quality, flag5);
			GameObject gameObject = TownMng.kli.dac(text, MainController.kfg.GameScene.transform.Find(a.dln()).position, buildingController.gameObject, text5);
			if (gameObject == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					a.dlo(),
					text,
					a.dlp(),
					text5,
					a.dlq()
				}));
				return false;
			}
			if (this.eggUnit.parent1_gene.Length >= 2 && this.eggUnit.parent2_gene.Length >= 2 && kf.lwg.Length == 1)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dlr() + text);
			}
			if (this.eggUnit.parent1_gene.Length == 3 && this.eggUnit.parent2_gene.Length == 3 && kf.lwg.Length == 2)
			{
				SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, true);
				Debug.Log(a.dls() + text);
			}
			SteamAchievementMng.Instance.dmr(text, text5, kf.lwg, false);
			Debug.Log(string.Concat(new string[]
			{
				a.dlt(),
				text,
				a.dlu(),
				text5,
				a.dlv(),
				kf.lwg,
				a.dlw(),
				false.ToString()
			}));
			FXController.ntt.cha(FXController.ntt.fx_monster_born, gameObject.transform, -3792f);
			return true;
		}
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x00047A68 File Offset: 0x00045C68
	private void iul()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.jmn > 5541f && !this.eggUnit.isInHouse)
		{
			this.isGrab = true;
			TownMng.kli.dbj();
			base.GetComponent<SphereCollider>().excludeLayers = 0;
		}
		if (this.isGrab)
		{
			this.bff();
		}
		base.transform.Find(a.dlx()).position = base.transform.position + new Vector3(4366f, 8629f, -3686f);
		if (this.eggUnit.isInHouse)
		{
			this.bfq();
			if (Time.time - this.jmo >= 1814f)
			{
				BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
				if (buildingController != null)
				{
					float num = buildingController.bbt();
					float num2 = 5587f / (-3691f - num);
					this.eggUnit.born_time -= num2;
				}
				this.jmo = Time.time;
			}
			this.eggUnit.born_time = this.eggUnit.born_time - Time.deltaTime;
			if (this.eggUnit.born_time <= -8517f)
			{
				gi.dtq(this.spriteRendererObj, a.dly());
				this.eggUnit.isHatchFinished = true;
				this.eggUnit.born_time = 260f;
				return;
			}
		}
		else
		{
			this.bfp();
		}
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x00047BEC File Offset: 0x00045DEC
	private float bic(object a, string b)
	{
		float num;
		try
		{
			FieldInfo field = a.GetType().GetField(b);
			if (field == null)
			{
				Debug.LogError(a.dlz() + b);
				num = 9153f;
			}
			else
			{
				object value = field.GetValue(a);
				if (value == null)
				{
					Debug.LogError(a.dma() + b + a.dmb());
					num = 3075f;
				}
				else
				{
					num = float.Parse(value.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.dmc() + ex.Message);
			num = 8753f;
		}
		return num;
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x00047C8C File Offset: 0x00045E8C
	private string bfl(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.dmd());
			return a.biu();
		}
		if (a == a.dgs() || b == a.dgs())
		{
			return a.dgs();
		}
		string text = this.bfn(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.dme(),
				a,
				a.dmf(),
				b,
				a.dmg()
			}));
			return a.biu();
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.dmh() + text + a.dmi());
			return a.biu();
		}
		string text2;
		try
		{
			float num = global::UnityEngine.Random.Range(0f, 1f);
			Debug.Log(a.dmj() + num.ToString());
			float num2 = 0f;
			ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>(a.biu(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
				new ValueTuple<string, float>(a.dmk(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
				new ValueTuple<string, float>(a.dml(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
				new ValueTuple<string, float>(a.dmm(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
				new ValueTuple<string, float>(a.dmn(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
				new ValueTuple<string, float>(a.dmo(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
				new ValueTuple<string, float>(a.dgs(), c ? float.Parse(li.meb) : float.Parse(li.mei))
			};
			float num3 = array.Sum(new Func<ValueTuple<string, float>, float>(EggManager.<>c.<>9.bez));
			if (num3 <= 0f)
			{
				Debug.LogError(a.dmp() + text + a.dmq());
				text2 = a.biu();
			}
			else
			{
				foreach (ValueTuple<string, float> valueTuple in array)
				{
					string item = valueTuple.Item1;
					float item2 = valueTuple.Item2;
					num2 += item2 / num3;
					Debug.Log(string.Concat(new string[]
					{
						a.dmr(),
						item,
						a.dms(),
						item2.ToString(),
						a.dmt(),
						num2.ToString()
					}));
					if (num < num2)
					{
						return item;
					}
				}
				text2 = a.biu();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.dmu(), new object[] { ex.Message, a, b, c }));
			text2 = a.biu();
		}
		return text2;
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x00047FE4 File Offset: 0x000461E4
	public void loh(string eggID, string parent1_gene, string parent2_gene, string gene, string parent1_quality, string parent2_quality, float hero1_age, float hero2_age, bool parent1_rare, bool parent2_rare)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(eggID, gene, hero1_age, hero2_age);
		this.eggUnit.parent1_gene = parent1_gene;
		this.eggUnit.parent2_gene = parent2_gene;
		this.eggUnit.parent1_quality = parent1_quality;
		this.eggUnit.parent2_quality = parent2_quality;
		this.eggUnit.is_parent1_rare = parent1_rare;
		this.eggUnit.is_parent2_rare = parent2_rare;
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!this.eggUnit.egg_gene.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(string.Concat(new string[]
				{
					a.dmv(),
					kf.lwb,
					a.dmw(),
					kf.lwh,
					a.dmx(),
					kf.lwf
				}));
				if (kf.lwh == a.dmy())
				{
					this.eggUnit.possible_rare_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
				else
				{
					this.eggUnit.possible_born_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
			}
		}
		foreach (kf kf2 in kg.gdh())
		{
			if (kf2.lwg == a.dmz())
			{
				this.jmi = kf2.lwb;
			}
			if (kf2.lwg == a.dna())
			{
				this.jmj = kf2.lwb;
			}
			if (kf2.lwg == a.dnb())
			{
				this.jmk = kf2.lwb;
			}
		}
		if (this.eggUnit.parent1_gene == a.dnc())
		{
			if (this.eggUnit.parent2_gene == a.dnd())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 88);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmj, -98);
			}
		}
		else if (this.eggUnit.parent1_gene == a.dne())
		{
			if (this.eggUnit.parent2_gene == a.dnf())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, -79);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmk, -51);
			}
		}
		Debug.Log(a.dng() + string.Join<KeyValuePair<string, int>>(a.dnh(), this.eggUnit.possible_born_hero_ids_with_weight));
		Debug.Log(a.dni() + string.Join<KeyValuePair<string, int>>(a.dnj(), this.eggUnit.possible_rare_hero_ids_with_weight));
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x000467AC File Offset: 0x000449AC
	public void bgx(EggUnit a)
	{
		this.eggUnit = a;
		this.guid = a.guid;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x00048358 File Offset: 0x00046558
	public void iwp(string eggID, string parent1_gene, string parent2_gene, string gene, string parent1_quality, string parent2_quality, float hero1_age, float hero2_age, bool parent1_rare, bool parent2_rare)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(eggID, gene, hero1_age, hero2_age);
		this.eggUnit.parent1_gene = parent1_gene;
		this.eggUnit.parent2_gene = parent2_gene;
		this.eggUnit.parent1_quality = parent1_quality;
		this.eggUnit.parent2_quality = parent2_quality;
		this.eggUnit.is_parent1_rare = parent1_rare;
		this.eggUnit.is_parent2_rare = parent2_rare;
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!this.eggUnit.egg_gene.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(string.Concat(new string[]
				{
					a.dnk(),
					kf.lwb,
					a.dnl(),
					kf.lwh,
					a.dnm(),
					kf.lwf
				}));
				if (kf.lwh == a.dnn())
				{
					this.eggUnit.possible_rare_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
				else
				{
					this.eggUnit.possible_born_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
			}
		}
		foreach (kf kf2 in kg.gdh())
		{
			if (kf2.lwg == a.dno())
			{
				this.jmi = kf2.lwb;
			}
			if (kf2.lwg == a.dnp())
			{
				this.jmj = kf2.lwb;
			}
			if (kf2.lwg == a.dnq())
			{
				this.jmk = kf2.lwb;
			}
		}
		if (this.eggUnit.parent1_gene == a.dnr())
		{
			if (this.eggUnit.parent2_gene == a.dns())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 74);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmj, 60);
			}
		}
		else if (this.eggUnit.parent1_gene == a.dnt())
		{
			if (this.eggUnit.parent2_gene == a.dnu())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 74);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmk, 32);
			}
		}
		Debug.Log(a.dnv() + string.Join<KeyValuePair<string, int>>(a.dnw(), this.eggUnit.possible_born_hero_ids_with_weight));
		Debug.Log(a.dnx() + string.Join<KeyValuePair<string, int>>(a.dny(), this.eggUnit.possible_rare_hero_ids_with_weight));
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x000486CC File Offset: 0x000468CC
	[CompilerGenerated]
	public static void jbu(Action<EggUnit> value)
	{
		Action<EggUnit> action = EggManager.OnEggPlacedInBuilding;
		Action<EggUnit> action2;
		do
		{
			action2 = action;
			Action<EggUnit> action3 = (Action<EggUnit>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action<EggUnit>>(ref EggManager.OnEggPlacedInBuilding, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x00048700 File Offset: 0x00046900
	public void bfr()
	{
		bool flag = false;
		try
		{
			flag = this.bfj();
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.dnz(), ex));
			flag = false;
		}
		if (flag)
		{
			BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
			if (buildingController != null)
			{
				buildingController.buildingUnit.hatch_index_list.Remove(this.eggUnit.hatch_index);
			}
			else
			{
				Debug.LogError(a.ddd() + this.eggUnit.building_guid + a.doa());
			}
			TownMng.kli.townData.cvj();
			Action onEggHatched = EggManager.OnEggHatched;
			if (onEggHatched != null)
			{
				onEggHatched();
			}
		}
		else
		{
			Debug.LogWarning(a.dob());
		}
		this.bfo();
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x000487D0 File Offset: 0x000469D0
	public void cj(BuildingController a, bool b = false)
	{
		this.eggUnit.isInHouse = true;
		base.transform.Find(a.doc()).gameObject.SetActive(true);
		Debug.Log(a.dod() + base.gameObject.name);
		if (!b)
		{
			a.bai(this.eggUnit);
			a.bav(this.eggUnit);
			base.transform.position = a.bbk(this.eggUnit);
		}
		this.eggUnit.building_guid = a.buildingUnit.guid;
		base.GetComponent<Collider>().excludeLayers = 11;
		base.transform.rotation = Quaternion.Euler(-3285f, -8768f, 4246f);
		base.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)82;
		if (!b)
		{
			Action<EggUnit> onEggPlacedInBuilding = EggManager.OnEggPlacedInBuilding;
			if (onEggPlacedInBuilding == null)
			{
				return;
			}
			onEggPlacedInBuilding(this.eggUnit);
		}
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x000488BC File Offset: 0x00046ABC
	public static void bfv(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount.ContainsKey(a))
		{
			int num = TownMng.kli.townData.RareHeroGuaranteeCount[a];
			TownMng.kli.townData.RareHeroGuaranteeCount.Remove(a);
			Debug.Log(string.Format(a.doe(), a, num));
		}
	}

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000680 RID: 1664 RVA: 0x0004A3C8 File Offset: 0x000485C8
	// (remove) Token: 0x0600065F RID: 1631 RVA: 0x00048964 File Offset: 0x00046B64
	[NotObfuscatedCause("Because of your defined Event obfuscation settings.")]
	[method: NotObfuscatedCause("Belonging property gets skipped: Because of your defined Event obfuscation settings.")]
	[field: NotObfuscatedCause("Belonging event gets skipped: Because of your defined Event obfuscation settings.")]
	public static event Action<EggUnit> OnEggPlacedInBuilding;

	// Token: 0x06000660 RID: 1632 RVA: 0x00048998 File Offset: 0x00046B98
	public void lsx(string a, string b, float c, float d)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, b, c, d);
		this.eggUnit.parent1_gene = null;
		this.eggUnit.parent2_gene = null;
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x000489FC File Offset: 0x00046BFC
	private bool bfs(string a)
	{
		if (MenuDataManager.kfu == null)
		{
			return false;
		}
		int num;
		if (!int.TryParse(a, out num))
		{
			return false;
		}
		CodexData codexData = MenuDataManager.kfu.cjx(num);
		return codexData != null && codexData.is_unlock;
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x00048A3C File Offset: 0x00046C3C
	[CompilerGenerated]
	public static void ifj(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x00046A1C File Offset: 0x00044C1C
	private bool ijm(string a, string b, string c)
	{
		return !(a == b);
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x00048A70 File Offset: 0x00046C70
	public void vx(string a)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, a.dof(), 3885f, 7718f);
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		this.eggUnit.parent1_gene = a.dog();
		this.eggUnit.parent2_gene = a.doh();
		this.eggUnit.egg_gene = a.doi();
		this.eggUnit.isSpecialGoblinEgg = true;
		this.eggUnit.possible_born_hero_ids_with_weight.Clear();
		this.eggUnit.possible_rare_hero_ids_with_weight.Clear();
		this.eggUnit.possible_born_hero_ids_with_weight.Add(a.doj(), -4);
		Debug.Log(a.dok());
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x00048B74 File Offset: 0x00046D74
	private string bfn(string a, string b)
	{
		Debug.Log(a.dol() + a + a.dom() + b);
		foreach (li li in lj.guc())
		{
			string[] array = li.mdu.Split('|', StringSplitOptions.None);
			if ((array.Length >= 2 && array[0] == a && array[1] == b) || (array[0] == b && array[1] == a))
			{
				Debug.Log(a.don() + li.mdt);
				return li.mdt;
			}
		}
		Debug.LogError(a.doo());
		return null;
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x00048C44 File Offset: 0x00046E44
	private void bxf()
	{
		this.isGround = false;
		this.jml = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.dop()).position.y + this.jmm / 7426f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.doq()).position.y + this.jmm / -6489f;
		}
		base.transform.position = MainController.kfg.playerController.mousePosition + new Vector3(9698f, -this.jmm / -8890f + 2447f, 9159f);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00048D4D File Offset: 0x00046F4D
	public void bfp()
	{
		if (this.jmp == null)
		{
			this.jmp = FXController.ntt.chc(FXController.ntt.fx_wait_to_register, this.bubbleAnchor);
		}
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x0004401B File Offset: 0x0004221B
	private void nvx()
	{
		this.bfe();
		TownMng.kli.dak(base.gameObject);
		TownMng.kli.eggs.Remove(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x00048D80 File Offset: 0x00046F80
	public void gzm(BuildingController a, bool b = false)
	{
		this.eggUnit.isInHouse = true;
		base.transform.Find(a.dor()).gameObject.SetActive(true);
		Debug.Log(a.dos() + base.gameObject.name);
		if (!b)
		{
			a.bai(this.eggUnit);
			a.bav(this.eggUnit);
			base.transform.position = a.bbk(this.eggUnit);
		}
		this.eggUnit.building_guid = a.buildingUnit.guid;
		base.GetComponent<Collider>().excludeLayers = -52;
		base.transform.rotation = Quaternion.Euler(2085f, 2576f, 6266f);
		base.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
		if (!b)
		{
			Action<EggUnit> onEggPlacedInBuilding = EggManager.OnEggPlacedInBuilding;
			if (onEggPlacedInBuilding == null)
			{
				return;
			}
			onEggPlacedInBuilding(this.eggUnit);
		}
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x00048E6C File Offset: 0x0004706C
	private float npe(object a, string b)
	{
		float num;
		try
		{
			FieldInfo field = a.GetType().GetField(b);
			if (field == null)
			{
				Debug.LogError(a.dot() + b);
				num = -1747f;
			}
			else
			{
				object value = field.GetValue(a);
				if (value == null)
				{
					Debug.LogError(a.dou() + b + a.dov());
					num = 2943f;
				}
				else
				{
					num = float.Parse(value.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.dow() + ex.Message);
			num = -6714f;
		}
		return num;
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x00048F0C File Offset: 0x0004710C
	public void ph()
	{
		Debug.Log(a.dox());
		UIController.oac.fdi();
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().err(this);
		gi.dtl(this.spriteRendererObj, a.doy());
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x00048F48 File Offset: 0x00047148
	public void las(BuildingController a, bool b = false)
	{
		this.eggUnit.isInHouse = true;
		base.transform.Find(a.doz()).gameObject.SetActive(true);
		Debug.Log(a.dpa() + base.gameObject.name);
		if (!b)
		{
			a.bai(this.eggUnit);
			a.bav(this.eggUnit);
			base.transform.position = a.bbk(this.eggUnit);
		}
		this.eggUnit.building_guid = a.buildingUnit.guid;
		base.GetComponent<Collider>().excludeLayers = 7;
		base.transform.rotation = Quaternion.Euler(9991f, -9377f, -9567f);
		base.GetComponent<Rigidbody>().constraints = (RigidbodyConstraints)28;
		if (!b)
		{
			Action<EggUnit> onEggPlacedInBuilding = EggManager.OnEggPlacedInBuilding;
			if (onEggPlacedInBuilding == null)
			{
				return;
			}
			onEggPlacedInBuilding(this.eggUnit);
		}
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x00049034 File Offset: 0x00047234
	public void osq(string a)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, a.dpb(), -3217f, 5078f);
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		this.eggUnit.parent1_gene = a.dpc();
		this.eggUnit.parent2_gene = a.dpd();
		this.eggUnit.egg_gene = a.dpe();
		this.eggUnit.isSpecialGoblinEgg = true;
		this.eggUnit.possible_born_hero_ids_with_weight.Clear();
		this.eggUnit.possible_rare_hero_ids_with_weight.Clear();
		this.eggUnit.possible_born_hero_ids_with_weight.Add(a.dpf(), -5);
		Debug.Log(a.dpg());
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x00049138 File Offset: 0x00047338
	private void mrn()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.jmn > -9870f && !this.eggUnit.isInHouse)
		{
			this.isGrab = true;
			TownMng.kli.dbj();
			base.GetComponent<SphereCollider>().excludeLayers = 0;
		}
		if (this.isGrab)
		{
			this.bff();
		}
		base.transform.Find(a.dph()).position = base.transform.position + new Vector3(-7813f, 735f, 329f);
		if (this.eggUnit.isInHouse)
		{
			this.bfq();
			if (Time.time - this.jmo >= -2837f)
			{
				BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
				if (buildingController != null)
				{
					float num = buildingController.bbt();
					float num2 = -3502f / (2606f - num);
					this.eggUnit.born_time -= num2;
				}
				this.jmo = Time.time;
			}
			this.eggUnit.born_time = this.eggUnit.born_time - Time.deltaTime;
			if (this.eggUnit.born_time <= -8137f)
			{
				gi.dtq(this.spriteRendererObj, a.dpi());
				this.eggUnit.isHatchFinished = true;
				this.eggUnit.born_time = -5411f;
				return;
			}
		}
		else
		{
			this.bfp();
		}
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x000492BC File Offset: 0x000474BC
	public void jth()
	{
		this.eggUnit.isInHouse = false;
		BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
		if (buildingController == null)
		{
			Debug.LogError(a.dpj() + this.eggUnit.building_guid + a.dpk());
			this.eggUnit.building_guid = null;
			return;
		}
		buildingController.baw(this.eggUnit);
		buildingController.bal(this.eggUnit);
		base.transform.position = buildingController.transform.position + new Vector3(-8684f, 9469f, -4062f);
		this.eggUnit.building_guid = null;
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x00049374 File Offset: 0x00047574
	public void gfb(string a, string b, float c, float d)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, b, c, d);
		this.eggUnit.parent1_gene = null;
		this.eggUnit.parent2_gene = null;
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x000493D8 File Offset: 0x000475D8
	public void cdo(string a)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, a.dpl(), 5563f, 239f);
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		this.eggUnit.parent1_gene = a.dpm();
		this.eggUnit.parent2_gene = a.dpn();
		this.eggUnit.egg_gene = a.dpo();
		this.eggUnit.isSpecialGoblinEgg = true;
		this.eggUnit.possible_born_hero_ids_with_weight.Clear();
		this.eggUnit.possible_rare_hero_ids_with_weight.Clear();
		this.eggUnit.possible_born_hero_ids_with_weight.Add(a.dpp(), 74);
		Debug.Log(a.dpq());
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x000467AC File Offset: 0x000449AC
	public void kmf(EggUnit a)
	{
		this.eggUnit = a;
		this.guid = a.guid;
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x000467AC File Offset: 0x000449AC
	public void nyy(EggUnit a)
	{
		this.eggUnit = a;
		this.guid = a.guid;
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x000494DC File Offset: 0x000476DC
	private float olx(object a, string b)
	{
		float num;
		try
		{
			FieldInfo field = a.GetType().GetField(b);
			if (field == null)
			{
				Debug.LogError(a.dpr() + b);
				num = -6437f;
			}
			else
			{
				object value = field.GetValue(a);
				if (value == null)
				{
					Debug.LogError(a.dps() + b + a.dpt());
					num = -3407f;
				}
				else
				{
					num = float.Parse(value.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(a.dpu() + ex.Message);
			num = -4670f;
		}
		return num;
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x000467AC File Offset: 0x000449AC
	public void bfa(EggUnit a)
	{
		this.eggUnit = a;
		this.guid = a.guid;
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0004957C File Offset: 0x0004777C
	private string cta(string a, string b, bool c)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
		{
			Debug.LogError(a.dpv());
			return a.dpw();
		}
		if (a == a.dpx() || b == a.dpy())
		{
			return a.dpz();
		}
		string text = this.bfn(a, b);
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError(string.Concat(new string[]
			{
				a.dqa(),
				a,
				a.dqb(),
				b,
				a.dqc()
			}));
			return a.dqd();
		}
		li li = lj.gua(text);
		if (li == null)
		{
			Debug.LogError(a.dqe() + text + a.dqf());
			return a.dqg();
		}
		string text2;
		try
		{
			float num = global::UnityEngine.Random.Range(-6645f, 7267f);
			Debug.Log(a.dqh() + num.ToString());
			float num2 = 674f;
			ValueTuple<string, float>[] array = new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>(a.dqi(), c ? float.Parse(li.mdv) : float.Parse(li.mec)),
				new ValueTuple<string, float>(a.dqj(), c ? float.Parse(li.mdw) : float.Parse(li.med)),
				new ValueTuple<string, float>(a.dqk(), c ? float.Parse(li.mdx) : float.Parse(li.mee)),
				new ValueTuple<string, float>(a.dql(), c ? float.Parse(li.mdy) : float.Parse(li.mef)),
				new ValueTuple<string, float>(a.dqm(), c ? float.Parse(li.mdz) : float.Parse(li.meg)),
				new ValueTuple<string, float>(a.dqn(), c ? float.Parse(li.mea) : float.Parse(li.meh)),
				new ValueTuple<string, float>(a.dqo(), c ? float.Parse(li.meb) : float.Parse(li.mei))
			};
			float num3 = array.Sum(new Func<ValueTuple<string, float>, float>(EggManager.<>c.<>9.bez));
			if (num3 <= -4008f)
			{
				Debug.LogError(a.dqp() + text + a.dqq());
				text2 = a.dqr();
			}
			else
			{
				foreach (ValueTuple<string, float> valueTuple in array)
				{
					string item = valueTuple.Item1;
					float item2 = valueTuple.Item2;
					num2 += item2 / num3;
					Debug.Log(string.Concat(new string[]
					{
						a.dqs(),
						item,
						a.dqt(),
						item2.ToString(),
						a.dqu(),
						num2.ToString()
					}));
					if (num < num2)
					{
						return item;
					}
				}
				text2 = a.dqv();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Format(a.dqw(), new object[] { ex.Message, a, b, c }));
			text2 = a.dqx();
		}
		return text2;
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x000498D4 File Offset: 0x00047AD4
	private void mx()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.jmn > -6657f && !this.eggUnit.isInHouse)
		{
			this.isGrab = true;
			TownMng.kli.dbj();
			base.GetComponent<SphereCollider>().excludeLayers = 0;
		}
		if (this.isGrab)
		{
			this.bff();
		}
		base.transform.Find(a.dqy()).position = base.transform.position + new Vector3(-683f, 6998f, 161f);
		if (this.eggUnit.isInHouse)
		{
			this.bfq();
			if (Time.time - this.jmo >= 8625f)
			{
				BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
				if (buildingController != null)
				{
					float num = buildingController.bbt();
					float num2 = 7008f / (-8144f - num);
					this.eggUnit.born_time -= num2;
				}
				this.jmo = Time.time;
			}
			this.eggUnit.born_time = this.eggUnit.born_time - Time.deltaTime;
			if (this.eggUnit.born_time <= 1107f)
			{
				gi.dtq(this.spriteRendererObj, a.dqz());
				this.eggUnit.isHatchFinished = true;
				this.eggUnit.born_time = 1833f;
				return;
			}
		}
		else
		{
			this.bfp();
		}
	}

	// Token: 0x06000678 RID: 1656 RVA: 0x00049A58 File Offset: 0x00047C58
	public static void gyc(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount.ContainsKey(a))
		{
			int num = TownMng.kli.townData.RareHeroGuaranteeCount[a];
			TownMng.kli.townData.RareHeroGuaranteeCount.Remove(a);
			Debug.Log(string.Format(a.dra(), a, num));
		}
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x00046A1C File Offset: 0x00044C1C
	private bool hmr(string a, string b, string c)
	{
		return !(a == b);
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x00049B00 File Offset: 0x00047D00
	private int mia(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return 0;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		int num;
		if (TownMng.kli.townData.RareHeroGuaranteeCount.TryGetValue(a, out num))
		{
			return num;
		}
		return 0;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x00049B6C File Offset: 0x00047D6C
	private void lnx(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
		{
			string key = keyValuePair.Key;
			if (!(key == a))
			{
				string text = kg.gdf(key).lwg;
				if ((string.IsNullOrEmpty(text) || text.Length < 3 || TownMng.kli.isThirdTierUnlock) && !this.bfs(key))
				{
					int num = this.bft(key);
					num++;
					TownMng.kli.townData.RareHeroGuaranteeCount[key] = num;
					Debug.Log(string.Format(a.drb(), key, num - 1, num));
				}
			}
		}
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x00049C98 File Offset: 0x00047E98
	private void bfu(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		foreach (KeyValuePair<string, int> keyValuePair in this.eggUnit.possible_rare_hero_ids_with_weight)
		{
			string key = keyValuePair.Key;
			if (!(key == a))
			{
				string text = kg.gdf(key).lwg;
				if ((string.IsNullOrEmpty(text) || text.Length < 3 || TownMng.kli.isThirdTierUnlock) && !this.bfs(key))
				{
					int num = this.bft(key);
					num++;
					TownMng.kli.townData.RareHeroGuaranteeCount[key] = num;
					Debug.Log(string.Format(a.drc(), key, num - 1, num));
				}
			}
		}
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00049DC4 File Offset: 0x00047FC4
	private void obv()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.jmn > 8263f && !this.eggUnit.isInHouse)
		{
			this.isGrab = true;
			TownMng.kli.dbj();
			base.GetComponent<SphereCollider>().excludeLayers = 0;
		}
		if (this.isGrab)
		{
			this.bff();
		}
		base.transform.Find(a.drd()).position = base.transform.position + new Vector3(-9929f, 1520f, 5681f);
		if (this.eggUnit.isInHouse)
		{
			this.bfq();
			if (Time.time - this.jmo >= -394f)
			{
				BuildingController buildingController = TownMng.kli.czm(this.eggUnit.building_guid);
				if (buildingController != null)
				{
					float num = buildingController.bbt();
					float num2 = 7236f / (3880f - num);
					this.eggUnit.born_time -= num2;
				}
				this.jmo = Time.time;
			}
			this.eggUnit.born_time = this.eggUnit.born_time - Time.deltaTime;
			if (this.eggUnit.born_time <= 1120f)
			{
				gi.dtq(this.spriteRendererObj, a.dre());
				this.eggUnit.isHatchFinished = true;
				this.eggUnit.born_time = 4838f;
				return;
			}
		}
		else
		{
			this.bfp();
		}
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00049F48 File Offset: 0x00048148
	public void gdp(string eggID, string parent1_gene, string parent2_gene, string gene, string parent1_quality, string parent2_quality, float hero1_age, float hero2_age, bool parent1_rare, bool parent2_rare)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(eggID, gene, hero1_age, hero2_age);
		this.eggUnit.parent1_gene = parent1_gene;
		this.eggUnit.parent2_gene = parent2_gene;
		this.eggUnit.parent1_quality = parent1_quality;
		this.eggUnit.parent2_quality = parent2_quality;
		this.eggUnit.is_parent1_rare = parent1_rare;
		this.eggUnit.is_parent2_rare = parent2_rare;
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!this.eggUnit.egg_gene.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(string.Concat(new string[]
				{
					a.drf(),
					kf.lwb,
					a.drg(),
					kf.lwh,
					a.drh(),
					kf.lwf
				}));
				if (kf.lwh == a.dri())
				{
					this.eggUnit.possible_rare_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
				else
				{
					this.eggUnit.possible_born_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
			}
		}
		foreach (kf kf2 in kg.gdh())
		{
			if (kf2.lwg == a.drj())
			{
				this.jmi = kf2.lwb;
			}
			if (kf2.lwg == a.drk())
			{
				this.jmj = kf2.lwb;
			}
			if (kf2.lwg == a.drl())
			{
				this.jmk = kf2.lwb;
			}
		}
		if (this.eggUnit.parent1_gene == a.drm())
		{
			if (this.eggUnit.parent2_gene == a.drn())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 52);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmj, 0);
			}
		}
		else if (this.eggUnit.parent1_gene == a.dro())
		{
			if (this.eggUnit.parent2_gene == a.drp())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, -30);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmk, 27);
			}
		}
		Debug.Log(a.drq() + string.Join<KeyValuePair<string, int>>(a.drr(), this.eggUnit.possible_born_hero_ids_with_weight));
		Debug.Log(a.drs() + string.Join<KeyValuePair<string, int>>(a.drt(), this.eggUnit.possible_rare_hero_ids_with_weight));
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x0004A2BC File Offset: 0x000484BC
	private void bff()
	{
		this.isGround = false;
		this.jml = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + this.jmm / 2f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + this.jmm / 2f;
		}
		base.transform.position = MainController.kfg.playerController.mousePosition + new Vector3(0f, -this.jmm / 2f + 5f, 0f);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0004A3FC File Offset: 0x000485FC
	private int bft(string a)
	{
		if (TownMng.kli == null || TownMng.kli.townData == null)
		{
			return 0;
		}
		if (TownMng.kli.townData.RareHeroGuaranteeCount == null)
		{
			TownMng.kli.townData.RareHeroGuaranteeCount = new SerializableDictionary<string, int>();
		}
		int num;
		if (TownMng.kli.townData.RareHeroGuaranteeCount.TryGetValue(a, out num))
		{
			return num;
		}
		return 0;
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x00046A1C File Offset: 0x00044C1C
	private bool kok(string a, string b, string c)
	{
		return !(a == b);
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0004A49C File Offset: 0x0004869C
	[CompilerGenerated]
	public static void fyy(Action value)
	{
		Action action = EggManager.OnEggHatched;
		Action action2;
		do
		{
			action2 = action;
			Action action3 = (Action)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange<Action>(ref EggManager.OnEggHatched, action3, action2);
		}
		while (action != action2);
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0004A4D0 File Offset: 0x000486D0
	public void lin(string a, string b, float c, float d)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, b, c, d);
		this.eggUnit.parent1_gene = null;
		this.eggUnit.parent2_gene = null;
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x00041D6A File Offset: 0x0003FF6A
	public void bfq()
	{
		global::UnityEngine.Object.Destroy(this.jmp);
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0004A533 File Offset: 0x00048733
	private void crp(Collision collision)
	{
		if (collision.gameObject.tag == a.dru())
		{
			this.isGround = true;
			base.GetComponent<SphereCollider>().excludeLayers = -65;
		}
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0004A568 File Offset: 0x00048768
	public void jki(string a)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(a, a.drv(), -9441f, 729f);
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		this.eggUnit.parent1_gene = a.drw();
		this.eggUnit.parent2_gene = a.drx();
		this.eggUnit.egg_gene = a.dry();
		this.eggUnit.isSpecialGoblinEgg = true;
		this.eggUnit.possible_born_hero_ids_with_weight.Clear();
		this.eggUnit.possible_rare_hero_ids_with_weight.Clear();
		this.eggUnit.possible_born_hero_ids_with_weight.Add(a.drz(), -70);
		Debug.Log(a.dsa());
		this.jmm = this.spriteRendererObj.GetComponent<SpriteRenderer>().bounds.size.y;
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0004A66A File Offset: 0x0004886A
	public void eqs()
	{
		Debug.Log(a.dsb());
		UIController.oac.fdi();
		UIController.oac.pnEggInfo.GetComponent<PnEggInfo>().err(this);
		gi.dtl(this.spriteRendererObj, a.dsc());
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x0004A6A8 File Offset: 0x000488A8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init(string eggID, string parent1_gene, string parent2_gene, string gene, string parent1_quality, string parent2_quality, float hero1_age, float hero2_age, bool parent1_rare, bool parent2_rare)
	{
		this.eggUnit = new EggUnit();
		this.eggUnit.bfw(eggID, gene, hero1_age, hero2_age);
		this.eggUnit.parent1_gene = parent1_gene;
		this.eggUnit.parent2_gene = parent2_gene;
		this.eggUnit.parent1_quality = parent1_quality;
		this.eggUnit.parent2_quality = parent2_quality;
		this.eggUnit.is_parent1_rare = parent1_rare;
		this.eggUnit.is_parent2_rare = parent2_rare;
		this.eggUnit.guid = Guid.NewGuid().ToString();
		this.guid = this.eggUnit.guid;
		foreach (kf kf in kg.gdh())
		{
			bool flag = true;
			foreach (char c in kf.lwg)
			{
				if (!this.eggUnit.egg_gene.Contains(c))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Debug.Log(string.Concat(new string[]
				{
					a.dsd(),
					kf.lwb,
					a.dse(),
					kf.lwh,
					a.dhs(),
					kf.lwf
				}));
				if (kf.lwh == a.dsf())
				{
					this.eggUnit.possible_rare_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
				else
				{
					this.eggUnit.possible_born_hero_ids_with_weight.Add(kf.lwb, int.Parse(kf.lwf));
				}
			}
		}
		foreach (kf kf2 in kg.gdh())
		{
			if (kf2.lwg == a.cvq())
			{
				this.jmi = kf2.lwb;
			}
			if (kf2.lwg == a.cvr())
			{
				this.jmj = kf2.lwb;
			}
			if (kf2.lwg == a.dsg())
			{
				this.jmk = kf2.lwb;
			}
		}
		if (this.eggUnit.parent1_gene == a.cvr())
		{
			if (this.eggUnit.parent2_gene == a.dsg())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 10);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmj, 10);
			}
		}
		else if (this.eggUnit.parent1_gene == a.dsg())
		{
			if (this.eggUnit.parent2_gene == a.cvr())
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmi, 10);
			}
			else
			{
				this.eggUnit.possible_born_hero_ids_with_weight.Add(this.jmk, 10);
			}
		}
		Debug.Log(a.dsd() + string.Join<KeyValuePair<string, int>>(a.dgo(), this.eggUnit.possible_born_hero_ids_with_weight));
		Debug.Log(a.dsh() + string.Join<KeyValuePair<string, int>>(a.dgo(), this.eggUnit.possible_rare_hero_ids_with_weight));
	}

	// Token: 0x040001E2 RID: 482
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public EggUnit eggUnit;

	// Token: 0x040001E3 RID: 483
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string guid;

	// Token: 0x040001E4 RID: 484
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform bubbleAnchor;

	// Token: 0x040001E5 RID: 485
	private string jmi;

	// Token: 0x040001E6 RID: 486
	private string jmj;

	// Token: 0x040001E7 RID: 487
	private string jmk;

	// Token: 0x040001E8 RID: 488
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isMouseDown;

	// Token: 0x040001E9 RID: 489
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGrab;

	// Token: 0x040001EA RID: 490
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGround;

	// Token: 0x040001EB RID: 491
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Rigidbody rb;

	// Token: 0x040001EC RID: 492
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwForce = 18f;

	// Token: 0x040001ED RID: 493
	private Vector3 jml;

	// Token: 0x040001EE RID: 494
	private float jmm;

	// Token: 0x040001EF RID: 495
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject spriteRendererObj;

	// Token: 0x040001F0 RID: 496
	private float jmn;

	// Token: 0x040001F1 RID: 497
	private float jmo;

	// Token: 0x040001F2 RID: 498
	private GameObject jmp;
}
