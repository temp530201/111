using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000458 RID: 1112
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Plays the audio clip. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Play : Action
	{
		// Token: 0x060045DA RID: 17882 RVA: 0x001BD0B5 File Offset: 0x001BB2B5
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x001BD0BE File Offset: 0x001BB2BE
		public virtual TaskStatus dno()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiw());
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x060045DC RID: 17884 RVA: 0x001BD0E6 File Offset: 0x001BB2E6
		public virtual TaskStatus onn()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yix());
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x001BD110 File Offset: 0x001BB310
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

		// Token: 0x060045DE RID: 17886 RVA: 0x001BD0B5 File Offset: 0x001BB2B5
		public virtual void osh()
		{
			this.targetGameObject = null;
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x001BD150 File Offset: 0x001BB350
		public virtual void inc()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x001BD190 File Offset: 0x001BB390
		public virtual void okh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x001BD1D0 File Offset: 0x001BB3D0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x001BD1F8 File Offset: 0x001BB3F8
		public virtual TaskStatus ost()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiy());
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x001BD220 File Offset: 0x001BB420
		public virtual void mfu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x001BD260 File Offset: 0x001BB460
		public virtual void fsw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x001BD2A0 File Offset: 0x001BB4A0
		public virtual TaskStatus bqg()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yiz());
				return TaskStatus.Failure;
			}
			this.audioSource.Play();
			return TaskStatus.Success;
		}

		// Token: 0x0400157B RID: 5499
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400157C RID: 5500
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400157D RID: 5501
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
