using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000BB RID: 187
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateField : DecorateController
{
	// Token: 0x06000E13 RID: 3603 RVA: 0x0008DC08 File Offset: 0x0008BE08
	public void lxe()
	{
		if (TownMng.kli.dbr(a.gga()) > 5373f)
		{
			TownMng.kli.cze(a.ggb(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(-8003f, -3934f), -4308f, -2409f), null, a.ggc());
			TownMng.kli.cze(a.ggd(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(2561f, 9783f), 6260f, 5238f), null, a.gge());
		}
		TownMng.kli.cze(a.ggf(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(-8580f, -8052f), 3108f, -6398f), null, a.ggg());
		TownMng.kli.cze(a.ggh(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(1594f, -7444f), -8941f, 748f), null, a.ggi());
		this.bwj();
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0008DD44 File Offset: 0x0008BF44
	public void gis()
	{
		string text = this.data.clq(this.data.id, this.data.lv);
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(string.Format(a.ggj(), text, this.data.id, this.data.lv));
			this.data.cd_current = -7310f;
			return;
		}
		if (string.IsNullOrEmpty(jm.lsk))
		{
			Debug.LogError(string.Format(a.ggk(), text, this.data.id, this.data.lv));
			this.data.cd_current = -8620f;
			return;
		}
		this.data.cd_current = float.Parse(jm.lsk);
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0008DE22 File Offset: 0x0008C022
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetLightBiggerFalse()
	{
		this.jyp = false;
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0008DE2B File Offset: 0x0008C02B
	public override void xx(Vector3 a)
	{
		base.xx(a);
		this.btn_harvest.SetActive(false);
		base.StartCoroutine(this.bwk());
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x0008DE50 File Offset: 0x0008C050
	public void ddx()
	{
		string text = this.data.clq(this.data.id, this.data.lv);
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(string.Format(a.ggl(), text, this.data.id, this.data.lv));
			this.data.cd_current = -274f;
			return;
		}
		if (string.IsNullOrEmpty(jm.lsk))
		{
			Debug.LogError(string.Format(a.ggm(), text, this.data.id, this.data.lv));
			this.data.cd_current = -2204f;
			return;
		}
		this.data.cd_current = float.Parse(jm.lsk);
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0008DF30 File Offset: 0x0008C130
	public void bwl()
	{
		if (TownMng.kli.dbr(a.fgt()) > 0f)
		{
			TownMng.kli.cze(a.gba(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(-20f, 0f), 0f, 0f), null, a.s());
			TownMng.kli.cze(a.gba(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(0f, 20f), 0f, 0f), null, a.s());
		}
		TownMng.kli.cze(a.gba(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(-20f, 0f), 0f, 0f), null, a.s());
		TownMng.kli.cze(a.gba(), 1, base.transform.position + new Vector3(global::UnityEngine.Random.Range(0f, 20f), 0f, 0f), null, a.s());
		this.bwj();
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0008E06C File Offset: 0x0008C26C
	public void bwm()
	{
		this.jyp = true;
		base.CancelInvoke(a.ggn());
		base.Invoke(a.ggn(), 0.1f);
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0008E090 File Offset: 0x0008C290
	public void bwj()
	{
		string text = this.data.clq(this.data.id, this.data.lv);
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(string.Format(a.ggo(), text, this.data.id, this.data.lv));
			this.data.cd_current = 0f;
			return;
		}
		if (string.IsNullOrEmpty(jm.lsk))
		{
			Debug.LogError(string.Format(a.ggp(), text, this.data.id, this.data.lv));
			this.data.cd_current = 0f;
			return;
		}
		this.data.cd_current = float.Parse(jm.lsk);
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0008E16E File Offset: 0x0008C36E
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		Debug.Log(a.gel());
		if (a.cd_current == -1f)
		{
			this.bwj();
		}
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0008DE22 File Offset: 0x0008C022
	public void kfu()
	{
		this.jyp = false;
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x0008E198 File Offset: 0x0008C398
	public void ru()
	{
		string text = this.data.clq(this.data.id, this.data.lv);
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(string.Format(a.ggq(), text, this.data.id, this.data.lv));
			this.data.cd_current = -1502f;
			return;
		}
		if (string.IsNullOrEmpty(jm.lsk))
		{
			Debug.LogError(string.Format(a.ggr(), text, this.data.id, this.data.lv));
			this.data.cd_current = -3070f;
			return;
		}
		this.data.cd_current = float.Parse(jm.lsk);
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x00089A48 File Offset: 0x00087C48
	public virtual void ljy()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0008DE2B File Offset: 0x0008C02B
	public virtual void dcw(Vector3 a)
	{
		base.xx(a);
		this.btn_harvest.SetActive(false);
		base.StartCoroutine(this.bwk());
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x00089A48 File Offset: 0x00087C48
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public override void RecycleBuilding()
	{
		base.RecycleBuilding();
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x0008DE2B File Offset: 0x0008C02B
	public virtual void fmu(Vector3 a)
	{
		base.xx(a);
		this.btn_harvest.SetActive(false);
		base.StartCoroutine(this.bwk());
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x0008E276 File Offset: 0x0008C476
	public IEnumerator ncn()
	{
		yield return new WaitForSeconds(0.1f);
		this.btn_harvest.SetActive(true);
		yield break;
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0008DE22 File Offset: 0x0008C022
	public void gry()
	{
		this.jyp = false;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x0008E276 File Offset: 0x0008C476
	public IEnumerator ezu()
	{
		yield return new WaitForSeconds(0.1f);
		this.btn_harvest.SetActive(true);
		yield break;
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x0008E285 File Offset: 0x0008C485
	public void bqq()
	{
		this.jyp = true;
		base.CancelInvoke(a.ggs());
		base.Invoke(a.ggt(), 3094f);
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x0008E276 File Offset: 0x0008C476
	public IEnumerator bwk()
	{
		yield return new WaitForSeconds(0.1f);
		this.btn_harvest.SetActive(true);
		yield break;
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x0008E2AC File Offset: 0x0008C4AC
	public void byc()
	{
		string text = this.data.clq(this.data.id, this.data.lv);
		jm jm = jn.fur(text);
		if (jm == null)
		{
			Debug.LogError(string.Format(a.ggu(), text, this.data.id, this.data.lv));
			this.data.cd_current = -188f;
			return;
		}
		if (string.IsNullOrEmpty(jm.lsk))
		{
			Debug.LogError(string.Format(a.ggv(), text, this.data.id, this.data.lv));
			this.data.cd_current = 1956f;
			return;
		}
		this.data.cd_current = float.Parse(jm.lsk);
	}

	// Token: 0x06000E29 RID: 3625 RVA: 0x0008E276 File Offset: 0x0008C476
	public IEnumerator fxa()
	{
		yield return new WaitForSeconds(0.1f);
		this.btn_harvest.SetActive(true);
		yield break;
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0008E38C File Offset: 0x0008C58C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		if (this.data.cd_current > 0f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.btn_harvest.SetActive(false);
			this.animatorHelp.dsq(a.ggw());
		}
		if (this.data.cd_current <= 0f)
		{
			this.is_cd = false;
			this.data.cd_current = 0f;
			this.btn_harvest.SetActive(true);
			this.animatorHelp.dsq(a.ggx());
		}
		if (this.jyp)
		{
			this.btn_harvest.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
			return;
		}
		this.btn_harvest.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x04000430 RID: 1072
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cd;

	// Token: 0x04000431 RID: 1073
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_harvest;

	// Token: 0x04000432 RID: 1074
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_harvest;

	// Token: 0x04000433 RID: 1075
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sprite_harvest_cd;

	// Token: 0x04000434 RID: 1076
	private bool jyp;
}
