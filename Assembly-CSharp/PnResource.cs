using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000243 RID: 579
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnResource : MonoBehaviour
{
	// Token: 0x0600303B RID: 12347 RVA: 0x0017C110 File Offset: 0x0017A310
	private void kiz()
	{
		this.text_honor.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvn.ToString(), a.wij());
	}

	// Token: 0x0600303C RID: 12348 RVA: 0x0017C14C File Offset: 0x0017A34C
	private void bnu()
	{
		this.text_honor.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezc;
		this.text_honor.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezd;
		this.text_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eza;
		this.text_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.eze;
		this.text_gem.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezb;
		this.text_gem.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezf;
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x0017C204 File Offset: 0x0017A404
	private void bax()
	{
		this.text_honor.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezc;
		this.text_honor.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezd;
		this.text_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eza;
		this.text_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.eze;
		this.text_gem.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezb;
		this.text_gem.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezf;
	}

	// Token: 0x0600303E RID: 12350 RVA: 0x0017C2BC File Offset: 0x0017A4BC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.text_honor.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezc;
		this.text_honor.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezd;
		this.text_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eza;
		this.text_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.eze;
		this.text_gem.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezb;
		this.text_gem.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezf;
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void ezd()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003040 RID: 12352 RVA: 0x0017C374 File Offset: 0x0017A574
	private void ezb()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wik(), null), a.s(), this.text_gem.transform.position + new Vector3(-10f, -5f, 0f));
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x0017C3DC File Offset: 0x0017A5DC
	private void ezg()
	{
		this.text_honor.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvn.ToString(), a.sld());
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x0017C418 File Offset: 0x0017A618
	private void bcn()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wil(), null), a.wim(), this.text_honor.transform.position + new Vector3(265f, 4620f, -5678f));
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x0017C480 File Offset: 0x0017A680
	private void nvr()
	{
		this.text_honor.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvn.ToString(), a.win());
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x0017C4BC File Offset: 0x0017A6BC
	private void lwo()
	{
		this.text_gem.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvp.ToString(), a.wio());
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x0017C4F8 File Offset: 0x0017A6F8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		TownMng.kli.OnHonorChanged += this.ezg;
		TownMng.kli.OnCoinChanged += this.ezh;
		TownMng.kli.OnGemChanged += this.ezi;
	}

	// Token: 0x06003046 RID: 12358 RVA: 0x0017C548 File Offset: 0x0017A748
	private void blp()
	{
		this.text_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.wip());
	}

	// Token: 0x06003048 RID: 12360 RVA: 0x0017C584 File Offset: 0x0017A784
	private void ezh()
	{
		this.text_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.sld());
	}

	// Token: 0x06003049 RID: 12361 RVA: 0x0017C5C0 File Offset: 0x0017A7C0
	private void kea()
	{
		this.text_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.wiq());
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x0017C5FC File Offset: 0x0017A7FC
	private void eza()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wir(), null), a.s(), this.text_coin.transform.position + new Vector3(-10f, -5f, 0f));
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x0017C664 File Offset: 0x0017A864
	private void nxz()
	{
		this.text_honor.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezc;
		this.text_honor.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezd;
		this.text_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eza;
		this.text_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.eze;
		this.text_gem.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezb;
		this.text_gem.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezf;
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void ezf()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x0600304D RID: 12365 RVA: 0x0017C71C File Offset: 0x0017A91C
	private void icy()
	{
		this.text_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.wis());
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x0017C758 File Offset: 0x0017A958
	public void cwy()
	{
		TownMng.kli.OnHonorChanged += this.ezg;
		TownMng.kli.OnCoinChanged += this.ezh;
		TownMng.kli.OnGemChanged += this.ezi;
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x0017C7A8 File Offset: 0x0017A9A8
	public void dqv()
	{
		TownMng.kli.OnHonorChanged += this.ezg;
		TownMng.kli.OnCoinChanged += this.ezh;
		TownMng.kli.OnGemChanged += this.ezi;
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x0017C7F8 File Offset: 0x0017A9F8
	public void cau()
	{
		TownMng.kli.OnHonorChanged += this.ezg;
		TownMng.kli.OnCoinChanged += this.ezh;
		TownMng.kli.OnGemChanged += this.ezi;
	}

	// Token: 0x06003051 RID: 12369 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void eze()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x0017C848 File Offset: 0x0017AA48
	private void ezi()
	{
		this.text_gem.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvp.ToString(), a.sld());
	}

	// Token: 0x06003053 RID: 12371 RVA: 0x0017C884 File Offset: 0x0017AA84
	private void gqw()
	{
		this.text_honor.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvn.ToString(), a.wit());
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x0017C8C0 File Offset: 0x0017AAC0
	private void bxu()
	{
		this.text_honor.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezc;
		this.text_honor.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezd;
		this.text_coin.GetComponent<InfoMouseEvent>().OnEnterChanged += this.eza;
		this.text_coin.GetComponent<InfoMouseEvent>().OnExitChanged += this.eze;
		this.text_gem.GetComponent<InfoMouseEvent>().OnEnterChanged += this.ezb;
		this.text_gem.GetComponent<InfoMouseEvent>().OnExitChanged += this.ezf;
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x0012E825 File Offset: 0x0012CA25
	private void fso()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().ClosePanel();
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x0017C975 File Offset: 0x0017AB75
	public void dpl()
	{
		this.ezg();
		this.ezh();
		this.ezi();
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x0017C98C File Offset: 0x0017AB8C
	private void cvj()
	{
		this.text_coin.GetComponent<TextMeshProUGUI>().text = ZZTool.dxs(TownMng.kli.nvo.ToString(), a.wiu());
	}

	// Token: 0x06003058 RID: 12376 RVA: 0x0017C975 File Offset: 0x0017AB75
	public void ezj()
	{
		this.ezg();
		this.ezh();
		this.ezi();
	}

	// Token: 0x06003059 RID: 12377 RVA: 0x0017C9C8 File Offset: 0x0017ABC8
	public void ca()
	{
		TownMng.kli.OnHonorChanged += this.ezg;
		TownMng.kli.OnCoinChanged += this.ezh;
		TownMng.kli.OnGemChanged += this.ezi;
	}

	// Token: 0x0600305A RID: 12378 RVA: 0x0017CA18 File Offset: 0x0017AC18
	private void ezc()
	{
		UIController.oac.pnGeneralInfo.GetComponent<PnGeneralInfo>().esb(false, false, MainController.kfg.i18N_Controller.dhe(a.wiv(), null), a.s(), this.text_honor.transform.position + new Vector3(-10f, -5f, 0f));
	}

	// Token: 0x04000DD3 RID: 3539
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AnimatorUtil AnimatorHelp;

	// Token: 0x04000DD4 RID: 3540
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_honor;

	// Token: 0x04000DD5 RID: 3541
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_coin;

	// Token: 0x04000DD6 RID: 3542
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject text_gem;

	// Token: 0x04000DD7 RID: 3543
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_honor_prefab;

	// Token: 0x04000DD8 RID: 3544
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_coin_prefab;

	// Token: 0x04000DD9 RID: 3545
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject add_gem_prefab;
}
