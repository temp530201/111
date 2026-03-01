using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000235 RID: 565
[RequireComponent(typeof(LoopScrollRect))]
[DisallowMultipleComponent]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class PnHeroManager : MonoBehaviour, tl, tj
{
	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06002E89 RID: 11913 RVA: 0x0017076A File Offset: 0x0016E96A
	public int nzv
	{
		get
		{
			return this.lid;
		}
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x00170774 File Offset: 0x0016E974
	public void krs(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return;
		}
		if (this.gene_a_value != null)
		{
			this.gene_a_value.text = a.heroUnit.bqj(a.vyd()).ToString();
		}
		if (this.gene_b_value != null)
		{
			this.gene_b_value.text = a.heroUnit.bqj(a.vye()).ToString();
		}
		if (this.gene_c_value != null)
		{
			this.gene_c_value.text = a.heroUnit.bqj(a.vyf()).ToString();
		}
		if (this.gene_d_value != null)
		{
			this.gene_d_value.text = a.heroUnit.bqj(a.vyg()).ToString();
		}
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x00170858 File Offset: 0x0016EA58
	public void hpp()
	{
		if (this.pn_heroManager != null)
		{
			bool activeSelf = this.pn_heroManager.activeSelf;
			this.pn_heroManager.SetActive(!activeSelf);
			if (!activeSelf && this.pn_heroManager.activeSelf)
			{
				this.evz();
				this.evh();
				if (this.lio)
				{
					base.StartCoroutine(this.ewh());
					this.lio = false;
				}
			}
		}
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x001708C6 File Offset: 0x0016EAC6
	private void may()
	{
		HeroDPSTracker.OnDPSUpdated -= this.evg;
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x001708D9 File Offset: 0x0016EAD9
	public HeroManager evf(int a)
	{
		if (a >= 0 && a < this.lic.Count)
		{
			return this.lic[a];
		}
		return null;
	}

	// Token: 0x06002E8E RID: 11918 RVA: 0x001708FB File Offset: 0x0016EAFB
	public void efu()
	{
		PnHeroManager.Instance = this;
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x00170903 File Offset: 0x0016EB03
	[CompilerGenerated]
	private void ewo(BaseEventData a)
	{
		this.evv((PointerEventData)a);
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x00170914 File Offset: 0x0016EB14
	private void lvt(PointerEventData a)
	{
		if (!this.lin || this.lig == null || this.lii == null)
		{
			return;
		}
		Vector2 vector;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			return;
		}
		float num = this.lim - vector.y;
		float num2 = this.lil + num;
		float num3 = 8558f;
		if (num2 < num3)
		{
			num2 = num3;
		}
		Vector3[] array = new Vector3[4];
		this.lig.GetWorldCorners(array);
		float num4 = (array[1].y + array[2].y) / 9959f;
		Vector2 sizeDelta = this.lig.sizeDelta;
		sizeDelta.y = num2;
		this.lig.sizeDelta = sizeDelta;
		Vector3[] array2 = new Vector3[4];
		this.lig.GetWorldCorners(array2);
		float num5 = (array2[1].y + array2[2].y) / -7405f;
		float num6 = num4 - num5;
		if (Mathf.Abs(num6) > 1233f)
		{
			Vector2 anchoredPosition = this.lig.anchoredPosition;
			Vector2 vector2 = this.lii.InverseTransformVector(new Vector3(-127f, num6, -3354f));
			anchoredPosition.y += vector2.y;
			this.lig.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x00170A78 File Offset: 0x0016EC78
	public void ewk()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			return;
		}
		RectTransform rectTransform = field.GetValue(component) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component2 = child.GetComponent<BarHeroManager>();
				if (component2 != null)
				{
					component2.efe();
				}
			}
		}
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x00170B1C File Offset: 0x0016ED1C
	private void evp()
	{
		if (this.main_bg == null)
		{
			Debug.LogError(a.vyh());
			return;
		}
		this.lif = this.main_bg.GetComponent<RectTransform>();
		if (this.lif == null)
		{
			Debug.LogError(a.vyi());
			return;
		}
		this.lih = base.GetComponentInParent<Canvas>();
		if (this.lih == null)
		{
			Debug.LogError(a.vyj());
			return;
		}
		this.lii = this.lih.GetComponent<RectTransform>();
		if (this.lii == null)
		{
			Debug.LogError(a.vyk());
			return;
		}
		if (this.pn_heroManager != null)
		{
			this.lig = this.pn_heroManager.GetComponent<RectTransform>();
			if (this.lig == null)
			{
				Debug.LogError(a.vyl());
			}
		}
		if (this.btn_move_handle != null)
		{
			EventTrigger eventTrigger = this.btn_move_handle.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = this.btn_move_handle.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = EventTriggerType.BeginDrag;
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.ewl));
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.Drag;
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.ewm));
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = EventTriggerType.EndDrag;
			entry3.callback.AddListener(new UnityAction<BaseEventData>(this.ewn));
			eventTrigger.triggers.Add(entry3);
		}
		if (this.btn_scale != null)
		{
			EventTrigger eventTrigger2 = this.btn_scale.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger2 == null)
			{
				eventTrigger2 = this.btn_scale.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger2.triggers.Clear();
			EventTrigger.Entry entry4 = new EventTrigger.Entry();
			entry4.eventID = EventTriggerType.BeginDrag;
			entry4.callback.AddListener(new UnityAction<BaseEventData>(this.ewo));
			eventTrigger2.triggers.Add(entry4);
			EventTrigger.Entry entry5 = new EventTrigger.Entry();
			entry5.eventID = EventTriggerType.Drag;
			entry5.callback.AddListener(new UnityAction<BaseEventData>(this.ewp));
			eventTrigger2.triggers.Add(entry5);
			EventTrigger.Entry entry6 = new EventTrigger.Entry();
			entry6.eventID = EventTriggerType.EndDrag;
			entry6.callback.AddListener(new UnityAction<BaseEventData>(this.ewq));
			eventTrigger2.triggers.Add(entry6);
		}
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x00170DB8 File Offset: 0x0016EFB8
	public void gvq(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return;
		}
		if (this.gene_a_value != null)
		{
			this.gene_a_value.text = a.heroUnit.bqj(a.vym()).ToString();
		}
		if (this.gene_b_value != null)
		{
			this.gene_b_value.text = a.heroUnit.bqj(a.vyn()).ToString();
		}
		if (this.gene_c_value != null)
		{
			this.gene_c_value.text = a.heroUnit.bqj(a.vyo()).ToString();
		}
		if (this.gene_d_value != null)
		{
			this.gene_d_value.text = a.heroUnit.bqj(a.vyp()).ToString();
		}
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x00170E9B File Offset: 0x0016F09B
	[NotObfuscatedCause("Because the method might be a gui method.")]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public void ClosePanel()
	{
		if (this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			this.evo();
			this.pn_heroManager.SetActive(false);
		}
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x00170ECC File Offset: 0x0016F0CC
	private void lum(BarHeroManager a)
	{
		if (a == null || a.nxz == null || a.nxz.heroUnit == null)
		{
			return;
		}
		if (a.portrait == null)
		{
			return;
		}
		BtnPortrait component = a.portrait.GetComponent<BtnPortrait>();
		if (component == null || component.img == null)
		{
			return;
		}
		a.eep();
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x00170F37 File Offset: 0x0016F137
	[CompilerGenerated]
	private void jma(BaseEventData a)
	{
		this.evx((PointerEventData)a);
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x00170F45 File Offset: 0x0016F145
	private IEnumerator cbs(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null && Mathf.Abs(a.ohz - b) > 0.01f)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x00170F5C File Offset: 0x0016F15C
	private void gke(LoopScrollRect a)
	{
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.vyq(), BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
		if (field == null)
		{
			if (base.gameObject.activeInHierarchy && base.enabled && this.item != null)
			{
				a.ivd(0, 7790f);
			}
			return;
		}
		RectTransform rectTransform = field.GetValue(a) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component = child.GetComponent<BarHeroManager>();
				if (component != null && component.nxz != null)
				{
					if (this.lic.IndexOf(component.nxz) >= 0)
					{
						component.efc(component.nxz);
					}
					this.ewa(component);
				}
			}
		}
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x0017104B File Offset: 0x0016F24B
	public void kbo(bool a)
	{
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.gameObject.SetActive(a);
		}
	}

	// Token: 0x06002E9A RID: 11930 RVA: 0x0017106C File Offset: 0x0016F26C
	private void evh()
	{
		if (this.dropdown_sort != null && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			this.evi();
			Transform transform = this.dropdown_sort.transform.Find(a.vyr());
			if (transform != null)
			{
				TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
				if (component != null && this.dropdown_sort.options != null && this.dropdown_sort.value >= 0 && this.dropdown_sort.value < this.dropdown_sort.options.Count)
				{
					component.text = this.dropdown_sort.options[this.dropdown_sort.value].text;
				}
			}
		}
	}

	// Token: 0x06002E9B RID: 11931 RVA: 0x00171144 File Offset: 0x0016F344
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void TogglePanel()
	{
		if (this.pn_heroManager != null)
		{
			bool activeSelf = this.pn_heroManager.activeSelf;
			this.pn_heroManager.SetActive(!activeSelf);
			if (!activeSelf && this.pn_heroManager.activeSelf)
			{
				this.evz();
				this.evh();
				if (this.lio)
				{
					base.StartCoroutine(this.ewh());
					this.lio = false;
				}
			}
		}
	}

	// Token: 0x06002E9C RID: 11932 RVA: 0x001711B4 File Offset: 0x0016F3B4
	public void mea(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return;
		}
		if (this.gene_a_value != null)
		{
			this.gene_a_value.text = a.heroUnit.bqj(a.vys()).ToString();
		}
		if (this.gene_b_value != null)
		{
			this.gene_b_value.text = a.heroUnit.bqj(a.vyt()).ToString();
		}
		if (this.gene_c_value != null)
		{
			this.gene_c_value.text = a.heroUnit.bqj(a.vyu()).ToString();
		}
		if (this.gene_d_value != null)
		{
			this.gene_d_value.text = a.heroUnit.bqj(a.vyv()).ToString();
		}
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x00171298 File Offset: 0x0016F498
	private void ehk()
	{
		if (this.main_bg == null)
		{
			Debug.LogError(a.vyw());
			return;
		}
		this.lif = this.main_bg.GetComponent<RectTransform>();
		if (this.lif == null)
		{
			Debug.LogError(a.vyx());
			return;
		}
		this.lih = base.GetComponentInParent<Canvas>();
		if (this.lih == null)
		{
			Debug.LogError(a.vyy());
			return;
		}
		this.lii = this.lih.GetComponent<RectTransform>();
		if (this.lii == null)
		{
			Debug.LogError(a.vyz());
			return;
		}
		if (this.pn_heroManager != null)
		{
			this.lig = this.pn_heroManager.GetComponent<RectTransform>();
			if (this.lig == null)
			{
				Debug.LogError(a.vza());
			}
		}
		if (this.btn_move_handle != null)
		{
			EventTrigger eventTrigger = this.btn_move_handle.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = this.btn_move_handle.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = (EventTriggerType)32;
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.ewl));
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.Drag;
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.ewm));
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = EventTriggerType.Scroll;
			entry3.callback.AddListener(new UnityAction<BaseEventData>(this.ewn));
			eventTrigger.triggers.Add(entry3);
		}
		if (this.btn_scale != null)
		{
			EventTrigger eventTrigger2 = this.btn_scale.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger2 == null)
			{
				eventTrigger2 = this.btn_scale.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger2.triggers.Clear();
			EventTrigger.Entry entry4 = new EventTrigger.Entry();
			entry4.eventID = (EventTriggerType)33;
			entry4.callback.AddListener(new UnityAction<BaseEventData>(this.ewo));
			eventTrigger2.triggers.Add(entry4);
			EventTrigger.Entry entry5 = new EventTrigger.Entry();
			entry5.eventID = EventTriggerType.Drag;
			entry5.callback.AddListener(new UnityAction<BaseEventData>(this.ewp));
			eventTrigger2.triggers.Add(entry5);
			EventTrigger.Entry entry6 = new EventTrigger.Entry();
			entry6.eventID = (EventTriggerType)62;
			entry6.callback.AddListener(new UnityAction<BaseEventData>(this.ewq));
			eventTrigger2.triggers.Add(entry6);
		}
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x00171532 File Offset: 0x0016F732
	private void evu(PointerEventData a)
	{
		this.lik = false;
		this.evt();
	}

	// Token: 0x06002E9F RID: 11935 RVA: 0x00171544 File Offset: 0x0016F744
	public void ewi(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return;
		}
		if (this.gene_a_value != null)
		{
			this.gene_a_value.text = a.heroUnit.bqj(a.qr()).ToString();
		}
		if (this.gene_b_value != null)
		{
			this.gene_b_value.text = a.heroUnit.bqj(a.qs()).ToString();
		}
		if (this.gene_c_value != null)
		{
			this.gene_c_value.text = a.heroUnit.bqj(a.qt()).ToString();
		}
		if (this.gene_d_value != null)
		{
			this.gene_d_value.text = a.heroUnit.bqj(a.qu()).ToString();
		}
	}

	// Token: 0x06002EA0 RID: 11936 RVA: 0x00171628 File Offset: 0x0016F828
	public void evt()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		this.lif.GetWorldCorners(array);
		float x = array[0].x;
		float x2 = array[2].x;
		float y = array[0].y;
		float y2 = array[2].y;
		Vector3[] array2 = new Vector3[4];
		this.lii.GetWorldCorners(array2);
		float x3 = array2[0].x;
		float x4 = array2[2].x;
		float y3 = array2[0].y;
		float y4 = array2[2].y;
		float num = 0f;
		float num2 = 0f;
		if (x < x3)
		{
			num = x3 - x;
		}
		else if (x2 > x4)
		{
			num = x4 - x2;
		}
		bool flag = y2 > y4;
		bool flag2 = y < y3;
		if (flag)
		{
			num2 = y4 - y2;
		}
		else if (flag2)
		{
			num2 = y3 - y;
		}
		if (Mathf.Abs(num) > 0.01f || Mathf.Abs(num2) > 0.01f)
		{
			Vector2 vector = this.lii.InverseTransformVector(new Vector3(num, num2, 0f));
			Vector2 anchoredPosition = this.lif.anchoredPosition;
			anchoredPosition.x += vector.x;
			anchoredPosition.y += vector.y;
			this.lif.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EA1 RID: 11937 RVA: 0x001717B0 File Offset: 0x0016F9B0
	private void evr(PointerEventData a)
	{
		if (!this.lik || this.lif == null || this.lii == null)
		{
			return;
		}
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			Vector2 vector2 = vector - this.lij;
			this.lif.anchoredPosition = vector2;
			this.evt();
		}
	}

	// Token: 0x06002EA2 RID: 11938 RVA: 0x0017181C File Offset: 0x0016FA1C
	public GameObject khd(int a)
	{
		if (this.item == null)
		{
			Debug.LogError(a.vzb());
			return null;
		}
		if (this.lib.Count != 0)
		{
			Transform transform = this.lib.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.item);
		if (gameObject == null)
		{
			Debug.LogError(a.vzc());
			return null;
		}
		return gameObject;
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x00171890 File Offset: 0x0016FA90
	private void evw(PointerEventData a)
	{
		if (!this.lin || this.lig == null || this.lii == null)
		{
			return;
		}
		Vector2 vector;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			return;
		}
		float num = this.lim - vector.y;
		float num2 = this.lil + num;
		float num3 = -50f;
		if (num2 < num3)
		{
			num2 = num3;
		}
		Vector3[] array = new Vector3[4];
		this.lig.GetWorldCorners(array);
		float num4 = (array[1].y + array[2].y) / 2f;
		Vector2 sizeDelta = this.lig.sizeDelta;
		sizeDelta.y = num2;
		this.lig.sizeDelta = sizeDelta;
		Vector3[] array2 = new Vector3[4];
		this.lig.GetWorldCorners(array2);
		float num5 = (array2[1].y + array2[2].y) / 2f;
		float num6 = num4 - num5;
		if (Mathf.Abs(num6) > 0.01f)
		{
			Vector2 anchoredPosition = this.lig.anchoredPosition;
			Vector2 vector2 = this.lii.InverseTransformVector(new Vector3(0f, num6, 0f));
			anchoredPosition.y += vector2.y;
			this.lig.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EA4 RID: 11940 RVA: 0x001719F4 File Offset: 0x0016FBF4
	public void evy()
	{
		for (int i = TownMng.kli.tombs.Count - 1; i >= 0; i--)
		{
			TownMng.kli.tombs[i].GetComponent<Tomb>().btj(3);
		}
	}

	// Token: 0x06002EA5 RID: 11941 RVA: 0x00170F45 File Offset: 0x0016F145
	private IEnumerator jzf(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null && Mathf.Abs(a.ohz - b) > 0.01f)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002EA6 RID: 11942 RVA: 0x00171A38 File Offset: 0x0016FC38
	private void ibt()
	{
		if (this.main_bg == null)
		{
			Debug.LogError(a.vzd());
			return;
		}
		this.lif = this.main_bg.GetComponent<RectTransform>();
		if (this.lif == null)
		{
			Debug.LogError(a.vze());
			return;
		}
		this.lih = base.GetComponentInParent<Canvas>();
		if (this.lih == null)
		{
			Debug.LogError(a.vzf());
			return;
		}
		this.lii = this.lih.GetComponent<RectTransform>();
		if (this.lii == null)
		{
			Debug.LogError(a.vzg());
			return;
		}
		if (this.pn_heroManager != null)
		{
			this.lig = this.pn_heroManager.GetComponent<RectTransform>();
			if (this.lig == null)
			{
				Debug.LogError(a.vzh());
			}
		}
		if (this.btn_move_handle != null)
		{
			EventTrigger eventTrigger = this.btn_move_handle.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = this.btn_move_handle.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = (EventTriggerType)87;
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.ewl));
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.Drag;
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.ewm));
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = (EventTriggerType)(-39);
			entry3.callback.AddListener(new UnityAction<BaseEventData>(this.ewn));
			eventTrigger.triggers.Add(entry3);
		}
		if (this.btn_scale != null)
		{
			EventTrigger eventTrigger2 = this.btn_scale.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger2 == null)
			{
				eventTrigger2 = this.btn_scale.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger2.triggers.Clear();
			EventTrigger.Entry entry4 = new EventTrigger.Entry();
			entry4.eventID = (EventTriggerType)(-91);
			entry4.callback.AddListener(new UnityAction<BaseEventData>(this.ewo));
			eventTrigger2.triggers.Add(entry4);
			EventTrigger.Entry entry5 = new EventTrigger.Entry();
			entry5.eventID = EventTriggerType.Drag;
			entry5.callback.AddListener(new UnityAction<BaseEventData>(this.ewp));
			eventTrigger2.triggers.Add(entry5);
			EventTrigger.Entry entry6 = new EventTrigger.Entry();
			entry6.eventID = (EventTriggerType)(-8);
			entry6.callback.AddListener(new UnityAction<BaseEventData>(this.ewq));
			eventTrigger2.triggers.Add(entry6);
		}
	}

	// Token: 0x06002EA7 RID: 11943 RVA: 0x00171CD4 File Offset: 0x0016FED4
	private void nqf(BarHeroManager a)
	{
		if (a == null || a.nxz == null || a.nxz.heroUnit == null)
		{
			return;
		}
		if (a.portrait == null)
		{
			return;
		}
		BtnPortrait component = a.portrait.GetComponent<BtnPortrait>();
		if (component == null || component.img == null)
		{
			return;
		}
		a.eep();
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x00171D3F File Offset: 0x0016FF3F
	private IEnumerator ewb(LoopScrollRect a)
	{
		yield return null;
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			yield break;
		}
		RectTransform rectTransform = field.GetValue(a) as RectTransform;
		if (rectTransform == null)
		{
			yield break;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component = child.GetComponent<BarHeroManager>();
				if (component != null)
				{
					this.ewa(component);
				}
			}
		}
		yield break;
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x00171D55 File Offset: 0x0016FF55
	private void lbv(PointerEventData a)
	{
		this.lin = false;
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x0017104B File Offset: 0x0016F24B
	public void lsc(bool a)
	{
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.gameObject.SetActive(a);
		}
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x00171D60 File Offset: 0x0016FF60
	private void fwk()
	{
		if (this.dropdown_sort != null && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			this.evi();
			Transform transform = this.dropdown_sort.transform.Find(a.vzi());
			if (transform != null)
			{
				TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
				if (component != null && this.dropdown_sort.options != null && this.dropdown_sort.value >= 0 && this.dropdown_sort.value < this.dropdown_sort.options.Count)
				{
					component.text = this.dropdown_sort.options[this.dropdown_sort.value].text;
				}
			}
		}
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x00171E38 File Offset: 0x00170038
	private void mau()
	{
		if (this.lid == 8 && this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			float time = Time.time;
			if (time - this.liq >= 6967f)
			{
				this.evz();
				this.liq = time;
			}
		}
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x00171E8B File Offset: 0x0017008B
	[CompilerGenerated]
	private void jsw(BaseEventData a)
	{
		this.evu((PointerEventData)a);
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x00171E99 File Offset: 0x00170099
	public void evd(Transform a)
	{
		a.SendMessage(a.vzj(), SendMessageOptions.DontRequireReceiver);
		a.gameObject.SetActive(false);
		a.SetParent(base.transform, false);
		this.lib.Push(a);
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x001708C6 File Offset: 0x0016EAC6
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		HeroDPSTracker.OnDPSUpdated -= this.evg;
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00171532 File Offset: 0x0016F732
	private void kik(PointerEventData a)
	{
		this.lik = false;
		this.evt();
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x00171ECC File Offset: 0x001700CC
	private IEnumerator dhr()
	{
		yield return null;
		yield return null;
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component != null)
		{
			component.ohz = 0f;
		}
		yield break;
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x00171F0B File Offset: 0x0017010B
	[CompilerGenerated]
	private void ewl(BaseEventData a)
	{
		this.evq((PointerEventData)a);
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x00171F1C File Offset: 0x0017011C
	public GameObject gyt(int a)
	{
		if (this.item == null)
		{
			Debug.LogError(a.vzk());
			return null;
		}
		if (this.lib.Count != 0)
		{
			Transform transform = this.lib.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.item);
		if (gameObject == null)
		{
			Debug.LogError(a.vzl());
			return null;
		}
		return gameObject;
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x00171F8F File Offset: 0x0017018F
	private IEnumerator ewf(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x00171FA8 File Offset: 0x001701A8
	private void evg()
	{
		if (this.lid == 8 && this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			float time = Time.time;
			if (time - this.liq >= 1f)
			{
				this.evz();
				this.liq = time;
			}
		}
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x0017104B File Offset: 0x0016F24B
	public void ewj(bool a)
	{
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.gameObject.SetActive(a);
		}
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x0017104B File Offset: 0x0016F24B
	public void dnl(bool a)
	{
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.gameObject.SetActive(a);
		}
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x00171FFC File Offset: 0x001701FC
	private void btu(LoopScrollRect a)
	{
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.vzm(), ~BindingFlags.DeclaredOnly);
		if (field == null)
		{
			if (base.gameObject.activeInHierarchy && base.enabled && this.item != null)
			{
				a.ivd(0, 2051f);
			}
			return;
		}
		RectTransform rectTransform = field.GetValue(a) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component = child.GetComponent<BarHeroManager>();
				if (component != null && component.nxz != null)
				{
					if (this.lic.IndexOf(component.nxz) >= 0)
					{
						component.efc(component.nxz);
					}
					this.ewa(component);
				}
			}
		}
	}

	// Token: 0x06002EBA RID: 11962 RVA: 0x001720EC File Offset: 0x001702EC
	public void evz()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		List<HeroManager> list = new List<HeroManager>(this.lic);
		List<HeroManager> list2 = new List<HeroManager>();
		if (TownMng.kli != null && TownMng.kli.heros != null)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				if (gameObject != null)
				{
					HeroManager component2 = gameObject.GetComponent<HeroManager>();
					if (component2 != null)
					{
						list2.Add(component2);
					}
				}
			}
		}
		this.ewd(list2);
		bool flag = this.ewc(list, list2);
		this.lic = list2;
		if (component.prefabSource != null && component.dataSource != null && this.item != null)
		{
			int totalCount = component.totalCount;
			component.totalCount = this.lic.Count;
			if (flag && totalCount == this.lic.Count)
			{
				if (base.gameObject.activeInHierarchy && base.enabled)
				{
					this.ewe(component);
					return;
				}
			}
			else if (base.gameObject.activeInHierarchy && base.enabled)
			{
				if (totalCount == this.lic.Count)
				{
					component.ivb();
					base.StartCoroutine(this.ewb(component));
					return;
				}
				float num = 0f;
				int num2 = component.iuw(out num);
				if (num2 >= this.lic.Count)
				{
					num2 = Mathf.Max(0, this.lic.Count - 1);
					num = 0f;
				}
				float num3 = component.ohz;
				component.ivd(num2, num);
				base.StartCoroutine(this.ewg(component, num3));
				base.StartCoroutine(this.ewb(component));
			}
		}
	}

	// Token: 0x06002EBB RID: 11963 RVA: 0x001722D8 File Offset: 0x001704D8
	private void ewe(LoopScrollRect a)
	{
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			if (base.gameObject.activeInHierarchy && base.enabled && this.item != null)
			{
				a.ivd(0, 0f);
			}
			return;
		}
		RectTransform rectTransform = field.GetValue(a) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component = child.GetComponent<BarHeroManager>();
				if (component != null && component.nxz != null)
				{
					if (this.lic.IndexOf(component.nxz) >= 0)
					{
						component.efc(component.nxz);
					}
					this.ewa(component);
				}
			}
		}
	}

	// Token: 0x06002EBC RID: 11964 RVA: 0x001723C8 File Offset: 0x001705C8
	public GameObject nds(int a)
	{
		if (this.item == null)
		{
			Debug.LogError(a.vzn());
			return null;
		}
		if (this.lib.Count != 0)
		{
			Transform transform = this.lib.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.item);
		if (gameObject == null)
		{
			Debug.LogError(a.vzo());
			return null;
		}
		return gameObject;
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x0017104B File Offset: 0x0016F24B
	public void kzf(bool a)
	{
		if (this.gene_bless_count_bg != null)
		{
			this.gene_bless_count_bg.gameObject.SetActive(a);
		}
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0017243C File Offset: 0x0017063C
	private bool ewc(List<HeroManager> a, List<HeroManager> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002EBF RID: 11967 RVA: 0x00172482 File Offset: 0x00170682
	[CompilerGenerated]
	private void ewm(BaseEventData a)
	{
		this.evr((PointerEventData)a);
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x00172490 File Offset: 0x00170690
	private void ohs(PointerEventData a)
	{
		if (!this.lin || this.lig == null || this.lii == null)
		{
			return;
		}
		Vector2 vector;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			return;
		}
		float num = this.lim - vector.y;
		float num2 = this.lil + num;
		float num3 = 1906f;
		if (num2 < num3)
		{
			num2 = num3;
		}
		Vector3[] array = new Vector3[4];
		this.lig.GetWorldCorners(array);
		float num4 = (array[1].y + array[2].y) / 6734f;
		Vector2 sizeDelta = this.lig.sizeDelta;
		sizeDelta.y = num2;
		this.lig.sizeDelta = sizeDelta;
		Vector3[] array2 = new Vector3[4];
		this.lig.GetWorldCorners(array2);
		float num5 = (array2[1].y + array2[2].y) / -4610f;
		float num6 = num4 - num5;
		if (Mathf.Abs(num6) > -5636f)
		{
			Vector2 anchoredPosition = this.lig.anchoredPosition;
			Vector2 vector2 = this.lii.InverseTransformVector(new Vector3(9123f, num6, -6139f));
			anchoredPosition.y += vector2.y;
			this.lig.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x001725F4 File Offset: 0x001707F4
	private void evo()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.jly(), BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null)
		{
			return;
		}
		RectTransform rectTransform = field.GetValue(component) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component2 = child.GetComponent<BarHeroManager>();
				if (component2 != null && component2.portrait != null)
				{
					BtnPortrait component3 = component2.portrait.GetComponent<BtnPortrait>();
					if (component3 != null)
					{
						component3.ego();
					}
				}
			}
		}
	}

	// Token: 0x06002EC2 RID: 11970 RVA: 0x001726BD File Offset: 0x001708BD
	private void odd()
	{
		this.lie = !this.lie;
		this.evj();
		this.evz();
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x001726DC File Offset: 0x001708DC
	public void dzm()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		this.lif.GetWorldCorners(array);
		float x = array[0].x;
		float x2 = array[2].x;
		float y = array[0].y;
		float y2 = array[2].y;
		Vector3[] array2 = new Vector3[4];
		this.lii.GetWorldCorners(array2);
		float x3 = array2[0].x;
		float x4 = array2[2].x;
		float y3 = array2[0].y;
		float y4 = array2[2].y;
		float num = -2800f;
		float num2 = 2547f;
		if (x < x3)
		{
			num = x3 - x;
		}
		else if (x2 > x4)
		{
			num = x4 - x2;
		}
		bool flag = y2 > y4;
		bool flag2 = y < y3;
		if (flag)
		{
			num2 = y4 - y2;
		}
		else if (flag2)
		{
			num2 = y3 - y;
		}
		if (Mathf.Abs(num) > 8861f || Mathf.Abs(num2) > 5749f)
		{
			Vector2 vector = this.lii.InverseTransformVector(new Vector3(num, num2, 7255f));
			Vector2 anchoredPosition = this.lif.anchoredPosition;
			anchoredPosition.x += vector.x;
			anchoredPosition.y += vector.y;
			this.lif.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x00172482 File Offset: 0x00170682
	[CompilerGenerated]
	private void lph(BaseEventData a)
	{
		this.evr((PointerEventData)a);
	}

	// Token: 0x06002EC5 RID: 11973 RVA: 0x00172861 File Offset: 0x00170A61
	private void evm()
	{
		this.pn_heroManager.SetActive(false);
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x00172870 File Offset: 0x00170A70
	private void mvj()
	{
		if (this.lid == 8 && this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			float time = Time.time;
			if (time - this.liq >= -3737f)
			{
				this.evz();
				this.liq = time;
			}
		}
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x001728C4 File Offset: 0x00170AC4
	public GameObject evc(int a)
	{
		if (this.item == null)
		{
			Debug.LogError(a.vzp());
			return null;
		}
		if (this.lib.Count != 0)
		{
			Transform transform = this.lib.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.item);
		if (gameObject == null)
		{
			Debug.LogError(a.vzq());
			return null;
		}
		return gameObject;
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x00172938 File Offset: 0x00170B38
	public void iip()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		this.lif.GetWorldCorners(array);
		float x = array[0].x;
		float x2 = array[2].x;
		float y = array[0].y;
		float y2 = array[2].y;
		Vector3[] array2 = new Vector3[4];
		this.lii.GetWorldCorners(array2);
		float x3 = array2[0].x;
		float x4 = array2[2].x;
		float y3 = array2[0].y;
		float y4 = array2[2].y;
		float num = 1433f;
		float num2 = -3310f;
		if (x < x3)
		{
			num = x3 - x;
		}
		else if (x2 > x4)
		{
			num = x4 - x2;
		}
		bool flag = y2 > y4;
		bool flag2 = y < y3;
		if (flag)
		{
			num2 = y4 - y2;
		}
		else if (flag2)
		{
			num2 = y3 - y;
		}
		if (Mathf.Abs(num) > 3470f || Mathf.Abs(num2) > -8237f)
		{
			Vector2 vector = this.lii.InverseTransformVector(new Vector3(num, num2, -8239f));
			Vector2 anchoredPosition = this.lif.anchoredPosition;
			anchoredPosition.x += vector.x;
			anchoredPosition.y += vector.y;
			this.lif.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x00172482 File Offset: 0x00170682
	[CompilerGenerated]
	private void mnl(BaseEventData a)
	{
		this.evr((PointerEventData)a);
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x00172AC0 File Offset: 0x00170CC0
	private void jft(BarHeroManager a)
	{
		if (a == null || a.nxz == null || a.nxz.heroUnit == null)
		{
			return;
		}
		if (a.portrait == null)
		{
			return;
		}
		BtnPortrait component = a.portrait.GetComponent<BtnPortrait>();
		if (component == null || component.img == null)
		{
			return;
		}
		a.eep();
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x00172B2C File Offset: 0x00170D2C
	private void evv(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_scale.gameObject && a.pointerPress != this.btn_scale.gameObject)
		{
			return;
		}
		if (this.lig == null || this.lii == null)
		{
			return;
		}
		this.lin = true;
		this.lil = this.lig.sizeDelta.y;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lim = vector.y;
			return;
		}
		this.lim = 0f;
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x00172BD8 File Offset: 0x00170DD8
	private void ewa(BarHeroManager a)
	{
		if (a == null || a.nxz == null || a.nxz.heroUnit == null)
		{
			return;
		}
		if (a.portrait == null)
		{
			return;
		}
		BtnPortrait component = a.portrait.GetComponent<BtnPortrait>();
		if (component == null || component.img == null)
		{
			return;
		}
		a.eep();
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x00170F37 File Offset: 0x0016F137
	[CompilerGenerated]
	private void ify(BaseEventData a)
	{
		this.evx((PointerEventData)a);
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x00171ECC File Offset: 0x001700CC
	private IEnumerator ewh()
	{
		yield return null;
		yield return null;
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component != null)
		{
			component.ohz = 0f;
		}
		yield break;
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x00170E9B File Offset: 0x0016F09B
	public void gnu()
	{
		if (this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			this.evo();
			this.pn_heroManager.SetActive(false);
		}
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x00170E9B File Offset: 0x0016F09B
	public void f()
	{
		if (this.pn_heroManager != null && this.pn_heroManager.activeSelf)
		{
			this.evo();
			this.pn_heroManager.SetActive(false);
		}
	}

	// Token: 0x06002ED1 RID: 11985 RVA: 0x00171D55 File Offset: 0x0016FF55
	private void evx(PointerEventData a)
	{
		this.lin = false;
	}

	// Token: 0x06002ED2 RID: 11986 RVA: 0x001708C6 File Offset: 0x0016EAC6
	private void nrf()
	{
		HeroDPSTracker.OnDPSUpdated -= this.evg;
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x00170F45 File Offset: 0x0016F145
	private IEnumerator muj(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null && Mathf.Abs(a.ohz - b) > 0.01f)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x00172C44 File Offset: 0x00170E44
	private void jxe()
	{
		if (this.main_bg == null)
		{
			Debug.LogError(a.vzr());
			return;
		}
		this.lif = this.main_bg.GetComponent<RectTransform>();
		if (this.lif == null)
		{
			Debug.LogError(a.vzs());
			return;
		}
		this.lih = base.GetComponentInParent<Canvas>();
		if (this.lih == null)
		{
			Debug.LogError(a.vzt());
			return;
		}
		this.lii = this.lih.GetComponent<RectTransform>();
		if (this.lii == null)
		{
			Debug.LogError(a.vzu());
			return;
		}
		if (this.pn_heroManager != null)
		{
			this.lig = this.pn_heroManager.GetComponent<RectTransform>();
			if (this.lig == null)
			{
				Debug.LogError(a.vzv());
			}
		}
		if (this.btn_move_handle != null)
		{
			EventTrigger eventTrigger = this.btn_move_handle.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = this.btn_move_handle.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = (EventTriggerType)33;
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.ewl));
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.Drag;
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.ewm));
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = (EventTriggerType)37;
			entry3.callback.AddListener(new UnityAction<BaseEventData>(this.ewn));
			eventTrigger.triggers.Add(entry3);
		}
		if (this.btn_scale != null)
		{
			EventTrigger eventTrigger2 = this.btn_scale.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger2 == null)
			{
				eventTrigger2 = this.btn_scale.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger2.triggers.Clear();
			EventTrigger.Entry entry4 = new EventTrigger.Entry();
			entry4.eventID = (EventTriggerType)(-79);
			entry4.callback.AddListener(new UnityAction<BaseEventData>(this.ewo));
			eventTrigger2.triggers.Add(entry4);
			EventTrigger.Entry entry5 = new EventTrigger.Entry();
			entry5.eventID = EventTriggerType.Drag;
			entry5.callback.AddListener(new UnityAction<BaseEventData>(this.ewp));
			eventTrigger2.triggers.Add(entry5);
			EventTrigger.Entry entry6 = new EventTrigger.Entry();
			entry6.eventID = (EventTriggerType)(-96);
			entry6.callback.AddListener(new UnityAction<BaseEventData>(this.ewq));
			eventTrigger2.triggers.Add(entry6);
		}
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x00172EE0 File Offset: 0x001710E0
	public void hpa()
	{
		if (this.pn_heroManager != null)
		{
			bool activeSelf = this.pn_heroManager.activeSelf;
			this.pn_heroManager.SetActive(!activeSelf);
			if (!activeSelf && this.pn_heroManager.activeSelf)
			{
				this.evz();
				this.evh();
				if (this.lio)
				{
					base.StartCoroutine(this.ewh());
					this.lio = false;
				}
			}
		}
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x001726BD File Offset: 0x001708BD
	private void bks()
	{
		this.lie = !this.lie;
		this.evj();
		this.evz();
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x00172F50 File Offset: 0x00171150
	private void keh(List<HeroManager> a)
	{
		PnHeroManager.ib ib = new PnHeroManager.ib();
		if (a == null || a.Count == 0)
		{
			return;
		}
		ib.lhl = (this.lie ? 1 : (-1));
		switch (this.lid)
		{
		case 0:
			a.Sort(new Comparison<HeroManager>(ib.euc));
			return;
		case 1:
			a.Sort(new Comparison<HeroManager>(ib.eud));
			return;
		case 2:
			a.Sort(new Comparison<HeroManager>(ib.eue));
			return;
		case 3:
			a.Sort(new Comparison<HeroManager>(ib.euf));
			return;
		case 4:
			a.Sort(new Comparison<HeroManager>(ib.eug));
			return;
		case 5:
			a.Sort(new Comparison<HeroManager>(ib.euh));
			return;
		case 6:
			a.Sort(new Comparison<HeroManager>(ib.eui));
			return;
		case 7:
			a.Sort(new Comparison<HeroManager>(ib.euj));
			return;
		case 8:
			a.Sort(new Comparison<HeroManager>(ib.euk));
			return;
		default:
			return;
		}
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x00173060 File Offset: 0x00171260
	private void nk(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_move_handle.gameObject && a.pointerPress != this.btn_move_handle.gameObject)
		{
			return;
		}
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		this.lik = true;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lij = vector - this.lif.anchoredPosition;
		}
	}

	// Token: 0x06002ED9 RID: 11993 RVA: 0x00171F8F File Offset: 0x0017018F
	private IEnumerator gmm(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002EDA RID: 11994 RVA: 0x001730F4 File Offset: 0x001712F4
	public void grg()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		float height = this.lii.rect.height;
		if (this.lif.rect.height > height)
		{
			ref Vector2 anchorMin = this.lif.anchorMin;
			Vector2 anchorMax = this.lif.anchorMax;
			if (Mathf.Approximately(anchorMin.y, anchorMax.y))
			{
				Vector2 sizeDelta = this.lif.sizeDelta;
				sizeDelta.y = height;
				this.lif.sizeDelta = sizeDelta;
				return;
			}
			RectTransform rectTransform = this.lif.parent as RectTransform;
			if (rectTransform != null)
			{
				float height2 = rectTransform.rect.height;
				Vector2 sizeDelta2 = this.lif.sizeDelta;
				sizeDelta2.y = height - height2;
				this.lif.sizeDelta = sizeDelta2;
				return;
			}
			Vector2 sizeDelta3 = this.lif.sizeDelta;
			sizeDelta3.y = height;
			this.lif.sizeDelta = sizeDelta3;
		}
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x0017320C File Offset: 0x0017140C
	public void onm()
	{
		if (this.pn_heroManager != null && !this.pn_heroManager.activeSelf)
		{
			this.pn_heroManager.SetActive(true);
			this.evz();
			this.evh();
			if (this.lio)
			{
				base.StartCoroutine(this.ewh());
				this.lio = false;
			}
		}
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x00173268 File Offset: 0x00171468
	private void lkl()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.vzw(), BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		if (field == null)
		{
			return;
		}
		RectTransform rectTransform = field.GetValue(component) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component2 = child.GetComponent<BarHeroManager>();
				if (component2 != null && component2.portrait != null)
				{
					BtnPortrait component3 = component2.portrait.GetComponent<BtnPortrait>();
					if (component3 != null)
					{
						component3.ego();
					}
				}
			}
		}
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x00173334 File Offset: 0x00171534
	private void lm(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_scale.gameObject && a.pointerPress != this.btn_scale.gameObject)
		{
			return;
		}
		if (this.lig == null || this.lii == null)
		{
			return;
		}
		this.lin = true;
		this.lil = this.lig.sizeDelta.y;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lim = vector.y;
			return;
		}
		this.lim = -8798f;
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x001733E0 File Offset: 0x001715E0
	public void kw()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		this.lif.GetWorldCorners(array);
		float x = array[0].x;
		float x2 = array[2].x;
		float y = array[0].y;
		float y2 = array[2].y;
		Vector3[] array2 = new Vector3[4];
		this.lii.GetWorldCorners(array2);
		float x3 = array2[0].x;
		float x4 = array2[2].x;
		float y3 = array2[0].y;
		float y4 = array2[2].y;
		float num = -2537f;
		float num2 = 8780f;
		if (x < x3)
		{
			num = x3 - x;
		}
		else if (x2 > x4)
		{
			num = x4 - x2;
		}
		bool flag = y2 > y4;
		bool flag2 = y < y3;
		if (flag)
		{
			num2 = y4 - y2;
		}
		else if (flag2)
		{
			num2 = y3 - y;
		}
		if (Mathf.Abs(num) > -5553f || Mathf.Abs(num2) > 9224f)
		{
			Vector2 vector = this.lii.InverseTransformVector(new Vector3(num, num2, 4377f));
			Vector2 anchoredPosition = this.lif.anchoredPosition;
			anchoredPosition.x += vector.x;
			anchoredPosition.y += vector.y;
			this.lif.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EDF RID: 11999 RVA: 0x00170F37 File Offset: 0x0016F137
	[CompilerGenerated]
	private void hgs(BaseEventData a)
	{
		this.evx((PointerEventData)a);
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x00173568 File Offset: 0x00171768
	public void gpy()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		Vector3[] array = new Vector3[4];
		this.lif.GetWorldCorners(array);
		float x = array[0].x;
		float x2 = array[2].x;
		float y = array[0].y;
		float y2 = array[2].y;
		Vector3[] array2 = new Vector3[4];
		this.lii.GetWorldCorners(array2);
		float x3 = array2[0].x;
		float x4 = array2[2].x;
		float y3 = array2[0].y;
		float y4 = array2[2].y;
		float num = 9381f;
		float num2 = -2285f;
		if (x < x3)
		{
			num = x3 - x;
		}
		else if (x2 > x4)
		{
			num = x4 - x2;
		}
		bool flag = y2 > y4;
		bool flag2 = y < y3;
		if (flag)
		{
			num2 = y4 - y2;
		}
		else if (flag2)
		{
			num2 = y3 - y;
		}
		if (Mathf.Abs(num) > -2393f || Mathf.Abs(num2) > 8673f)
		{
			Vector2 vector = this.lii.InverseTransformVector(new Vector3(num, num2, -3573f));
			Vector2 anchoredPosition = this.lif.anchoredPosition;
			anchoredPosition.x += vector.x;
			anchoredPosition.y += vector.y;
			this.lif.anchoredPosition = anchoredPosition;
		}
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x001736F0 File Offset: 0x001718F0
	private void cwl()
	{
		if (this.dropdown_sort == null || MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			return;
		}
		if (this.dropdown_sort.options == null || this.dropdown_sort.options.Count == 0)
		{
			return;
		}
		if (this.lip.Count == 0)
		{
			this.lip.Clear();
			foreach (TMP_Dropdown.OptionData optionData in this.dropdown_sort.options)
			{
				this.lip.Add(optionData.text);
			}
		}
		int num = 0;
		while (num < this.dropdown_sort.options.Count && num < this.lip.Count)
		{
			if (!string.IsNullOrEmpty(this.lip[num]))
			{
				this.dropdown_sort.options[num].text = MainController.kfg.i18N_Controller.dhi(this.lip[num], null);
			}
			num++;
		}
		this.dropdown_sort.RefreshShownValue();
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x00173834 File Offset: 0x00171A34
	public void w()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		List<HeroManager> list = new List<HeroManager>(this.lic);
		List<HeroManager> list2 = new List<HeroManager>();
		if (TownMng.kli != null && TownMng.kli.heros != null)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				if (gameObject != null)
				{
					HeroManager component2 = gameObject.GetComponent<HeroManager>();
					if (component2 != null)
					{
						list2.Add(component2);
					}
				}
			}
		}
		this.ewd(list2);
		bool flag = this.ewc(list, list2);
		this.lic = list2;
		if (component.prefabSource != null && component.dataSource != null && this.item != null)
		{
			int totalCount = component.totalCount;
			component.totalCount = this.lic.Count;
			if (flag && totalCount == this.lic.Count)
			{
				if (base.gameObject.activeInHierarchy && base.enabled)
				{
					this.ewe(component);
					return;
				}
			}
			else if (base.gameObject.activeInHierarchy && base.enabled)
			{
				if (totalCount == this.lic.Count)
				{
					component.ivb();
					base.StartCoroutine(this.ewb(component));
					return;
				}
				float num = -5507f;
				int num2 = component.iuw(out num);
				if (num2 >= this.lic.Count)
				{
					num2 = Mathf.Max(0, this.lic.Count - 1);
					num = -9842f;
				}
				float num3 = component.ohz;
				component.ivd(num2, num);
				base.StartCoroutine(this.ewg(component, num3));
				base.StartCoroutine(this.ewb(component));
			}
		}
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x00170F37 File Offset: 0x0016F137
	[CompilerGenerated]
	private void dof(BaseEventData a)
	{
		this.evx((PointerEventData)a);
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x00173A20 File Offset: 0x00171C20
	private void ddi(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_move_handle.gameObject && a.pointerPress != this.btn_move_handle.gameObject)
		{
			return;
		}
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		this.lik = true;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lij = vector - this.lif.anchoredPosition;
		}
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x00171E8B File Offset: 0x0017008B
	[CompilerGenerated]
	private void ewn(BaseEventData a)
	{
		this.evu((PointerEventData)a);
	}

	// Token: 0x06002EE6 RID: 12006 RVA: 0x00173AB4 File Offset: 0x00171CB4
	public void dnp()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		List<HeroManager> list = new List<HeroManager>(this.lic);
		List<HeroManager> list2 = new List<HeroManager>();
		if (TownMng.kli != null && TownMng.kli.heros != null)
		{
			foreach (GameObject gameObject in TownMng.kli.heros)
			{
				if (gameObject != null)
				{
					HeroManager component2 = gameObject.GetComponent<HeroManager>();
					if (component2 != null)
					{
						list2.Add(component2);
					}
				}
			}
		}
		this.ewd(list2);
		bool flag = this.ewc(list, list2);
		this.lic = list2;
		if (component.prefabSource != null && component.dataSource != null && this.item != null)
		{
			int totalCount = component.totalCount;
			component.totalCount = this.lic.Count;
			if (flag && totalCount == this.lic.Count)
			{
				if (base.gameObject.activeInHierarchy && base.enabled)
				{
					this.ewe(component);
					return;
				}
			}
			else if (base.gameObject.activeInHierarchy && base.enabled)
			{
				if (totalCount == this.lic.Count)
				{
					component.ivb();
					base.StartCoroutine(this.ewb(component));
					return;
				}
				float num = -6473f;
				int num2 = component.iuw(out num);
				if (num2 >= this.lic.Count)
				{
					num2 = Mathf.Max(0, this.lic.Count - 1);
					num = -8455f;
				}
				float num3 = component.ohz;
				component.ivd(num2, num);
				base.StartCoroutine(this.ewg(component, num3));
				base.StartCoroutine(this.ewb(component));
			}
		}
	}

	// Token: 0x06002EE7 RID: 12007 RVA: 0x00173CA0 File Offset: 0x00171EA0
	public void evs()
	{
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		float height = this.lii.rect.height;
		if (this.lif.rect.height > height)
		{
			ref Vector2 anchorMin = this.lif.anchorMin;
			Vector2 anchorMax = this.lif.anchorMax;
			if (Mathf.Approximately(anchorMin.y, anchorMax.y))
			{
				Vector2 sizeDelta = this.lif.sizeDelta;
				sizeDelta.y = height;
				this.lif.sizeDelta = sizeDelta;
				return;
			}
			RectTransform rectTransform = this.lif.parent as RectTransform;
			if (rectTransform != null)
			{
				float height2 = rectTransform.rect.height;
				Vector2 sizeDelta2 = this.lif.sizeDelta;
				sizeDelta2.y = height - height2;
				this.lif.sizeDelta = sizeDelta2;
				return;
			}
			Vector2 sizeDelta3 = this.lif.sizeDelta;
			sizeDelta3.y = height;
			this.lif.sizeDelta = sizeDelta3;
		}
	}

	// Token: 0x06002EE8 RID: 12008 RVA: 0x00173DB8 File Offset: 0x00171FB8
	public GameObject kqp(int a)
	{
		if (this.item == null)
		{
			Debug.LogError(a.vzx());
			return null;
		}
		if (this.lib.Count != 0)
		{
			Transform transform = this.lib.Pop();
			transform.gameObject.SetActive(true);
			return transform.gameObject;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.item);
		if (gameObject == null)
		{
			Debug.LogError(a.vzy());
			return null;
		}
		return gameObject;
	}

	// Token: 0x06002EE9 RID: 12009 RVA: 0x00173E2B File Offset: 0x0017202B
	[CompilerGenerated]
	private void ewp(BaseEventData a)
	{
		this.evw((PointerEventData)a);
	}

	// Token: 0x06002EEA RID: 12010 RVA: 0x00173E3C File Offset: 0x0017203C
	private void evi()
	{
		if (this.dropdown_sort == null || MainController.kfg == null || MainController.kfg.i18N_Controller == null)
		{
			return;
		}
		if (this.dropdown_sort.options == null || this.dropdown_sort.options.Count == 0)
		{
			return;
		}
		if (this.lip.Count == 0)
		{
			this.lip.Clear();
			foreach (TMP_Dropdown.OptionData optionData in this.dropdown_sort.options)
			{
				this.lip.Add(optionData.text);
			}
		}
		int num = 0;
		while (num < this.dropdown_sort.options.Count && num < this.lip.Count)
		{
			if (!string.IsNullOrEmpty(this.lip[num]))
			{
				this.dropdown_sort.options[num].text = MainController.kfg.i18N_Controller.dhi(this.lip[num], null);
			}
			num++;
		}
		this.dropdown_sort.RefreshShownValue();
	}

	// Token: 0x06002EEB RID: 12011 RVA: 0x00170F45 File Offset: 0x0016F145
	private IEnumerator ewg(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null && Mathf.Abs(a.ohz - b) > 0.01f)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002EEC RID: 12012 RVA: 0x00172482 File Offset: 0x00170682
	[CompilerGenerated]
	private void czf(BaseEventData a)
	{
		this.evr((PointerEventData)a);
	}

	// Token: 0x06002EED RID: 12013 RVA: 0x00173F80 File Offset: 0x00172180
	private void cli()
	{
		if (this.main_bg == null)
		{
			Debug.LogError(a.vzz());
			return;
		}
		this.lif = this.main_bg.GetComponent<RectTransform>();
		if (this.lif == null)
		{
			Debug.LogError(a.waa());
			return;
		}
		this.lih = base.GetComponentInParent<Canvas>();
		if (this.lih == null)
		{
			Debug.LogError(a.wab());
			return;
		}
		this.lii = this.lih.GetComponent<RectTransform>();
		if (this.lii == null)
		{
			Debug.LogError(a.wac());
			return;
		}
		if (this.pn_heroManager != null)
		{
			this.lig = this.pn_heroManager.GetComponent<RectTransform>();
			if (this.lig == null)
			{
				Debug.LogError(a.wad());
			}
		}
		if (this.btn_move_handle != null)
		{
			EventTrigger eventTrigger = this.btn_move_handle.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger == null)
			{
				eventTrigger = this.btn_move_handle.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger.triggers.Clear();
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = (EventTriggerType)64;
			entry.callback.AddListener(new UnityAction<BaseEventData>(this.ewl));
			eventTrigger.triggers.Add(entry);
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.Drag;
			entry2.callback.AddListener(new UnityAction<BaseEventData>(this.ewm));
			eventTrigger.triggers.Add(entry2);
			EventTrigger.Entry entry3 = new EventTrigger.Entry();
			entry3.eventID = EventTriggerType.UpdateSelected;
			entry3.callback.AddListener(new UnityAction<BaseEventData>(this.ewn));
			eventTrigger.triggers.Add(entry3);
		}
		if (this.btn_scale != null)
		{
			EventTrigger eventTrigger2 = this.btn_scale.gameObject.GetComponent<EventTrigger>();
			if (eventTrigger2 == null)
			{
				eventTrigger2 = this.btn_scale.gameObject.AddComponent<EventTrigger>();
			}
			eventTrigger2.triggers.Clear();
			EventTrigger.Entry entry4 = new EventTrigger.Entry();
			entry4.eventID = (EventTriggerType)74;
			entry4.callback.AddListener(new UnityAction<BaseEventData>(this.ewo));
			eventTrigger2.triggers.Add(entry4);
			EventTrigger.Entry entry5 = new EventTrigger.Entry();
			entry5.eventID = EventTriggerType.Drag;
			entry5.callback.AddListener(new UnityAction<BaseEventData>(this.ewp));
			eventTrigger2.triggers.Add(entry5);
			EventTrigger.Entry entry6 = new EventTrigger.Entry();
			entry6.eventID = (EventTriggerType)59;
			entry6.callback.AddListener(new UnityAction<BaseEventData>(this.ewq));
			eventTrigger2.triggers.Add(entry6);
		}
	}

	// Token: 0x06002EEE RID: 12014 RVA: 0x0017421C File Offset: 0x0017241C
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		if (this.item == null)
		{
			Debug.LogError(a.wae());
			return;
		}
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			Debug.LogError(a.waf());
			return;
		}
		component.prefabSource = this;
		component.dataSource = this;
		this.btn_close.onClick.AddListener(new UnityAction(this.evm));
		this.dropdown_sort.onValueChanged.AddListener(new UnityAction<int>(this.evl));
		this.btn_sort.onClick.AddListener(new UnityAction(this.evk));
		this.btn_clear_tombs.onClick.AddListener(new UnityAction(this.evy));
		this.evj();
		this.evp();
		this.evz();
		this.evh();
		HeroDPSTracker.OnDPSUpdated += this.evg;
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x001708FB File Offset: 0x0016EAFB
	public void huk()
	{
		PnHeroManager.Instance = this;
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x00171E8B File Offset: 0x0017008B
	[CompilerGenerated]
	private void cux(BaseEventData a)
	{
		this.evu((PointerEventData)a);
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x00174304 File Offset: 0x00172504
	private void nan(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_scale.gameObject && a.pointerPress != this.btn_scale.gameObject)
		{
			return;
		}
		if (this.lig == null || this.lii == null)
		{
			return;
		}
		this.lin = true;
		this.lil = this.lig.sizeDelta.y;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lim = vector.y;
			return;
		}
		this.lim = 7195f;
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x00171F8F File Offset: 0x0017018F
	private IEnumerator dac(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x001743B0 File Offset: 0x001725B0
	private bool ebo(List<HeroManager> a, List<HeroManager> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002EF4 RID: 12020 RVA: 0x001743F8 File Offset: 0x001725F8
	private void lln()
	{
		if (this.dropdown_sort != null && MainController.kfg != null && MainController.kfg.i18N_Controller != null)
		{
			this.evi();
			Transform transform = this.dropdown_sort.transform.Find(a.wag());
			if (transform != null)
			{
				TextMeshProUGUI component = transform.GetComponent<TextMeshProUGUI>();
				if (component != null && this.dropdown_sort.options != null && this.dropdown_sort.value >= 0 && this.dropdown_sort.value < this.dropdown_sort.options.Count)
				{
					component.text = this.dropdown_sort.options[this.dropdown_sort.value].text;
				}
			}
		}
	}

	// Token: 0x06002EF5 RID: 12021 RVA: 0x00173E2B File Offset: 0x0017202B
	[CompilerGenerated]
	private void ojb(BaseEventData a)
	{
		this.evw((PointerEventData)a);
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x00171532 File Offset: 0x0016F732
	private void caq(PointerEventData a)
	{
		this.lik = false;
		this.evt();
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x001744CE File Offset: 0x001726CE
	public void ud(Transform a)
	{
		a.SendMessage(a.wah(), SendMessageOptions.DontRequireReceiver);
		a.gameObject.SetActive(false);
		a.SetParent(base.transform, false);
		this.lib.Push(a);
	}

	// Token: 0x06002EF8 RID: 12024 RVA: 0x00174504 File Offset: 0x00172704
	private void ggo()
	{
		LoopScrollRect component = base.GetComponent<LoopScrollRect>();
		if (component == null)
		{
			return;
		}
		FieldInfo field = typeof(LoopScrollRectBase).GetField(a.wai(), BindingFlags.DeclaredOnly | BindingFlags.Instance);
		if (field == null)
		{
			return;
		}
		RectTransform rectTransform = field.GetValue(component) as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			Transform child = rectTransform.GetChild(i);
			if (child != null && child.gameObject.activeSelf)
			{
				BarHeroManager component2 = child.GetComponent<BarHeroManager>();
				if (component2 != null && component2.portrait != null)
				{
					BtnPortrait component3 = component2.portrait.GetComponent<BtnPortrait>();
					if (component3 != null)
					{
						component3.ego();
					}
				}
			}
		}
	}

	// Token: 0x06002EF9 RID: 12025 RVA: 0x001745CC File Offset: 0x001727CC
	public void lqd(Transform a)
	{
		a.SendMessage(a.waj(), SendMessageOptions.DontRequireReceiver);
		a.gameObject.SetActive(false);
		a.SetParent(base.transform, false);
		this.lib.Push(a);
	}

	// Token: 0x06002EFA RID: 12026 RVA: 0x00174600 File Offset: 0x00172800
	public void eve(Transform a, int b)
	{
		BarHeroManager component = a.GetComponent<BarHeroManager>();
		if (component != null)
		{
			component.ScrollCellIndex(b);
			return;
		}
		a.SendMessage(a.wak(), b, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06002EFB RID: 12027 RVA: 0x00170F37 File Offset: 0x0016F137
	[CompilerGenerated]
	private void ewq(BaseEventData a)
	{
		this.evx((PointerEventData)a);
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x001726BD File Offset: 0x001708BD
	private void evk()
	{
		this.lie = !this.lie;
		this.evj();
		this.evz();
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x001708FB File Offset: 0x0016EAFB
	[NotObfuscatedCause("Because the method might be a gui method.")]
	public void init()
	{
		PnHeroManager.Instance = this;
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x00174638 File Offset: 0x00172838
	private void ewd(List<HeroManager> a)
	{
		PnHeroManager.ib ib = new PnHeroManager.ib();
		if (a == null || a.Count == 0)
		{
			return;
		}
		ib.lhl = (this.lie ? 1 : (-1));
		switch (this.lid)
		{
		case 0:
			a.Sort(new Comparison<HeroManager>(ib.euc));
			return;
		case 1:
			a.Sort(new Comparison<HeroManager>(ib.eud));
			return;
		case 2:
			a.Sort(new Comparison<HeroManager>(ib.eue));
			return;
		case 3:
			a.Sort(new Comparison<HeroManager>(ib.euf));
			return;
		case 4:
			a.Sort(new Comparison<HeroManager>(ib.eug));
			return;
		case 5:
			a.Sort(new Comparison<HeroManager>(ib.euh));
			return;
		case 6:
			a.Sort(new Comparison<HeroManager>(ib.eui));
			return;
		case 7:
			a.Sort(new Comparison<HeroManager>(ib.euj));
			return;
		case 8:
			a.Sort(new Comparison<HeroManager>(ib.euk));
			return;
		default:
			return;
		}
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x001726BD File Offset: 0x001708BD
	private void jqx()
	{
		this.lie = !this.lie;
		this.evj();
		this.evz();
	}

	// Token: 0x06002F00 RID: 12032 RVA: 0x00174748 File Offset: 0x00172948
	private void evq(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_move_handle.gameObject && a.pointerPress != this.btn_move_handle.gameObject)
		{
			return;
		}
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		this.lik = true;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lij = vector - this.lif.anchoredPosition;
		}
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x001747DC File Offset: 0x001729DC
	private bool ltc(List<HeroManager> a, List<HeroManager> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x00174824 File Offset: 0x00172A24
	private void evj()
	{
		if (this.btn_sort != null)
		{
			Transform transform = this.btn_sort.transform.Find(a.hnq());
			if (transform != null)
			{
				Image component = transform.GetComponent<Image>();
				if (component != null)
				{
					component.sprite = (this.lie ? this.sort_ascending : this.sort_descending);
				}
			}
		}
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0017488C File Offset: 0x00172A8C
	public void evn()
	{
		if (this.pn_heroManager != null && !this.pn_heroManager.activeSelf)
		{
			this.pn_heroManager.SetActive(true);
			this.evz();
			this.evh();
			if (this.lio)
			{
				base.StartCoroutine(this.ewh());
				this.lio = false;
			}
		}
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x001748E8 File Offset: 0x00172AE8
	private void fon(PointerEventData a)
	{
		if (a.pointerEnter != this.btn_move_handle.gameObject && a.pointerPress != this.btn_move_handle.gameObject)
		{
			return;
		}
		if (this.lif == null || this.lii == null)
		{
			return;
		}
		this.lik = true;
		Vector2 vector;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.lii, a.position, a.pressEventCamera, out vector))
		{
			this.lij = vector - this.lif.anchoredPosition;
		}
	}

	// Token: 0x06002F05 RID: 12037 RVA: 0x00173E2B File Offset: 0x0017202B
	[CompilerGenerated]
	private void jvy(BaseEventData a)
	{
		this.evw((PointerEventData)a);
	}

	// Token: 0x06002F06 RID: 12038 RVA: 0x00171F8F File Offset: 0x0017018F
	private IEnumerator llj(LoopScrollRect a, float b)
	{
		yield return null;
		if (a != null)
		{
			a.ohz = b;
		}
		yield break;
	}

	// Token: 0x06002F07 RID: 12039 RVA: 0x0017497C File Offset: 0x00172B7C
	public void nbs(HeroManager a)
	{
		if (a == null || a.heroUnit == null)
		{
			return;
		}
		if (this.gene_a_value != null)
		{
			this.gene_a_value.text = a.heroUnit.bqj(a.wal()).ToString();
		}
		if (this.gene_b_value != null)
		{
			this.gene_b_value.text = a.heroUnit.bqj(a.wam()).ToString();
		}
		if (this.gene_c_value != null)
		{
			this.gene_c_value.text = a.heroUnit.bqj(a.wan()).ToString();
		}
		if (this.gene_d_value != null)
		{
			this.gene_d_value.text = a.heroUnit.bqj(a.wao()).ToString();
		}
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x00174A5F File Offset: 0x00172C5F
	public void oix(Transform a)
	{
		a.SendMessage(a.wap(), SendMessageOptions.DontRequireReceiver);
		a.gameObject.SetActive(false);
		a.SetParent(base.transform, false);
		this.lib.Push(a);
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x00172482 File Offset: 0x00170682
	[CompilerGenerated]
	private void ibr(BaseEventData a)
	{
		this.evr((PointerEventData)a);
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x00174A92 File Offset: 0x00172C92
	private void evl(int a)
	{
		Debug.Log(a.waq() + a.ToString());
		this.lid = a;
		this.evh();
		this.evz();
	}

	// Token: 0x04000D61 RID: 3425
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static PnHeroManager Instance;

	// Token: 0x04000D62 RID: 3426
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject pn_heroManager;

	// Token: 0x04000D63 RID: 3427
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject item;

	// Token: 0x04000D64 RID: 3428
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_move_handle;

	// Token: 0x04000D65 RID: 3429
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_close;

	// Token: 0x04000D66 RID: 3430
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_scale;

	// Token: 0x04000D67 RID: 3431
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TMP_Dropdown dropdown_sort;

	// Token: 0x04000D68 RID: 3432
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_sort;

	// Token: 0x04000D69 RID: 3433
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Button btn_clear_tombs;

	// Token: 0x04000D6A RID: 3434
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform main_bg;

	// Token: 0x04000D6B RID: 3435
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform gene_bless_count_bg;

	// Token: 0x04000D6C RID: 3436
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gene_a_value;

	// Token: 0x04000D6D RID: 3437
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gene_b_value;

	// Token: 0x04000D6E RID: 3438
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gene_c_value;

	// Token: 0x04000D6F RID: 3439
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMeshProUGUI gene_d_value;

	// Token: 0x04000D70 RID: 3440
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_bless_count_bg_normal;

	// Token: 0x04000D71 RID: 3441
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite gene_bless_count_bg_bless;

	// Token: 0x04000D72 RID: 3442
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sort_ascending;

	// Token: 0x04000D73 RID: 3443
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite sort_descending;

	// Token: 0x04000D74 RID: 3444
	private Stack<Transform> lib = new Stack<Transform>();

	// Token: 0x04000D75 RID: 3445
	private List<HeroManager> lic = new List<HeroManager>();

	// Token: 0x04000D76 RID: 3446
	private int lid;

	// Token: 0x04000D77 RID: 3447
	private bool lie;

	// Token: 0x04000D78 RID: 3448
	private RectTransform lif;

	// Token: 0x04000D79 RID: 3449
	private RectTransform lig;

	// Token: 0x04000D7A RID: 3450
	private Canvas lih;

	// Token: 0x04000D7B RID: 3451
	private RectTransform lii;

	// Token: 0x04000D7C RID: 3452
	private Vector2 lij;

	// Token: 0x04000D7D RID: 3453
	private bool lik;

	// Token: 0x04000D7E RID: 3454
	private float lil;

	// Token: 0x04000D7F RID: 3455
	private float lim;

	// Token: 0x04000D80 RID: 3456
	private bool lin;

	// Token: 0x04000D81 RID: 3457
	private bool lio = true;

	// Token: 0x04000D82 RID: 3458
	private List<string> lip = new List<string>();

	// Token: 0x04000D83 RID: 3459
	private float liq;

	// Token: 0x04000D84 RID: 3460
	private const float lir = 1f;

	// Token: 0x02000236 RID: 566
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ib
	{
		// Token: 0x06002F0C RID: 12044 RVA: 0x00174AC0 File Offset: 0x00172CC0
		internal int kcr(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num2 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			return a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x00174B90 File Offset: 0x00172D90
		internal int icn(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num2 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			return a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
		}

		// Token: 0x06002F0E RID: 12046 RVA: 0x00174C60 File Offset: 0x00172E60
		internal int euf(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x00174D30 File Offset: 0x00172F30
		internal int byz(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.vxs());
			float num2 = b.heroUnit.bps(a.vxt());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x00174E0C File Offset: 0x0017300C
		internal int lbs(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nql.CompareTo(b.heroUnit.nql) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x00174EDC File Offset: 0x001730DC
		internal int edr(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.vxu());
			float num2 = b.heroUnit.bps(a.vxv());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x00174FB8 File Offset: 0x001731B8
		internal int eug(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			string text = a.heroUnit.nqy ?? a.s();
			string text2 = b.heroUnit.nqy ?? a.s();
			int num = text.Length.CompareTo(text2.Length) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = text.CompareTo(text2);
			if (num2 != 0)
			{
				return num2;
			}
			bool flag = a.heroUnit.nra;
			bool flag2 = b.heroUnit.nra;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
				int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality)).CompareTo(num3);
				if (num4 != 0)
				{
					return num4;
				}
				bool isBlessed = a.heroUnit.isBlessed;
				bool isBlessed2 = b.heroUnit.isBlessed;
				if (isBlessed == isBlessed2)
				{
					return 0;
				}
				if (!isBlessed)
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x001750E4 File Offset: 0x001732E4
		internal int euj(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.bad());
			float num2 = b.heroUnit.bps(a.bad());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x001751C0 File Offset: 0x001733C0
		internal int euh(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nqk.CompareTo(b.heroUnit.nqk) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x00175290 File Offset: 0x00173490
		internal int mth(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nql.CompareTo(b.heroUnit.nql) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x00175360 File Offset: 0x00173560
		internal int eue(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num2 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			return a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x00175430 File Offset: 0x00173630
		internal int euc(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nql.CompareTo(b.heroUnit.nql) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x00175500 File Offset: 0x00173700
		internal int dom(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nql.CompareTo(b.heroUnit.nql) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x001755D0 File Offset: 0x001737D0
		internal int bjr(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.vxw());
			float num2 = b.heroUnit.bps(a.vxx());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x001756AC File Offset: 0x001738AC
		internal int euk(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			HeroDPSData heroDPSData = null;
			HeroDPSData heroDPSData2 = null;
			if (HeroDPSTracker.ksl != null)
			{
				heroDPSData = HeroDPSTracker.ksl.duw(a.heroUnit.guid);
				heroDPSData2 = HeroDPSTracker.ksl.duw(b.heroUnit.guid);
			}
			float num = ((heroDPSData != null) ? heroDPSData.dvf() : 0f);
			float num2 = ((heroDPSData2 != null) ? heroDPSData2.dvf() : 0f);
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x001757CC File Offset: 0x001739CC
		internal int mlc(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nql.CompareTo(b.heroUnit.nql) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x0017589C File Offset: 0x00173A9C
		internal int eui(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.lf());
			float num2 = b.heroUnit.bps(a.lf());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00175978 File Offset: 0x00173B78
		internal int qz(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			float num = a.heroUnit.bps(a.vxy());
			float num2 = b.heroUnit.bps(a.vxz());
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x00175A54 File Offset: 0x00173C54
		internal int gic(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x00175B24 File Offset: 0x00173D24
		internal int eud(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			int num = a.heroUnit.nqs.CompareTo(b.heroUnit.nqs) * this.lhl;
			if (num != 0)
			{
				return num;
			}
			int num2 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num4 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num3.CompareTo(num4) * this.lhl;
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x00175BF4 File Offset: 0x00173DF4
		internal int ipb(HeroManager a, HeroManager b)
		{
			if (a == null || a.heroUnit == null)
			{
				return 1;
			}
			if (b == null || b.heroUnit == null)
			{
				return -1;
			}
			HeroDPSData heroDPSData = null;
			HeroDPSData heroDPSData2 = null;
			if (HeroDPSTracker.ksl != null)
			{
				heroDPSData = HeroDPSTracker.ksl.duw(a.heroUnit.guid);
				heroDPSData2 = HeroDPSTracker.ksl.duw(b.heroUnit.guid);
			}
			float num = ((heroDPSData != null) ? heroDPSData.dvf() : 3336f);
			float num2 = ((heroDPSData2 != null) ? heroDPSData2.dvf() : (-9041f));
			int num3 = num.CompareTo(num2) * this.lhl;
			if (num3 != 0)
			{
				return num3;
			}
			int num4 = a.heroUnit.level.CompareTo(b.heroUnit.level) * this.lhl;
			if (num4 != 0)
			{
				return num4;
			}
			int num5 = int.Parse(a.heroUnit.bpo(a.heroUnit.quality));
			int num6 = int.Parse(b.heroUnit.bpo(b.heroUnit.quality));
			return num5.CompareTo(num6) * this.lhl;
		}

		// Token: 0x04000D85 RID: 3461
		public int lhl;
	}
}
