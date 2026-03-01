using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000463 RID: 1123
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the pitch value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPitch : Action
	{
		// Token: 0x06004648 RID: 17992 RVA: 0x001BE26C File Offset: 0x001BC46C
		public virtual TaskStatus oqk()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjx());
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x001BE29F File Offset: 0x001BC49F
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600464B RID: 17995 RVA: 0x001BE2D4 File Offset: 0x001BC4D4
		public virtual void jba()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600464C RID: 17996 RVA: 0x001BE314 File Offset: 0x001BC514
		public virtual void ksz()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600464D RID: 17997 RVA: 0x001BE354 File Offset: 0x001BC554
		public virtual void dao()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600464E RID: 17998 RVA: 0x001BE394 File Offset: 0x001BC594
		public virtual void lve()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600464F RID: 17999 RVA: 0x001BE3D4 File Offset: 0x001BC5D4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.pitch = 1f;
		}

		// Token: 0x06004650 RID: 18000 RVA: 0x001BE3F0 File Offset: 0x001BC5F0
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

		// Token: 0x06004651 RID: 18001 RVA: 0x001BE430 File Offset: 0x001BC630
		public virtual TaskStatus ecp()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjy());
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004652 RID: 18002 RVA: 0x001BE463 File Offset: 0x001BC663
		public virtual TaskStatus hze()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjz());
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004653 RID: 18003 RVA: 0x001BE496 File Offset: 0x001BC696
		public virtual void eia()
		{
			this.targetGameObject = null;
			this.pitch = -4571f;
		}

		// Token: 0x06004654 RID: 18004 RVA: 0x001BE4AF File Offset: 0x001BC6AF
		public virtual TaskStatus dqx()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yka());
				return TaskStatus.Failure;
			}
			this.audioSource.pitch = this.pitch.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004655 RID: 18005 RVA: 0x001BE4E2 File Offset: 0x001BC6E2
		public virtual void hsb()
		{
			this.targetGameObject = null;
			this.pitch = -6449f;
		}

		// Token: 0x040015A7 RID: 5543
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015A8 RID: 5544
		[Tooltip("The pitch value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat pitch;

		// Token: 0x040015A9 RID: 5545
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015AA RID: 5546
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
