using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x02000469 RID: 1129
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the time value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetTime : Action
	{
		// Token: 0x0600467B RID: 18043 RVA: 0x001BEB08 File Offset: 0x001BCD08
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

		// Token: 0x0600467C RID: 18044 RVA: 0x001BEB48 File Offset: 0x001BCD48
		public virtual void khx()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600467D RID: 18045 RVA: 0x001BEB88 File Offset: 0x001BCD88
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.time = 1f;
		}

		// Token: 0x0600467F RID: 18047 RVA: 0x001BEBA1 File Offset: 0x001BCDA1
		public virtual void clj()
		{
			this.targetGameObject = null;
			this.time = 1543f;
		}

		// Token: 0x06004680 RID: 18048 RVA: 0x001BEBBA File Offset: 0x001BCDBA
		public virtual void bno()
		{
			this.targetGameObject = null;
			this.time = 1197f;
		}

		// Token: 0x06004681 RID: 18049 RVA: 0x001BEBD4 File Offset: 0x001BCDD4
		public virtual void nkn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004682 RID: 18050 RVA: 0x001BEC14 File Offset: 0x001BCE14
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.time = this.time.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004683 RID: 18051 RVA: 0x001BEC47 File Offset: 0x001BCE47
		public virtual TaskStatus haq()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.ykh());
				return TaskStatus.Failure;
			}
			this.audioSource.time = this.time.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06004684 RID: 18052 RVA: 0x001BEC7A File Offset: 0x001BCE7A
		public virtual void bqy()
		{
			this.targetGameObject = null;
			this.time = 8646f;
		}

		// Token: 0x040015BF RID: 5567
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015C0 RID: 5568
		[Tooltip("The time value of the AudioSource")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedFloat time;

		// Token: 0x040015C1 RID: 5569
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015C2 RID: 5570
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
