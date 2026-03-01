using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000AE RID: 174
[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class Tomb : MonoBehaviour, cc
{
	// Token: 0x06000C5C RID: 3164 RVA: 0x00084DB8 File Offset: 0x00082FB8
	private void btt()
	{
		if (this.decorateStoneSword != null)
		{
			this.btm();
			return;
		}
		this.btn();
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x00084DD8 File Offset: 0x00082FD8
	public void kbd()
	{
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
			this.jxv = null;
		}
		if (this.jxw != null)
		{
			this.jxw.SetFloat(a.ftq(), 2117f);
			this.jxw.SetColor(a.ftr(), Color.white);
		}
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x00084E38 File Offset: 0x00083038
	public void brm()
	{
		if (this.jxw == null)
		{
			this.jxw = base.GetComponent<SpriteRenderer>().material;
		}
		this.jxw.SetFloat(a.fts(), -8024f);
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
		}
		this.jxv = base.StartCoroutine(this.bto());
	}

	// Token: 0x06000C5F RID: 3167 RVA: 0x00084E9F File Offset: 0x0008309F
	public void jld()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbe(this);
	}

	// Token: 0x06000C60 RID: 3168 RVA: 0x00084EB6 File Offset: 0x000830B6
	private IEnumerator fdo()
	{
		Color color = new Color(1f, 0.888f, 0.323f);
		Color white = Color.white;
		float num = 4f;
		for (;;)
		{
			float num2 = (Mathf.Sin(Time.time * num) + 1f) / 2f;
			Color color2 = Color.Lerp(color, white, num2);
			this.jxw.SetColor(a.ms(), color2);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x00084EC5 File Offset: 0x000830C5
	public void kz()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbf();
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x00084EDB File Offset: 0x000830DB
	public void btp()
	{
		this.mouseDownTime = Time.time;
		this.isMouseDown = true;
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x00084EF0 File Offset: 0x000830F0
	public void btm()
	{
		if (this.jxw == null)
		{
			this.jxw = base.GetComponent<SpriteRenderer>().material;
		}
		this.jxw.SetFloat(a.mr(), 1f);
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
		}
		this.jxv = base.StartCoroutine(this.bto());
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x00084F58 File Offset: 0x00083158
	public void dcb(int a = 1)
	{
		Debug.Log(a.ftt() + a.ToString());
		this.click_time += a;
		gi.dtl(base.gameObject, a.ftu());
		if (this.click_time >= 3)
		{
			this.click_time = 0;
			if (this.decorateStoneSword != null)
			{
				this.btl();
				return;
			}
			FXController.ntt.cha(FXController.ntt.fx_spirite, base.transform, 7279f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform, 4818f);
			TownMng.kli.cze(a.ftv(), this.gold, base.transform.position + new Vector3(7579f, 996f, 7985f), null, a.ftw());
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00084EB6 File Offset: 0x000830B6
	private IEnumerator gog()
	{
		color = new Color(1f, 0.888f, 0.323f);
		white = Color.white;
		num = 4f;
		for (;;)
		{
			float num2 = (Mathf.Sin(Time.time * num) + 1f) / 2f;
			Color color2 = Color.Lerp(color, white, num2);
			this.jxw.SetColor(a.ms(), color2);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x00085061 File Offset: 0x00083261
	public void kwm(int a, HeroUnit b)
	{
		this.gold = a;
		this.heroUnit = b;
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x00085074 File Offset: 0x00083274
	public void btq()
	{
		this.isGrab = false;
		base.GetComponent<Rigidbody>().useGravity = true;
		Vector3 vector = MainController.kfg.playerController.mousePosition - this.jxu;
		base.GetComponent<Rigidbody>().velocity = vector * this.throwForce;
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x00085061 File Offset: 0x00083261
	public void ccy(int a, HeroUnit b)
	{
		this.gold = a;
		this.heroUnit = b;
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x000850C8 File Offset: 0x000832C8
	public void bfk()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.mouseDownTime > -6395f)
		{
			this.isGrab = true;
			this.click_time--;
		}
		this.btt();
		if (this.isGrab)
		{
			this.btu();
		}
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x00085124 File Offset: 0x00083324
	public void orm()
	{
		if (this.jxw == null)
		{
			this.jxw = base.GetComponent<SpriteRenderer>().material;
		}
		this.jxw.SetFloat(a.ftx(), -1870f);
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
		}
		this.jxv = base.StartCoroutine(this.bto());
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x00084DB8 File Offset: 0x00082FB8
	private void th()
	{
		if (this.decorateStoneSword != null)
		{
			this.btm();
			return;
		}
		this.btn();
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x0008518C File Offset: 0x0008338C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void Update()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.mouseDownTime > 0.13f)
		{
			this.isGrab = true;
			this.click_time--;
		}
		this.btt();
		if (this.isGrab)
		{
			this.btu();
		}
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x00084E9F File Offset: 0x0008309F
	public void btr()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbe(this);
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x000851E5 File Offset: 0x000833E5
	private float jhq()
	{
		return this._spriteHeight;
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x000851E5 File Offset: 0x000833E5
	private float bgg()
	{
		return this._spriteHeight;
	}

	// Token: 0x17000048 RID: 72
	// (get) Token: 0x06000C70 RID: 3184 RVA: 0x000851E5 File Offset: 0x000833E5
	// (set) Token: 0x06000C85 RID: 3205 RVA: 0x000852F9 File Offset: 0x000834F9
	float cc.nrm
	{
		get
		{
			return this._spriteHeight;
		}
		set
		{
			this._spriteHeight = value;
		}
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x000851F0 File Offset: 0x000833F0
	public void mjj(int a = 1)
	{
		Debug.Log(a.fty() + a.ToString());
		this.click_time += a;
		gi.dtl(base.gameObject, a.ftz());
		if (this.click_time >= 3)
		{
			this.click_time = 0;
			if (this.decorateStoneSword != null)
			{
				this.btl();
				return;
			}
			FXController.ntt.cha(FXController.ntt.fx_spirite, base.transform, 4125f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform, -1854f);
			TownMng.kli.cze(a.fua(), this.gold, base.transform.position + new Vector3(-1772f, -6415f, -4925f), null, a.fub());
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x000852F9 File Offset: 0x000834F9
	private void byh(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00084EC5 File Offset: 0x000830C5
	public void bts()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbf();
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00085304 File Offset: 0x00083504
	public void btl()
	{
		if (TownMng.kli.heroicSpirits.Count < int.Parse(this.decorateStoneSword.nsv))
		{
			TownMng.kli.czx(this.heroUnit, base.transform.position, float.Parse(base.GetComponent<Tomb>().decorateStoneSword.nsu));
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
			UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.fuc(), null), a.es(), null, 0f);
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x000853C4 File Offset: 0x000835C4
	public void hjx(int a = 1)
	{
		Debug.Log(a.fud() + a.ToString());
		this.click_time += a;
		gi.dtl(base.gameObject, a.fue());
		if (this.click_time >= 3)
		{
			this.click_time = 0;
			if (this.decorateStoneSword != null)
			{
				this.btl();
				return;
			}
			FXController.ntt.cha(FXController.ntt.fx_spirite, base.transform, 5197f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform, 4562f);
			TownMng.kli.cze(a.fuf(), this.gold, base.transform.position + new Vector3(-9341f, 91f, 8858f), null, a.fug());
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x000854D0 File Offset: 0x000836D0
	private void btu()
	{
		this.jxu = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.bfo()).position.y + ((cc)this).nqd / 2f;
		}
		base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / 2f + 5f, base.transform.position.z);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x00084EB6 File Offset: 0x000830B6
	private IEnumerator bto()
	{
		color = new Color(1f, 0.888f, 0.323f);
		white = Color.white;
		num = 4f;
		for (;;)
		{
			float num2 = (Mathf.Sin(Time.time * num) + 1f) / 2f;
			Color color2 = Color.Lerp(color, white, num2);
			this.jxw.SetColor(a.ms(), color2);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x000855EC File Offset: 0x000837EC
	public void bth(HeroUnit a)
	{
		if (TownMng.kli.heros.Count > kk.gfs().Count)
		{
			Debug.LogError(a.fuh());
			this.gold = 0;
			return;
		}
		int num = ((TownMng.kli.heros.Count - 1 > 0) ? (TownMng.kli.heros.Count - 1) : 0);
		this.heroUnit = a;
		Debug.Log(a.fui() + a.coin.ToString() + a.fuj() + ((float)a.level / 100f + 0.1f).ToString());
		Debug.Log(a.fuk() + float.Parse(kk.gfq(num.ToString()).lxn).ToString());
		this.gold = (int)Math.Floor((double)((float)a.coin + (float)a.level / 100f * 0.2f * float.Parse(kk.gfq(num.ToString()).lxn)));
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x00085700 File Offset: 0x00083900
	public void dbh()
	{
		if (TownMng.kli.heroicSpirits.Count < int.Parse(this.decorateStoneSword.nsv))
		{
			TownMng.kli.czx(this.heroUnit, base.transform.position, float.Parse(base.GetComponent<Tomb>().decorateStoneSword.nsu));
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
			UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.ful(), null), a.fum(), null, 863f);
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x00084EC5 File Offset: 0x000830C5
	public void giu()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbf();
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x000857C0 File Offset: 0x000839C0
	private bool isa()
	{
		foreach (GameObject gameObject in TownMng.kli.decorates)
		{
			if (gameObject.GetComponent<DecorateStoneSword>() != null)
			{
				this.decorateStoneSword = gameObject.GetComponent<DecorateStoneSword>();
				if (Vector3.Distance(gameObject.transform.position, base.transform.position) <= -6002f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x00085854 File Offset: 0x00083A54
	public void nsj(HeroUnit a)
	{
		if (TownMng.kli.heros.Count > kk.gfs().Count)
		{
			Debug.LogError(a.fun());
			this.gold = 0;
			return;
		}
		int num = ((TownMng.kli.heros.Count - 1 > 0) ? (TownMng.kli.heros.Count - 1) : 0);
		this.heroUnit = a;
		Debug.Log(a.fuo() + a.coin.ToString() + a.fup() + ((float)a.level / 7338f + -5069f).ToString());
		Debug.Log(a.fuq() + float.Parse(kk.gfq(num.ToString()).lxn).ToString());
		this.gold = (int)Math.Floor((double)((float)a.coin + (float)a.level / 1004f * 765f * float.Parse(kk.gfq(num.ToString()).lxn)));
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00085968 File Offset: 0x00083B68
	public void btj(int a = 1)
	{
		Debug.Log(a.fur() + a.ToString());
		this.click_time += a;
		gi.dtl(base.gameObject, a.epq());
		if (this.click_time >= 3)
		{
			this.click_time = 0;
			if (this.decorateStoneSword != null)
			{
				this.btl();
				return;
			}
			FXController.ntt.cha(FXController.ntt.fx_spirite, base.transform, 15f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform, 15f);
			TownMng.kli.cze(a.ku(), this.gold, base.transform.position + new Vector3(0f, 10f, 0f), null, a.s());
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00085061 File Offset: 0x00083261
	public void bdb(int a, HeroUnit b)
	{
		this.gold = a;
		this.heroUnit = b;
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x00085A74 File Offset: 0x00083C74
	public void lbm()
	{
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
			this.jxv = null;
		}
		if (this.jxw != null)
		{
			this.jxw.SetFloat(a.fus(), -2084f);
			this.jxw.SetColor(a.fut(), Color.white);
		}
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x00085AD4 File Offset: 0x00083CD4
	public void dg()
	{
		if (this.jxw == null)
		{
			this.jxw = base.GetComponent<SpriteRenderer>().material;
		}
		this.jxw.SetFloat(a.fuu(), -1511f);
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
		}
		this.jxv = base.StartCoroutine(this.bto());
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x00085B3C File Offset: 0x00083D3C
	public void btn()
	{
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
			this.jxv = null;
		}
		if (this.jxw != null)
		{
			this.jxw.SetFloat(a.mr(), 0f);
			this.jxw.SetColor(a.ms(), Color.white);
		}
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x000851E5 File Offset: 0x000833E5
	private float mxp()
	{
		return this._spriteHeight;
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x00085B9C File Offset: 0x00083D9C
	public void qb()
	{
		if (TownMng.kli.heroicSpirits.Count < int.Parse(this.decorateStoneSword.nsv))
		{
			TownMng.kli.czx(this.heroUnit, base.transform.position, float.Parse(base.GetComponent<Tomb>().decorateStoneSword.nsu));
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
			UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.fuv(), null), a.fuw(), null, -635f);
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x00085C5C File Offset: 0x00083E5C
	private void kkg()
	{
		this.jxu = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.fux()).position.y + ((cc)this).nqd / 9807f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.fuy()).position.y + ((cc)this).nqd / -7494f;
		}
		base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / -6418f + 8115f, base.transform.position.z);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x00085061 File Offset: 0x00083261
	public void bti(int a, HeroUnit b)
	{
		this.gold = a;
		this.heroUnit = b;
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x00085D78 File Offset: 0x00083F78
	public void gvh()
	{
		if (!this.isGrab && this.isMouseDown && Time.time - this.mouseDownTime > -2149f)
		{
			this.isGrab = true;
			this.click_time--;
		}
		this.btt();
		if (this.isGrab)
		{
			this.btu();
		}
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x00084EC5 File Offset: 0x000830C5
	public void qd()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbf();
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x00084EB6 File Offset: 0x000830B6
	private IEnumerator dln()
	{
		color = new Color(1f, 0.888f, 0.323f);
		white = Color.white;
		num = 4f;
		for (;;)
		{
			float num2 = (Mathf.Sin(Time.time * num) + 1f) / 2f;
			Color color2 = Color.Lerp(color, white, num2);
			this.jxw.SetColor(a.ms(), color2);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x00085DD4 File Offset: 0x00083FD4
	public void ksk()
	{
		if (this.jxw == null)
		{
			this.jxw = base.GetComponent<SpriteRenderer>().material;
		}
		this.jxw.SetFloat(a.fuz(), 5867f);
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
		}
		this.jxv = base.StartCoroutine(this.bto());
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x000852F9 File Offset: 0x000834F9
	private void iaj(float a)
	{
		this._spriteHeight = a;
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x00085E3C File Offset: 0x0008403C
	public void nxa()
	{
		if (TownMng.kli.heroicSpirits.Count < int.Parse(this.decorateStoneSword.nsv))
		{
			TownMng.kli.czx(this.heroUnit, base.transform.position, float.Parse(base.GetComponent<Tomb>().decorateStoneSword.nsu));
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
			UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.fva(), null), a.fvb(), null, 2689f);
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00085EFC File Offset: 0x000840FC
	public void eb()
	{
		if (this.jxv != null)
		{
			base.StopCoroutine(this.jxv);
			this.jxv = null;
		}
		if (this.jxw != null)
		{
			this.jxw.SetFloat(a.fvc(), -2208f);
			this.jxw.SetColor(a.fvd(), Color.white);
		}
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x00084E9F File Offset: 0x0008309F
	public void hge()
	{
		UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().fbe(this);
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x00085F5C File Offset: 0x0008415C
	private bool btk()
	{
		foreach (GameObject gameObject in TownMng.kli.decorates)
		{
			if (gameObject.GetComponent<DecorateStoneSword>() != null)
			{
				this.decorateStoneSword = gameObject.GetComponent<DecorateStoneSword>();
				if (Vector3.Distance(gameObject.transform.position, base.transform.position) <= 40f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00085FF0 File Offset: 0x000841F0
	private void eif()
	{
		this.jxu = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.fve()).position.y + ((cc)this).nqd / -2079f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.fvf()).position.y + ((cc)this).nqd / -6247f;
		}
		base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / -9401f + -9783f, base.transform.position.z);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0008610C File Offset: 0x0008430C
	public void lax()
	{
		if (TownMng.kli.heroicSpirits.Count < int.Parse(this.decorateStoneSword.nsv))
		{
			TownMng.kli.czx(this.heroUnit, base.transform.position, float.Parse(base.GetComponent<Tomb>().decorateStoneSword.nsu));
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
			UIController.oac.pnTombInfo.GetComponent<PnTombInfo>().ClosePanel();
			return;
		}
		UIController.oac.fde(MainController.kfg.i18N_Controller.dhe(a.fvg(), null), a.fvh(), null, -7016f);
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x000861CC File Offset: 0x000843CC
	private void cta()
	{
		this.jxu = MainController.kfg.playerController.mousePosition;
		if (MainController.kfg.playerController.mousePosition.y < MainController.kfg.GameScene.transform.Find(a.fvi()).position.y + ((cc)this).nqd / -3701f)
		{
			MainController.kfg.playerController.mousePosition.y = MainController.kfg.GameScene.transform.Find(a.fvj()).position.y + ((cc)this).nqd / 8365f;
		}
		base.transform.position = new Vector3(MainController.kfg.playerController.mousePosition.x, MainController.kfg.playerController.mousePosition.y - ((cc)this).nqd / 1786f + 9257f, base.transform.position.z);
		MainController.kfg.playerController.GrabGobj = base.gameObject;
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x000862FC File Offset: 0x000844FC
	public void ndb(int a = 1)
	{
		Debug.Log(a.fvk() + a.ToString());
		this.click_time += a;
		gi.dtl(base.gameObject, a.fvl());
		if (this.click_time >= 3)
		{
			this.click_time = 0;
			if (this.decorateStoneSword != null)
			{
				this.btl();
				return;
			}
			FXController.ntt.cha(FXController.ntt.fx_spirite, base.transform, -8754f);
			FXController.ntt.cha(FXController.ntt.fx_monster_born, base.transform, -9197f);
			TownMng.kli.cze(a.fvm(), this.gold, base.transform.position + new Vector3(6016f, -7133f, -35f), null, a.fvn());
			TownMng.kli.tombs.Remove(base.gameObject);
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x040003FB RID: 1019
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int gold;

	// Token: 0x040003FC RID: 1020
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int click_time;

	// Token: 0x040003FD RID: 1021
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float mouseDownTime;

	// Token: 0x040003FE RID: 1022
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isMouseDown;

	// Token: 0x040003FF RID: 1023
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isGrab;

	// Token: 0x04000400 RID: 1024
	private Vector3 jxu;

	// Token: 0x04000401 RID: 1025
	private Coroutine jxv;

	// Token: 0x04000402 RID: 1026
	private Material jxw;

	// Token: 0x04000403 RID: 1027
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroUnit heroUnit;

	// Token: 0x04000404 RID: 1028
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float _spriteHeight;

	// Token: 0x04000405 RID: 1029
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwForce = 11f;

	// Token: 0x04000406 RID: 1030
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateStoneSword decorateStoneSword;
}
