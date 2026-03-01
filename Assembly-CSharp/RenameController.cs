using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200024D RID: 589
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class RenameController : MonoBehaviour
{
	// Token: 0x06003172 RID: 12658 RVA: 0x001830BA File Offset: 0x001812BA
	public void fbs(HeroManager a)
	{
		this.cur_hero = a;
		this.nameInputField.interactable = true;
		this.nameInputField.text = a.heroUnit.custom_name;
		this.nameInputField.ActivateInputField();
	}

	// Token: 0x06003173 RID: 12659 RVA: 0x001830F0 File Offset: 0x001812F0
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init(GameObject heroName)
	{
		this.heroName_obj = heroName;
		this.nameInputField.onEndEdit.AddListener(new UnityAction<string>(this.fbt));
		this.nameInputField.onValueChanged.AddListener(new UnityAction<string>(this.fbu));
	}

	// Token: 0x06003174 RID: 12660 RVA: 0x0018313C File Offset: 0x0018133C
	private void nin(string a)
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			this.nameInputField.DeactivateInputField(false);
			base.gameObject.SetActive(false);
			return;
		}
		string text = a.wpn();
		if (a == a.wpo())
		{
			this.cur_hero.heroUnit.custom_name = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, null);
		}
		else
		{
			this.cur_hero.heroUnit.custom_name = a;
		}
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null && component.cur_hero == this.cur_hero)
			{
				component.ets();
			}
		}
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evz();
		}
		this.heroName_obj.transform.localPosition = new Vector3(-7668f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		this.nameInputField.DeactivateInputField(false);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003175 RID: 12661 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void fda()
	{
	}

	// Token: 0x06003176 RID: 12662 RVA: 0x0018329C File Offset: 0x0018149C
	public void dtu(GameObject heroName)
	{
		this.heroName_obj = heroName;
		this.nameInputField.onEndEdit.AddListener(new UnityAction<string>(this.fbt));
		this.nameInputField.onValueChanged.AddListener(new UnityAction<string>(this.fbu));
	}

	// Token: 0x06003177 RID: 12663 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	// Token: 0x06003178 RID: 12664 RVA: 0x001832E8 File Offset: 0x001814E8
	private void iyi(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in a)
		{
			int num3 = (this.fbv(c) ? 2 : 1);
			if (num + num3 > this.customLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		if (num2 < a.Length)
		{
			this.nameInputField.text = a.Substring(0, num2);
		}
		if (this.heroName_obj != null)
		{
			this.heroName_obj.transform.localPosition = new Vector3(3440f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		}
	}

	// Token: 0x06003179 RID: 12665 RVA: 0x001833A8 File Offset: 0x001815A8
	public void qm(GameObject heroName)
	{
		this.heroName_obj = heroName;
		this.nameInputField.onEndEdit.AddListener(new UnityAction<string>(this.fbt));
		this.nameInputField.onValueChanged.AddListener(new UnityAction<string>(this.fbu));
	}

	// Token: 0x0600317A RID: 12666 RVA: 0x001833F4 File Offset: 0x001815F4
	public void ktu(GameObject heroName)
	{
		this.heroName_obj = heroName;
		this.nameInputField.onEndEdit.AddListener(new UnityAction<string>(this.fbt));
		this.nameInputField.onValueChanged.AddListener(new UnityAction<string>(this.fbu));
	}

	// Token: 0x0600317B RID: 12667 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void gky()
	{
	}

	// Token: 0x0600317C RID: 12668 RVA: 0x00183440 File Offset: 0x00181640
	private void lyw(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in a)
		{
			int num3 = (this.fbv(c) ? 2 : 1);
			if (num + num3 > this.customLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		if (num2 < a.Length)
		{
			this.nameInputField.text = a.Substring(0, num2);
		}
		if (this.heroName_obj != null)
		{
			this.heroName_obj.transform.localPosition = new Vector3(7699f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		}
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x00183500 File Offset: 0x00181700
	private void bcw(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in a)
		{
			int num3 = (this.fbv(c) ? 2 : 1);
			if (num + num3 > this.customLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		if (num2 < a.Length)
		{
			this.nameInputField.text = a.Substring(0, num2);
		}
		if (this.heroName_obj != null)
		{
			this.heroName_obj.transform.localPosition = new Vector3(376f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		}
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x001835C0 File Offset: 0x001817C0
	private void fbu(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in a)
		{
			int num3 = (this.fbv(c) ? 2 : 1);
			if (num + num3 > this.customLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		if (num2 < a.Length)
		{
			this.nameInputField.text = a.Substring(0, num2);
		}
		if (this.heroName_obj != null)
		{
			this.heroName_obj.transform.localPosition = new Vector3(0f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		}
	}

	// Token: 0x0600317F RID: 12671 RVA: 0x00183680 File Offset: 0x00181880
	private void heu(string a)
	{
		int num = 0;
		int num2 = 0;
		foreach (char c in a)
		{
			int num3 = (this.fbv(c) ? 2 : 1);
			if (num + num3 > this.customLimit)
			{
				break;
			}
			num += num3;
			num2++;
		}
		if (num2 < a.Length)
		{
			this.nameInputField.text = a.Substring(0, num2);
		}
		if (this.heroName_obj != null)
		{
			this.heroName_obj.transform.localPosition = new Vector3(-6545f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		}
	}

	// Token: 0x06003180 RID: 12672 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void kbb()
	{
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x00183740 File Offset: 0x00181940
	public void dlq(GameObject heroName)
	{
		this.heroName_obj = heroName;
		this.nameInputField.onEndEdit.AddListener(new UnityAction<string>(this.fbt));
		this.nameInputField.onValueChanged.AddListener(new UnityAction<string>(this.fbu));
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x0018378C File Offset: 0x0018198C
	private void fbt(string a)
	{
		if (this.cur_hero == null || this.cur_hero.heroUnit == null)
		{
			this.nameInputField.DeactivateInputField(false);
			base.gameObject.SetActive(false);
			return;
		}
		string text = a.s();
		if (a == a.s())
		{
			this.cur_hero.heroUnit.custom_name = MainController.kfg.i18N_Controller.dhe(this.cur_hero.heroUnit.heroName, null);
		}
		else
		{
			this.cur_hero.heroUnit.custom_name = a;
		}
		if (UIController.oac != null && UIController.oac.pnHeroInfo != null)
		{
			PnHeroInfo component = UIController.oac.pnHeroInfo.GetComponent<PnHeroInfo>();
			if (component != null && component.cur_hero == this.cur_hero)
			{
				component.ets();
			}
		}
		if (PnHeroManager.Instance != null)
		{
			PnHeroManager.Instance.evz();
		}
		this.heroName_obj.transform.localPosition = new Vector3(0f, this.heroName_obj.transform.localPosition.y, this.heroName_obj.transform.localPosition.z);
		this.nameInputField.DeactivateInputField(false);
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003183 RID: 12675 RVA: 0x001838E9 File Offset: 0x00181AE9
	private bool fbv(char a)
	{
		return a >= '一' && a <= '鿿';
	}

	// Token: 0x06003184 RID: 12676 RVA: 0x000049F8 File Offset: 0x00002BF8
	private void ogz()
	{
	}

	// Token: 0x04000E4B RID: 3659
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_InputField nameInputField;

	// Token: 0x04000E4C RID: 3660
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public HeroManager cur_hero;

	// Token: 0x04000E4D RID: 3661
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject heroName_obj;

	// Token: 0x04000E4E RID: 3662
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int customLimit = 11;
}
