using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000256 RID: 598
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class UIMagic : MonoBehaviour
{
	// Token: 0x06003246 RID: 12870 RVA: 0x00189C9F File Offset: 0x00187E9F
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SkillLevelUp()
	{
		if (this.skills_level < 5)
		{
			this.skills_level++;
		}
	}

	// Token: 0x06003247 RID: 12871 RVA: 0x00189C9F File Offset: 0x00187E9F
	public void lvm()
	{
		if (this.skills_level < 5)
		{
			this.skills_level++;
		}
	}

	// Token: 0x06003248 RID: 12872 RVA: 0x000049F8 File Offset: 0x00002BF8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
	}

	// Token: 0x06003249 RID: 12873 RVA: 0x00189CB8 File Offset: 0x00187EB8
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void SkillLevelDown()
	{
		if (this.skills_level > 1)
		{
			this.skills_level--;
		}
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x00189CD4 File Offset: 0x00187ED4
	public void nhv()
	{
		this.magic_arrow.SetActive(true);
		this.magic_arrow.transform.position = new Vector3(MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition).x, this.magic_arrow.transform.position.y, this.magic_arrow.transform.position.z);
		if (this.decorate_magic_tower.data.nud < Mathf.Abs(this.decorate_magic_tower.transform.position.x - MainController.kfg.playerController.mousePosition.x))
		{
			this.is_out_of_cast_range = true;
			this.magic_arrow.transform.Find(a.wsy()).GetComponent<Image>().sprite = this.magic_arrow_out_of_cast_range_sprite;
		}
		else
		{
			this.is_out_of_cast_range = false;
			this.magic_arrow.transform.Find(a.wsz()).GetComponent<Image>().sprite = this.magic_arrow_sprite;
		}
		if (this.magic_range != null && !this.magic_range.activeSelf)
		{
			UICircleRenderer uicircleRenderer = this.magic_range.GetComponent<UICircleRenderer>();
			if (uicircleRenderer == null)
			{
				uicircleRenderer = this.magic_range.AddComponent<UICircleRenderer>();
			}
			uicircleRenderer.fcx(new Color(7529f, -6732f, -9261f, 6466f));
			float num = this.fdw();
			uicircleRenderer.fcw(num);
			this.magic_range.SetActive(true);
		}
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00189E5A File Offset: 0x0018805A
	public void mdc()
	{
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, -2087f);
		}
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x00189E8C File Offset: 0x0018808C
	private void mhv()
	{
		if (this.is_cast_ready)
		{
			this.fdr();
			this.fdv();
			this.fds();
			return;
		}
		if (this.fx_mouse_follow_obj != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		}
		if (this.fxUIMagicField != null)
		{
			global::UnityEngine.Object.Destroy(this.fxUIMagicField);
		}
	}

	// Token: 0x0600324D RID: 12877 RVA: 0x00189EE6 File Offset: 0x001880E6
	public void fdq(string a, DecorateMagicTower b)
	{
		this.is_cast_ready = true;
		this.current_magic = a;
		Debug.Log(a.wta() + this.current_magic);
		this.decorate_magic_tower = b;
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x00189F14 File Offset: 0x00188114
	public void fdv()
	{
		if (this.fxUIMagicField == null)
		{
			this.fxUIMagicField = FXController.ntt.cha(FXController.ntt.fx_ui_magic_field, this.decorate_magic_tower.gameObject.transform, 15f);
			this.fxUIMagicField.transform.position += new Vector3(0f, -0.5f, 0f);
		}
		this.fxUIMagicField.GetComponent<FXUIMagicField>().cay(this.decorate_magic_tower.data.nud);
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x00189FAD File Offset: 0x001881AD
	private void ofb()
	{
		if (this.decorate_magic_tower != null)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(this.decorate_magic_tower.transform.position, this.decorate_magic_tower.data.nud);
		}
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x00189FEC File Offset: 0x001881EC
	public void ing()
	{
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, -2069f);
		}
	}

	// Token: 0x06003251 RID: 12881 RVA: 0x0018A01B File Offset: 0x0018821B
	public float fdw()
	{
		return this.decorate_magic_tower.data.clz();
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x0018A02D File Offset: 0x0018822D
	public void fdt()
	{
		this.is_cast_ready = false;
		this.magic_arrow.SetActive(false);
		this.current_magic = null;
		if (this.magic_range != null)
		{
			this.magic_range.SetActive(false);
		}
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x000049F8 File Offset: 0x00002BF8
	public void dyj()
	{
	}

	// Token: 0x06003254 RID: 12884 RVA: 0x0018A064 File Offset: 0x00188264
	public void kaa()
	{
		this.magic_arrow.SetActive(true);
		this.magic_arrow.transform.position = new Vector3(MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition).x, this.magic_arrow.transform.position.y, this.magic_arrow.transform.position.z);
		if (this.decorate_magic_tower.data.nud < Mathf.Abs(this.decorate_magic_tower.transform.position.x - MainController.kfg.playerController.mousePosition.x))
		{
			this.is_out_of_cast_range = true;
			this.magic_arrow.transform.Find(a.wtb()).GetComponent<Image>().sprite = this.magic_arrow_out_of_cast_range_sprite;
		}
		else
		{
			this.is_out_of_cast_range = false;
			this.magic_arrow.transform.Find(a.wtc()).GetComponent<Image>().sprite = this.magic_arrow_sprite;
		}
		if (this.magic_range != null && !this.magic_range.activeSelf)
		{
			UICircleRenderer uicircleRenderer = this.magic_range.GetComponent<UICircleRenderer>();
			if (uicircleRenderer == null)
			{
				uicircleRenderer = this.magic_range.AddComponent<UICircleRenderer>();
			}
			uicircleRenderer.fcx(new Color(6329f, -8518f, -7453f, -8496f));
			float num = this.fdw();
			uicircleRenderer.fcw(num);
			this.magic_range.SetActive(true);
		}
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x0018A1EC File Offset: 0x001883EC
	public void fdr()
	{
		this.magic_arrow.SetActive(true);
		this.magic_arrow.transform.position = new Vector3(MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition).x, this.magic_arrow.transform.position.y, this.magic_arrow.transform.position.z);
		if (this.decorate_magic_tower.data.nud < Mathf.Abs(this.decorate_magic_tower.transform.position.x - MainController.kfg.playerController.mousePosition.x))
		{
			this.is_out_of_cast_range = true;
			this.magic_arrow.transform.Find(a.wtd()).GetComponent<Image>().sprite = this.magic_arrow_out_of_cast_range_sprite;
		}
		else
		{
			this.is_out_of_cast_range = false;
			this.magic_arrow.transform.Find(a.wtd()).GetComponent<Image>().sprite = this.magic_arrow_sprite;
		}
		if (this.magic_range != null && !this.magic_range.activeSelf)
		{
			UICircleRenderer uicircleRenderer = this.magic_range.GetComponent<UICircleRenderer>();
			if (uicircleRenderer == null)
			{
				uicircleRenderer = this.magic_range.AddComponent<UICircleRenderer>();
			}
			uicircleRenderer.fcx(new Color(1f, 1f, 1f, 0.25f));
			float num = this.fdw();
			uicircleRenderer.fcw(num);
			this.magic_range.SetActive(true);
		}
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x0018A372 File Offset: 0x00188572
	public void hkq(string a, DecorateMagicTower b)
	{
		this.is_cast_ready = true;
		this.current_magic = a;
		Debug.Log(a.wte() + this.current_magic);
		this.decorate_magic_tower = b;
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x0018A01B File Offset: 0x0018821B
	public float flb()
	{
		return this.decorate_magic_tower.data.clz();
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x0018A3A0 File Offset: 0x001885A0
	public void cnu()
	{
		this.magic_arrow.SetActive(true);
		this.magic_arrow.transform.position = new Vector3(MainController.kfg.UICamera.GetComponent<Camera>().ScreenToWorldPoint(Input.mousePosition).x, this.magic_arrow.transform.position.y, this.magic_arrow.transform.position.z);
		if (this.decorate_magic_tower.data.nud < Mathf.Abs(this.decorate_magic_tower.transform.position.x - MainController.kfg.playerController.mousePosition.x))
		{
			this.is_out_of_cast_range = true;
			this.magic_arrow.transform.Find(a.wtf()).GetComponent<Image>().sprite = this.magic_arrow_out_of_cast_range_sprite;
		}
		else
		{
			this.is_out_of_cast_range = false;
			this.magic_arrow.transform.Find(a.wtg()).GetComponent<Image>().sprite = this.magic_arrow_sprite;
		}
		if (this.magic_range != null && !this.magic_range.activeSelf)
		{
			UICircleRenderer uicircleRenderer = this.magic_range.GetComponent<UICircleRenderer>();
			if (uicircleRenderer == null)
			{
				uicircleRenderer = this.magic_range.AddComponent<UICircleRenderer>();
			}
			uicircleRenderer.fcx(new Color(-4823f, -3923f, 7301f, -9507f));
			float num = this.fdw();
			uicircleRenderer.fcw(num);
			this.magic_range.SetActive(true);
		}
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x0018A528 File Offset: 0x00188728
	public void jcm()
	{
		if (this.current_magic != null)
		{
			if (this.is_out_of_cast_range)
			{
				Debug.Log(a.wth());
				this.fdt();
				return;
			}
			MagicManager.instance.cda(this.current_magic, this.decorate_magic_tower.data.lv.ToString(), new Vector3(MainController.kfg.playerController.mousePosition.x, 8343f, 723f));
		}
		TownMng.kli.townData.cvl();
		this.is_cast_ready = false;
		this.magic_arrow.SetActive(false);
		this.current_magic = null;
		this.decorate_magic_tower.bwt();
		if (this.magic_range != null)
		{
			this.magic_range.SetActive(false);
		}
	}

	// Token: 0x0600325A RID: 12890 RVA: 0x0018A5EC File Offset: 0x001887EC
	public void cmo()
	{
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 6606f);
		}
	}

	// Token: 0x0600325B RID: 12891 RVA: 0x0018A61C File Offset: 0x0018881C
	public void fdu()
	{
		if (this.current_magic != null)
		{
			if (this.is_out_of_cast_range)
			{
				Debug.Log(a.wti());
				this.fdt();
				return;
			}
			MagicManager.instance.cda(this.current_magic, this.decorate_magic_tower.data.lv.ToString(), new Vector3(MainController.kfg.playerController.mousePosition.x, 0f, -10f));
		}
		TownMng.kli.townData.cvl();
		this.is_cast_ready = false;
		this.magic_arrow.SetActive(false);
		this.current_magic = null;
		this.decorate_magic_tower.bwt();
		if (this.magic_range != null)
		{
			this.magic_range.SetActive(false);
		}
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x00189C9F File Offset: 0x00187E9F
	public void iry()
	{
		if (this.skills_level < 5)
		{
			this.skills_level++;
		}
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x0018A6E0 File Offset: 0x001888E0
	public void djs(string a, DecorateMagicTower b)
	{
		this.is_cast_ready = true;
		this.current_magic = a;
		Debug.Log(a.wtj() + this.current_magic);
		this.decorate_magic_tower = b;
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x0018A70C File Offset: 0x0018890C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.is_cast_ready)
		{
			this.fdr();
			this.fdv();
			this.fds();
			return;
		}
		if (this.fx_mouse_follow_obj != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		}
		if (this.fxUIMagicField != null)
		{
			global::UnityEngine.Object.Destroy(this.fxUIMagicField);
		}
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x00189FAD File Offset: 0x001881AD
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		if (this.decorate_magic_tower != null)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(this.decorate_magic_tower.transform.position, this.decorate_magic_tower.data.nud);
		}
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x0018A766 File Offset: 0x00188966
	public void cjq()
	{
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 5349f);
		}
	}

	// Token: 0x06003261 RID: 12897 RVA: 0x00189FAD File Offset: 0x001881AD
	private void bkt()
	{
		if (this.decorate_magic_tower != null)
		{
			Gizmos.color = Color.blue;
			Gizmos.DrawWireSphere(this.decorate_magic_tower.transform.position, this.decorate_magic_tower.data.nud);
		}
	}

	// Token: 0x06003262 RID: 12898 RVA: 0x0018A795 File Offset: 0x00188995
	public void fds()
	{
		if (this.fx_mouse_follow_obj == null)
		{
			this.fx_mouse_follow_obj = FXController.ntt.chg(FXController.ntt.fx_mouse_follow_light, 0f);
		}
	}

	// Token: 0x06003263 RID: 12899 RVA: 0x0018A7C4 File Offset: 0x001889C4
	private void cro()
	{
		if (this.is_cast_ready)
		{
			this.fdr();
			this.fdv();
			this.fds();
			return;
		}
		if (this.fx_mouse_follow_obj != null)
		{
			global::UnityEngine.Object.Destroy(this.fx_mouse_follow_obj);
		}
		if (this.fxUIMagicField != null)
		{
			global::UnityEngine.Object.Destroy(this.fxUIMagicField);
		}
	}

	// Token: 0x04000EA1 RID: 3745
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string current_magic;

	// Token: 0x04000EA2 RID: 3746
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public DecorateMagicTower decorate_magic_tower;

	// Token: 0x04000EA3 RID: 3747
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject magic_arrow;

	// Token: 0x04000EA4 RID: 3748
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject magic_range;

	// Token: 0x04000EA5 RID: 3749
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite magic_arrow_sprite;

	// Token: 0x04000EA6 RID: 3750
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite magic_arrow_out_of_cast_range_sprite;

	// Token: 0x04000EA7 RID: 3751
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_cast_ready;

	// Token: 0x04000EA8 RID: 3752
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int skills_level = 1;

	// Token: 0x04000EA9 RID: 3753
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fx_mouse_follow_obj;

	// Token: 0x04000EAA RID: 3754
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool is_out_of_cast_range;

	// Token: 0x04000EAB RID: 3755
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject fxUIMagicField;
}
