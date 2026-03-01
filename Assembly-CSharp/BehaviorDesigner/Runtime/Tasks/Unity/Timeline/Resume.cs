using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Playables;

namespace BehaviorDesigner.Runtime.Tasks.Unity.Timeline
{
	// Token: 0x02000318 RID: 792
	[TaskCategory("Unity/Timeline")]
	[TaskDescription("Resume playing a paused playable.")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class Resume : Action
	{
		// Token: 0x06003B21 RID: 15137 RVA: 0x001A50F4 File Offset: 0x001A32F4
		public virtual void jcj()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x001A513C File Offset: 0x001A333C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xrs());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				this.playableDirector.Resume();
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x001A51AC File Offset: 0x001A33AC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stopWhenComplete = false;
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x001A51C4 File Offset: 0x001A33C4
		public virtual TaskStatus jxn()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xsb());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				this.playableDirector.Resume();
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x001A5234 File Offset: 0x001A3434
		public virtual TaskStatus kjw()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xsc());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				this.playableDirector.Resume();
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x001A51AC File Offset: 0x001A33AC
		public virtual void gum()
		{
			this.targetGameObject = null;
			this.stopWhenComplete = false;
		}

		// Token: 0x06003B27 RID: 15143 RVA: 0x001A52A4 File Offset: 0x001A34A4
		public virtual void cxq()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x001A52EC File Offset: 0x001A34EC
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.playableDirector = defaultGameObject.GetComponent<PlayableDirector>();
				this.prevGameObject = defaultGameObject;
			}
			this.playbackStarted = false;
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x001A5334 File Offset: 0x001A3534
		public virtual TaskStatus npt()
		{
			if (this.playableDirector == null)
			{
				Debug.LogWarning(a.xsd());
				return TaskStatus.Failure;
			}
			if (this.playbackStarted)
			{
				if (this.stopWhenComplete.Value && this.playableDirector.state == PlayState.Playing)
				{
					return TaskStatus.Running;
				}
				return TaskStatus.Success;
			}
			else
			{
				this.playableDirector.Resume();
				this.playbackStarted = true;
				if (!this.stopWhenComplete.Value)
				{
					return TaskStatus.Success;
				}
				return TaskStatus.Running;
			}
		}

		// Token: 0x04001151 RID: 4433
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04001152 RID: 4434
		[Tooltip("Should the task be stopped when the timeline has stopped playing?")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedBool stopWhenComplete;

		// Token: 0x04001153 RID: 4435
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private PlayableDirector playableDirector;

		// Token: 0x04001154 RID: 4436
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private GameObject prevGameObject;

		// Token: 0x04001155 RID: 4437
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool playbackStarted;
	}
}
