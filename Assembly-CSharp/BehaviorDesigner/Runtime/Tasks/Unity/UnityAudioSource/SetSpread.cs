using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000468 RID: 1128
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the spread value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetSpread : Action
	{
		// Token: 0x06004675 RID: 18037 RVA: 0x001BEA08 File Offset: 0x001BCC08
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

		// Token: 0x06004677 RID: 18039 RVA: 0x001BEA48 File Offset: 0x001BCC48
		public virtual void olj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x001BEA88 File Offset: 0x001BCC88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.spread = this.spread.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004679 RID: 18041 RVA: 0x001BEABB File Offset: 0x001BCCBB
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.spread = 1f;
		}

		// Token: 0x0600467A RID: 18042 RVA: 0x001BEAD4 File Offset: 0x001BCCD4
		public virtual TaskStatus dgf()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.ykg());
				return TaskStatus.Failure;
			}
			this.audioSource.spread = this.spread.Value;
			return TaskStatus.Success;
		}

		// Token: 0x040015BB RID: 5563
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015BC RID: 5564
		[Tooltip("The spread value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat spread;

		// Token: 0x040015BD RID: 5565
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015BE RID: 5566
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
