using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000319 RID: 793
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Stops playback of the current Playable and destroys the corresponding graph.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Stop : Action
	{
		// Token: 0x06003B2B RID: 15147 RVA: 0x001A53A4 File Offset: 0x001A35A4
		public virtual void jav()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x001A53E4 File Offset: 0x001A35E4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x001A53E4 File Offset: 0x001A35E4
		public virtual void emy()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x001A53F0 File Offset: 0x001A35F0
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

		// Token: 0x06003B30 RID: 15152 RVA: 0x001A5430 File Offset: 0x001A3630
		public virtual void ctj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x001A5470 File Offset: 0x001A3670
		public virtual void pl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x001A53E4 File Offset: 0x001A35E4
		public virtual void gbn()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x001A53E4 File Offset: 0x001A35E4
		public virtual void crl()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x001A54B0 File Offset: 0x001A36B0
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			this.playableDirector.Stop();
			return TaskStatus.Success;
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x001A53E4 File Offset: 0x001A35E4
		public virtual void hsm()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001156 RID: 4438
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001157 RID: 4439
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x04001158 RID: 4440
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
