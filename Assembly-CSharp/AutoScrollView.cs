using System;
using System.Collections;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001D9 RID: 473
[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AutoScrollView : MonoBehaviour
{
	// Token: 0x06002642 RID: 9794 RVA: 0x0012CD7C File Offset: 0x0012AF7C
	private void mlz()
	{
		if (this.kxa != null && Input.GetMouseButton(0))
		{
			RectTransform component = this.kxa.GetComponent<RectTransform>();
			Vector2 vector = Input.mousePosition;
			RectTransformUtility.RectangleContainsScreenPoint(component, vector);
		}
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x0012CDBC File Offset: 0x0012AFBC
	private void mjq()
	{
		if (this.kxa != null && Input.GetMouseButton(0))
		{
			RectTransform component = this.kxa.GetComponent<RectTransform>();
			Vector2 vector = Input.mousePosition;
			RectTransformUtility.RectangleContainsScreenPoint(component, vector);
		}
	}

	// Token: 0x06002644 RID: 9796 RVA: 0x0012CDFC File Offset: 0x0012AFFC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		if (this.kxa != null)
		{
			this.edc();
		}
	}

	// Token: 0x06002645 RID: 9797 RVA: 0x0012CE12 File Offset: 0x0012B012
	public void edc()
	{
		if (this.kxa == null)
		{
			return;
		}
		this.edd();
		this.kxb = base.StartCoroutine(this.ede());
	}

	// Token: 0x06002646 RID: 9798 RVA: 0x0012CE12 File Offset: 0x0012B012
	public void mfi()
	{
		if (this.kxa == null)
		{
			return;
		}
		this.edd();
		this.kxb = base.StartCoroutine(this.ede());
	}

	// Token: 0x06002647 RID: 9799 RVA: 0x0012CDFC File Offset: 0x0012AFFC
	private void nzj()
	{
		if (this.kxa != null)
		{
			this.edc();
		}
	}

	// Token: 0x06002648 RID: 9800 RVA: 0x0012CE3B File Offset: 0x0012B03B
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		this.edd();
	}

	// Token: 0x06002649 RID: 9801 RVA: 0x0012CE12 File Offset: 0x0012B012
	public void gnr()
	{
		if (this.kxa == null)
		{
			return;
		}
		this.edd();
		this.kxb = base.StartCoroutine(this.ede());
	}

	// Token: 0x0600264A RID: 9802 RVA: 0x0012CE43 File Offset: 0x0012B043
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		this.kxa = base.GetComponent<ScrollRect>();
		if (this.kxa == null)
		{
			Debug.LogError(a.tew());
			return;
		}
		this.kxa.verticalNormalizedPosition = 1f;
		this.edc();
	}

	// Token: 0x0600264B RID: 9803 RVA: 0x0012CDFC File Offset: 0x0012AFFC
	private void gub()
	{
		if (this.kxa != null)
		{
			this.edc();
		}
	}

	// Token: 0x0600264C RID: 9804 RVA: 0x0012CE80 File Offset: 0x0012B080
	private IEnumerator ede()
	{
		for (;;)
		{
			this.kxa.verticalNormalizedPosition = 1f;
			yield return new WaitForSeconds(this.topWaitTime);
			this.kxc = true;
			yield return base.StartCoroutine(this.edf(10f));
			this.kxc = false;
			yield return new WaitForSeconds(this.bottomWaitTime);
			this.kxa.verticalNormalizedPosition = 1f;
		}
		yield break;
	}

	// Token: 0x0600264D RID: 9805 RVA: 0x0012CE8F File Offset: 0x0012B08F
	public void edd()
	{
		if (this.kxb != null)
		{
			base.StopCoroutine(this.kxb);
			this.kxb = null;
		}
		this.kxc = false;
	}

	// Token: 0x0600264E RID: 9806 RVA: 0x0012CEB3 File Offset: 0x0012B0B3
	private IEnumerator edf(float a)
	{
		float verticalNormalizedPosition = this.kxa.verticalNormalizedPosition;
		float num = 0f;
		float num2 = 0f;
		while (num2 < a)
		{
			num2 += Time.deltaTime;
			float num3 = Mathf.Clamp01(num2 / a);
			this.kxa.verticalNormalizedPosition = Mathf.Lerp(verticalNormalizedPosition, num, num3);
			yield return null;
		}
		this.kxa.verticalNormalizedPosition = num;
		yield break;
	}

	// Token: 0x0600264F RID: 9807 RVA: 0x0012CECC File Offset: 0x0012B0CC
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		if (this.kxa != null && Input.GetMouseButton(0))
		{
			RectTransform component = this.kxa.GetComponent<RectTransform>();
			Vector2 vector = Input.mousePosition;
			RectTransformUtility.RectangleContainsScreenPoint(component, vector);
		}
	}

	// Token: 0x06002650 RID: 9808 RVA: 0x0012CF0C File Offset: 0x0012B10C
	private void ivu()
	{
		if (this.kxa != null && Input.GetMouseButton(0))
		{
			RectTransform component = this.kxa.GetComponent<RectTransform>();
			Vector2 vector = Input.mousePosition;
			RectTransformUtility.RectangleContainsScreenPoint(component, vector);
		}
	}

	// Token: 0x06002651 RID: 9809 RVA: 0x0012CEB3 File Offset: 0x0012B0B3
	private IEnumerator ine(float a)
	{
		verticalNormalizedPosition = this.kxa.verticalNormalizedPosition;
		num = 0f;
		num2 = 0f;
		while (num2 < a)
		{
			num2 += Time.deltaTime;
			float num3 = Mathf.Clamp01(num2 / a);
			this.kxa.verticalNormalizedPosition = Mathf.Lerp(verticalNormalizedPosition, num, num3);
			yield return null;
		}
		this.kxa.verticalNormalizedPosition = num;
		yield break;
	}

	// Token: 0x06002653 RID: 9811 RVA: 0x0012CE80 File Offset: 0x0012B080
	private IEnumerator dbm()
	{
		for (;;)
		{
			this.kxa.verticalNormalizedPosition = 1f;
			yield return new WaitForSeconds(this.topWaitTime);
			this.kxc = true;
			yield return base.StartCoroutine(this.edf(10f));
			this.kxc = false;
			yield return new WaitForSeconds(this.bottomWaitTime);
			this.kxa.verticalNormalizedPosition = 1f;
		}
		yield break;
	}

	// Token: 0x06002654 RID: 9812 RVA: 0x0012CE80 File Offset: 0x0012B080
	private IEnumerator lpv()
	{
		for (;;)
		{
			this.kxa.verticalNormalizedPosition = 1f;
			yield return new WaitForSeconds(this.topWaitTime);
			this.kxc = true;
			yield return base.StartCoroutine(this.edf(10f));
			this.kxc = false;
			yield return new WaitForSeconds(this.bottomWaitTime);
			this.kxa.verticalNormalizedPosition = 1f;
		}
		yield break;
	}

	// Token: 0x06002655 RID: 9813 RVA: 0x0012CE80 File Offset: 0x0012B080
	private IEnumerator nzb()
	{
		for (;;)
		{
			this.kxa.verticalNormalizedPosition = 1f;
			yield return new WaitForSeconds(this.topWaitTime);
			this.kxc = true;
			yield return base.StartCoroutine(this.edf(10f));
			this.kxc = false;
			yield return new WaitForSeconds(this.bottomWaitTime);
			this.kxa.verticalNormalizedPosition = 1f;
		}
		yield break;
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x0012CDFC File Offset: 0x0012AFFC
	private void kkh()
	{
		if (this.kxa != null)
		{
			this.edc();
		}
	}

	// Token: 0x06002657 RID: 9815 RVA: 0x0012CE12 File Offset: 0x0012B012
	public void kql()
	{
		if (this.kxa == null)
		{
			return;
		}
		this.edd();
		this.kxb = base.StartCoroutine(this.ede());
	}

	// Token: 0x06002658 RID: 9816 RVA: 0x0012CDFC File Offset: 0x0012AFFC
	private void jvo()
	{
		if (this.kxa != null)
		{
			this.edc();
		}
	}

	// Token: 0x06002659 RID: 9817 RVA: 0x0012CE12 File Offset: 0x0012B012
	public void kuf()
	{
		if (this.kxa == null)
		{
			return;
		}
		this.edd();
		this.kxb = base.StartCoroutine(this.ede());
	}

	// Token: 0x0600265A RID: 9818 RVA: 0x0012CF78 File Offset: 0x0012B178
	private void ogz()
	{
		if (this.kxa != null && Input.GetMouseButton(0))
		{
			RectTransform component = this.kxa.GetComponent<RectTransform>();
			Vector2 vector = Input.mousePosition;
			RectTransformUtility.RectangleContainsScreenPoint(component, vector);
		}
	}

	// Token: 0x04000AA3 RID: 2723
	private ScrollRect kxa;

	// Token: 0x04000AA4 RID: 2724
	private Coroutine kxb;

	// Token: 0x04000AA5 RID: 2725
	[Header("滚动设置")]
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float scrollSpeed = 500f;

	// Token: 0x04000AA6 RID: 2726
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float topWaitTime = 1f;

	// Token: 0x04000AA7 RID: 2727
	[SerializeField]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	private float bottomWaitTime = 2f;

	// Token: 0x04000AA8 RID: 2728
	private bool kxc;
}
