using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000462 RID: 1122
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the mute value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetMute : Action
	{
		// Token: 0x0600463B RID: 17979 RVA: 0x001BE0D8 File Offset: 0x001BC2D8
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

		// Token: 0x0600463C RID: 17980 RVA: 0x001BE118 File Offset: 0x001BC318
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x001BE14B File Offset: 0x001BC34B
		public virtual void cdg()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x001BE160 File Offset: 0x001BC360
		public virtual void lba()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x001BE14B File Offset: 0x001BC34B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x001BE1A0 File Offset: 0x001BC3A0
		public virtual TaskStatus mvz()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjt());
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x001BE1D3 File Offset: 0x001BC3D3
		public virtual TaskStatus mcj()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yju());
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x001BE206 File Offset: 0x001BC406
		public virtual TaskStatus exj()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjv());
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x001BE14B File Offset: 0x001BC34B
		public virtual void dgv()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x001BE14B File Offset: 0x001BC34B
		public virtual void epc()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x06004646 RID: 17990 RVA: 0x001BE239 File Offset: 0x001BC439
		public virtual TaskStatus mhn()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjw());
				return TaskStatus.Failure;
			}
			this.audioSource.mute = this.mute.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004647 RID: 17991 RVA: 0x001BE14B File Offset: 0x001BC34B
		public virtual void lvj()
		{
			this.targetGameObject = null;
			this.mute = false;
		}

		// Token: 0x040015A3 RID: 5539
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015A4 RID: 5540
		[Tooltip("The mute value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool mute;

		// Token: 0x040015A5 RID: 5541
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015A6 RID: 5542
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
