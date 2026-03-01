using System;
using System.Collections;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x0200022E RID: 558
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnGuild : MonoBehaviour
{
	// Token: 0x06002DE8 RID: 11752 RVA: 0x00168F74 File Offset: 0x00167174
	private IEnumerator guc()
	{
		yield return null;
		this.txtHideHotKey.text = string.Format(MainController.kfg.i18N_Controller.dhe(this.txtHideHotKey.GetComponent<I18N_Text>().id, this.txtHideHotKey.gameObject), QuickHideHotkeyManager.kgv.cog());
		yield break;
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x00117E98 File Offset: 0x00116098
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x00168F83 File Offset: 0x00167183
	public void esj()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.esk());
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x00168F74 File Offset: 0x00167174
	private IEnumerator esk()
	{
		yield return null;
		this.txtHideHotKey.text = string.Format(MainController.kfg.i18N_Controller.dhe(this.txtHideHotKey.GetComponent<I18N_Text>().id, this.txtHideHotKey.gameObject), QuickHideHotkeyManager.kgv.cog());
		yield break;
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00168F83 File Offset: 0x00167183
	public void dzz()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.esk());
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00168F83 File Offset: 0x00167183
	public void fmd()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.esk());
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00117E98 File Offset: 0x00116098
	public void hzj()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00168F83 File Offset: 0x00167183
	public void nwu()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.esk());
	}

	// Token: 0x06002DF2 RID: 11762 RVA: 0x00168F74 File Offset: 0x00167174
	private IEnumerator dgi()
	{
		yield return null;
		this.txtHideHotKey.text = string.Format(MainController.kfg.i18N_Controller.dhe(this.txtHideHotKey.GetComponent<I18N_Text>().id, this.txtHideHotKey.gameObject), QuickHideHotkeyManager.kgv.cog());
		yield break;
	}

	// Token: 0x06002DF3 RID: 11763 RVA: 0x00168F74 File Offset: 0x00167174
	private IEnumerator ym()
	{
		yield return null;
		this.txtHideHotKey.text = string.Format(MainController.kfg.i18N_Controller.dhe(this.txtHideHotKey.GetComponent<I18N_Text>().id, this.txtHideHotKey.gameObject), QuickHideHotkeyManager.kgv.cog());
		yield break;
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x00168F83 File Offset: 0x00167183
	public void kdr()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.esk());
	}

	// Token: 0x04000D09 RID: 3337
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI txtHideHotKey;
}
