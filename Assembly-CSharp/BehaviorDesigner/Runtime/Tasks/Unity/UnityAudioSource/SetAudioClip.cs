using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityAudioSource
{
	// Token: 0x0200045C RID: 1116
	[TaskCategory("Unity/AudioSource")]
	[TaskDescription("Sets the clip value of the AudioSource. Returns Success.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class SetAudioClip : Action
	{
		// Token: 0x06004600 RID: 17920 RVA: 0x001BD7A0 File Offset: 0x001BB9A0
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

		// Token: 0x06004601 RID: 17921 RVA: 0x001BD7E0 File Offset: 0x001BB9E0
		public virtual void cwq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004602 RID: 17922 RVA: 0x001BD820 File Offset: 0x001BBA20
		public virtual TaskStatus lgf()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yjg());
				return TaskStatus.Failure;
			}
			this.audioSource.clip = this.audioClip;
			return TaskStatus.Success;
		}

		// Token: 0x06004603 RID: 17923 RVA: 0x001BD84E File Offset: 0x001BBA4E
		public virtual void iks()
		{
			this.targetGameObject = null;
			this.audioClip = null;
		}

		// Token: 0x06004605 RID: 17925 RVA: 0x001BD860 File Offset: 0x001BBA60
		public virtual void fxr()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004606 RID: 17926 RVA: 0x001BD84E File Offset: 0x001BBA4E
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.audioClip = null;
		}

		// Token: 0x06004607 RID: 17927 RVA: 0x001BD8A0 File Offset: 0x001BBAA0
		public virtual void cdq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.audioSource = defaultGameObject.GetComponent<AudioSource>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06004608 RID: 17928 RVA: 0x001BD8E0 File Offset: 0x001BBAE0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.audioSource == null)
			{
				Debug.LogWarning(a.yhw());
				return TaskStatus.Failure;
			}
			this.audioSource.clip = this.audioClip;
			return TaskStatus.Success;
		}

		// Token: 0x06004609 RID: 17929 RVA: 0x001BD84E File Offset: 0x001BBA4E
		public virtual void gke()
		{
			this.targetGameObject = null;
			this.audioClip = null;
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x001BD84E File Offset: 0x001BBA4E
		public virtual void meq()
		{
			this.targetGameObject = null;
			this.audioClip = null;
		}

		// Token: 0x0400158B RID: 5515
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400158C RID: 5516
		[Tooltip("The AudioSource clip")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public AudioClip audioClip;

		// Token: 0x0400158D RID: 5517
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AudioSource audioSource;

		// Token: 0x0400158E RID: 5518
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
