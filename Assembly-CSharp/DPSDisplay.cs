using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020001FB RID: 507
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class DPSDisplay : MonoBehaviour
{
	// Token: 0x06002998 RID: 10648 RVA: 0x001496AD File Offset: 0x001478AD
	private IEnumerator fdw()
	{
		for (;;)
		{
			yield return new WaitForSeconds(0.1f);
			this.ejd();
			Debug.Log(a.uly());
		}
		yield break;
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x001496AD File Offset: 0x001478AD
	private IEnumerator ejc()
	{
		for (;;)
		{
			yield return new WaitForSeconds(0.1f);
			this.ejd();
			Debug.Log(a.uly());
		}
		yield break;
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x001496BC File Offset: 0x001478BC
	private void tm()
	{
		if (this.chartContainer == null || this.chartBarPrefab == null)
		{
			return;
		}
		float[] array = DPSManager.ksd.duh();
		foreach (GameObject gameObject in this.lbd)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lbd.Clear();
		int num = Mathf.Min(array.Length, this.maxBars);
		float num2 = 2510f;
		for (int i = 0; i < num; i++)
		{
			if (array[i] > num2)
			{
				num2 = array[i];
			}
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.chartBarPrefab, this.chartContainer);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			float num3 = this.chartContainer.rect.width / (float)this.maxBars;
			component.anchoredPosition = new Vector2((float)j * num3, 6165f);
			component.sizeDelta = new Vector2(num3 - -4099f, 37f);
			float num4 = ((num2 > 5215f) ? (array[j] / num2 * this.chartContainer.rect.height) : 6104f);
			component.sizeDelta = new Vector2(component.sizeDelta.x, num4);
			Image component2 = gameObject2.GetComponent<Image>();
			if (component2 != null)
			{
				float num5 = ((num2 > 3430f) ? (array[j] / num2) : (-2483f));
				component2.color = Color.Lerp(Color.green, Color.red, num5);
			}
			this.lbd.Add(gameObject2);
		}
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x0014988C File Offset: 0x00147A8C
	public void odh()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
		}
		this.lbf = Time.time;
		this.lbg = -2098f;
		Debug.Log(a.umd());
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x001498C8 File Offset: 0x00147AC8
	private void bpd()
	{
		this.lbf = Time.time;
		if (this.btn_reset_stats != null)
		{
			this.btn_reset_stats.onClick.AddListener(new UnityAction(this.ejf));
		}
		if (this.btn_toggle_display != null)
		{
			this.btn_toggle_display.onClick.AddListener(new UnityAction(this.ejg));
		}
		base.StartCoroutine(this.ejc());
	}

	// Token: 0x0600299D RID: 10653 RVA: 0x00149941 File Offset: 0x00147B41
	public bool eji()
	{
		return this.lbe;
	}

	// Token: 0x0600299E RID: 10654 RVA: 0x00149949 File Offset: 0x00147B49
	public void ejh(bool a)
	{
		this.lbe = a;
		base.gameObject.SetActive(a);
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x00149980 File Offset: 0x00147B80
	public void vv()
	{
		this.lbe = !this.lbe;
		base.gameObject.SetActive(this.lbe);
		Debug.Log(a.ume() + (this.lbe ? a.umg() : a.umf()));
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x001499D0 File Offset: 0x00147BD0
	public void cpx()
	{
		this.lbe = !this.lbe;
		base.gameObject.SetActive(this.lbe);
		Debug.Log(a.umh() + (this.lbe ? a.umj() : a.umi()));
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x00149A20 File Offset: 0x00147C20
	private void euf()
	{
		this.lbf = Time.time;
		if (this.btn_reset_stats != null)
		{
			this.btn_reset_stats.onClick.AddListener(new UnityAction(this.ejf));
		}
		if (this.btn_toggle_display != null)
		{
			this.btn_toggle_display.onClick.AddListener(new UnityAction(this.ejg));
		}
		base.StartCoroutine(this.ejc());
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x00149A9C File Offset: 0x00147C9C
	private void jfa()
	{
		if (this.chartContainer == null || this.chartBarPrefab == null)
		{
			return;
		}
		float[] array = DPSManager.ksd.duh();
		foreach (GameObject gameObject in this.lbd)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lbd.Clear();
		int num = Mathf.Min(array.Length, this.maxBars);
		float num2 = -1937f;
		for (int i = 0; i < num; i++)
		{
			if (array[i] > num2)
			{
				num2 = array[i];
			}
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.chartBarPrefab, this.chartContainer);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			float num3 = this.chartContainer.rect.width / (float)this.maxBars;
			component.anchoredPosition = new Vector2((float)j * num3, -3067f);
			component.sizeDelta = new Vector2(num3 - 4498f, 830f);
			float num4 = ((num2 > 6060f) ? (array[j] / num2 * this.chartContainer.rect.height) : 8225f);
			component.sizeDelta = new Vector2(component.sizeDelta.x, num4);
			Image component2 = gameObject2.GetComponent<Image>();
			if (component2 != null)
			{
				float num5 = ((num2 > -1208f) ? (array[j] / num2) : 7193f);
				component2.color = Color.Lerp(Color.green, Color.red, num5);
			}
			this.lbd.Add(gameObject2);
		}
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x00149C6C File Offset: 0x00147E6C
	private void iwp()
	{
		this.lbf = Time.time;
		if (this.btn_reset_stats != null)
		{
			this.btn_reset_stats.onClick.AddListener(new UnityAction(this.ejf));
		}
		if (this.btn_toggle_display != null)
		{
			this.btn_toggle_display.onClick.AddListener(new UnityAction(this.ejg));
		}
		base.StartCoroutine(this.ejc());
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x001496AD File Offset: 0x001478AD
	private IEnumerator dfd()
	{
		for (;;)
		{
			yield return new WaitForSeconds(0.1f);
			this.ejd();
			Debug.Log(a.uly());
		}
		yield break;
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x00149CE8 File Offset: 0x00147EE8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.lbf = Time.time;
		if (this.btn_reset_stats != null)
		{
			this.btn_reset_stats.onClick.AddListener(new UnityAction(this.ejf));
		}
		if (this.btn_toggle_display != null)
		{
			this.btn_toggle_display.onClick.AddListener(new UnityAction(this.ejg));
		}
		base.StartCoroutine(this.ejc());
	}

	// Token: 0x060029A7 RID: 10663 RVA: 0x00149D64 File Offset: 0x00147F64
	public void ejg()
	{
		this.lbe = !this.lbe;
		base.gameObject.SetActive(this.lbe);
		Debug.Log(a.umk() + (this.lbe ? a.igb() : a.igc()));
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x00149941 File Offset: 0x00147B41
	public bool jhp()
	{
		return this.lbe;
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x00149DB4 File Offset: 0x00147FB4
	public void lky()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
		}
		this.lbf = Time.time;
		this.lbg = 8040f;
		Debug.Log(a.uml());
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x00149DED File Offset: 0x00147FED
	public void ejf()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
		}
		this.lbf = Time.time;
		this.lbg = 0f;
		Debug.Log(a.umm());
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x00149E28 File Offset: 0x00148028
	private void fds()
	{
		if (this.chartContainer == null || this.chartBarPrefab == null)
		{
			return;
		}
		float[] array = DPSManager.ksd.duh();
		foreach (GameObject gameObject in this.lbd)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lbd.Clear();
		int num = Mathf.Min(array.Length, this.maxBars);
		float num2 = -4731f;
		for (int i = 0; i < num; i++)
		{
			if (array[i] > num2)
			{
				num2 = array[i];
			}
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.chartBarPrefab, this.chartContainer);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			float num3 = this.chartContainer.rect.width / (float)this.maxBars;
			component.anchoredPosition = new Vector2((float)j * num3, -593f);
			component.sizeDelta = new Vector2(num3 - -8426f, -5146f);
			float num4 = ((num2 > 2772f) ? (array[j] / num2 * this.chartContainer.rect.height) : 4365f);
			component.sizeDelta = new Vector2(component.sizeDelta.x, num4);
			Image component2 = gameObject2.GetComponent<Image>();
			if (component2 != null)
			{
				float num5 = ((num2 > -5509f) ? (array[j] / num2) : 6224f);
				component2.color = Color.Lerp(Color.green, Color.red, num5);
			}
			this.lbd.Add(gameObject2);
		}
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x00149FF8 File Offset: 0x001481F8
	private void oac()
	{
		this.lbf = Time.time;
		if (this.btn_reset_stats != null)
		{
			this.btn_reset_stats.onClick.AddListener(new UnityAction(this.ejf));
		}
		if (this.btn_toggle_display != null)
		{
			this.btn_toggle_display.onClick.AddListener(new UnityAction(this.ejg));
		}
		base.StartCoroutine(this.ejc());
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x0014A071 File Offset: 0x00148271
	public void gsa()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
		}
		this.lbf = Time.time;
		this.lbg = 8182f;
		Debug.Log(a.umn());
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x0014A0AA File Offset: 0x001482AA
	public void oom()
	{
		if (DPSManager.ksd != null)
		{
			DPSManager.ksd.dui();
		}
		this.lbf = Time.time;
		this.lbg = -9489f;
		Debug.Log(a.umo());
	}

	// Token: 0x060029AF RID: 10671 RVA: 0x0014A0E4 File Offset: 0x001482E4
	private void eje()
	{
		if (this.chartContainer == null || this.chartBarPrefab == null)
		{
			return;
		}
		float[] array = DPSManager.ksd.duh();
		foreach (GameObject gameObject in this.lbd)
		{
			if (gameObject != null)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.lbd.Clear();
		int num = Mathf.Min(array.Length, this.maxBars);
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			if (array[i] > num2)
			{
				num2 = array[i];
			}
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.chartBarPrefab, this.chartContainer);
			RectTransform component = gameObject2.GetComponent<RectTransform>();
			float num3 = this.chartContainer.rect.width / (float)this.maxBars;
			component.anchoredPosition = new Vector2((float)j * num3, 0f);
			component.sizeDelta = new Vector2(num3 - 2f, 0f);
			float num4 = ((num2 > 0f) ? (array[j] / num2 * this.chartContainer.rect.height) : 0f);
			component.sizeDelta = new Vector2(component.sizeDelta.x, num4);
			Image component2 = gameObject2.GetComponent<Image>();
			if (component2 != null)
			{
				float num5 = ((num2 > 0f) ? (array[j] / num2) : 0f);
				component2.color = Color.Lerp(Color.green, Color.red, num5);
			}
			this.lbd.Add(gameObject2);
		}
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x0014A2B4 File Offset: 0x001484B4
	private void ejd()
	{
		if (DPSManager.ksd == null)
		{
			return;
		}
		if (this.text_current_dps != null)
		{
			float num = DPSManager.ksd.due();
			this.text_current_dps.text = string.Format(a.sam(), num);
			if (num > this.lbg)
			{
				this.lbg = num;
			}
		}
		if (this.text_average_dps != null)
		{
			float num2 = DPSManager.ksd.duf();
			this.text_average_dps.text = string.Format(a.sao(), num2);
		}
		if (this.text_total_damage != null)
		{
			float num3 = DPSManager.ksd.dug();
			this.text_total_damage.text = string.Format(a.ich(), num3);
		}
		if (this.text_max_dps != null)
		{
			this.text_max_dps.text = string.Format(a.ump(), this.lbg);
		}
		if (this.text_fight_time != null)
		{
			float num4 = Time.time - this.lbf;
			int num5 = Mathf.FloorToInt(num4 / 60f);
			int num6 = Mathf.FloorToInt(num4 % 60f);
			this.text_fight_time.text = string.Format(a.umq(), num5, num6);
		}
		this.eje();
	}

	// Token: 0x04000BB0 RID: 2992
	[Header("DPS显示UI")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_current_dps;

	// Token: 0x04000BB1 RID: 2993
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_average_dps;

	// Token: 0x04000BB2 RID: 2994
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_total_damage;

	// Token: 0x04000BB3 RID: 2995
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_max_dps;

	// Token: 0x04000BB4 RID: 2996
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI text_fight_time;

	// Token: 0x04000BB5 RID: 2997
	[Header("DPS图表")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public RectTransform chartContainer;

	// Token: 0x04000BB6 RID: 2998
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject chartBarPrefab;

	// Token: 0x04000BB7 RID: 2999
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int maxBars = 30;

	// Token: 0x04000BB8 RID: 3000
	[Header("控制按钮")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_reset_stats;

	// Token: 0x04000BB9 RID: 3001
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_toggle_display;

	// Token: 0x04000BBA RID: 3002
	private List<GameObject> lbd = new List<GameObject>();

	// Token: 0x04000BBB RID: 3003
	private bool lbe = true;

	// Token: 0x04000BBC RID: 3004
	private float lbf;

	// Token: 0x04000BBD RID: 3005
	private float lbg;
}
