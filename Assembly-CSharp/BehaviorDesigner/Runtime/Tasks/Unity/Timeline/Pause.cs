using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000316 RID: 790
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Pauses playback of the currently running playable.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Pause : Action
	{
		// Token: 0x06003B0B RID: 15115 RVA: 0x001A4C9C File Offset: 0x001A2E9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B0C RID: 15116 RVA: 0x001A4CDC File Offset: 0x001A2EDC
		public virtual void hrb()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x001A4CDC File Offset: 0x001A2EDC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x001A4CE5 File Offset: 0x001A2EE5
		public virtual TaskStatus bfe()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrx());
				return TaskStatus.Failure;
			}
			this.playableDirector.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06003B0F RID: 15119 RVA: 0x001A4D10 File Offset: 0x001A2F10
		public virtual void frp()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B10 RID: 15120 RVA: 0x001A4D50 File Offset: 0x001A2F50
		public virtual TaskStatus ngf()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xry());
				return TaskStatus.Failure;
			}
			this.playableDirector.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06003B11 RID: 15121 RVA: 0x001A4D78 File Offset: 0x001A2F78
		public virtual void fho()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x001A4DB8 File Offset: 0x001A2FB8
		public virtual void isq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B13 RID: 15123 RVA: 0x001A4DF8 File Offset: 0x001A2FF8
		public virtual TaskStatus fwo()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrz());
				return TaskStatus.Failure;
			}
			this.playableDirector.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x001A4E20 File Offset: 0x001A3020
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			this.playableDirector.Pause();
			return TaskStatus.Success;
		}

		// Token: 0x04001148 RID: 4424
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001149 RID: 4425
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x0400114A RID: 4426
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
