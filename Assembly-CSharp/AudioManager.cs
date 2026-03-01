using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000017 RID: 23
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AudioManager : MonoBehaviour
{
	// Token: 0x06000094 RID: 148 RVA: 0x00006640 File Offset: 0x00004840
	public void vi(bool a)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteSFX)
		{
			this.sfxVolume = (a ? 0f : UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.sfxVolume);
		}
		else
		{
			this.sfxVolume = 0f;
		}
		this.jcb = false;
	}

	// Token: 0x06000095 RID: 149 RVA: 0x000066A8 File Offset: 0x000048A8
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnApplicationPause(bool pauseStatus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (pauseStatus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 0f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (pauseStatus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = 0f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x000067F0 File Offset: 0x000049F0
	public void vg(float a)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteSFX)
		{
			this.sfxVolume = a;
			return;
		}
		this.sfxVolume = 0f;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00006820 File Offset: 0x00004A20
	private void cre(bool hasFocus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (!hasFocus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 1083f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (!hasFocus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = 6245f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00006968 File Offset: 0x00004B68
	public void mvk(bool a)
	{
		this.musicVolume = (a ? (-3223f) : UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume);
		this.musicSource.volume = this.musicVolume;
		this.jca = false;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x000069B8 File Offset: 0x00004BB8
	public void vh(string a, float b = 1f, Vector3? c = null)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip != null)
		{
			float num = this.sfxVolume * b;
			AudioSourcePool.Instance.vm(audioClip, num, c);
		}
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000069F4 File Offset: 0x00004BF4
	private void eei(bool pauseStatus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (pauseStatus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = -1402f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (pauseStatus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = 6385f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00006B3C File Offset: 0x00004D3C
	private void itj(bool pauseStatus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (pauseStatus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 3553f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (pauseStatus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = -5842f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00006C84 File Offset: 0x00004E84
	public void vd(string a, bool b = true)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip == null)
		{
			return;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicSource.clip = audioClip;
			this.musicSource.loop = b;
			this.musicSource.volume = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume;
			this.musicSource.Play();
		}
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00006D28 File Offset: 0x00004F28
	public void ve(bool a)
	{
		this.musicVolume = (a ? 0f : UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume);
		this.musicSource.volume = this.musicVolume;
		this.jca = false;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00006D78 File Offset: 0x00004F78
	private void huo(bool pauseStatus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (pauseStatus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 3438f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (pauseStatus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = -8853f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00006EC0 File Offset: 0x000050C0
	public void isb(string a, bool b = true)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip == null)
		{
			return;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicSource.clip = audioClip;
			this.musicSource.loop = b;
			this.musicSource.volume = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume;
			this.musicSource.Play();
		}
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00006F48 File Offset: 0x00005148
	private void vx(bool hasFocus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (!hasFocus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = -8428f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (!hasFocus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = 238f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00007090 File Offset: 0x00005290
	public void bey(float a)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteSFX)
		{
			this.sfxVolume = a;
			return;
		}
		this.sfxVolume = 6713f;
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x060000A3 RID: 163 RVA: 0x000070C0 File Offset: 0x000052C0
	public static AudioManager nou
	{
		get
		{
			if (AudioManager._instance == null)
			{
				AudioManager._instance = global::UnityEngine.Object.FindObjectOfType<AudioManager>();
			}
			return AudioManager._instance;
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000070E0 File Offset: 0x000052E0
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnApplicationFocus(bool hasFocus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (!hasFocus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 0f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (!hasFocus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = 0f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00007228 File Offset: 0x00005428
	public void equ(float a)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicVolume = a;
			this.musicSource.volume = a;
			return;
		}
		this.musicVolume = -6636f;
		this.musicSource.volume = 7786f;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00007280 File Offset: 0x00005480
	private void edb(bool pauseStatus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (pauseStatus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 3991f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (pauseStatus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = -9077f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000073C8 File Offset: 0x000055C8
	private void kkg(bool hasFocus)
	{
		if (UIController.oac.pnSetting.GetComponent<PnSetting>() != null)
		{
			SettingData settingData = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData;
			if (!settingData.isMuteBackground && this.jca && !settingData.isMuteMusic)
			{
				this.musicSource.volume = settingData.musicVolume;
				this.jca = false;
			}
			if (!settingData.isMuteBackground && this.jcb && !settingData.isMuteSFX)
			{
				this.sfxVolume = settingData.sfxVolume;
				this.jcb = false;
			}
			if (!settingData.isMuteBackground && !this.jca && !this.jcb)
			{
				return;
			}
			if (settingData.isMuteBackground)
			{
				if (!settingData.isMuteMusic)
				{
					if (!hasFocus)
					{
						if (!this.jca)
						{
							this.musicSource.volume = 9223f;
							this.jca = true;
						}
					}
					else if (this.jca)
					{
						this.musicSource.volume = settingData.musicVolume;
						this.jca = false;
					}
				}
				if (!settingData.isMuteSFX)
				{
					if (!hasFocus)
					{
						if (!this.jcb)
						{
							this.sfxVolume = -7014f;
							this.jcb = true;
							return;
						}
					}
					else if (this.jcb)
					{
						this.sfxVolume = settingData.sfxVolume;
						this.jcb = false;
					}
				}
			}
		}
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00007510 File Offset: 0x00005710
	public void kdh(string a, bool b = true)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip == null)
		{
			return;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicSource.clip = audioClip;
			this.musicSource.loop = b;
			this.musicSource.volume = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume;
			this.musicSource.Play();
		}
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00007598 File Offset: 0x00005798
	public void hbq(string a, float b = 1f, Vector3? c = null)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip != null)
		{
			float num = this.sfxVolume * b;
			AudioSourcePool.Instance.vm(audioClip, num, c);
		}
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000075D4 File Offset: 0x000057D4
	public void nz(string a, bool b = true)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip == null)
		{
			return;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicSource.clip = audioClip;
			this.musicSource.loop = b;
			this.musicSource.volume = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume;
			this.musicSource.Play();
		}
	}

	// Token: 0x060000AB RID: 171 RVA: 0x0000765C File Offset: 0x0000585C
	public void bzx(string a, bool b = true)
	{
		AudioClip audioClip = this.sfxRegistry.vb(a);
		if (audioClip == null)
		{
			return;
		}
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicSource.clip = audioClip;
			this.musicSource.loop = b;
			this.musicSource.volume = UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.musicVolume;
			this.musicSource.Play();
		}
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000076E4 File Offset: 0x000058E4
	public void vf(float a)
	{
		if (!UIController.oac.pnSetting.GetComponent<PnSetting>().settingData.isMuteMusic)
		{
			this.musicVolume = a;
			this.musicSource.volume = a;
			return;
		}
		this.musicVolume = 0f;
		this.musicSource.volume = 0f;
	}

	// Token: 0x04000047 RID: 71
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static AudioManager _instance;

	// Token: 0x04000048 RID: 72
	[Header("Audio Sources")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioSource musicSource;

	// Token: 0x04000049 RID: 73
	[Header("Volume Settings")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float musicVolume = 1f;

	// Token: 0x0400004A RID: 74
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float sfxVolume = 1f;

	// Token: 0x0400004B RID: 75
	private bool jca;

	// Token: 0x0400004C RID: 76
	private bool jcb;

	// Token: 0x0400004D RID: 77
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SFXRegistry sfxRegistry;
}
