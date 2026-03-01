using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000460 RID: 1120
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the max distance value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMaxDistance : Action
	{
		// Token: 0x06004626 RID: 17958 RVA: 0x001BDD44 File Offset: 0x001BBF44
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

		// Token: 0x06004627 RID: 17959 RVA: 0x001BDD84 File Offset: 0x001BBF84
		public virtual TaskStatus liq()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjp());
				return TaskStatus.Failure;
			}
			this.audioSource.maxDistance = this.maxDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x001BDDB7 File Offset: 0x001BBFB7
		public virtual void kqu()
		{
			this.targetGameObject = null;
			this.maxDistance = -8512f;
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x001BDDD0 File Offset: 0x001BBFD0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.maxDistance = this.maxDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x001BDE04 File Offset: 0x001BC004
		public virtual void ivk()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x001BDE44 File Offset: 0x001BC044
		public virtual void ocy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x001BDE84 File Offset: 0x001BC084
		public virtual void iod()
		{
			this.targetGameObject = null;
			this.maxDistance = -9083f;
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x001BDEA0 File Offset: 0x001BC0A0
		public virtual void nlg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x001BDEE0 File Offset: 0x001BC0E0
		public virtual TaskStatus myt()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjq());
				return TaskStatus.Failure;
			}
			this.audioSource.maxDistance = this.maxDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x001BDF14 File Offset: 0x001BC114
		public virtual void erg()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x001BDF54 File Offset: 0x001BC154
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.maxDistance = 1f;
		}

		// Token: 0x0400159B RID: 5531
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400159C RID: 5532
		[Tooltip("The max distance value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat maxDistance;

		// Token: 0x0400159D RID: 5533
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400159E RID: 5534
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
