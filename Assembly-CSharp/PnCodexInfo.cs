using System;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;

// Token: 0x02000212 RID: 530
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnCodexInfo : MonoBehaviour
{
	// Token: 0x06002BC5 RID: 11205 RVA: 0x00159320 File Offset: 0x00157520
	public void enf(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		this.data = a;
		kf kf = kg.gdf(a.hero_id.ToString());
		if (kf == null)
		{
			return;
		}
		if (this.t_name != null)
		{
			this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(kf.lwd, null);
		}
		if (this.t_desc != null)
		{
			string text = this.eng(kf);
			this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(text, null);
		}
		if (this.t_rcmd_decor != null)
		{
			this.t_decor_title.SetActive(true);
			string text2 = this.enh(kf);
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split('|', StringSplitOptions.None);
				List<string> list = new List<string>();
				foreach (string text3 in array)
				{
					if (!string.IsNullOrEmpty(text3.Trim()))
					{
						jk jk = jl.ftf(text3.Trim());
						if (jk != null && !string.IsNullOrEmpty(jk.lrm))
						{
							string text4 = MainController.kfg.i18N_Controller.dhe(jk.lrm, null);
							if (!string.IsNullOrEmpty(text4))
							{
								list.Add(text4);
							}
						}
					}
				}
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = string.Join(a.vas(), list);
			}
			else
			{
				this.t_decor_title.SetActive(false);
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.s();
			}
		}
		else
		{
			this.t_decor_title.SetActive(false);
			this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.s();
		}
		this.eni(kf);
	}

	// Token: 0x06002BC6 RID: 11206 RVA: 0x001594D3 File Offset: 0x001576D3
	public void noe(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		base.gameObject.SetActive(true);
		this.enf(a);
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x001594EC File Offset: 0x001576EC
	private string ocu(kf a)
	{
		return a.lwj ?? a.vat();
	}

	// Token: 0x06002BC8 RID: 11208 RVA: 0x00159500 File Offset: 0x00157700
	private void eni(kf a)
	{
		if (this.gene_content == null)
		{
			return;
		}
		string text = a.lwg ?? a.s();
		foreach (object obj in this.gene_content)
		{
			Transform transform = (Transform)obj;
			if (!(transform == null))
			{
				string text2 = transform.name.ToLower();
				bool flag = text.Contains(text2);
				transform.gameObject.SetActive(flag);
			}
		}
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x001595A0 File Offset: 0x001577A0
	private void mjx(kf a)
	{
		if (this.gene_content == null)
		{
			return;
		}
		string text = a.lwg ?? a.vau();
		foreach (object obj in this.gene_content)
		{
			Transform transform = (Transform)obj;
			if (!(transform == null))
			{
				string text2 = transform.name.ToLower();
				bool flag = text.Contains(text2);
				transform.gameObject.SetActive(flag);
			}
		}
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x00159640 File Offset: 0x00157840
	private string ep(kf a)
	{
		return a.lwk ?? a.vav();
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x00159654 File Offset: 0x00157854
	public void ili(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		this.data = a;
		kf kf = kg.gdf(a.hero_id.ToString());
		if (kf == null)
		{
			return;
		}
		if (this.t_name != null)
		{
			this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(kf.lwd, null);
		}
		if (this.t_desc != null)
		{
			string text = this.eng(kf);
			this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(text, null);
		}
		if (this.t_rcmd_decor != null)
		{
			this.t_decor_title.SetActive(true);
			string text2 = this.enh(kf);
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split('\b', StringSplitOptions.None);
				List<string> list = new List<string>();
				foreach (string text3 in array)
				{
					if (!string.IsNullOrEmpty(text3.Trim()))
					{
						jk jk = jl.ftf(text3.Trim());
						if (jk != null && !string.IsNullOrEmpty(jk.lrm))
						{
							string text4 = MainController.kfg.i18N_Controller.dhe(jk.lrm, null);
							if (!string.IsNullOrEmpty(text4))
							{
								list.Add(text4);
							}
						}
					}
				}
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = string.Join(a.vaw(), list);
			}
			else
			{
				this.t_decor_title.SetActive(false);
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vax();
			}
		}
		else
		{
			this.t_decor_title.SetActive(false);
			this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vay();
		}
		this.eni(kf);
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x00159806 File Offset: 0x00157A06
	public void hex()
	{
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x0015981C File Offset: 0x00157A1C
	public void bkm(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		this.data = a;
		kf kf = kg.gdf(a.hero_id.ToString());
		if (kf == null)
		{
			return;
		}
		if (this.t_name != null)
		{
			this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(kf.lwd, null);
		}
		if (this.t_desc != null)
		{
			string text = this.eng(kf);
			this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(text, null);
		}
		if (this.t_rcmd_decor != null)
		{
			this.t_decor_title.SetActive(true);
			string text2 = this.enh(kf);
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split((char)(-10), StringSplitOptions.None);
				List<string> list = new List<string>();
				foreach (string text3 in array)
				{
					if (!string.IsNullOrEmpty(text3.Trim()))
					{
						jk jk = jl.ftf(text3.Trim());
						if (jk != null && !string.IsNullOrEmpty(jk.lrm))
						{
							string text4 = MainController.kfg.i18N_Controller.dhe(jk.lrm, null);
							if (!string.IsNullOrEmpty(text4))
							{
								list.Add(text4);
							}
						}
					}
				}
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = string.Join(a.vaz(), list);
			}
			else
			{
				this.t_decor_title.SetActive(false);
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vba();
			}
		}
		else
		{
			this.t_decor_title.SetActive(false);
			this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vbb();
		}
		this.eni(kf);
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x001599CF File Offset: 0x00157BCF
	private string ee(kf a)
	{
		return a.lwj ?? a.vbc();
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x001599E0 File Offset: 0x00157BE0
	public void ikl(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		this.data = a;
		kf kf = kg.gdf(a.hero_id.ToString());
		if (kf == null)
		{
			return;
		}
		if (this.t_name != null)
		{
			this.t_name.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(kf.lwd, null);
		}
		if (this.t_desc != null)
		{
			string text = this.eng(kf);
			this.t_desc.GetComponent<TextMeshProUGUI>().text = MainController.kfg.i18N_Controller.dhe(text, null);
		}
		if (this.t_rcmd_decor != null)
		{
			this.t_decor_title.SetActive(true);
			string text2 = this.enh(kf);
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = text2.Split((char)(-18), StringSplitOptions.None);
				List<string> list = new List<string>();
				foreach (string text3 in array)
				{
					if (!string.IsNullOrEmpty(text3.Trim()))
					{
						jk jk = jl.ftf(text3.Trim());
						if (jk != null && !string.IsNullOrEmpty(jk.lrm))
						{
							string text4 = MainController.kfg.i18N_Controller.dhe(jk.lrm, null);
							if (!string.IsNullOrEmpty(text4))
							{
								list.Add(text4);
							}
						}
					}
				}
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = string.Join(a.vbd(), list);
			}
			else
			{
				this.t_decor_title.SetActive(false);
				this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vbe();
			}
		}
		else
		{
			this.t_decor_title.SetActive(false);
			this.t_rcmd_decor.GetComponent<TextMeshProUGUI>().text = a.vbf();
		}
		this.eni(kf);
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x00159806 File Offset: 0x00157A06
	public void iyf()
	{
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x00159B94 File Offset: 0x00157D94
	private void mrl(kf a)
	{
		if (this.gene_content == null)
		{
			return;
		}
		string text = a.lwg ?? a.vbg();
		foreach (object obj in this.gene_content)
		{
			Transform transform = (Transform)obj;
			if (!(transform == null))
			{
				string text2 = transform.name.ToLower();
				bool flag = text.Contains(text2);
				transform.gameObject.SetActive(flag);
			}
		}
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x00159806 File Offset: 0x00157A06
	public void izo()
	{
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x00159806 File Offset: 0x00157A06
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x00159806 File Offset: 0x00157A06
	public void brt()
	{
		base.gameObject.SetActive(false);
		this.data = null;
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x00159C34 File Offset: 0x00157E34
	private string ixr(kf a)
	{
		return a.lwj ?? a.vbh();
	}

	// Token: 0x06002BD6 RID: 11222 RVA: 0x001594D3 File Offset: 0x001576D3
	public void enj(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		base.gameObject.SetActive(true);
		this.enf(a);
	}

	// Token: 0x06002BD8 RID: 11224 RVA: 0x00159C48 File Offset: 0x00157E48
	private void jnq(kf a)
	{
		if (this.gene_content == null)
		{
			return;
		}
		string text = a.lwg ?? a.vbi();
		foreach (object obj in this.gene_content)
		{
			Transform transform = (Transform)obj;
			if (!(transform == null))
			{
				string text2 = transform.name.ToLower();
				bool flag = text.Contains(text2);
				transform.gameObject.SetActive(flag);
			}
		}
	}

	// Token: 0x06002BD9 RID: 11225 RVA: 0x00159CE8 File Offset: 0x00157EE8
	private string enh(kf a)
	{
		return a.lwk ?? a.s();
	}

	// Token: 0x06002BDA RID: 11226 RVA: 0x001594D3 File Offset: 0x001576D3
	public void mjg(CodexData a)
	{
		if (a == null)
		{
			return;
		}
		base.gameObject.SetActive(true);
		this.enf(a);
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x00159CFC File Offset: 0x00157EFC
	private void bpv(kf a)
	{
		if (this.gene_content == null)
		{
			return;
		}
		string text = a.lwg ?? a.vbj();
		foreach (object obj in this.gene_content)
		{
			Transform transform = (Transform)obj;
			if (!(transform == null))
			{
				string text2 = transform.name.ToLower();
				bool flag = text.Contains(text2);
				transform.gameObject.SetActive(flag);
			}
		}
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x00159D9C File Offset: 0x00157F9C
	private string eng(kf a)
	{
		return a.lwj ?? a.s();
	}

	// Token: 0x04000C66 RID: 3174
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_name;

	// Token: 0x04000C67 RID: 3175
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_desc;

	// Token: 0x04000C68 RID: 3176
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_decor_title;

	// Token: 0x04000C69 RID: 3177
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject t_rcmd_decor;

	// Token: 0x04000C6A RID: 3178
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_content;

	// Token: 0x04000C6B RID: 3179
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CodexData data;
}
