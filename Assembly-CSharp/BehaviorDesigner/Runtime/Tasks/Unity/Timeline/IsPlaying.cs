using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000315 RID: 789
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Is the timeline currently playing?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsPlaying : Conditional
	{
		// Token: 0x06003B01 RID: 15105 RVA: 0x001A4B9C File Offset: 0x001A2D9C
		public virtual void hla()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x001A4B9C File Offset: 0x001A2D9C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B04 RID: 15108 RVA: 0x001A4BA5 File Offset: 0x001A2DA5
		public virtual TaskStatus nyt()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xru());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Playing)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B05 RID: 15109 RVA: 0x001A4BD2 File Offset: 0x001A2DD2
		public virtual TaskStatus mow()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrv());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Playing)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B06 RID: 15110 RVA: 0x001A4BFF File Offset: 0x001A2DFF
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Playing)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B07 RID: 15111 RVA: 0x001A4C2C File Offset: 0x001A2E2C
		public virtual TaskStatus mja()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrw());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Playing)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003B08 RID: 15112 RVA: 0x001A4B9C File Offset: 0x001A2D9C
		public virtual void jpo()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003B09 RID: 15113 RVA: 0x001A4C5C File Offset: 0x001A2E5C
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

		// Token: 0x06003B0A RID: 15114 RVA: 0x001A4B9C File Offset: 0x001A2D9C
		public virtual void iyj()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001145 RID: 4421
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001146 RID: 4422
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x04001147 RID: 4423
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
