using System;
using System.Collections;
using System.Collections.Generic;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x0200020F RID: 527
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnBuildingPortrait : MonoBehaviour
{
	// Token: 0x06002B71 RID: 11121 RVA: 0x001577E4 File Offset: 0x001559E4
	private void emz()
	{
		if (!this.ldq || this.ldr == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.ldr.gameObject || playerController.GrabGobj == this.ldr.gameObject))
		{
			playerController.cmj();
		}
		this.ldq = false;
		this.ldr = null;
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x00157860 File Offset: 0x00155A60
	private void dzn()
	{
		this.ldu = base.GetComponent<CanvasGroup>();
		if (this.ldu == null)
		{
			this.ldu = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.emq(false);
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x00157894 File Offset: 0x00155A94
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
			this.lds = null;
		}
		this.emq(false);
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x001578B8 File Offset: 0x00155AB8
	public bool btz()
	{
		int num = 0;
		using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
				{
					num++;
				}
			}
		}
		return num == this.building.GetComponent<BuildingController>().buildingUnit.residents.Count;
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x00157860 File Offset: 0x00155A60
	private void bea()
	{
		this.ldu = base.GetComponent<CanvasGroup>();
		if (this.ldu == null)
		{
			this.ldu = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.emq(false);
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x0015793C File Offset: 0x00155B3C
	public void edp(BuildingController a)
	{
		this.building = a.gameObject;
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x0015794C File Offset: 0x00155B4C
	public void emy(HeroManager a)
	{
		if (a == null)
		{
			return;
		}
		if (a.heroUnit != null && a.heroUnit.isInHouse)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController == null)
		{
			return;
		}
		this.ldq = true;
		this.ldr = a;
		a.bnb();
		a.bnf(true);
		playerController.cmi(a);
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x001579B0 File Offset: 0x00155BB0
	public void cfe(float a = 2f)
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (this.building != null && !this.building.GetComponent<BuildingController>().isPortraitAlways)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(a));
				return;
			}
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x00157894 File Offset: 0x00155A94
	public void ifh()
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
			this.lds = null;
		}
		this.emq(false);
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x00157A20 File Offset: 0x00155C20
	public void fra()
	{
		if (this.building != null)
		{
			this.emu();
		}
		else if (this.building == null && this.ldu != null && this.ldu.alpha > 3868f)
		{
			UIController.oac.fdc(this);
			return;
		}
		this.ldx++;
		if (this.ldx >= 3)
		{
			this.ldx = 0;
			if (this.building.GetComponent<BuildingController>().buildingUnit.npi != this.residents_frame.Count)
			{
				this.emv();
			}
			int num = 0;
			using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
					{
						num++;
					}
				}
			}
			if (num != this.building.GetComponent<BuildingController>().buildingUnit.residents.Count)
			{
				this.emv();
			}
		}
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x00157B40 File Offset: 0x00155D40
	public void emr(BuildingController a, float b = 0f)
	{
		if (a == null)
		{
			Debug.LogError(a.vaj());
			return;
		}
		if (this.building == null)
		{
			this.ems(a);
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		this.emq(true);
		if (this.lds == null && !this.emw())
		{
			this.emv();
		}
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (!a.isPortraitAlways && b > 0f && this.ldu != null && this.ldu.alpha > 0f)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(b));
			}
			else
			{
				this.emq(false);
				this.lds = null;
			}
		}
		if (!a.isPortraitAlways && b == 0.1f)
		{
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x00157C40 File Offset: 0x00155E40
	public void emu()
	{
		if (this.building == null)
		{
			return;
		}
		Vector3 vector = ZZTool.dxm(base.transform, this.building.transform.Find(a.pf()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldv) > 0.5f)
		{
			base.transform.position = vector;
			this.Resident_ScrollVeiw.transform.position = ZZTool.dxm(this.Resident_ScrollVeiw.transform, this.building.transform.Find(a.vak()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			this.ldv = vector;
		}
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x00157D14 File Offset: 0x00155F14
	public void fdx(float a = 2f)
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (this.building != null && !this.building.GetComponent<BuildingController>().isPortraitAlways)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(a));
				return;
			}
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B7E RID: 11134 RVA: 0x00157D84 File Offset: 0x00155F84
	public void emx(float a = 2f)
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (this.building != null && !this.building.GetComponent<BuildingController>().isPortraitAlways)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(a));
				return;
			}
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x00157DF4 File Offset: 0x00155FF4
	private void laz()
	{
		if (!this.ldq || this.ldr == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.ldr.gameObject || playerController.GrabGobj == this.ldr.gameObject))
		{
			playerController.cmj();
		}
		this.ldq = false;
		this.ldr = null;
	}

	// Token: 0x06002B80 RID: 11136 RVA: 0x0015793C File Offset: 0x00155B3C
	public void fbv(BuildingController a)
	{
		this.building = a.gameObject;
	}

	// Token: 0x06002B81 RID: 11137 RVA: 0x00157860 File Offset: 0x00155A60
	private void esc()
	{
		this.ldu = base.GetComponent<CanvasGroup>();
		if (this.ldu == null)
		{
			this.ldu = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.emq(false);
	}

	// Token: 0x06002B82 RID: 11138 RVA: 0x00157E70 File Offset: 0x00156070
	public bool nej()
	{
		int num = 0;
		using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
				{
					num++;
				}
			}
		}
		return num == this.building.GetComponent<BuildingController>().buildingUnit.residents.Count;
	}

	// Token: 0x06002B83 RID: 11139 RVA: 0x00157EF4 File Offset: 0x001560F4
	public bool bxq()
	{
		int num = 0;
		using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
				{
					num++;
				}
			}
		}
		return num == this.building.GetComponent<BuildingController>().buildingUnit.residents.Count;
	}

	// Token: 0x06002B84 RID: 11140 RVA: 0x00157F78 File Offset: 0x00156178
	public void mxz()
	{
		if (this.building == null)
		{
			return;
		}
		this.emu();
		foreach (GameObject gameObject in this.residents_frame)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.residents_frame.Clear();
		this.ldt = this.building.GetComponent<BuildingController>().buildingUnit.npi;
		if (this.residents_frame.Count < this.ldt)
		{
			for (int i = 0; i < this.ldt; i++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				BtnPortrait component = gameObject2.GetComponent<BtnPortrait>();
				component.pnBuildingPortrait = base.gameObject;
				this.residents_frame.Add(gameObject2);
				List<string> residents = this.building.GetComponent<BuildingController>().buildingUnit.residents;
				string text = null;
				if (i < residents.Count && residents[i] != null)
				{
					text = residents[i];
				}
				component.eha(text, true);
			}
		}
		for (int j = 0; j < this.ldt; j++)
		{
			this.residents_frame[j].SetActive(true);
		}
	}

	// Token: 0x06002B85 RID: 11141 RVA: 0x001580C8 File Offset: 0x001562C8
	public void khu()
	{
		if (this.building == null)
		{
			return;
		}
		Vector3 vector = ZZTool.dxm(base.transform, this.building.transform.Find(a.val()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldv) > -4090f)
		{
			base.transform.position = vector;
			this.Resident_ScrollVeiw.transform.position = ZZTool.dxm(this.Resident_ScrollVeiw.transform, this.building.transform.Find(a.vam()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			this.ldv = vector;
		}
	}

	// Token: 0x06002B86 RID: 11142 RVA: 0x0015819C File Offset: 0x0015639C
	public void fmo()
	{
		if (this.building == null)
		{
			return;
		}
		Vector3 vector = ZZTool.dxm(base.transform, this.building.transform.Find(a.van()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldv) > -2034f)
		{
			base.transform.position = vector;
			this.Resident_ScrollVeiw.transform.position = ZZTool.dxm(this.Resident_ScrollVeiw.transform, this.building.transform.Find(a.vao()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			this.ldv = vector;
		}
	}

	// Token: 0x06002B87 RID: 11143 RVA: 0x00158270 File Offset: 0x00156470
	private IEnumerator ipy(float a)
	{
		yield return new WaitForSeconds(a);
		this.emq(false);
		this.lds = null;
		yield break;
	}

	// Token: 0x06002B88 RID: 11144 RVA: 0x00158288 File Offset: 0x00156488
	public void emv()
	{
		if (this.building == null)
		{
			return;
		}
		this.emu();
		foreach (GameObject gameObject in this.residents_frame)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.residents_frame.Clear();
		this.ldt = this.building.GetComponent<BuildingController>().buildingUnit.npi;
		if (this.residents_frame.Count < this.ldt)
		{
			for (int i = 0; i < this.ldt; i++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				BtnPortrait component = gameObject2.GetComponent<BtnPortrait>();
				component.pnBuildingPortrait = base.gameObject;
				this.residents_frame.Add(gameObject2);
				List<string> residents = this.building.GetComponent<BuildingController>().buildingUnit.residents;
				string text = null;
				if (i < residents.Count && residents[i] != null)
				{
					text = residents[i];
				}
				component.eha(text, true);
			}
		}
		for (int j = 0; j < this.ldt; j++)
		{
			this.residents_frame[j].SetActive(true);
		}
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x00157894 File Offset: 0x00155A94
	public void lvt()
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
			this.lds = null;
		}
		this.emq(false);
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x00157860 File Offset: 0x00155A60
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		this.ldu = base.GetComponent<CanvasGroup>();
		if (this.ldu == null)
		{
			this.ldu = base.gameObject.AddComponent<CanvasGroup>();
		}
		this.emq(false);
	}

	// Token: 0x06002B8C RID: 11148 RVA: 0x001583EC File Offset: 0x001565EC
	public bool emw()
	{
		int num = 0;
		using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
				{
					num++;
				}
			}
		}
		return num == this.building.GetComponent<BuildingController>().buildingUnit.residents.Count;
	}

	// Token: 0x06002B8D RID: 11149 RVA: 0x00157894 File Offset: 0x00155A94
	public void cof()
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
			this.lds = null;
		}
		this.emq(false);
	}

	// Token: 0x06002B8E RID: 11150 RVA: 0x00158470 File Offset: 0x00156670
	public void eav()
	{
		if (this.building == null)
		{
			return;
		}
		Vector3 vector = ZZTool.dxm(base.transform, this.building.transform.Find(a.vap()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
		if (Vector3.Distance(vector, this.ldv) > -956f)
		{
			base.transform.position = vector;
			this.Resident_ScrollVeiw.transform.position = ZZTool.dxm(this.Resident_ScrollVeiw.transform, this.building.transform.Find(a.vaq()), MainController.kfg.ObjectsCamera.transform, MainController.kfg.RenderTexture.transform);
			this.ldv = vector;
		}
	}

	// Token: 0x06002B8F RID: 11151 RVA: 0x00158544 File Offset: 0x00156744
	public void qd()
	{
		if (this.building == null)
		{
			return;
		}
		this.emu();
		foreach (GameObject gameObject in this.residents_frame)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this.residents_frame.Clear();
		this.ldt = this.building.GetComponent<BuildingController>().buildingUnit.npi;
		if (this.residents_frame.Count < this.ldt)
		{
			for (int i = 0; i < this.ldt; i++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.Resident_prefab, this.Resident_Content.transform);
				BtnPortrait component = gameObject2.GetComponent<BtnPortrait>();
				component.pnBuildingPortrait = base.gameObject;
				this.residents_frame.Add(gameObject2);
				List<string> residents = this.building.GetComponent<BuildingController>().buildingUnit.residents;
				string text = null;
				if (i < residents.Count && residents[i] != null)
				{
					text = residents[i];
				}
				component.eha(text, true);
			}
		}
		for (int j = 0; j < this.ldt; j++)
		{
			this.residents_frame[j].SetActive(true);
		}
	}

	// Token: 0x06002B90 RID: 11152 RVA: 0x00158694 File Offset: 0x00156894
	public void eup(float a = 2f)
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (this.building != null && !this.building.GetComponent<BuildingController>().isPortraitAlways)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(a));
				return;
			}
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B91 RID: 11153 RVA: 0x00158270 File Offset: 0x00156470
	private IEnumerator emt(float a)
	{
		yield return new WaitForSeconds(a);
		this.emq(false);
		this.lds = null;
		yield break;
	}

	// Token: 0x06002B92 RID: 11154 RVA: 0x0015793C File Offset: 0x00155B3C
	public void ems(BuildingController a)
	{
		this.building = a.gameObject;
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x00158704 File Offset: 0x00156904
	public bool huy()
	{
		int num = 0;
		using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
				{
					num++;
				}
			}
		}
		return num == this.building.GetComponent<BuildingController>().buildingUnit.residents.Count;
	}

	// Token: 0x06002B94 RID: 11156 RVA: 0x00158788 File Offset: 0x00156988
	private void emq(bool a)
	{
		if (this.ldu == null)
		{
			this.ldu = base.GetComponent<CanvasGroup>();
			if (this.ldu == null)
			{
				this.ldu = base.gameObject.AddComponent<CanvasGroup>();
			}
		}
		this.ldu.alpha = (a ? 1f : 0f);
		this.ldu.interactable = a;
		this.ldu.blocksRaycasts = a;
	}

	// Token: 0x06002B95 RID: 11157 RVA: 0x00158800 File Offset: 0x00156A00
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	public void LateUpdate()
	{
		if (this.building != null)
		{
			this.emu();
		}
		else if (this.building == null && this.ldu != null && this.ldu.alpha > 0f)
		{
			UIController.oac.fdc(this);
			return;
		}
		this.ldx++;
		if (this.ldx >= 3)
		{
			this.ldx = 0;
			if (this.building.GetComponent<BuildingController>().buildingUnit.npi != this.residents_frame.Count)
			{
				this.emv();
			}
			int num = 0;
			using (List<GameObject>.Enumerator enumerator = this.residents_frame.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetComponent<BtnPortrait>().target != null)
					{
						num++;
					}
				}
			}
			if (num != this.building.GetComponent<BuildingController>().buildingUnit.residents.Count)
			{
				this.emv();
			}
		}
	}

	// Token: 0x06002B96 RID: 11158 RVA: 0x00158920 File Offset: 0x00156B20
	public void dah(BuildingController a, float b = 0f)
	{
		if (a == null)
		{
			Debug.LogError(a.var());
			return;
		}
		if (this.building == null)
		{
			this.ems(a);
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		this.emq(true);
		if (this.lds == null && !this.emw())
		{
			this.emv();
		}
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (!a.isPortraitAlways && b > 2514f && this.ldu != null && this.ldu.alpha > 2486f)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(b));
			}
			else
			{
				this.emq(false);
				this.lds = null;
			}
		}
		if (!a.isPortraitAlways && b == 6864f)
		{
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x00158A20 File Offset: 0x00156C20
	public void kaa(float a = 2f)
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
		}
		if (this.building != null && !this.building.GetComponent<BuildingController>().isPortraitAlways)
		{
			if (base.gameObject.activeInHierarchy)
			{
				this.lds = base.StartCoroutine(this.emt(a));
				return;
			}
			this.emq(false);
			this.lds = null;
		}
	}

	// Token: 0x06002B98 RID: 11160 RVA: 0x00158A90 File Offset: 0x00156C90
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.ldq && this.ldr != null && Input.GetMouseButtonUp(0))
		{
			this.emz();
		}
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x0015793C File Offset: 0x00155B3C
	public void bhx(BuildingController a)
	{
		this.building = a.gameObject;
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x00157894 File Offset: 0x00155A94
	public void yj()
	{
		if (this.lds != null)
		{
			base.StopCoroutine(this.lds);
			this.lds = null;
		}
		this.emq(false);
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x00158AB8 File Offset: 0x00156CB8
	private void njg()
	{
		if (!this.ldq || this.ldr == null)
		{
			return;
		}
		PlayerController playerController = MainController.kfg.playerController;
		if (playerController != null && (playerController.mouseDownHero == this.ldr.gameObject || playerController.GrabGobj == this.ldr.gameObject))
		{
			playerController.cmj();
		}
		this.ldq = false;
		this.ldr = null;
	}

	// Token: 0x04000C4C RID: 3148
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool isOpen;

	// Token: 0x04000C4D RID: 3149
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_prefab;

	// Token: 0x04000C4E RID: 3150
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_Content;

	// Token: 0x04000C4F RID: 3151
	private bool ldq;

	// Token: 0x04000C50 RID: 3152
	private HeroManager ldr;

	// Token: 0x04000C51 RID: 3153
	private Coroutine lds;

	// Token: 0x04000C52 RID: 3154
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject building;

	// Token: 0x04000C53 RID: 3155
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject Resident_ScrollVeiw;

	// Token: 0x04000C54 RID: 3156
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<GameObject> residents_frame = new List<GameObject>();

	// Token: 0x04000C55 RID: 3157
	private int ldt;

	// Token: 0x04000C56 RID: 3158
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool mouseEnter;

	// Token: 0x04000C57 RID: 3159
	private CanvasGroup ldu;

	// Token: 0x04000C58 RID: 3160
	private Vector3 ldv;

	// Token: 0x04000C59 RID: 3161
	private const float ldw = 0.5f;

	// Token: 0x04000C5A RID: 3162
	private int ldx;

	// Token: 0x04000C5B RID: 3163
	private const int ldy = 3;
}
