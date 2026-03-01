using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.UI;

// Token: 0x02000137 RID: 311
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class SceneCamera : MonoBehaviour
{
	// Token: 0x0600180D RID: 6157 RVA: 0x000CB200 File Offset: 0x000C9400
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		float num = (float)(base.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
		float num2 = base.gameObject.transform.position.x - num;
		float num3 = base.gameObject.transform.position.x + num;
		float x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x;
		float x2 = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x;
		if (num2 < x && num3 > x2)
		{
			base.gameObject.transform.position = new Vector3(0f, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
		}
		else
		{
			if (num2 < x)
			{
				base.gameObject.transform.position = new Vector3(x + num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
			if (num3 > x2)
			{
				base.gameObject.transform.position = new Vector3(x2 - num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
		}
		if (this.target != null)
		{
			GameObject gameObject = this.target;
			float x3 = gameObject.transform.position.x;
			float x4 = base.transform.position.x;
			float num4 = x3 - x4;
			float num5 = Mathf.Abs(num4);
			float num6 = ((num5 > 500f) ? this.fastMoveSpeed : this.moveSpeed);
			if (this.kin && num5 <= this.moveSpeed)
			{
				base.transform.position = new Vector3(x3, base.transform.position.y, base.transform.position.z);
				this.csg();
				return;
			}
			if (num4 < 0f)
			{
				this.csd(new Vector3(1f, 0f, 0f), num6, true);
				if (gameObject.transform.position.x > base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
			else if (num4 > 0f)
			{
				this.csd(new Vector3(-1f, 0f, 0f), num6, true);
				if (gameObject.transform.position.x < base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
		}
		this.csh();
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x000CB561 File Offset: 0x000C9761
	public void jhs()
	{
		if (this.SceneUI != null)
		{
			this.SceneUI.GetComponent<RectTransform>().sizeDelta = new Vector2((float)base.GetComponent<PixelPerfectCamera>().refResolutionX, (float)base.GetComponent<PixelPerfectCamera>().refResolutionY);
		}
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x000CB5BC File Offset: 0x000C97BC
	public void luz(GameObject a, float b)
	{
		this.target = a;
		this.kin = false;
		Debug.Log(a.ksu() + a.name);
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x000CB5E1 File Offset: 0x000C97E1
	public void igl(GameObject a, float b)
	{
		this.target = a;
		this.kin = false;
		Debug.Log(a.ksv() + a.name);
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x000CB608 File Offset: 0x000C9808
	public void csi()
	{
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ksw(), (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / 2f / MainController.kfg.resolutionChange.fix_user_resolution.x);
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ksx(), 1f - (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / 2f / MainController.kfg.resolutionChange.fix_user_resolution.x);
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x000CB6C8 File Offset: 0x000C98C8
	public void eev()
	{
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ksy(), (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / -5196f / MainController.kfg.resolutionChange.fix_user_resolution.x);
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ksz(), -8587f - (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / -1526f / MainController.kfg.resolutionChange.fix_user_resolution.x);
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x000CB787 File Offset: 0x000C9987
	public void csg()
	{
		this.kin = false;
		this.target = null;
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x000CB797 File Offset: 0x000C9997
	public void mvr(GameObject a, float b)
	{
		this.target = a;
		this.kin = false;
		Debug.Log(a.kta() + a.name);
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x000CB7BC File Offset: 0x000C99BC
	private void jez()
	{
		float num = (float)(base.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
		float num2 = base.gameObject.transform.position.x - num;
		float num3 = base.gameObject.transform.position.x + num;
		float x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x;
		float x2 = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x;
		if (num2 < x && num3 > x2)
		{
			base.gameObject.transform.position = new Vector3(-1383f, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
		}
		else
		{
			if (num2 < x)
			{
				base.gameObject.transform.position = new Vector3(x + num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
			if (num3 > x2)
			{
				base.gameObject.transform.position = new Vector3(x2 - num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
		}
		if (this.target != null)
		{
			GameObject gameObject = this.target;
			float x3 = gameObject.transform.position.x;
			float x4 = base.transform.position.x;
			float num4 = x3 - x4;
			float num5 = Mathf.Abs(num4);
			float num6 = ((num5 > 4047f) ? this.fastMoveSpeed : this.moveSpeed);
			if (this.kin && num5 <= this.moveSpeed)
			{
				base.transform.position = new Vector3(x3, base.transform.position.y, base.transform.position.z);
				this.csg();
				return;
			}
			if (num4 < -9470f)
			{
				this.csd(new Vector3(7452f, -2111f, -4260f), num6, true);
				if (gameObject.transform.position.x > base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
			else if (num4 > 4253f)
			{
				this.csd(new Vector3(-6788f, 1350f, 5938f), num6, true);
				if (gameObject.transform.position.x < base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
		}
		this.csh();
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x000CBB1D File Offset: 0x000C9D1D
	public void fsj(Vector3 a, float b, bool c = false)
	{
		if (!c)
		{
			this.csg();
		}
		base.gameObject.transform.position += new Vector3(-a.x * b, -3801f, -2543f);
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x000CB787 File Offset: 0x000C9987
	public void nza()
	{
		this.kin = false;
		this.target = null;
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x000CBB5B File Offset: 0x000C9D5B
	public void lfk(Vector3 a, float b, bool c = false)
	{
		if (!c)
		{
			this.csg();
		}
		base.gameObject.transform.position += new Vector3(-a.x * b, 2271f, 989f);
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x000CBB9C File Offset: 0x000C9D9C
	private void hfg()
	{
		float num = (float)(base.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
		float num2 = base.gameObject.transform.position.x - num;
		float num3 = base.gameObject.transform.position.x + num;
		float x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x;
		float x2 = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x;
		if (num2 < x && num3 > x2)
		{
			base.gameObject.transform.position = new Vector3(8265f, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
		}
		else
		{
			if (num2 < x)
			{
				base.gameObject.transform.position = new Vector3(x + num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
			if (num3 > x2)
			{
				base.gameObject.transform.position = new Vector3(x2 - num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
		}
		if (this.target != null)
		{
			GameObject gameObject = this.target;
			float x3 = gameObject.transform.position.x;
			float x4 = base.transform.position.x;
			float num4 = x3 - x4;
			float num5 = Mathf.Abs(num4);
			float num6 = ((num5 > 8429f) ? this.fastMoveSpeed : this.moveSpeed);
			if (this.kin && num5 <= this.moveSpeed)
			{
				base.transform.position = new Vector3(x3, base.transform.position.y, base.transform.position.z);
				this.csg();
				return;
			}
			if (num4 < 2132f)
			{
				this.csd(new Vector3(294f, 6648f, -5195f), num6, true);
				if (gameObject.transform.position.x > base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
			else if (num4 > 1467f)
			{
				this.csd(new Vector3(6605f, -6593f, -5981f), num6, true);
				if (gameObject.transform.position.x < base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
		}
		this.csh();
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x000CB787 File Offset: 0x000C9987
	public void dq()
	{
		this.kin = false;
		this.target = null;
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x000CBEFD File Offset: 0x000CA0FD
	public void cab(GameObject a)
	{
		this.target = a;
		this.kin = true;
		Debug.Log(a.ktb() + a.name + a.ktc());
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x000CBF27 File Offset: 0x000CA127
	public void gyu(GameObject a)
	{
		this.target = a;
		this.kin = true;
		Debug.Log(a.ktd() + a.name + a.kte());
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x000CBF51 File Offset: 0x000CA151
	public void csf(GameObject a)
	{
		this.target = a;
		this.kin = true;
		Debug.Log(a.ktf() + a.name + a.ktg());
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x000CBF7B File Offset: 0x000CA17B
	public void csd(Vector3 a, float b, bool c = false)
	{
		if (!c)
		{
			this.csg();
		}
		base.gameObject.transform.position += new Vector3(-a.x * b, 0f, 0f);
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x000CB561 File Offset: 0x000C9761
	public void jiu()
	{
		if (this.SceneUI != null)
		{
			this.SceneUI.GetComponent<RectTransform>().sizeDelta = new Vector2((float)base.GetComponent<PixelPerfectCamera>().refResolutionX, (float)base.GetComponent<PixelPerfectCamera>().refResolutionY);
		}
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x000CBFB9 File Offset: 0x000CA1B9
	public void cse(GameObject a, float b)
	{
		this.target = a;
		this.kin = false;
		Debug.Log(a.kth() + a.name);
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x000CBFE0 File Offset: 0x000CA1E0
	private void hyu()
	{
		float num = (float)(base.GetComponent<PixelPerfectCamera>().refResolutionX / 2);
		float num2 = base.gameObject.transform.position.x - num;
		float num3 = base.gameObject.transform.position.x + num;
		float x = MainController.kfg.wallAutoAdapter.Wall_L.transform.position.x;
		float x2 = MainController.kfg.wallAutoAdapter.Wall_R.transform.position.x;
		if (num2 < x && num3 > x2)
		{
			base.gameObject.transform.position = new Vector3(907f, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
		}
		else
		{
			if (num2 < x)
			{
				base.gameObject.transform.position = new Vector3(x + num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
			if (num3 > x2)
			{
				base.gameObject.transform.position = new Vector3(x2 - num, base.gameObject.transform.position.y, base.gameObject.transform.position.z);
			}
		}
		if (this.target != null)
		{
			GameObject gameObject = this.target;
			float x3 = gameObject.transform.position.x;
			float x4 = base.transform.position.x;
			float num4 = x3 - x4;
			float num5 = Mathf.Abs(num4);
			float num6 = ((num5 > 8850f) ? this.fastMoveSpeed : this.moveSpeed);
			if (this.kin && num5 <= this.moveSpeed)
			{
				base.transform.position = new Vector3(x3, base.transform.position.y, base.transform.position.z);
				this.csg();
				return;
			}
			if (num4 < -9005f)
			{
				this.csd(new Vector3(9941f, -1858f, -4795f), num6, true);
				if (gameObject.transform.position.x > base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
			else if (num4 > 1975f)
			{
				this.csd(new Vector3(5812f, -3221f, -3554f), num6, true);
				if (gameObject.transform.position.x < base.transform.position.x)
				{
					base.transform.position = new Vector3(gameObject.transform.position.x, base.transform.position.y, base.transform.position.z);
					if (this.kin)
					{
						this.csg();
						return;
					}
				}
			}
		}
		this.csh();
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x000CB561 File Offset: 0x000C9761
	public void csh()
	{
		if (this.SceneUI != null)
		{
			this.SceneUI.GetComponent<RectTransform>().sizeDelta = new Vector2((float)base.GetComponent<PixelPerfectCamera>().refResolutionX, (float)base.GetComponent<PixelPerfectCamera>().refResolutionY);
		}
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x000CC344 File Offset: 0x000CA544
	public void lsd()
	{
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.kti(), (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / 7543f / MainController.kfg.resolutionChange.fix_user_resolution.x);
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ktj(), -8190f - (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / -4625f / MainController.kfg.resolutionChange.fix_user_resolution.x);
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x000CC403 File Offset: 0x000CA603
	public void rp(GameObject a, float b)
	{
		this.target = a;
		this.kin = false;
		Debug.Log(a.ktk() + a.name);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x000CC428 File Offset: 0x000CA628
	public void bid()
	{
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ktl(), (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / 980f / MainController.kfg.resolutionChange.fix_user_resolution.x);
		this.rawImage.GetComponent<RawImage>().material.SetFloat(a.ktm(), -8959f - (MainController.kfg.resolutionChange.fix_user_resolution.x - (float)base.GetComponent<PixelPerfectCamera>().refResolutionX) / 507f / MainController.kfg.resolutionChange.fix_user_resolution.x);
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x000CC4E7 File Offset: 0x000CA6E7
	public void kaa(Vector3 a, float b, bool c = false)
	{
		if (!c)
		{
			this.csg();
		}
		base.gameObject.transform.position += new Vector3(-a.x * b, -5012f, 1251f);
	}

	// Token: 0x04000737 RID: 1847
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 moveArea;

	// Token: 0x04000738 RID: 1848
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject target;

	// Token: 0x04000739 RID: 1849
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject SceneUI;

	// Token: 0x0400073A RID: 1850
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject rawImage;

	// Token: 0x0400073B RID: 1851
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveSpeed = 11f;

	// Token: 0x0400073C RID: 1852
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fastMoveSpeed = 22f;

	// Token: 0x0400073D RID: 1853
	private bool kin;
}
