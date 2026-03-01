using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000461 RID: 1121
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the min distance value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMinDistance : Action
	{
		// Token: 0x06004632 RID: 17970 RVA: 0x001BDF70 File Offset: 0x001BC170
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

		// Token: 0x06004633 RID: 17971 RVA: 0x001BDFB0 File Offset: 0x001BC1B0
		public virtual TaskStatus jic()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjr());
				return TaskStatus.Failure;
			}
			this.audioSource.minDistance = this.minDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x001BDFE4 File Offset: 0x001BC1E4
		public virtual void hfh()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x001BE024 File Offset: 0x001BC224
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.minDistance = this.minDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x001BE057 File Offset: 0x001BC257
		public virtual TaskStatus cbf()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjs());
				return TaskStatus.Failure;
			}
			this.audioSource.minDistance = this.minDistance.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x001BE08A File Offset: 0x001BC28A
		public virtual void oga()
		{
			this.targetGameObject = null;
			this.minDistance = 4964f;
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x001BE0A3 File Offset: 0x001BC2A3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.minDistance = 1f;
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x001BE0BC File Offset: 0x001BC2BC
		public virtual void oe()
		{
			this.targetGameObject = null;
			this.minDistance = -3432f;
		}

		// Token: 0x0400159F RID: 5535
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015A0 RID: 5536
		[Tooltip("The min distance value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat minDistance;

		// Token: 0x040015A1 RID: 5537
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015A2 RID: 5538
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
