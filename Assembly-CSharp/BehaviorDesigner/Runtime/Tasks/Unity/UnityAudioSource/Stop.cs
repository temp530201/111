using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200046C RID: 1132
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Stops playing the audio clip. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Stop : Action
	{
		// Token: 0x06004695 RID: 18069 RVA: 0x001BEF58 File Offset: 0x001BD158
		public virtual void qt()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004696 RID: 18070 RVA: 0x001BEF98 File Offset: 0x001BD198
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06004697 RID: 18071 RVA: 0x001BEFC0 File Offset: 0x001BD1C0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06004698 RID: 18072 RVA: 0x001BEFCC File Offset: 0x001BD1CC
		public virtual void mmv()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600469A RID: 18074 RVA: 0x001BF00C File Offset: 0x001BD20C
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

		// Token: 0x0600469B RID: 18075 RVA: 0x001BF04C File Offset: 0x001BD24C
		public virtual void dmn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600469C RID: 18076 RVA: 0x001BF08C File Offset: 0x001BD28C
		public virtual TaskStatus hjj()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yki());
				return TaskStatus.Failure;
			}
			this.audioSource.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x0600469D RID: 18077 RVA: 0x001BEFC0 File Offset: 0x001BD1C0
		public virtual void gaw()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0600469E RID: 18078 RVA: 0x001BEFC0 File Offset: 0x001BD1C0
		public virtual void ncj()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040015CB RID: 5579
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040015CC RID: 5580
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x040015CD RID: 5581
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
