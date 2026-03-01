using System;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x020001F4 RID: 500
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class BtnSave : MonoBehaviour
{
	// Token: 0x060028BC RID: 10428 RVA: 0x00144263 File Offset: 0x00142463
	public void cap(int a)
	{
		this.kzz = a;
		this.ehj();
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x00144263 File Offset: 0x00142463
	public void dta(int a)
	{
		this.kzz = a;
		this.ehj();
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x00144272 File Offset: 0x00142472
	[CompilerGenerated]
	private void ehl()
	{
		if (MainController.kfg.saveManager.dlf() == this.kzz)
		{
			Debug.Log(a.uca());
			return;
		}
		MainController.kfg.saveManager.dkv(this.kzz);
		this.ehj();
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x00144263 File Offset: 0x00142463
	public void ehh(int a)
	{
		this.kzz = a;
		this.ehj();
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x001442B4 File Offset: 0x001424B4
	private void ehj()
	{
		SaveManager.fu fu = MainController.kfg.saveManager.dkz(this.kzz);
		if (!fu.kpm)
		{
			this.newGameObj.SetActive(true);
			this.existObj.SetActive(false);
			return;
		}
		this.newGameObj.SetActive(false);
		this.existObj.SetActive(true);
		this.saveTime.text = fu.kpv.ToString(a.hwv());
		if (TownMng.kli.hot_cycle > 0)
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.ucb(), null);
		}
		else
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.ucc(), null);
		}
		if (fu.kpo < 1)
		{
			this.hot_level.text = fu.kpn.ToString();
		}
		else
		{
			this.hot_level.text = fu.kpo.ToString() + a.ucd() + (fu.kpn - 292).ToString();
		}
		this.honor.text = ZZTool.dxs(fu.kpp.ToString(), a.sld());
		this.coin.text = ZZTool.dxs(fu.kpq.ToString(), a.sld());
		this.gem.text = ZZTool.dxs(fu.kpr.ToString(), a.sld());
		this.gameTime.text = fu.kps.ToString(a.mc()) + a.uce();
		this.buildingCount.text = fu.kpt.ToString();
		this.heroCount.text = fu.kpu.ToString();
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x00144480 File Offset: 0x00142680
	private void fij()
	{
		SaveManager.fu fu = MainController.kfg.saveManager.dkz(this.kzz);
		if (!fu.kpm)
		{
			this.newGameObj.SetActive(true);
			this.existObj.SetActive(false);
			return;
		}
		this.newGameObj.SetActive(false);
		this.existObj.SetActive(true);
		this.saveTime.text = fu.kpv.ToString(a.ucf());
		if (TownMng.kli.hot_cycle > 0)
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.ucg(), null);
		}
		else
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.uch(), null);
		}
		if (fu.kpo < 1)
		{
			this.hot_level.text = fu.kpn.ToString();
		}
		else
		{
			this.hot_level.text = fu.kpo.ToString() + a.uci() + (fu.kpn - 34).ToString();
		}
		this.honor.text = ZZTool.dxs(fu.kpp.ToString(), a.ucj());
		this.coin.text = ZZTool.dxs(fu.kpq.ToString(), a.uck());
		this.gem.text = ZZTool.dxs(fu.kpr.ToString(), a.ucl());
		this.gameTime.text = fu.kps.ToString(a.ucm()) + a.ucn();
		this.buildingCount.text = fu.kpt.ToString();
		this.heroCount.text = fu.kpu.ToString();
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x00144649 File Offset: 0x00142849
	public void lle()
	{
		this.t_current.SetActive(true);
		this.btn_delete.SetActive(false);
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x00144664 File Offset: 0x00142864
	public void kzr()
	{
		Debug.Log(a.uco());
		if (!MainController.kfg.saveManager.dkt(this.kzz))
		{
			this.ehk();
			return;
		}
		if (this.kzz == MainController.kfg.saveManager.currentSlot)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.ucp(), null), a.ucq(), null, -3088f);
			return;
		}
		this.OnClickLoad();
	}

	// Token: 0x060028C5 RID: 10437 RVA: 0x001446E4 File Offset: 0x001428E4
	private void foq()
	{
		SaveManager.fu fu = MainController.kfg.saveManager.dkz(this.kzz);
		if (!fu.kpm)
		{
			this.newGameObj.SetActive(true);
			this.existObj.SetActive(false);
			return;
		}
		this.newGameObj.SetActive(false);
		this.existObj.SetActive(true);
		this.saveTime.text = fu.kpv.ToString(a.ucr());
		if (TownMng.kli.hot_cycle > 0)
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.ucs(), null);
		}
		else
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.uct(), null);
		}
		if (fu.kpo < 1)
		{
			this.hot_level.text = fu.kpn.ToString();
		}
		else
		{
			this.hot_level.text = fu.kpo.ToString() + a.ucu() + (fu.kpn - -21).ToString();
		}
		this.honor.text = ZZTool.dxs(fu.kpp.ToString(), a.ucv());
		this.coin.text = ZZTool.dxs(fu.kpq.ToString(), a.ucw());
		this.gem.text = ZZTool.dxs(fu.kpr.ToString(), a.ucx());
		this.gameTime.text = fu.kps.ToString(a.ucy()) + a.ucz();
		this.buildingCount.text = fu.kpt.ToString();
		this.heroCount.text = fu.kpu.ToString();
	}

	// Token: 0x060028C6 RID: 10438 RVA: 0x001448B0 File Offset: 0x00142AB0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickDelete()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.uda(), null), a.jcz(), new Action(this.ehl), null, 510f);
	}

	// Token: 0x060028C7 RID: 10439 RVA: 0x001448FD File Offset: 0x00142AFD
	public void ehk()
	{
		MainController.kfg.saveManager.dkq();
		MainController.kfg.saveManager.dkp(this.kzz);
		this.ehj();
	}

	// Token: 0x060028C8 RID: 10440 RVA: 0x00144649 File Offset: 0x00142849
	public void jro()
	{
		this.t_current.SetActive(true);
		this.btn_delete.SetActive(false);
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x00144649 File Offset: 0x00142849
	public void onx()
	{
		this.t_current.SetActive(true);
		this.btn_delete.SetActive(false);
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x00144929 File Offset: 0x00142B29
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClickLoad()
	{
		MainController.kfg.saveManager.dkq();
		MainController.kfg.saveManager.dkr(this.kzz);
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x00144950 File Offset: 0x00142B50
	private void nrk()
	{
		SaveManager.fu fu = MainController.kfg.saveManager.dkz(this.kzz);
		if (!fu.kpm)
		{
			this.newGameObj.SetActive(true);
			this.existObj.SetActive(false);
			return;
		}
		this.newGameObj.SetActive(false);
		this.existObj.SetActive(true);
		this.saveTime.text = fu.kpv.ToString(a.udb());
		if (TownMng.kli.hot_cycle > 0)
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.udc(), null);
		}
		else
		{
			this.hot_level_name.text = MainController.kfg.i18N_Controller.dhi(a.udd(), null);
		}
		if (fu.kpo < 1)
		{
			this.hot_level.text = fu.kpn.ToString();
		}
		else
		{
			this.hot_level.text = fu.kpo.ToString() + a.ude() + (fu.kpn - 82).ToString();
		}
		this.honor.text = ZZTool.dxs(fu.kpp.ToString(), a.udf());
		this.coin.text = ZZTool.dxs(fu.kpq.ToString(), a.udg());
		this.gem.text = ZZTool.dxs(fu.kpr.ToString(), a.udh());
		this.gameTime.text = fu.kps.ToString(a.udi()) + a.udj();
		this.buildingCount.text = fu.kpt.ToString();
		this.heroCount.text = fu.kpu.ToString();
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x00144649 File Offset: 0x00142849
	public void ehi()
	{
		this.t_current.SetActive(true);
		this.btn_delete.SetActive(false);
	}

	// Token: 0x060028CD RID: 10445 RVA: 0x00144B19 File Offset: 0x00142D19
	[CompilerGenerated]
	private void lpp()
	{
		if (MainController.kfg.saveManager.dlf() == this.kzz)
		{
			Debug.Log(a.udk());
			return;
		}
		MainController.kfg.saveManager.dkv(this.kzz);
		this.ehj();
	}

	// Token: 0x060028CE RID: 10446 RVA: 0x00144B58 File Offset: 0x00142D58
	public void gkg()
	{
		Debug.Log(a.udl());
		if (!MainController.kfg.saveManager.dkt(this.kzz))
		{
			this.ehk();
			return;
		}
		if (this.kzz == MainController.kfg.saveManager.currentSlot)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.udm(), null), a.udn(), null, -3774f);
			return;
		}
		this.OnClickLoad();
	}

	// Token: 0x060028CF RID: 10447 RVA: 0x00144BD8 File Offset: 0x00142DD8
	public void nzd()
	{
		UIController.oac.pnPopupComfirm.GetComponent<PnPopupComfirm>().eyy(MainController.kfg.i18N_Controller.dhi(a.udo(), null), a.udp(), new Action(this.ehl), null, 8331f);
	}

	// Token: 0x060028D0 RID: 10448 RVA: 0x00144929 File Offset: 0x00142B29
	public void cnx()
	{
		MainController.kfg.saveManager.dkq();
		MainController.kfg.saveManager.dkr(this.kzz);
	}

	// Token: 0x060028D1 RID: 10449 RVA: 0x00144929 File Offset: 0x00142B29
	public void eil()
	{
		MainController.kfg.saveManager.dkq();
		MainController.kfg.saveManager.dkr(this.kzz);
	}

	// Token: 0x060028D2 RID: 10450 RVA: 0x00144C28 File Offset: 0x00142E28
	public void nfk()
	{
		Debug.Log(a.udq());
		if (!MainController.kfg.saveManager.dkt(this.kzz))
		{
			this.ehk();
			return;
		}
		if (this.kzz == MainController.kfg.saveManager.currentSlot)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.udr(), null), a.uds(), null, 8327f);
			return;
		}
		this.OnClickLoad();
	}

	// Token: 0x060028D3 RID: 10451 RVA: 0x00144263 File Offset: 0x00142463
	public void nnq(int a)
	{
		this.kzz = a;
		this.ehj();
	}

	// Token: 0x060028D4 RID: 10452 RVA: 0x00144CA8 File Offset: 0x00142EA8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void OnClick()
	{
		Debug.Log(a.udt());
		if (!MainController.kfg.saveManager.dkt(this.kzz))
		{
			this.ehk();
			return;
		}
		if (this.kzz == MainController.kfg.saveManager.currentSlot)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.udu(), null), a.eu(), null, 0f);
			return;
		}
		this.OnClickLoad();
	}

	// Token: 0x060028D5 RID: 10453 RVA: 0x00144D28 File Offset: 0x00142F28
	public void ocf()
	{
		Debug.Log(a.udv());
		if (!MainController.kfg.saveManager.dkt(this.kzz))
		{
			this.ehk();
			return;
		}
		if (this.kzz == MainController.kfg.saveManager.currentSlot)
		{
			UIController.oac.fde(MainController.kfg.i18N_Controller.dhi(a.udw(), null), a.udx(), null, 8630f);
			return;
		}
		this.OnClickLoad();
	}

	// Token: 0x060028D6 RID: 10454 RVA: 0x00144DA5 File Offset: 0x00142FA5
	[CompilerGenerated]
	private void kon()
	{
		if (MainController.kfg.saveManager.dlf() == this.kzz)
		{
			Debug.Log(a.udy());
			return;
		}
		MainController.kfg.saveManager.dkv(this.kzz);
		this.ehj();
	}

	// Token: 0x060028D7 RID: 10455 RVA: 0x00144929 File Offset: 0x00142B29
	public void ham()
	{
		MainController.kfg.saveManager.dkq();
		MainController.kfg.saveManager.dkr(this.kzz);
	}

	// Token: 0x04000B6F RID: 2927
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject newGameObj;

	// Token: 0x04000B70 RID: 2928
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject existObj;

	// Token: 0x04000B71 RID: 2929
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI slotIndex;

	// Token: 0x04000B72 RID: 2930
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI saveTime;

	// Token: 0x04000B73 RID: 2931
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI hot_level_name;

	// Token: 0x04000B74 RID: 2932
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI hot_level;

	// Token: 0x04000B75 RID: 2933
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI honor;

	// Token: 0x04000B76 RID: 2934
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI coin;

	// Token: 0x04000B77 RID: 2935
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gem;

	// Token: 0x04000B78 RID: 2936
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gameTime;

	// Token: 0x04000B79 RID: 2937
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI buildingCount;

	// Token: 0x04000B7A RID: 2938
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI heroCount;

	// Token: 0x04000B7B RID: 2939
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_current;

	// Token: 0x04000B7C RID: 2940
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject btn_delete;

	// Token: 0x04000B7D RID: 2941
	private int kzz;
}
