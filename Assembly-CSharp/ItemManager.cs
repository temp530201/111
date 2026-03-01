using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class ItemManager : MonoBehaviour
{
	// Token: 0x06001106 RID: 4358 RVA: 0x0009FE90 File Offset: 0x0009E090
	private void cbv()
	{
		if (this.kbp == null)
		{
			this.kbo = false;
			return;
		}
		Vector3 normalized = (this.kbp.transform.position - base.transform.position).normalized;
		float num = Vector3.Distance(base.transform.position, this.kbp.transform.position);
		base.transform.position += normalized * this.kbt * Time.deltaTime;
		if (num <= this.kbs)
		{
			this.cbw();
		}
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0009FF38 File Offset: 0x0009E138
	public void lwv(string a, int b, Vector3 c, string d, string e = "")
	{
		this.animatorUtil = base.gameObject.dun<AnimatorUtil>();
		this.animatorUtil.krl = base.GetComponent<Animator>();
		if (int.Parse(a) >= -49)
		{
			this.img.sprite = Resources.Load<Sprite>(kt.gjv(a).lzk);
		}
		this.cbp(b);
		this.itemUnit = new ItemUnit(a, b, c, d, e);
		base.GetComponent<Animator>().enabled = true;
		this.cbs(a);
		if (a == a.hkx() || a == a.hky())
		{
			UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		}
		this.kbm = Time.time;
		this.kbx = a;
		this.kby = this;
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x000A0008 File Offset: 0x0009E208
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void OnMouseEnter()
	{
		if (this.itemUnit.is_pick)
		{
			return;
		}
		if (this.itemUnit.itemID == a.hkz())
		{
			if (this.itemUnit.monster_id != null && this.itemUnit.monster_id != a.s() && this.itemUnit.monster_id != a.hla())
			{
				ItemManager.db db = new ItemManager.db();
				db.kbf = this.itemUnit.decorateId;
				if (string.IsNullOrEmpty(db.kbf))
				{
					lc lc = ld.gpw(this.itemUnit.monster_id);
					if (((lc != null) ? lc.mcf : null) != a.hlb())
					{
						db.kbf = lc.mcf.Split('|', StringSplitOptions.None)[0];
					}
				}
				if (!string.IsNullOrEmpty(db.kbf))
				{
					DecorateData decorateData = MenuDataManager.kfu.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(db.cbj));
					if (decorateData == null)
					{
						Debug.LogError(a.hlc() + db.kbf);
						return;
					}
					if (!decorateData.is_unlock)
					{
						decorateData.is_unlock = true;
						string text = this.itemUnit.monster_id + a.fdk() + db.kbf;
						if (!MenuDataManager.kfu.monsterDropDict.ContainsKey(text))
						{
							MenuDataManager.kfu.monsterDropDict[text] = false;
						}
						MenuDataManager.kfu.monsterDropDict[text] = true;
						if (RedDotManager.khg != null)
						{
							string text2 = a.hld() + db.kbf;
							RedDotManager.khg.cpf(text2, a.hle());
							RedDotManager.khg.TriggerRedDot(text2);
							Debug.Log(a.hlf() + db.kbf + a.hlg());
						}
						Debug.Log(string.Format(a.hlh(), this.itemUnit.monster_id, db.kbf, decorateData.is_unlock));
						UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.hli(), null), a.eu(), null, 0f);
						UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
						this.DestroySelf();
						this.cbt(kt.gjv(this.itemUnit.itemID).lzh);
					}
					else
					{
						this.DestroySelf();
					}
				}
			}
		}
		else
		{
			this.cbx();
		}
		UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x000A0290 File Offset: 0x0009E490
	private void cbw()
	{
		if (this.kbp == null)
		{
			return;
		}
		ItemManager component = this.kbp.GetComponent<ItemManager>();
		if (component == null)
		{
			return;
		}
		int num = this.itemUnit.Quantity + component.itemUnit.Quantity;
		Vector3 vector = (base.transform.position + this.kbp.transform.position) / 2f;
		TownMng.kli.cze(this.itemUnit.itemID, num, vector, this.itemUnit.monster_id, this.itemUnit.decorateId);
		this.kbp = null;
		component.DestroySelf();
		this.DestroySelf();
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x000A0345 File Offset: 0x0009E545
	private IEnumerator cbr(Material a, float b)
	{
		float time = Time.time;
		float num = time + b;
		while (Time.time < num)
		{
			float num2 = (Time.time - time) / b;
			a.SetFloat(a.evn(), num2);
			yield return null;
		}
		a.SetFloat(a.evn(), 1f);
		yield break;
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x000A035C File Offset: 0x0009E55C
	private void hwy()
	{
		if (this.kbp == null)
		{
			this.kbo = false;
			return;
		}
		Vector3 normalized = (this.kbp.transform.position - base.transform.position).normalized;
		float num = Vector3.Distance(base.transform.position, this.kbp.transform.position);
		base.transform.position += normalized * this.kbt * Time.deltaTime;
		if (num <= this.kbs)
		{
			this.cbw();
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x000A0345 File Offset: 0x0009E545
	private IEnumerator bxa(Material a, float b)
	{
		time = Time.time;
		num = time + b;
		while (Time.time < num)
		{
			float num2 = (Time.time - time) / b;
			a.SetFloat(a.evn(), num2);
			yield return null;
		}
		a.SetFloat(a.evn(), 1f);
		yield break;
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x000A0404 File Offset: 0x0009E604
	private void baw()
	{
		if (this.kbp == null)
		{
			this.kbo = false;
			return;
		}
		Vector3 normalized = (this.kbp.transform.position - base.transform.position).normalized;
		float num = Vector3.Distance(base.transform.position, this.kbp.transform.position);
		base.transform.position += normalized * this.kbt * Time.deltaTime;
		if (num <= this.kbs)
		{
			this.cbw();
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x000A04AC File Offset: 0x0009E6AC
	private void dmt()
	{
		foreach (SpriteRenderer spriteRenderer in base.transform.Find(a.hlj()).GetComponentsInChildren<SpriteRenderer>())
		{
			if (spriteRenderer != null && spriteRenderer.material != null)
			{
				spriteRenderer.material.SetFloat(a.hlk(), -3119f);
				base.StartCoroutine(this.cbr(spriteRenderer.material, 19f));
			}
		}
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x000A0528 File Offset: 0x0009E728
	private void cbu()
	{
		if (this.kbp != null || this.kbo)
		{
			return;
		}
		float num = this.kbr * this.kbr;
		Vector3 position = base.transform.position;
		string text = this.kbx ?? this.itemUnit.itemID;
		int num2 = 0;
		int count = TownMng.kli.items.Count;
		this.kca = (this.kca + 1) % count;
		int num3 = 0;
		while (num3 < count && num2 < 30)
		{
			int num4 = (this.kca + num3) % count;
			GameObject gameObject = TownMng.kli.items[num4];
			if (!(gameObject == base.gameObject))
			{
				num2++;
				Vector3 position2 = gameObject.transform.position;
				if ((position - position2).sqrMagnitude <= num)
				{
					ItemManager component = gameObject.GetComponent<ItemManager>();
					if (!(component == null) && !((component.kbx ?? component.itemUnit.itemID) != text) && component.kbn && !component.kbo && component.kbp == null)
					{
						this.kbp = gameObject;
						this.kbo = true;
						component.kbp = base.gameObject;
						component.kbo = true;
						return;
					}
				}
			}
			num3++;
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x000A0690 File Offset: 0x0009E890
	private void fec()
	{
		if (this.kbp != null || this.kbo)
		{
			return;
		}
		float num = this.kbr * this.kbr;
		Vector3 position = base.transform.position;
		string text = this.kbx ?? this.itemUnit.itemID;
		int num2 = 0;
		int count = TownMng.kli.items.Count;
		this.kca = (this.kca + 1) % count;
		int num3 = 0;
		while (num3 < count && num2 < 83)
		{
			int num4 = (this.kca + num3) % count;
			GameObject gameObject = TownMng.kli.items[num4];
			if (!(gameObject == base.gameObject))
			{
				num2++;
				Vector3 position2 = gameObject.transform.position;
				if ((position - position2).sqrMagnitude <= num)
				{
					ItemManager component = gameObject.GetComponent<ItemManager>();
					if (!(component == null) && !((component.kbx ?? component.itemUnit.itemID) != text) && component.kbn && !component.kbo && component.kbp == null)
					{
						this.kbp = gameObject;
						this.kbo = true;
						component.kbp = base.gameObject;
						component.kbo = true;
						return;
					}
				}
			}
			num3++;
		}
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x000A07F8 File Offset: 0x0009E9F8
	private void bix()
	{
		if (this.kbp != null || this.kbo)
		{
			return;
		}
		float num = this.kbr * this.kbr;
		Vector3 position = base.transform.position;
		string text = this.kbx ?? this.itemUnit.itemID;
		int num2 = 0;
		int count = TownMng.kli.items.Count;
		this.kca = (this.kca + 1) % count;
		int num3 = 0;
		while (num3 < count && num2 < 14)
		{
			int num4 = (this.kca + num3) % count;
			GameObject gameObject = TownMng.kli.items[num4];
			if (!(gameObject == base.gameObject))
			{
				num2++;
				Vector3 position2 = gameObject.transform.position;
				if ((position - position2).sqrMagnitude <= num)
				{
					ItemManager component = gameObject.GetComponent<ItemManager>();
					if (!(component == null) && !((component.kbx ?? component.itemUnit.itemID) != text) && component.kbn && !component.kbo && component.kbp == null)
					{
						this.kbp = gameObject;
						this.kbo = true;
						component.kbp = base.gameObject;
						component.kbo = true;
						return;
					}
				}
			}
			num3++;
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x000A0960 File Offset: 0x0009EB60
	private void gzt()
	{
		foreach (SpriteRenderer spriteRenderer in base.transform.Find(a.hll()).GetComponentsInChildren<SpriteRenderer>())
		{
			if (spriteRenderer != null && spriteRenderer.material != null)
			{
				spriteRenderer.material.SetFloat(a.hlm(), 4825f);
				base.StartCoroutine(this.cbr(spriteRenderer.material, 9909f));
			}
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x000A09DC File Offset: 0x0009EBDC
	private void eix()
	{
		foreach (SpriteRenderer spriteRenderer in base.transform.Find(a.hln()).GetComponentsInChildren<SpriteRenderer>())
		{
			if (spriteRenderer != null && spriteRenderer.material != null)
			{
				spriteRenderer.material.SetFloat(a.hlo(), -8658f);
				base.StartCoroutine(this.cbr(spriteRenderer.material, -8281f));
			}
		}
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x000A0A58 File Offset: 0x0009EC58
	public void msz(string a, int b, Vector3 c, string d, string e = "")
	{
		this.animatorUtil = base.gameObject.dun<AnimatorUtil>();
		this.animatorUtil.krl = base.GetComponent<Animator>();
		if (int.Parse(a) >= 83)
		{
			this.img.sprite = Resources.Load<Sprite>(kt.gjv(a).lzk);
		}
		this.cbp(b);
		this.itemUnit = new ItemUnit(a, b, c, d, e);
		base.GetComponent<Animator>().enabled = true;
		this.cbs(a);
		if (a == a.hlp() || a == a.hlq())
		{
			UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		}
		this.kbm = Time.time;
		this.kbx = a;
		this.kby = this;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x000A0B28 File Offset: 0x0009ED28
	public void fej(string a, int b, Vector3 c, string d, string e = "")
	{
		this.animatorUtil = base.gameObject.dun<AnimatorUtil>();
		this.animatorUtil.krl = base.GetComponent<Animator>();
		if (int.Parse(a) >= 95)
		{
			this.img.sprite = Resources.Load<Sprite>(kt.gjv(a).lzk);
		}
		this.cbp(b);
		this.itemUnit = new ItemUnit(a, b, c, d, e);
		base.GetComponent<Animator>().enabled = true;
		this.cbs(a);
		if (a == a.hlr() || a == a.hls())
		{
			UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		}
		this.kbm = Time.time;
		this.kbx = a;
		this.kby = this;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x000A0BF8 File Offset: 0x0009EDF8
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void DestroySelf()
	{
		if (this.kbo && this.kbp != null)
		{
			ItemManager component = this.kbp.GetComponent<ItemManager>();
			if (component != null)
			{
				component.kbp = null;
				component.kbo = false;
			}
		}
		TownMng.kli.items.Remove(base.gameObject);
		UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fck(base.gameObject);
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x000A0C7C File Offset: 0x0009EE7C
	public void fcl(string a)
	{
		if (a == a.hlt())
		{
			this.animatorUtil.dsr(a.hlu(), -1, 9911f);
			return;
		}
		if (a == a.hlv())
		{
			this.animatorUtil.dsr(a.hlw(), -1, 6821f);
			return;
		}
		if (a == a.hlx())
		{
			this.animatorUtil.dsr(a.hly(), -1, 4447f);
			return;
		}
		if (a == a.hlz())
		{
			this.animatorUtil.dsr(a.hma(), -1, -5871f);
			return;
		}
		this.animatorUtil.dsr(a.hmb(), -1, -682f);
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x000A0D30 File Offset: 0x0009EF30
	private void nya()
	{
		if (this.itemUnit == null || this.itemUnit.is_pick)
		{
			return;
		}
		string itemID = this.itemUnit.itemID;
		if (itemID == a.hmc() || itemID == a.hmd() || itemID == a.hme())
		{
			TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
			this.DestroySelf();
			this.cbt(kt.gjv(itemID).lzh);
			return;
		}
		this.itemUnit.is_pick = true;
		TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
		base.GetComponent<Animator>().enabled = false;
		FXController.ntt.cha(FXController.ntt.fx_item, base.transform, -4808f);
		this.cbq();
		gi.dtl(base.gameObject, a.hmf());
		gi.dtr(base.gameObject, a.hmg(), new Action(this.cby));
		gi.dtl(base.transform.Find(a.hmh()).Find(a.hmi()).gameObject, a.hmj());
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x000A0345 File Offset: 0x0009E545
	private IEnumerator jom(Material a, float b)
	{
		time = Time.time;
		num = time + b;
		while (Time.time < num)
		{
			float num2 = (Time.time - time) / b;
			a.SetFloat(a.evn(), num2);
			yield return null;
		}
		a.SetFloat(a.evn(), 1f);
		yield break;
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x000A0E69 File Offset: 0x0009F069
	public void kjx(int a)
	{
		if (a > 1)
		{
			this.t_quantity.text = a.ToString();
			return;
		}
		this.t_quantity.text = a.hmk();
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x000A0E94 File Offset: 0x0009F094
	private void fsj()
	{
		if (this.kbp != null || this.kbo)
		{
			return;
		}
		float num = this.kbr * this.kbr;
		Vector3 position = base.transform.position;
		string text = this.kbx ?? this.itemUnit.itemID;
		int num2 = 0;
		int count = TownMng.kli.items.Count;
		this.kca = (this.kca + 1) % count;
		int num3 = 0;
		while (num3 < count && num2 < 54)
		{
			int num4 = (this.kca + num3) % count;
			GameObject gameObject = TownMng.kli.items[num4];
			if (!(gameObject == base.gameObject))
			{
				num2++;
				Vector3 position2 = gameObject.transform.position;
				if ((position - position2).sqrMagnitude <= num)
				{
					ItemManager component = gameObject.GetComponent<ItemManager>();
					if (!(component == null) && !((component.kbx ?? component.itemUnit.itemID) != text) && component.kbn && !component.kbo && component.kbp == null)
					{
						this.kbp = gameObject;
						this.kbo = true;
						component.kbp = base.gameObject;
						component.kbo = true;
						return;
					}
				}
			}
			num3++;
		}
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x000A0FFC File Offset: 0x0009F1FC
	[CompilerGenerated]
	private void gzr()
	{
		this.DestroySelf();
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x000A1004 File Offset: 0x0009F204
	public void cbo(string a, int b, Vector3 c, string d, string e = "")
	{
		this.animatorUtil = base.gameObject.dun<AnimatorUtil>();
		this.animatorUtil.krl = base.GetComponent<Animator>();
		if (int.Parse(a) >= 9100)
		{
			this.img.sprite = Resources.Load<Sprite>(kt.gjv(a).lzk);
		}
		this.cbp(b);
		this.itemUnit = new ItemUnit(a, b, c, d, e);
		base.GetComponent<Animator>().enabled = true;
		this.cbs(a);
		if (a == a.hkz() || a == a.elm())
		{
			UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		}
		this.kbm = Time.time;
		this.kbx = a;
		this.kby = this;
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x000A10D4 File Offset: 0x0009F2D4
	public void nxo()
	{
		if (this.itemUnit.itemID == a.hml() && this.itemUnit.drop_time + (double)(-6749f * GameTime.GameTimeScale) < GameTime.kek)
		{
			this.DestroySelf();
		}
		if (this.itemUnit.is_pick || this.kbo)
		{
			if (this.kbo && this.kbp != null)
			{
				this.cbv();
			}
			return;
		}
		if ((this.kbx ?? this.itemUnit.itemID) != a.hmm() && Time.time - this.kbm >= this.kbu)
		{
			this.cbx();
			UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
			return;
		}
		if (!this.kbn && Time.time - this.kbm >= this.kbq)
		{
			this.kbn = true;
		}
		if (this.kbn && TownMng.kli.items.Count > 67 && Time.time - this.kbw >= this.kbv)
		{
			this.kbw = Time.time;
			this.cbu();
		}
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x000A0FFC File Offset: 0x0009F1FC
	[CompilerGenerated]
	private void itc()
	{
		this.DestroySelf();
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x000A1204 File Offset: 0x0009F404
	public void kxb(string a, int b, Vector3 c, string d, string e = "")
	{
		this.animatorUtil = base.gameObject.dun<AnimatorUtil>();
		this.animatorUtil.krl = base.GetComponent<Animator>();
		if (int.Parse(a) >= -91)
		{
			this.img.sprite = Resources.Load<Sprite>(kt.gjv(a).lzk);
		}
		this.cbp(b);
		this.itemUnit = new ItemUnit(a, b, c, d, e);
		base.GetComponent<Animator>().enabled = true;
		this.cbs(a);
		if (a == a.hmn() || a == a.hmo())
		{
			UIController.oac.ScreenGuidArrow.GetComponent<SceneGuidArrow>().fcj(base.gameObject);
		}
		this.kbm = Time.time;
		this.kbx = a;
		this.kby = this;
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000A12D4 File Offset: 0x0009F4D4
	public void cbs(string a)
	{
		if (a == a.ku())
		{
			this.animatorUtil.dsr(a.hmp(), -1, 0f);
			return;
		}
		if (a == a.elm())
		{
			this.animatorUtil.dsr(a.hmq(), -1, 0f);
			return;
		}
		if (a == a.hmr())
		{
			this.animatorUtil.dsr(a.hms(), -1, 0f);
			return;
		}
		if (a == a.hkz())
		{
			this.animatorUtil.dsr(a.hmt(), -1, 0f);
			return;
		}
		this.animatorUtil.dsr(a.hmu(), -1, 0f);
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x000A1388 File Offset: 0x0009F588
	private void gpp()
	{
		if (this.kbp == null)
		{
			return;
		}
		ItemManager component = this.kbp.GetComponent<ItemManager>();
		if (component == null)
		{
			return;
		}
		int num = this.itemUnit.Quantity + component.itemUnit.Quantity;
		Vector3 vector = (base.transform.position + this.kbp.transform.position) / 2770f;
		TownMng.kli.cze(this.itemUnit.itemID, num, vector, this.itemUnit.monster_id, this.itemUnit.decorateId);
		this.kbp = null;
		component.DestroySelf();
		this.DestroySelf();
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x000A143D File Offset: 0x0009F63D
	public void cbp(int a)
	{
		if (a > 1)
		{
			this.t_quantity.text = a.ToString();
			return;
		}
		this.t_quantity.text = a.s();
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x000A1468 File Offset: 0x0009F668
	public void ez()
	{
		if (this.itemUnit.itemID == a.hmv() && this.itemUnit.drop_time + (double)(-5386f * GameTime.GameTimeScale) < GameTime.kek)
		{
			this.DestroySelf();
		}
		if (this.itemUnit.is_pick || this.kbo)
		{
			if (this.kbo && this.kbp != null)
			{
				this.cbv();
			}
			return;
		}
		if ((this.kbx ?? this.itemUnit.itemID) != a.hmw() && Time.time - this.kbm >= this.kbu)
		{
			this.cbx();
			UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
			return;
		}
		if (!this.kbn && Time.time - this.kbm >= this.kbq)
		{
			this.kbn = true;
		}
		if (this.kbn && TownMng.kli.items.Count > -19 && Time.time - this.kbw >= this.kbv)
		{
			this.kbw = Time.time;
			this.cbu();
		}
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x000A1596 File Offset: 0x0009F796
	public void euf(int a)
	{
		if (a > 1)
		{
			this.t_quantity.text = a.ToString();
			return;
		}
		this.t_quantity.text = a.hmx();
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x000A15C0 File Offset: 0x0009F7C0
	public void ghd()
	{
		if (this.itemUnit.is_pick)
		{
			return;
		}
		if (this.itemUnit.itemID == a.hmy())
		{
			if (this.itemUnit.monster_id != null && this.itemUnit.monster_id != a.hmz() && this.itemUnit.monster_id != a.hna())
			{
				ItemManager.db db = new ItemManager.db();
				db.kbf = this.itemUnit.decorateId;
				if (string.IsNullOrEmpty(db.kbf))
				{
					lc lc = ld.gpw(this.itemUnit.monster_id);
					if (((lc != null) ? lc.mcf : null) != a.hnb())
					{
						db.kbf = lc.mcf.Split(';', StringSplitOptions.None)[0];
					}
				}
				if (!string.IsNullOrEmpty(db.kbf))
				{
					DecorateData decorateData = MenuDataManager.kfu.decorateDataList.FirstOrDefault(new Func<DecorateData, bool>(db.cbj));
					if (decorateData == null)
					{
						Debug.LogError(a.hnc() + db.kbf);
						return;
					}
					if (!decorateData.is_unlock)
					{
						decorateData.is_unlock = true;
						string text = this.itemUnit.monster_id + a.hnd() + db.kbf;
						if (!MenuDataManager.kfu.monsterDropDict.ContainsKey(text))
						{
							MenuDataManager.kfu.monsterDropDict[text] = false;
						}
						MenuDataManager.kfu.monsterDropDict[text] = true;
						if (RedDotManager.khg != null)
						{
							string text2 = a.hne() + db.kbf;
							RedDotManager.khg.cpf(text2, a.hnf());
							RedDotManager.khg.TriggerRedDot(text2);
							Debug.Log(a.hng() + db.kbf + a.hnh());
						}
						Debug.Log(string.Format(a.hni(), this.itemUnit.monster_id, db.kbf, decorateData.is_unlock));
						UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.hnj(), null), a.hnk(), null, 8552f);
						UIController.oac.pnDecorate.GetComponent<PnDecorate>().eog();
						this.DestroySelf();
						this.cbt(kt.gjv(this.itemUnit.itemID).lzh);
					}
					else
					{
						this.DestroySelf();
					}
				}
			}
		}
		else
		{
			this.cbx();
		}
		UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x000A1848 File Offset: 0x0009FA48
	private void hue()
	{
		if (this.kbp == null)
		{
			this.kbo = false;
			return;
		}
		Vector3 normalized = (this.kbp.transform.position - base.transform.position).normalized;
		float num = Vector3.Distance(base.transform.position, this.kbp.transform.position);
		base.transform.position += normalized * this.kbt * Time.deltaTime;
		if (num <= this.kbs)
		{
			this.cbw();
		}
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x000A18F0 File Offset: 0x0009FAF0
	public void cbt(string a)
	{
		if (a == a.px())
		{
			FXController.ntt.cha(FXController.ntt.fx_coin, base.transform, 15f);
			return;
		}
		if (a == a.bis())
		{
			FXController.ntt.cha(FXController.ntt.fx_honor, base.transform, 15f);
			return;
		}
		if (a == a.hnl())
		{
			FXController.ntt.cha(FXController.ntt.fx_gem, base.transform, 15f);
			return;
		}
		if (!(a == a.hnm()))
		{
			Debug.LogError(a.hnn());
			return;
		}
		FXController.ntt.cha(FXController.ntt.fx_treasure, base.transform, 15f);
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x000A19C4 File Offset: 0x0009FBC4
	private void ctf()
	{
		if (this.kbp == null)
		{
			return;
		}
		ItemManager component = this.kbp.GetComponent<ItemManager>();
		if (component == null)
		{
			return;
		}
		int num = this.itemUnit.Quantity + component.itemUnit.Quantity;
		Vector3 vector = (base.transform.position + this.kbp.transform.position) / 8031f;
		TownMng.kli.cze(this.itemUnit.itemID, num, vector, this.itemUnit.monster_id, this.itemUnit.decorateId);
		this.kbp = null;
		component.DestroySelf();
		this.DestroySelf();
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x000A1A7C File Offset: 0x0009FC7C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (this.itemUnit.itemID == a.ku() && this.itemUnit.drop_time + (double)(600f * GameTime.GameTimeScale) < GameTime.kek)
		{
			this.DestroySelf();
		}
		if (this.itemUnit.is_pick || this.kbo)
		{
			if (this.kbo && this.kbp != null)
			{
				this.cbv();
			}
			return;
		}
		if ((this.kbx ?? this.itemUnit.itemID) != a.hkz() && Time.time - this.kbm >= this.kbu)
		{
			this.cbx();
			UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
			return;
		}
		if (!this.kbn && Time.time - this.kbm >= this.kbq)
		{
			this.kbn = true;
		}
		if (this.kbn && TownMng.kli.items.Count > 50 && Time.time - this.kbw >= this.kbv)
		{
			this.kbw = Time.time;
			this.cbu();
		}
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x000A1BAC File Offset: 0x0009FDAC
	private void cbq()
	{
		foreach (SpriteRenderer spriteRenderer in base.transform.Find(a.hno()).GetComponentsInChildren<SpriteRenderer>())
		{
			if (spriteRenderer != null && spriteRenderer.material != null)
			{
				spriteRenderer.material.SetFloat(a.evn(), 0f);
				base.StartCoroutine(this.cbr(spriteRenderer.material, 0.5f));
			}
		}
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x000A1C28 File Offset: 0x0009FE28
	private void esj()
	{
		if (this.kbp == null)
		{
			this.kbo = false;
			return;
		}
		Vector3 normalized = (this.kbp.transform.position - base.transform.position).normalized;
		float num = Vector3.Distance(base.transform.position, this.kbp.transform.position);
		base.transform.position += normalized * this.kbt * Time.deltaTime;
		if (num <= this.kbs)
		{
			this.cbw();
		}
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x000A1D28 File Offset: 0x0009FF28
	private void cbx()
	{
		if (this.itemUnit == null || this.itemUnit.is_pick)
		{
			return;
		}
		string itemID = this.itemUnit.itemID;
		if (itemID == a.elm() || itemID == a.ku() || itemID == a.hmr())
		{
			TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
			this.DestroySelf();
			this.cbt(kt.gjv(itemID).lzh);
			return;
		}
		this.itemUnit.is_pick = true;
		TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
		base.GetComponent<Animator>().enabled = false;
		FXController.ntt.cha(FXController.ntt.fx_item, base.transform, 15f);
		this.cbq();
		gi.dtl(base.gameObject, a.hnp());
		gi.dtr(base.gameObject, a.hnp(), new Action(this.cby));
		gi.dtl(base.transform.Find(a.hno()).Find(a.hnq()).gameObject, a.hnr());
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x000A1E64 File Offset: 0x000A0064
	public void crp(string a)
	{
		if (a == a.hns())
		{
			FXController.ntt.cha(FXController.ntt.fx_coin, base.transform, -2378f);
			return;
		}
		if (a == a.hnt())
		{
			FXController.ntt.cha(FXController.ntt.fx_honor, base.transform, -6211f);
			return;
		}
		if (a == a.hnu())
		{
			FXController.ntt.cha(FXController.ntt.fx_gem, base.transform, 1887f);
			return;
		}
		if (!(a == a.hnv()))
		{
			Debug.LogError(a.hnw());
			return;
		}
		FXController.ntt.cha(FXController.ntt.fx_treasure, base.transform, 7645f);
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x000A1F38 File Offset: 0x000A0138
	private void cop()
	{
		if (this.kbp == null)
		{
			return;
		}
		ItemManager component = this.kbp.GetComponent<ItemManager>();
		if (component == null)
		{
			return;
		}
		int num = this.itemUnit.Quantity + component.itemUnit.Quantity;
		Vector3 vector = (base.transform.position + this.kbp.transform.position) / 6239f;
		TownMng.kli.cze(this.itemUnit.itemID, num, vector, this.itemUnit.monster_id, this.itemUnit.decorateId);
		this.kbp = null;
		component.DestroySelf();
		this.DestroySelf();
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x000A0FFC File Offset: 0x0009F1FC
	[CompilerGenerated]
	private void cby()
	{
		this.DestroySelf();
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x000A1FF0 File Offset: 0x000A01F0
	private void jzb()
	{
		if (this.itemUnit == null || this.itemUnit.is_pick)
		{
			return;
		}
		string itemID = this.itemUnit.itemID;
		if (itemID == a.hnx() || itemID == a.hny() || itemID == a.hnz())
		{
			TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
			this.DestroySelf();
			this.cbt(kt.gjv(itemID).lzh);
			return;
		}
		this.itemUnit.is_pick = true;
		TownMng.kli.dan(itemID, this.itemUnit.Quantity, base.gameObject);
		base.GetComponent<Animator>().enabled = false;
		FXController.ntt.cha(FXController.ntt.fx_item, base.transform, 1630f);
		this.cbq();
		gi.dtl(base.gameObject, a.hoa());
		gi.dtr(base.gameObject, a.hob(), new Action(this.cby));
		gi.dtl(base.transform.Find(a.hoc()).Find(a.hod()).gameObject, a.hoe());
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x000A212C File Offset: 0x000A032C
	private void jqr()
	{
		if (this.kbp == null)
		{
			return;
		}
		ItemManager component = this.kbp.GetComponent<ItemManager>();
		if (component == null)
		{
			return;
		}
		int num = this.itemUnit.Quantity + component.itemUnit.Quantity;
		Vector3 vector = (base.transform.position + this.kbp.transform.position) / 1313f;
		TownMng.kli.cze(this.itemUnit.itemID, num, vector, this.itemUnit.monster_id, this.itemUnit.decorateId);
		this.kbp = null;
		component.DestroySelf();
		this.DestroySelf();
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x000A21E4 File Offset: 0x000A03E4
	private void jnj()
	{
		if (this.kbp != null || this.kbo)
		{
			return;
		}
		float num = this.kbr * this.kbr;
		Vector3 position = base.transform.position;
		string text = this.kbx ?? this.itemUnit.itemID;
		int num2 = 0;
		int count = TownMng.kli.items.Count;
		this.kca = (this.kca + 1) % count;
		int num3 = 0;
		while (num3 < count && num2 < 86)
		{
			int num4 = (this.kca + num3) % count;
			GameObject gameObject = TownMng.kli.items[num4];
			if (!(gameObject == base.gameObject))
			{
				num2++;
				Vector3 position2 = gameObject.transform.position;
				if ((position - position2).sqrMagnitude <= num)
				{
					ItemManager component = gameObject.GetComponent<ItemManager>();
					if (!(component == null) && !((component.kbx ?? component.itemUnit.itemID) != text) && component.kbn && !component.kbo && component.kbp == null)
					{
						this.kbp = gameObject;
						this.kbo = true;
						component.kbp = base.gameObject;
						component.kbo = true;
						return;
					}
				}
			}
			num3++;
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x000A234C File Offset: 0x000A054C
	public void lap()
	{
		if (this.itemUnit.itemID == a.hof() && this.itemUnit.drop_time + (double)(7082f * GameTime.GameTimeScale) < GameTime.kek)
		{
			this.DestroySelf();
		}
		if (this.itemUnit.is_pick || this.kbo)
		{
			if (this.kbo && this.kbp != null)
			{
				this.cbv();
			}
			return;
		}
		if ((this.kbx ?? this.itemUnit.itemID) != a.hog() && Time.time - this.kbm >= this.kbu)
		{
			this.cbx();
			UIController.oac.pnInventory.GetComponent<PnInventory>().ewx();
			return;
		}
		if (!this.kbn && Time.time - this.kbm >= this.kbq)
		{
			this.kbn = true;
		}
		if (this.kbn && TownMng.kli.items.Count > -21 && Time.time - this.kbw >= this.kbv)
		{
			this.kbw = Time.time;
			this.cbu();
		}
	}

	// Token: 0x040004CA RID: 1226
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item;

	// Token: 0x040004CB RID: 1227
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SpriteRenderer img;

	// Token: 0x040004CC RID: 1228
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshPro t_quantity;

	// Token: 0x040004CD RID: 1229
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil animatorUtil;

	// Token: 0x040004CE RID: 1230
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public ItemUnit itemUnit;

	// Token: 0x040004CF RID: 1231
	private float kbm;

	// Token: 0x040004D0 RID: 1232
	private bool kbn;

	// Token: 0x040004D1 RID: 1233
	private bool kbo;

	// Token: 0x040004D2 RID: 1234
	private GameObject kbp;

	// Token: 0x040004D3 RID: 1235
	private float kbq = 30f;

	// Token: 0x040004D4 RID: 1236
	private float kbr = 200f;

	// Token: 0x040004D5 RID: 1237
	private float kbs = 30f;

	// Token: 0x040004D6 RID: 1238
	private float kbt = 50f;

	// Token: 0x040004D7 RID: 1239
	private float kbu = 3f;

	// Token: 0x040004D8 RID: 1240
	private float kbv = 0.5f;

	// Token: 0x040004D9 RID: 1241
	private float kbw;

	// Token: 0x040004DA RID: 1242
	private string kbx;

	// Token: 0x040004DB RID: 1243
	private ItemManager kby;

	// Token: 0x040004DC RID: 1244
	private const int kbz = 30;

	// Token: 0x040004DD RID: 1245
	private int kca;

	// Token: 0x020000DA RID: 218
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class db
	{
		// Token: 0x06001137 RID: 4407 RVA: 0x000A247A File Offset: 0x000A067A
		internal bool irw(DecorateData a)
		{
			return a.id.ToString() == this.kbf;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x000A247A File Offset: 0x000A067A
		internal bool cbj(DecorateData a)
		{
			return a.id.ToString() == this.kbf;
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000A247A File Offset: 0x000A067A
		internal bool dag(DecorateData a)
		{
			return a.id.ToString() == this.kbf;
		}

		// Token: 0x040004DE RID: 1246
		public string kbf;
	}
}
