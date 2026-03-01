using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200045E RID: 1118
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the ignore listener pause value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIgnoreListenerPause : Action
	{
		// Token: 0x06004617 RID: 17943 RVA: 0x001BDB34 File Offset: 0x001BBD34
		public virtual TaskStatus hxk()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjk());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004618 RID: 17944 RVA: 0x001BDB67 File Offset: 0x001BBD67
		public virtual TaskStatus kns()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjl());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004619 RID: 17945 RVA: 0x001BDB9A File Offset: 0x001BBD9A
		public virtual void bwx()
		{
			this.targetGameObject = null;
			this.ignoreListenerPause = false;
		}

		// Token: 0x0600461A RID: 17946 RVA: 0x001BDBAF File Offset: 0x001BBDAF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600461B RID: 17947 RVA: 0x001BDBE2 File Offset: 0x001BBDE2
		public virtual TaskStatus cca()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjm());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600461D RID: 17949 RVA: 0x001BDB9A File Offset: 0x001BBD9A
		public virtual void gma()
		{
			this.targetGameObject = null;
			this.ignoreListenerPause = false;
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x001BDC15 File Offset: 0x001BBE15
		public virtual TaskStatus gbk()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjn());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerPause = this.ignoreListenerPause.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600461F RID: 17951 RVA: 0x001BDC48 File Offset: 0x001BBE48
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x001BDB9A File Offset: 0x001BBD9A
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.ignoreListenerPause = false;
		}

		// Token: 0x04001593 RID: 5523
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001594 RID: 5524
		[Tooltip("The ignore listener pause value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool ignoreListenerPause;

		// Token: 0x04001595 RID: 5525
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001596 RID: 5526
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
