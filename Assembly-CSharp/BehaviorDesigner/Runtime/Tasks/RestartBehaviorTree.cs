using System;
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002A6 RID: 678
	[TaskDescription("Restarts a behavior tree, returns success after it has been restarted.")]
	[TaskIcon("{SkinColor}RestartBehaviorTreeIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class RestartBehaviorTree : Action
	{
		// Token: 0x06003600 RID: 13824 RVA: 0x00198FC9 File Offset: 0x001971C9
		public virtual void kfy()
		{
			this.behavior = null;
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x00198FD4 File Offset: 0x001971D4
		public virtual void mrq()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x00199054 File Offset: 0x00197254
		public virtual void chh()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x001990D3 File Offset: 0x001972D3
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (this.behavior == null)
			{
				return TaskStatus.Failure;
			}
			this.behavior.DisableBehavior();
			this.behavior.EnableBehavior();
			return TaskStatus.Success;
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x00198FC9 File Offset: 0x001971C9
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.behavior = null;
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x00198FC9 File Offset: 0x001971C9
		public virtual void cuk()
		{
			this.behavior = null;
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x001990FC File Offset: 0x001972FC
		public virtual void bjo()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x0019917C File Offset: 0x0019737C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnAwake()
		{
			Behavior[] components = base.GetDefaultGameObject(this.behaviorGameObject.Value).GetComponents<Behavior>();
			if (components.Length == 1)
			{
				this.behavior = components[0];
				return;
			}
			if (components.Length > 1)
			{
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i].Group == this.group.Value)
					{
						this.behavior = components[i];
						break;
					}
				}
				if (this.behavior == null)
				{
					this.behavior = components[0];
				}
			}
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x00198FC9 File Offset: 0x001971C9
		public virtual void fvb()
		{
			this.behavior = null;
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x00198FC9 File Offset: 0x001971C9
		public virtual void ijg()
		{
			this.behavior = null;
		}

		// Token: 0x04000FCA RID: 4042
		[Tooltip("The GameObject of the behavior tree that should be restarted. If null use the current behavior")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedGameObject behaviorGameObject;

		// Token: 0x04000FCB RID: 4043
		[Tooltip("The group of the behavior tree that should be restarted")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedInt group;

		// Token: 0x04000FCC RID: 4044
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private Behavior behavior;
	}
}
