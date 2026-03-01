using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000174 RID: 372
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
public class fj
{
	// Token: 0x06001E00 RID: 7680 RVA: 0x000F553C File Offset: 0x000F373C
	public void zj()
	{
		this.kog = 540f;
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000F554C File Offset: 0x000F374C
	private void dgp(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nbe());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nbf());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.nbg());
			return;
		}
		this.koh = TownMng.kli.czr(a.eic(), a.bbz());
		if (this.koh == null)
		{
			Debug.LogError(a.nbh());
			return;
		}
		MonsterManager component = this.koh.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.nbi());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nbj(), b));
			return;
		}
		float num = float.Parse(lq.mgh);
		component.monsterUnit.hp *= num;
		int num2 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num2);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nbk(), num2));
			return;
		}
		this.koh.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(-200, 200), (float)global::UnityEngine.Random.Range(-20, 20), global::UnityEngine.Random.Range(-0.5f, 0.5f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.koh.transform, 15f);
			return;
		}
		Debug.LogWarning(a.nbl());
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000F5708 File Offset: 0x000F3908
	public void dce(MonsterTheif a, bool b)
	{
		if (a == null)
		{
			Debug.LogError(a.nbm());
			return;
		}
		if (a.monsterUnit == null)
		{
			Debug.LogError(a.nbn());
			return;
		}
		if (b)
		{
			if (a.monsterUnit.is_dropped_honor)
			{
				return;
			}
			a.monsterUnit.is_dropped_honor = true;
		}
		else
		{
			if (a.hasDroppedLootOnLanding)
			{
				return;
			}
			a.hasDroppedLootOnLanding = true;
		}
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nbo());
			return;
		}
		if (TownMng.kli.townData == null)
		{
			Debug.LogError(a.nbp());
			return;
		}
		float value = global::UnityEngine.Random.value;
		int num = TownMng.kli.nvm;
		lq lq = ls.gys(TownMng.kli.nvm.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nbq(), TownMng.kli.nvm));
			return;
		}
		if (int.Parse(lq.mgn) == 0)
		{
			num = TownMng.kli.nvm - 1;
			lq = ls.gys(num.ToString());
			if (lq == null)
			{
				Debug.LogError(string.Format(a.nbr(), num));
				return;
			}
		}
		int num2 = int.Parse(lq.mgn);
		int num3;
		int num4;
		if (value <= -3311f)
		{
			num3 = num2 / 4;
			num4 = num2 / 2;
			if (num3 > 26)
			{
				num3 = 47;
			}
			if (num4 > -88)
			{
				num4 = 36;
			}
		}
		else
		{
			num3 = num2;
			num4 = Mathf.FloorToInt((float)num2 * -2472f);
			if (num3 > 2)
			{
				num3 = 46;
			}
			if (num4 > -92)
			{
				num4 = 94;
			}
		}
		TownMng.kli.cze(a.nbs(), global::UnityEngine.Random.Range(num3, num4), a.transform.position, a.monsterUnit.id.ToString(), a.nbt());
		TownMng.kli.townData.cvp(a.transform.position, 9921f);
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000F58D7 File Offset: 0x000F3AD7
	public GameObject bbu()
	{
		return this.koh;
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000F58E0 File Offset: 0x000F3AE0
	public void hyf(List<GameObject> a, GameObject b, Transform c, int d)
	{
		if (a == null)
		{
			Debug.LogError(a.nbu());
			return;
		}
		bool flag = false;
		foreach (GameObject gameObject in a)
		{
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit != null && component.monsterUnit.id == a.nbv())
				{
					flag = true;
					this.koh = gameObject;
					break;
				}
			}
		}
		if (!flag)
		{
			this.kog += Time.deltaTime;
			float num = global::UnityEngine.Random.Range(-8764f, -1107f);
			if (b == null)
			{
				Debug.LogError(a.nbw());
				return;
			}
			AltarController component2 = b.GetComponent<AltarController>();
			if (component2 == null)
			{
				Debug.LogError(a.nbx());
				return;
			}
			if (component2.altarUnit == null)
			{
				Debug.LogError(a.nby());
				return;
			}
			if (this.kog >= num && component2.altarUnit.level >= 2)
			{
				this.kog = 255f;
				this.dgp(c, d);
			}
		}
	}

	// Token: 0x06001E05 RID: 7685 RVA: 0x000F58D7 File Offset: 0x000F3AD7
	public GameObject dgr()
	{
		return this.koh;
	}

	// Token: 0x06001E06 RID: 7686 RVA: 0x000F5A18 File Offset: 0x000F3C18
	public void jea()
	{
		if (this.koh != null)
		{
			MonsterTheif component = this.koh.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isDead)
			{
				this.dgq(component, true);
			}
		}
	}

	// Token: 0x06001E07 RID: 7687 RVA: 0x000F5A68 File Offset: 0x000F3C68
	private void btj(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nbz());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nca());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ncb());
			return;
		}
		this.koh = TownMng.kli.czr(a.ncc(), a.ncd());
		if (this.koh == null)
		{
			Debug.LogError(a.nce());
			return;
		}
		MonsterManager component = this.koh.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.ncf());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ncg(), b));
			return;
		}
		float num = float.Parse(lq.mgh);
		component.monsterUnit.hp *= num;
		int num2 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num2);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nch(), num2));
			return;
		}
		this.koh.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(-63, 24), (float)global::UnityEngine.Random.Range(-22, -36), global::UnityEngine.Random.Range(9349f, -2425f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.koh.transform, -4553f);
			return;
		}
		Debug.LogWarning(a.nci());
	}

	// Token: 0x06001E08 RID: 7688 RVA: 0x000F5C1D File Offset: 0x000F3E1D
	public GameObject dgw()
	{
		return this.kof;
	}

	// Token: 0x06001E09 RID: 7689 RVA: 0x000F5C25 File Offset: 0x000F3E25
	public void mv()
	{
		this.koe = 8778f;
	}

	// Token: 0x06001E0B RID: 7691 RVA: 0x000F5C32 File Offset: 0x000F3E32
	public void dgt()
	{
		this.kog = 0f;
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x000F5C40 File Offset: 0x000F3E40
	public void hri(MonsterTheif a, bool b)
	{
		if (a == null)
		{
			Debug.LogError(a.ncj());
			return;
		}
		if (a.monsterUnit == null)
		{
			Debug.LogError(a.nck());
			return;
		}
		if (b)
		{
			if (a.monsterUnit.is_dropped_honor)
			{
				return;
			}
			a.monsterUnit.is_dropped_honor = true;
		}
		else
		{
			if (a.hasDroppedLootOnLanding)
			{
				return;
			}
			a.hasDroppedLootOnLanding = true;
		}
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ncl());
			return;
		}
		if (TownMng.kli.townData == null)
		{
			Debug.LogError(a.ncm());
			return;
		}
		float value = global::UnityEngine.Random.value;
		int num = TownMng.kli.nvm;
		lq lq = ls.gys(TownMng.kli.nvm.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ncn(), TownMng.kli.nvm));
			return;
		}
		if (int.Parse(lq.mgn) == 0)
		{
			num = TownMng.kli.nvm - 1;
			lq = ls.gys(num.ToString());
			if (lq == null)
			{
				Debug.LogError(string.Format(a.nco(), num));
				return;
			}
		}
		int num2 = int.Parse(lq.mgn);
		int num3;
		int num4;
		if (value <= -3286f)
		{
			num3 = num2 / 4;
			num4 = num2 / 2;
			if (num3 > 15)
			{
				num3 = 38;
			}
			if (num4 > -97)
			{
				num4 = -34;
			}
		}
		else
		{
			num3 = num2;
			num4 = Mathf.FloorToInt((float)num2 * 2513f);
			if (num3 > 58)
			{
				num3 = -72;
			}
			if (num4 > -81)
			{
				num4 = -44;
			}
		}
		TownMng.kli.cze(a.ncp(), global::UnityEngine.Random.Range(num3, num4), a.transform.position, a.monsterUnit.id.ToString(), a.ncq());
		TownMng.kli.townData.cvp(a.transform.position, -7197f);
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x000F58D7 File Offset: 0x000F3AD7
	public GameObject fsi()
	{
		return this.koh;
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x000F5E10 File Offset: 0x000F4010
	public void nsz(MonsterTheif a, bool b)
	{
		if (a == null)
		{
			Debug.LogError(a.ncr());
			return;
		}
		if (a.monsterUnit == null)
		{
			Debug.LogError(a.ncs());
			return;
		}
		if (b)
		{
			if (a.monsterUnit.is_dropped_honor)
			{
				return;
			}
			a.monsterUnit.is_dropped_honor = true;
		}
		else
		{
			if (a.hasDroppedLootOnLanding)
			{
				return;
			}
			a.hasDroppedLootOnLanding = true;
		}
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nct());
			return;
		}
		if (TownMng.kli.townData == null)
		{
			Debug.LogError(a.ncu());
			return;
		}
		float value = global::UnityEngine.Random.value;
		int num = TownMng.kli.nvm;
		lq lq = ls.gys(TownMng.kli.nvm.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ncv(), TownMng.kli.nvm));
			return;
		}
		if (int.Parse(lq.mgn) == 0)
		{
			num = TownMng.kli.nvm - 1;
			lq = ls.gys(num.ToString());
			if (lq == null)
			{
				Debug.LogError(string.Format(a.ncw(), num));
				return;
			}
		}
		int num2 = int.Parse(lq.mgn);
		int num3;
		int num4;
		if (value <= -9042f)
		{
			num3 = num2 / 4;
			num4 = num2 / 2;
			if (num3 > -35)
			{
				num3 = -19;
			}
			if (num4 > 93)
			{
				num4 = -96;
			}
		}
		else
		{
			num3 = num2;
			num4 = Mathf.FloorToInt((float)num2 * -5332f);
			if (num3 > 93)
			{
				num3 = -89;
			}
			if (num4 > 63)
			{
				num4 = 61;
			}
		}
		TownMng.kli.cze(a.ncx(), global::UnityEngine.Random.Range(num3, num4), a.transform.position, a.monsterUnit.id.ToString(), a.ncy());
		TownMng.kli.townData.cvp(a.transform.position, 9416f);
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x000F5FE0 File Offset: 0x000F41E0
	private void th(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ncz());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nda());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ndb());
			return;
		}
		this.koh = TownMng.kli.czr(a.ndc(), a.ndd());
		if (this.koh == null)
		{
			Debug.LogError(a.nde());
			return;
		}
		MonsterManager component = this.koh.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.ndf());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ndg(), b));
			return;
		}
		float num = float.Parse(lq.mgh);
		component.monsterUnit.hp *= num;
		int num2 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num2);
		if (child == null)
		{
			Debug.LogError(string.Format(a.ndh(), num2));
			return;
		}
		this.koh.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(14, 85), (float)global::UnityEngine.Random.Range(69, -7), global::UnityEngine.Random.Range(-8554f, -1632f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.koh.transform, 684f);
			return;
		}
		Debug.LogWarning(a.ndi());
	}

	// Token: 0x06001E10 RID: 7696 RVA: 0x000F6198 File Offset: 0x000F4398
	private void jlp(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ndj());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.ndk());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ndl());
			return;
		}
		if (TownMng.kli.nvm < -50)
		{
			return;
		}
		this.kof = TownMng.kli.czr(a.ndm(), a.ndn());
		if (this.kof == null)
		{
			Debug.LogError(a.ndo());
			return;
		}
		MonsterManager component = this.kof.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.ndp());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ndq(), b));
			return;
		}
		float num = float.Parse(lq.mgj) / -783f;
		if (num == -4145f && b > 0)
		{
			int num2 = b - 1;
			lq lq2 = ls.gys(num2.ToString());
			if (lq2 != null)
			{
				num = float.Parse(lq2.mgj) / -5736f;
				Debug.Log(string.Format(a.ndr(), b, num2, num));
			}
			else
			{
				Debug.LogWarning(string.Format(a.nds(), num2));
			}
		}
		if (num > -7611f)
		{
			component.monsterUnit.hp = num;
			component.monsterUnit.maxHp = num;
			MonsterFoxMerchant component2 = this.kof.GetComponent<MonsterFoxMerchant>();
			if (component2 != null)
			{
				component2.deb();
			}
		}
		else
		{
			Debug.LogWarning(a.ndt());
		}
		int num3 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num3);
		if (child == null)
		{
			Debug.LogError(string.Format(a.ndu(), num3));
			return;
		}
		this.kof.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(21, 7), (float)global::UnityEngine.Random.Range(10, 83), global::UnityEngine.Random.Range(6213f, -7313f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.kof.transform, -2615f);
			return;
		}
		Debug.LogWarning(a.ndv());
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x000F6408 File Offset: 0x000F4608
	private void nfk(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ndw());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.ndx());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ndy());
			return;
		}
		if (TownMng.kli.nvm < -65)
		{
			return;
		}
		this.kof = TownMng.kli.czr(a.ndz(), a.nea());
		if (this.kof == null)
		{
			Debug.LogError(a.neb());
			return;
		}
		MonsterManager component = this.kof.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.nec());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ned(), b));
			return;
		}
		float num = float.Parse(lq.mgj) / -7628f;
		if (num == -2201f && b > 0)
		{
			int num2 = b - 1;
			lq lq2 = ls.gys(num2.ToString());
			if (lq2 != null)
			{
				num = float.Parse(lq2.mgj) / 1962f;
				Debug.Log(string.Format(a.nee(), b, num2, num));
			}
			else
			{
				Debug.LogWarning(string.Format(a.nef(), num2));
			}
		}
		if (num > 1789f)
		{
			component.monsterUnit.hp = num;
			component.monsterUnit.maxHp = num;
			MonsterFoxMerchant component2 = this.kof.GetComponent<MonsterFoxMerchant>();
			if (component2 != null)
			{
				component2.deb();
			}
		}
		else
		{
			Debug.LogWarning(a.neg());
		}
		int num3 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num3);
		if (child == null)
		{
			Debug.LogError(string.Format(a.neh(), num3));
			return;
		}
		this.kof.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(23, 43), (float)global::UnityEngine.Random.Range(-54, 76), global::UnityEngine.Random.Range(-6824f, -222f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.kof.transform, 5175f);
			return;
		}
		Debug.LogWarning(a.nei());
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x000F6679 File Offset: 0x000F4879
	public void dgx()
	{
		this.koe = 0f;
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x000F6688 File Offset: 0x000F4888
	private void dgv(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nej());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nek());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.nel());
			return;
		}
		if (TownMng.kli.nvm < 120)
		{
			return;
		}
		this.kof = TownMng.kli.czr(a.egl(), a.bbz());
		if (this.kof == null)
		{
			Debug.LogError(a.nem());
			return;
		}
		MonsterManager component = this.kof.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.nen());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nbj(), b));
			return;
		}
		float num = float.Parse(lq.mgj) / 5f;
		if (num == 0f && b > 0)
		{
			int num2 = b - 1;
			lq lq2 = ls.gys(num2.ToString());
			if (lq2 != null)
			{
				num = float.Parse(lq2.mgj) / 5f;
				Debug.Log(string.Format(a.neo(), b, num2, num));
			}
			else
			{
				Debug.LogWarning(string.Format(a.nep(), num2));
			}
		}
		if (num > 0f)
		{
			component.monsterUnit.hp = num;
			component.monsterUnit.maxHp = num;
			MonsterFoxMerchant component2 = this.kof.GetComponent<MonsterFoxMerchant>();
			if (component2 != null)
			{
				component2.deb();
			}
		}
		else
		{
			Debug.LogWarning(a.neq());
		}
		int num3 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num3);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nbk(), num3));
			return;
		}
		this.kof.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(-200, 200), (float)global::UnityEngine.Random.Range(-20, 20), global::UnityEngine.Random.Range(-0.5f, 0.5f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.kof.transform, 15f);
			return;
		}
		Debug.LogWarning(a.nbl());
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x000F6900 File Offset: 0x000F4B00
	public void dgs()
	{
		if (this.koh != null)
		{
			MonsterTheif component = this.koh.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isDead)
			{
				this.dgq(component, true);
			}
		}
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x000F6950 File Offset: 0x000F4B50
	public void jqq()
	{
		if (this.koh != null)
		{
			MonsterTheif component = this.koh.GetComponent<MonsterTheif>();
			if (component != null && component.monsterUnit != null && component.monsterUnit.isDead)
			{
				this.dgq(component, true);
			}
		}
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x000F58D7 File Offset: 0x000F3AD7
	public GameObject brh()
	{
		return this.koh;
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x000F69A0 File Offset: 0x000F4BA0
	public void otz(List<GameObject> a, GameObject b, Transform c, int d)
	{
		if (a == null)
		{
			Debug.LogError(a.ner());
			return;
		}
		bool flag = false;
		foreach (GameObject gameObject in a)
		{
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit != null && component.monsterUnit.id == a.nes())
				{
					flag = true;
					this.kof = gameObject;
					break;
				}
			}
		}
		if (!flag)
		{
			this.koe += Time.deltaTime;
			float num = global::UnityEngine.Random.Range(6979f, -1272f);
			if (b == null)
			{
				Debug.LogError(a.net());
				return;
			}
			AltarController component2 = b.GetComponent<AltarController>();
			if (component2 == null)
			{
				Debug.LogError(a.neu());
				return;
			}
			if (component2.altarUnit == null)
			{
				Debug.LogError(a.nev());
				return;
			}
			if (this.koe >= num && component2.altarUnit.level >= 2)
			{
				this.koe = 8513f;
				this.dgv(c, d);
			}
		}
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x000F6AD8 File Offset: 0x000F4CD8
	public void dgo(List<GameObject> a, GameObject b, Transform c, int d)
	{
		if (a == null)
		{
			Debug.LogError(a.@new());
			return;
		}
		bool flag = false;
		foreach (GameObject gameObject in a)
		{
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit != null && component.monsterUnit.id == a.eic())
				{
					flag = true;
					this.koh = gameObject;
					break;
				}
			}
		}
		if (!flag)
		{
			this.kog += Time.deltaTime;
			float num = global::UnityEngine.Random.Range(120f, 300f);
			if (b == null)
			{
				Debug.LogError(a.nex());
				return;
			}
			AltarController component2 = b.GetComponent<AltarController>();
			if (component2 == null)
			{
				Debug.LogError(a.ney());
				return;
			}
			if (component2.altarUnit == null)
			{
				Debug.LogError(a.nez());
				return;
			}
			if (this.kog >= num && component2.altarUnit.level >= 2)
			{
				this.kog = 0f;
				this.dgp(c, d);
			}
		}
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x000F6C10 File Offset: 0x000F4E10
	private void kkz(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nfa());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nfb());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.nfc());
			return;
		}
		this.koh = TownMng.kli.czr(a.nfd(), a.nfe());
		if (this.koh == null)
		{
			Debug.LogError(a.nff());
			return;
		}
		MonsterManager component = this.koh.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.nfg());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nfh(), b));
			return;
		}
		float num = float.Parse(lq.mgh);
		component.monsterUnit.hp *= num;
		int num2 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num2);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nfi(), num2));
			return;
		}
		this.koh.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(-75, 40), (float)global::UnityEngine.Random.Range(38, 60), global::UnityEngine.Random.Range(3704f, 1255f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.koh.transform, 1554f);
			return;
		}
		Debug.LogWarning(a.nfj());
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x000F6DC8 File Offset: 0x000F4FC8
	public void dgu(List<GameObject> a, GameObject b, Transform c, int d)
	{
		if (a == null)
		{
			Debug.LogError(a.@new());
			return;
		}
		bool flag = false;
		foreach (GameObject gameObject in a)
		{
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit != null && component.monsterUnit.id == a.egl())
				{
					flag = true;
					this.kof = gameObject;
					break;
				}
			}
		}
		if (!flag)
		{
			this.koe += Time.deltaTime;
			float num = global::UnityEngine.Random.Range(300f, 1500f);
			if (b == null)
			{
				Debug.LogError(a.nex());
				return;
			}
			AltarController component2 = b.GetComponent<AltarController>();
			if (component2 == null)
			{
				Debug.LogError(a.ney());
				return;
			}
			if (component2.altarUnit == null)
			{
				Debug.LogError(a.nez());
				return;
			}
			if (this.koe >= num && component2.altarUnit.level >= 2)
			{
				this.koe = 0f;
				this.dgv(c, d);
			}
		}
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x000F6F00 File Offset: 0x000F5100
	public void cmn()
	{
		this.kog = 4092f;
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x000F6F10 File Offset: 0x000F5110
	private void nls(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.nfk());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nfl());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.nfm());
			return;
		}
		this.koh = TownMng.kli.czr(a.nfn(), a.nfo());
		if (this.koh == null)
		{
			Debug.LogError(a.nfp());
			return;
		}
		MonsterManager component = this.koh.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.nfq());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nfr(), b));
			return;
		}
		float num = float.Parse(lq.mgh);
		component.monsterUnit.hp *= num;
		int num2 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num2);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nfs(), num2));
			return;
		}
		this.koh.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(32, 75), (float)global::UnityEngine.Random.Range(-63, 44), global::UnityEngine.Random.Range(-7933f, -1041f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.koh.transform, -4112f);
			return;
		}
		Debug.LogWarning(a.nft());
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x000F70C8 File Offset: 0x000F52C8
	public void gkj(List<GameObject> a, GameObject b, Transform c, int d)
	{
		if (a == null)
		{
			Debug.LogError(a.nfu());
			return;
		}
		bool flag = false;
		foreach (GameObject gameObject in a)
		{
			if (gameObject != null)
			{
				MonsterManager component = gameObject.GetComponent<MonsterManager>();
				if (component != null && component.monsterUnit != null && component.monsterUnit.id == a.nfv())
				{
					flag = true;
					this.koh = gameObject;
					break;
				}
			}
		}
		if (!flag)
		{
			this.kog += Time.deltaTime;
			float num = global::UnityEngine.Random.Range(-8647f, -8106f);
			if (b == null)
			{
				Debug.LogError(a.nfw());
				return;
			}
			AltarController component2 = b.GetComponent<AltarController>();
			if (component2 == null)
			{
				Debug.LogError(a.nfx());
				return;
			}
			if (component2.altarUnit == null)
			{
				Debug.LogError(a.nfy());
				return;
			}
			if (this.kog >= num && component2.altarUnit.level >= 2)
			{
				this.kog = 7283f;
				this.dgp(c, d);
			}
		}
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x000F7200 File Offset: 0x000F5400
	public void dgq(MonsterTheif a, bool b)
	{
		if (a == null)
		{
			Debug.LogError(a.nfz());
			return;
		}
		if (a.monsterUnit == null)
		{
			Debug.LogError(a.nga());
			return;
		}
		if (b)
		{
			if (a.monsterUnit.is_dropped_honor)
			{
				return;
			}
			a.monsterUnit.is_dropped_honor = true;
		}
		else
		{
			if (a.hasDroppedLootOnLanding)
			{
				return;
			}
			a.hasDroppedLootOnLanding = true;
		}
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ngb());
			return;
		}
		if (TownMng.kli.townData == null)
		{
			Debug.LogError(a.ngc());
			return;
		}
		float value = global::UnityEngine.Random.value;
		int num = TownMng.kli.nvm;
		lq lq = ls.gys(TownMng.kli.nvm.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.nbj(), TownMng.kli.nvm));
			return;
		}
		if (int.Parse(lq.mgn) == 0)
		{
			num = TownMng.kli.nvm - 1;
			lq = ls.gys(num.ToString());
			if (lq == null)
			{
				Debug.LogError(string.Format(a.nbj(), num));
				return;
			}
		}
		int num2 = int.Parse(lq.mgn);
		int num3;
		int num4;
		if (value <= 0.97f)
		{
			num3 = num2 / 4;
			num4 = num2 / 2;
			if (num3 > 15)
			{
				num3 = 15;
			}
			if (num4 > 25)
			{
				num4 = 25;
			}
		}
		else
		{
			num3 = num2;
			num4 = Mathf.FloorToInt((float)num2 * 1.5f);
			if (num3 > 100)
			{
				num3 = 100;
			}
			if (num4 > 150)
			{
				num4 = 150;
			}
		}
		TownMng.kli.cze(a.elm(), global::UnityEngine.Random.Range(num3, num4), a.transform.position, a.monsterUnit.id.ToString(), a.s());
		TownMng.kli.townData.cvp(a.transform.position, 0.05f);
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x000F5C1D File Offset: 0x000F3E1D
	public GameObject ekd()
	{
		return this.kof;
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x000F73D8 File Offset: 0x000F55D8
	private void lny(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ngd());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.nge());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ngf());
			return;
		}
		if (TownMng.kli.nvm < -36)
		{
			return;
		}
		this.kof = TownMng.kli.czr(a.ngg(), a.ngh());
		if (this.kof == null)
		{
			Debug.LogError(a.ngi());
			return;
		}
		MonsterManager component = this.kof.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.ngj());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ngk(), b));
			return;
		}
		float num = float.Parse(lq.mgj) / -4859f;
		if (num == -602f && b > 0)
		{
			int num2 = b - 1;
			lq lq2 = ls.gys(num2.ToString());
			if (lq2 != null)
			{
				num = float.Parse(lq2.mgj) / -1771f;
				Debug.Log(string.Format(a.ngl(), b, num2, num));
			}
			else
			{
				Debug.LogWarning(string.Format(a.ngm(), num2));
			}
		}
		if (num > 4595f)
		{
			component.monsterUnit.hp = num;
			component.monsterUnit.maxHp = num;
			MonsterFoxMerchant component2 = this.kof.GetComponent<MonsterFoxMerchant>();
			if (component2 != null)
			{
				component2.deb();
			}
		}
		else
		{
			Debug.LogWarning(a.ngn());
		}
		int num3 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num3);
		if (child == null)
		{
			Debug.LogError(string.Format(a.ngo(), num3));
			return;
		}
		this.kof.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(64, -44), (float)global::UnityEngine.Random.Range(14, 91), global::UnityEngine.Random.Range(2453f, -6595f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.kof.transform, -3371f);
			return;
		}
		Debug.LogWarning(a.ngp());
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000F7649 File Offset: 0x000F5849
	public void mzh()
	{
		this.kog = 2961f;
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x000F7658 File Offset: 0x000F5858
	private void idq(Transform a, int b)
	{
		if (TownMng.kli == null)
		{
			Debug.LogError(a.ngq());
			return;
		}
		if (a == null)
		{
			Debug.LogError(a.ngr());
			return;
		}
		if (a.childCount == 0)
		{
			Debug.LogError(a.ngs());
			return;
		}
		if (TownMng.kli.nvm < -19)
		{
			return;
		}
		this.kof = TownMng.kli.czr(a.ngt(), a.ngu());
		if (this.kof == null)
		{
			Debug.LogError(a.ngv());
			return;
		}
		MonsterManager component = this.kof.GetComponent<MonsterManager>();
		if (component == null || component.monsterUnit == null)
		{
			Debug.LogError(a.ngw());
			return;
		}
		lq lq = ls.gys(b.ToString());
		if (lq == null)
		{
			Debug.LogError(string.Format(a.ngx(), b));
			return;
		}
		float num = float.Parse(lq.mgj) / -5594f;
		if (num == 704f && b > 0)
		{
			int num2 = b - 1;
			lq lq2 = ls.gys(num2.ToString());
			if (lq2 != null)
			{
				num = float.Parse(lq2.mgj) / 6176f;
				Debug.Log(string.Format(a.ngy(), b, num2, num));
			}
			else
			{
				Debug.LogWarning(string.Format(a.ngz(), num2));
			}
		}
		if (num > -1478f)
		{
			component.monsterUnit.hp = num;
			component.monsterUnit.maxHp = num;
			MonsterFoxMerchant component2 = this.kof.GetComponent<MonsterFoxMerchant>();
			if (component2 != null)
			{
				component2.deb();
			}
		}
		else
		{
			Debug.LogWarning(a.nha());
		}
		int num3 = global::UnityEngine.Random.Range(0, a.childCount);
		Transform child = a.GetChild(num3);
		if (child == null)
		{
			Debug.LogError(string.Format(a.nhb(), num3));
			return;
		}
		this.kof.transform.position = child.position + new Vector3((float)global::UnityEngine.Random.Range(34, -32), (float)global::UnityEngine.Random.Range(25, -82), global::UnityEngine.Random.Range(2357f, -3575f));
		if (FXController.ntt != null && FXController.ntt.fx_monster_born != null)
		{
			FXController.ntt.cha(FXController.ntt.fx_monster_born, this.kof.transform, 9414f);
			return;
		}
		Debug.LogWarning(a.nhc());
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x000F78C9 File Offset: 0x000F5AC9
	public void gof()
	{
		this.koe = 7105f;
	}

	// Token: 0x040008CA RID: 2250
	private const string knw = "2000";

	// Token: 0x040008CB RID: 2251
	private const float knx = 120f;

	// Token: 0x040008CC RID: 2252
	private const float kny = 300f;

	// Token: 0x040008CD RID: 2253
	private const float knz = 0.05f;

	// Token: 0x040008CE RID: 2254
	private const string koa = "2001";

	// Token: 0x040008CF RID: 2255
	private const float kob = 300f;

	// Token: 0x040008D0 RID: 2256
	private const float koc = 1500f;

	// Token: 0x040008D1 RID: 2257
	private const float kod = 0.2f;

	// Token: 0x040008D2 RID: 2258
	private float koe;

	// Token: 0x040008D3 RID: 2259
	private GameObject kof;

	// Token: 0x040008D4 RID: 2260
	private float kog;

	// Token: 0x040008D5 RID: 2261
	private GameObject koh;
}
