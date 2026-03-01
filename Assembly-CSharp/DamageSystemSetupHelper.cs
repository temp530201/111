using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001AB RID: 427
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DamageSystemSetupHelper : MonoBehaviour
{
	// Token: 0x060022B1 RID: 8881 RVA: 0x00119790 File Offset: 0x00117990
	[ContextMenu("显示详细状态")]
	public void miy()
	{
		Debug.Log(a.rqj());
		if (ObjectPoolManager.kow != null)
		{
			Debug.Log(a.rqk());
		}
		else
		{
			Debug.Log(a.rql());
		}
		if (FXController.ntt != null)
		{
			Debug.Log(a.rqm());
			Debug.Log(a.rqn() + ((FXController.ntt.fx_damage_word != null) ? FXController.ntt.fx_damage_word.name : a.rqo()));
		}
		else
		{
			Debug.Log(a.rqp());
		}
		if (DamageTextManager.lau != null)
		{
			Debug.Log(a.rqq());
			Debug.Log(a.rqr() + DamageTextManager.lau.eiu());
		}
		else
		{
			Debug.Log(a.rqs());
		}
		Debug.Log(a.rqt());
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x0011986C File Offset: 0x00117A6C
	[ContextMenu("显示详细状态")]
	public void kaa()
	{
		Debug.Log(a.rqu());
		if (ObjectPoolManager.kow != null)
		{
			Debug.Log(a.rqv());
		}
		else
		{
			Debug.Log(a.rqw());
		}
		if (FXController.ntt != null)
		{
			Debug.Log(a.rqx());
			Debug.Log(a.rqy() + ((FXController.ntt.fx_damage_word != null) ? FXController.ntt.fx_damage_word.name : a.rqz()));
		}
		else
		{
			Debug.Log(a.rra());
		}
		if (DamageTextManager.lau != null)
		{
			Debug.Log(a.rrb());
			Debug.Log(a.rrc() + DamageTextManager.lau.eiu());
		}
		else
		{
			Debug.Log(a.rrd());
		}
		Debug.Log(a.rre());
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x00119946 File Offset: 0x00117B46
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.autoSetupOnStart)
		{
			this.dtd();
		}
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x00119956 File Offset: 0x00117B56
	private void dtf()
	{
		Debug.Log(a.rrf());
		new GameObject(a.rrg()).AddComponent<ObjectPoolManager>();
		Debug.Log(a.rrh());
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x0011997C File Offset: 0x00117B7C
	private void olp()
	{
		Debug.Log(a.rri());
		new GameObject(a.rrj()).AddComponent<ObjectPoolManager>();
		Debug.Log(a.rrk());
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x00119946 File Offset: 0x00117B46
	private void hkr()
	{
		if (this.autoSetupOnStart)
		{
			this.dtd();
		}
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x001199B8 File Offset: 0x00117BB8
	[ContextMenu("检查伤害系统设置")]
	public void ivt()
	{
		Debug.Log(a.rrl());
		bool flag = true;
		if (ObjectPoolManager.kow == null)
		{
			Debug.LogError(a.rrm());
			Debug.LogError(a.rrn());
			flag = false;
			if (global::UnityEngine.Object.FindObjectOfType<ObjectPoolManager>() == null)
			{
				this.dtf();
			}
		}
		else
		{
			Debug.Log(a.rro());
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.rrp());
			Debug.LogError(a.rrq());
			flag = false;
		}
		else
		{
			Debug.Log(a.rrr());
			if (FXController.ntt.fx_damage_word == null)
			{
				Debug.LogError(a.rrs());
				Debug.LogError(a.rrt());
				flag = false;
			}
			else
			{
				Debug.Log(a.rru());
				this.dte(FXController.ntt.fx_damage_word);
			}
		}
		if (DamageTextManager.lau == null)
		{
			Debug.LogError(a.rrv());
			Debug.LogError(a.rrw());
			flag = false;
			if (global::UnityEngine.Object.FindObjectOfType<DamageTextManager>() == null)
			{
				this.dtg();
			}
		}
		else
		{
			Debug.Log(a.rrx());
		}
		if (flag)
		{
			Debug.Log(a.rry());
		}
		else
		{
			Debug.LogWarning(a.rrz());
		}
		Debug.Log(a.rsa());
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x00119AEB File Offset: 0x00117CEB
	private void eqs()
	{
		Debug.Log(a.rsb());
		new GameObject(a.rsc()).AddComponent<DamageTextManager>();
		Debug.Log(a.rsd());
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x00119B14 File Offset: 0x00117D14
	private void icr(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		if (a.GetComponent<TextMeshPro>() == null)
		{
			Debug.LogError(a.rse() + a.name + a.rsf());
			Debug.LogError(a.rsg());
		}
		else
		{
			Debug.Log(a.rsh() + a.name + a.rsi());
		}
		if (a.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.rsj() + a.name + a.rsk());
			Debug.LogError(a.rsl());
		}
		else
		{
			Debug.Log(a.rsm() + a.name + a.rsn());
		}
		if (a.GetComponent<Collider>() != null)
		{
			Debug.Log(a.rso() + a.name + a.rsp());
			return;
		}
		Debug.LogWarning(a.rsq() + a.name + a.rsr());
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x00119C0C File Offset: 0x00117E0C
	[ContextMenu("显示详细状态")]
	public void dth()
	{
		Debug.Log(a.rss());
		if (ObjectPoolManager.kow != null)
		{
			Debug.Log(a.rst());
		}
		else
		{
			Debug.Log(a.rsu());
		}
		if (FXController.ntt != null)
		{
			Debug.Log(a.rsv());
			Debug.Log(a.rsw() + ((FXController.ntt.fx_damage_word != null) ? FXController.ntt.fx_damage_word.name : a.rsx()));
		}
		else
		{
			Debug.Log(a.rsy());
		}
		if (DamageTextManager.lau != null)
		{
			Debug.Log(a.rsz());
			Debug.Log(a.rta() + DamageTextManager.lau.eiu());
		}
		else
		{
			Debug.Log(a.rtb());
		}
		Debug.Log(a.rtc());
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x00119CE8 File Offset: 0x00117EE8
	private void dte(GameObject a)
	{
		if (a == null)
		{
			return;
		}
		if (a.GetComponent<TextMeshPro>() == null)
		{
			Debug.LogError(a.rtd() + a.name + a.rte());
			Debug.LogError(a.rtf());
		}
		else
		{
			Debug.Log(a.rtg() + a.name + a.rth());
		}
		if (a.GetComponent<DamageWord>() == null)
		{
			Debug.LogError(a.rtd() + a.name + a.rti());
			Debug.LogError(a.rtj());
		}
		else
		{
			Debug.Log(a.rtg() + a.name + a.rtk());
		}
		if (a.GetComponent<Collider>() != null)
		{
			Debug.Log(a.rtg() + a.name + a.rtl());
			return;
		}
		Debug.LogWarning(a.rtm() + a.name + a.rtn());
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x00119DE0 File Offset: 0x00117FE0
	[ContextMenu("检查伤害系统设置")]
	public void dtd()
	{
		Debug.Log(a.rto());
		bool flag = true;
		if (ObjectPoolManager.kow == null)
		{
			Debug.LogError(a.rtp());
			Debug.LogError(a.rtq());
			flag = false;
			if (global::UnityEngine.Object.FindObjectOfType<ObjectPoolManager>() == null)
			{
				this.dtf();
			}
		}
		else
		{
			Debug.Log(a.rtr());
		}
		if (FXController.ntt == null)
		{
			Debug.LogError(a.rts());
			Debug.LogError(a.rtt());
			flag = false;
		}
		else
		{
			Debug.Log(a.rtu());
			if (FXController.ntt.fx_damage_word == null)
			{
				Debug.LogError(a.rtv());
				Debug.LogError(a.rtw());
				flag = false;
			}
			else
			{
				Debug.Log(a.rtx());
				this.dte(FXController.ntt.fx_damage_word);
			}
		}
		if (DamageTextManager.lau == null)
		{
			Debug.LogError(a.rty());
			Debug.LogError(a.rtz());
			flag = false;
			if (global::UnityEngine.Object.FindObjectOfType<DamageTextManager>() == null)
			{
				this.dtg();
			}
		}
		else
		{
			Debug.Log(a.rua());
		}
		if (flag)
		{
			Debug.Log(a.rub());
		}
		else
		{
			Debug.LogWarning(a.ruc());
		}
		Debug.Log(a.rud());
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x00119F13 File Offset: 0x00118113
	private void dtg()
	{
		Debug.Log(a.rue());
		new GameObject(a.ruf()).AddComponent<DamageTextManager>();
		Debug.Log(a.rug());
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x00119F39 File Offset: 0x00118139
	private void gw()
	{
		Debug.Log(a.ruh());
		new GameObject(a.rui()).AddComponent<ObjectPoolManager>();
		Debug.Log(a.ruj());
	}

	// Token: 0x040009B1 RID: 2481
	[Header("自动设置选项")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private bool autoSetupOnStart = true;

	// Token: 0x040009B2 RID: 2482
	[Header("组件检查")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private bool showDetailedStatus = true;
}
