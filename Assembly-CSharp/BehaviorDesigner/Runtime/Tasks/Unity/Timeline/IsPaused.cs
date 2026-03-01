using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000314 RID: 788
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Is the timeline currently paused?")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class IsPaused : Conditional
	{
		// Token: 0x06003AF5 RID: 15093 RVA: 0x001A4A20 File Offset: 0x001A2C20
		public virtual TaskStatus ljo()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrq());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Paused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003AF6 RID: 15094 RVA: 0x001A4A4C File Offset: 0x001A2C4C
		public virtual TaskStatus mtg()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrr());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Paused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x001A4A78 File Offset: 0x001A2C78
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

		// Token: 0x06003AF9 RID: 15097 RVA: 0x001A4AB8 File Offset: 0x001A2CB8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Paused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x001A4AE4 File Offset: 0x001A2CE4
		public virtual void lkl()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x001A4B24 File Offset: 0x001A2D24
		public virtual TaskStatus gta()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrt());
				return TaskStatus.Failure;
			}
			if (this.playableDirector.state != PlayState.Paused)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x001A4B50 File Offset: 0x001A2D50
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x001A4B50 File Offset: 0x001A2D50
		public virtual void ibe()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x001A4B50 File Offset: 0x001A2D50
		public virtual void oja()
		{
			this.targetGameObject = null;
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x001A4B5C File Offset: 0x001A2D5C
		public virtual void hfn()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x001A4B50 File Offset: 0x001A2D50
		public virtual void mus()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04001142 RID: 4418
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001143 RID: 4419
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x04001144 RID: 4420
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;
	}
}
