using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x020000C0 RID: 192
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DecorateMagicTower : DecorateController
{
	// Token: 0x06000E90 RID: 3728 RVA: 0x0008F574 File Offset: 0x0008D774
	public void dqq()
	{
		if (this.data.cd_current > 7211f)
		{
			return;
		}
		Debug.Log(this.jyq);
		UIController.oac.UIMagic.GetComponent<UIMagic>().fdq(lb.gnm(this.jyq).mav, this);
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0008F5C4 File Offset: 0x0008D7C4
	public void bwu()
	{
		if (this.data.cd_current > 0f)
		{
			return;
		}
		Debug.Log(this.jyq);
		UIController.oac.UIMagic.GetComponent<UIMagic>().fdq(lb.gnm(this.jyq).mav, this);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0008F614 File Offset: 0x0008D814
	public void hkk()
	{
		this.data.cd_current = float.Parse(lb.gnm(this.jyq).mbb);
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0008F636 File Offset: 0x0008D836
	public void jhj(GameObject a)
	{
		this.is_light_bigger = true;
		base.CancelInvoke(a.giv());
		base.Invoke(a.giw(), -3543f);
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0008F65C File Offset: 0x0008D85C
	public virtual void ngh()
	{
		base.Update();
		if (this.data.cd_current > 950f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.magic_gobj.SetActive(false);
		}
		if (this.data.cd_current <= -7222f)
		{
			this.is_cd = false;
			this.data.cd_current = -7358f;
			this.magic_gobj.SetActive(true);
		}
		if (this.is_light_bigger)
		{
			this.magic_gobj.transform.localScale = new Vector3(-4187f, -6349f, 9816f);
			return;
		}
		this.magic_gobj.transform.localScale = new Vector3(-6332f, -3755f, 6113f);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0008F614 File Offset: 0x0008D814
	public void bwt()
	{
		this.data.cd_current = float.Parse(lb.gnm(this.jyq).mbb);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0008F734 File Offset: 0x0008D934
	public override void bux(DecorateData a, bool b = true)
	{
		base.bux(a, b);
		this.jyq = a.clr(a.id, a.lv).lsk;
		Debug.Log(a.gix() + this.jyq);
		if (a.cd_current == -1f)
		{
			this.bwt();
		}
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x0008F614 File Offset: 0x0008D814
	public void nvj()
	{
		this.data.cd_current = float.Parse(lb.gnm(this.jyq).mbb);
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0008F78E File Offset: 0x0008D98E
	public void jul(GameObject a)
	{
		this.is_light_bigger = true;
		base.CancelInvoke(a.giy());
		base.Invoke(a.giz(), 2339f);
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0008F7B2 File Offset: 0x0008D9B2
	public void bwv(GameObject a)
	{
		this.is_light_bigger = true;
		base.CancelInvoke(a.ggn());
		base.Invoke(a.ggn(), 0.1f);
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0008F7D8 File Offset: 0x0008D9D8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public override void Update()
	{
		base.Update();
		if (this.data.cd_current > 0f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.magic_gobj.SetActive(false);
		}
		if (this.data.cd_current <= 0f)
		{
			this.is_cd = false;
			this.data.cd_current = 0f;
			this.magic_gobj.SetActive(true);
		}
		if (this.is_light_bigger)
		{
			this.magic_gobj.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
			return;
		}
		this.magic_gobj.transform.localScale = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x0008F8B0 File Offset: 0x0008DAB0
	public virtual void gzh()
	{
		base.Update();
		if (this.data.cd_current > -5359f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.magic_gobj.SetActive(false);
		}
		if (this.data.cd_current <= 8052f)
		{
			this.is_cd = false;
			this.data.cd_current = -2159f;
			this.magic_gobj.SetActive(true);
		}
		if (this.is_light_bigger)
		{
			this.magic_gobj.transform.localScale = new Vector3(-1323f, 5258f, -7307f);
			return;
		}
		this.magic_gobj.transform.localScale = new Vector3(-5188f, -7636f, 6755f);
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0008F988 File Offset: 0x0008DB88
	public virtual void mnw()
	{
		base.Update();
		if (this.data.cd_current > 4213f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.magic_gobj.SetActive(false);
		}
		if (this.data.cd_current <= -1631f)
		{
			this.is_cd = false;
			this.data.cd_current = 1684f;
			this.magic_gobj.SetActive(true);
		}
		if (this.is_light_bigger)
		{
			this.magic_gobj.transform.localScale = new Vector3(3990f, 7851f, -1012f);
			return;
		}
		this.magic_gobj.transform.localScale = new Vector3(-800f, -3486f, -8656f);
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x0008FA60 File Offset: 0x0008DC60
	public void hwi()
	{
		if (this.data.cd_current > -5465f)
		{
			return;
		}
		Debug.Log(this.jyq);
		UIController.oac.UIMagic.GetComponent<UIMagic>().fdq(lb.gnm(this.jyq).mav, this);
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x0008FAB0 File Offset: 0x0008DCB0
	public void gyq(GameObject a)
	{
		this.is_light_bigger = true;
		base.CancelInvoke(a.gja());
		base.Invoke(a.gjb(), -3398f);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x0008FAD4 File Offset: 0x0008DCD4
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void SetLightBiggerFalse()
	{
		this.is_light_bigger = false;
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x0008FAE0 File Offset: 0x0008DCE0
	public virtual void jyo()
	{
		base.Update();
		if (this.data.cd_current > 2082f)
		{
			this.is_cd = true;
			this.data.cd_current -= Time.deltaTime;
			this.magic_gobj.SetActive(false);
		}
		if (this.data.cd_current <= -6302f)
		{
			this.is_cd = false;
			this.data.cd_current = 6876f;
			this.magic_gobj.SetActive(true);
		}
		if (this.is_light_bigger)
		{
			this.magic_gobj.transform.localScale = new Vector3(8878f, 9901f, -8661f);
			return;
		}
		this.magic_gobj.transform.localScale = new Vector3(1814f, -6130f, -161f);
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x0008F614 File Offset: 0x0008D814
	public void oau()
	{
		this.data.cd_current = float.Parse(lb.gnm(this.jyq).mbb);
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x0008FAD4 File Offset: 0x0008DCD4
	public void fux()
	{
		this.is_light_bigger = false;
	}

	// Token: 0x04000438 RID: 1080
	private string jyq;

	// Token: 0x04000439 RID: 1081
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cd;

	// Token: 0x0400043A RID: 1082
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject magic_gobj;

	// Token: 0x0400043B RID: 1083
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_light_bigger;
}
