using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;

// Token: 0x02000018 RID: 24
[NotObfuscatedCause("Class: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
[NotObfuscatedCause("Namespace: Obfuscation of MonoBehaviours in Unity Assemblies got deactivated by settings.")]
public class AudioSourcePool : MonoBehaviour
{
	// Token: 0x060000AD RID: 173 RVA: 0x0000773C File Offset: 0x0000593C
	public void vm(AudioClip a, float b = 1f, Vector3? c = null)
	{
		AudioSource audioSource = this.vl();
		if (audioSource == null || a == null)
		{
			return;
		}
		if (c != null)
		{
			audioSource.transform.position = c.Value;
			audioSource.spatialBlend = 1f;
		}
		else
		{
			audioSource.transform.position = Vector3.zero;
			audioSource.spatialBlend = 0f;
		}
		audioSource.volume = b;
		audioSource.PlayOneShot(a);
	}

	// Token: 0x060000AE RID: 174 RVA: 0x000077B4 File Offset: 0x000059B4
	private AudioSource lmh()
	{
		AudioSource audioSource = global::UnityEngine.Object.Instantiate<AudioSource>(this.audioSourceTemplate, base.transform);
		audioSource.playOnAwake = false;
		this.jcc.Add(audioSource);
		return audioSource;
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000077E8 File Offset: 0x000059E8
	private AudioSource heo()
	{
		foreach (AudioSource audioSource in this.jcc)
		{
			if (!audioSource.isPlaying)
			{
				return audioSource;
			}
		}
		if (this.allowExpand)
		{
			return this.vk();
		}
		return null;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00007854 File Offset: 0x00005A54
	private AudioSource vl()
	{
		foreach (AudioSource audioSource in this.jcc)
		{
			if (!audioSource.isPlaying)
			{
				return audioSource;
			}
		}
		if (this.allowExpand)
		{
			return this.vk();
		}
		return null;
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x000078C0 File Offset: 0x00005AC0
	public void exq(AudioClip a, float b = 1f, Vector3? c = null)
	{
		AudioSource audioSource = this.vl();
		if (audioSource == null || a == null)
		{
			return;
		}
		if (c != null)
		{
			audioSource.transform.position = c.Value;
			audioSource.spatialBlend = 3136f;
		}
		else
		{
			audioSource.transform.position = Vector3.zero;
			audioSource.spatialBlend = -1248f;
		}
		audioSource.volume = b;
		audioSource.PlayOneShot(a);
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00007938 File Offset: 0x00005B38
	private AudioSource chv()
	{
		foreach (AudioSource audioSource in this.jcc)
		{
			if (!audioSource.isPlaying)
			{
				return audioSource;
			}
		}
		if (this.allowExpand)
		{
			return this.vk();
		}
		return null;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x000079A4 File Offset: 0x00005BA4
	private void hlw()
	{
		if (AudioSourcePool.Instance == null)
		{
			AudioSourcePool.Instance = this;
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.vj();
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x000079A4 File Offset: 0x00005BA4
	private void dvc()
	{
		if (AudioSourcePool.Instance == null)
		{
			AudioSourcePool.Instance = this;
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.vj();
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x000079A4 File Offset: 0x00005BA4
	private void ljx()
	{
		if (AudioSourcePool.Instance == null)
		{
			AudioSourcePool.Instance = this;
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.vj();
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x000079CC File Offset: 0x00005BCC
	private AudioSource cud()
	{
		AudioSource audioSource = global::UnityEngine.Object.Instantiate<AudioSource>(this.audioSourceTemplate, base.transform);
		audioSource.playOnAwake = false;
		this.jcc.Add(audioSource);
		return audioSource;
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00007A00 File Offset: 0x00005C00
	private void bbl()
	{
		for (int i = 0; i < this.initialPoolSize; i++)
		{
			this.vk();
		}
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x000079A4 File Offset: 0x00005BA4
	private void jqf()
	{
		if (AudioSourcePool.Instance == null)
		{
			AudioSourcePool.Instance = this;
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.vj();
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00007A28 File Offset: 0x00005C28
	public void cnn(AudioClip a, float b = 1f, Vector3? c = null)
	{
		AudioSource audioSource = this.vl();
		if (audioSource == null || a == null)
		{
			return;
		}
		if (c != null)
		{
			audioSource.transform.position = c.Value;
			audioSource.spatialBlend = -9242f;
		}
		else
		{
			audioSource.transform.position = Vector3.zero;
			audioSource.spatialBlend = -1818f;
		}
		audioSource.volume = b;
		audioSource.PlayOneShot(a);
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00007AA0 File Offset: 0x00005CA0
	private AudioSource mjm()
	{
		foreach (AudioSource audioSource in this.jcc)
		{
			if (!audioSource.isPlaying)
			{
				return audioSource;
			}
		}
		if (this.allowExpand)
		{
			return this.vk();
		}
		return null;
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00007B0C File Offset: 0x00005D0C
	private void kfv()
	{
		for (int i = 0; i < this.initialPoolSize; i++)
		{
			this.vk();
		}
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00007B34 File Offset: 0x00005D34
	private AudioSource mob()
	{
		AudioSource audioSource = global::UnityEngine.Object.Instantiate<AudioSource>(this.audioSourceTemplate, base.transform);
		audioSource.playOnAwake = false;
		this.jcc.Add(audioSource);
		return audioSource;
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00007B68 File Offset: 0x00005D68
	private void vj()
	{
		for (int i = 0; i < this.initialPoolSize; i++)
		{
			this.vk();
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00007B90 File Offset: 0x00005D90
	private AudioSource vk()
	{
		AudioSource audioSource = global::UnityEngine.Object.Instantiate<AudioSource>(this.audioSourceTemplate, base.transform);
		audioSource.playOnAwake = false;
		this.jcc.Add(audioSource);
		return audioSource;
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00007BE8 File Offset: 0x00005DE8
	public void mkv(AudioClip a, float b = 1f, Vector3? c = null)
	{
		AudioSource audioSource = this.vl();
		if (audioSource == null || a == null)
		{
			return;
		}
		if (c != null)
		{
			audioSource.transform.position = c.Value;
			audioSource.spatialBlend = 9583f;
		}
		else
		{
			audioSource.transform.position = Vector3.zero;
			audioSource.spatialBlend = 9080f;
		}
		audioSource.volume = b;
		audioSource.PlayOneShot(a);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x000079A4 File Offset: 0x00005BA4
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		if (AudioSourcePool.Instance == null)
		{
			AudioSourcePool.Instance = this;
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		this.vj();
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00007C60 File Offset: 0x00005E60
	private AudioSource htc()
	{
		AudioSource audioSource = global::UnityEngine.Object.Instantiate<AudioSource>(this.audioSourceTemplate, base.transform);
		audioSource.playOnAwake = false;
		this.jcc.Add(audioSource);
		return audioSource;
	}

	// Token: 0x0400004E RID: 78
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static AudioSourcePool Instance;

	// Token: 0x0400004F RID: 79
	[Header("Pool Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int initialPoolSize = 10;

	// Token: 0x04000050 RID: 80
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool allowExpand = true;

	// Token: 0x04000051 RID: 81
	[Header("Default Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioSource audioSourceTemplate;

	// Token: 0x04000052 RID: 82
	private List<AudioSource> jcc = new List<AudioSource>();
}
