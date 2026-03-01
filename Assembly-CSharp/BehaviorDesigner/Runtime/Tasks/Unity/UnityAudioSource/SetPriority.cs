using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000464 RID: 1124
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the priority value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetPriority : Action
	{
		// Token: 0x06004657 RID: 18007 RVA: 0x001BE4FC File Offset: 0x001BC6FC
		public virtual void mfy()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x001BE53C File Offset: 0x001BC73C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.priority = this.priority.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x001BE570 File Offset: 0x001BC770
		public virtual void wu()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600465A RID: 18010 RVA: 0x001BE5B0 File Offset: 0x001BC7B0
		public virtual void hvl()
		{
			this.targetGameObject = null;
			this.priority = 1;
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x001BE5C8 File Offset: 0x001BC7C8
		public virtual void jyq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x001BE608 File Offset: 0x001BC808
		public virtual void nsw()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x001BE5B0 File Offset: 0x001BC7B0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.priority = 1;
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x001BE648 File Offset: 0x001BC848
		public virtual TaskStatus jfu()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.ykb());
				return TaskStatus.Failure;
			}
			this.audioSource.priority = this.priority.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x001BE67C File Offset: 0x001BC87C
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

		// Token: 0x040015AB RID: 5547
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015AC RID: 5548
		[Tooltip("The priority value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt priority;

		// Token: 0x040015AD RID: 5549
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015AE RID: 5550
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
