using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200045D RID: 1117
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the ignore listener volume value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetIgnoreListenerVolume : Action
	{
		// Token: 0x0600460C RID: 17932 RVA: 0x001BD910 File Offset: 0x001BBB10
		public virtual void gxz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x001BD950 File Offset: 0x001BBB50
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerVolume = this.ignoreListenerVolume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600460E RID: 17934 RVA: 0x001BD983 File Offset: 0x001BBB83
		public virtual TaskStatus mnr()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjh());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerVolume = this.ignoreListenerVolume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600460F RID: 17935 RVA: 0x001BD9B8 File Offset: 0x001BBBB8
		public virtual void hsc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004610 RID: 17936 RVA: 0x001BD9F8 File Offset: 0x001BBBF8
		public virtual void dkn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004611 RID: 17937 RVA: 0x001BDA38 File Offset: 0x001BBC38
		public virtual TaskStatus coh()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yji());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerVolume = this.ignoreListenerVolume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004612 RID: 17938 RVA: 0x001BDA6C File Offset: 0x001BBC6C
		public virtual void cnl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004613 RID: 17939 RVA: 0x001BDAAC File Offset: 0x001BBCAC
		public virtual void ofv()
		{
			this.targetGameObject = null;
			this.ignoreListenerVolume = false;
		}

		// Token: 0x06004614 RID: 17940 RVA: 0x001BDAAC File Offset: 0x001BBCAC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.ignoreListenerVolume = false;
		}

		// Token: 0x06004615 RID: 17941 RVA: 0x001BDAC1 File Offset: 0x001BBCC1
		public virtual TaskStatus cii()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjj());
				return TaskStatus.Failure;
			}
			this.audioSource.ignoreListenerVolume = this.ignoreListenerVolume.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004616 RID: 17942 RVA: 0x001BDAF4 File Offset: 0x001BBCF4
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

		// Token: 0x0400158F RID: 5519
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001590 RID: 5520
		[Tooltip("The ignore listener volume value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool ignoreListenerVolume;

		// Token: 0x04001591 RID: 5521
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x04001592 RID: 5522
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
