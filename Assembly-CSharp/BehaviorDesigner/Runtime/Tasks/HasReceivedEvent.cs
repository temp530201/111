using System;
using <PrivateImplementationDetails>{C262EA84-21E4-4B23-A700-8E83515ED0CC};
using OPS.Obfuscator.Attribute;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x020002B7 RID: 695
	[TaskDescription("Returns success as soon as the event specified by eventName has been received.")]
	[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of the global Namespace obfuscation settings.")]
	public class HasReceivedEvent : Conditional
	{
		// Token: 0x06003766 RID: 14182 RVA: 0x0019C1A8 File Offset: 0x0019A3A8
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void ReceivedEvent(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x06003767 RID: 14183 RVA: 0x0019C1FD File Offset: 0x0019A3FD
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override TaskStatus OnUpdate()
		{
			if (!this.eventReceived)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x0019C20C File Offset: 0x0019A40C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void ReceivedEvent(object arg1, object arg2, object arg3)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
			if (this.storedValue3 != null && !this.storedValue3.IsNone)
			{
				this.storedValue3.SetValue(arg3);
			}
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x0019C284 File Offset: 0x0019A484
		public virtual void nkg()
		{
			if (!this.registered)
			{
				base.Owner.RegisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.RegisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = true;
			}
		}

		// Token: 0x0600376A RID: 14186 RVA: 0x0019C32B File Offset: 0x0019A52B
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnReset()
		{
			this.eventName = a.s();
		}

		// Token: 0x0600376B RID: 14187 RVA: 0x0019C33D File Offset: 0x0019A53D
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void ReceivedEvent(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x0019C366 File Offset: 0x0019A566
		private void dyw()
		{
			this.eventReceived = true;
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x0019C366 File Offset: 0x0019A566
		private void caa()
		{
			this.eventReceived = true;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x0019C370 File Offset: 0x0019A570
		public virtual void dur()
		{
			if (this.eventReceived)
			{
				base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = false;
			}
			this.eventReceived = false;
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x0019C420 File Offset: 0x0019A620
		private void eif(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x0019C478 File Offset: 0x0019A678
		public virtual void bcl()
		{
			if (!this.registered)
			{
				base.Owner.RegisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.RegisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = true;
			}
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x0019C520 File Offset: 0x0019A720
		public virtual void jtn()
		{
			base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
			this.eventReceived = false;
			this.registered = false;
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x0019C5C4 File Offset: 0x0019A7C4
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnEnd()
		{
			if (this.eventReceived)
			{
				base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = false;
			}
			this.eventReceived = false;
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x0019C1FD File Offset: 0x0019A3FD
		public virtual TaskStatus krv()
		{
			if (!this.eventReceived)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x0019C674 File Offset: 0x0019A874
		public virtual void jqg()
		{
			if (this.eventReceived)
			{
				base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = false;
			}
			this.eventReceived = false;
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x0019C366 File Offset: 0x0019A566
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private void ReceivedEvent()
		{
			this.eventReceived = true;
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x0019C1FD File Offset: 0x0019A3FD
		public virtual TaskStatus dld()
		{
			if (!this.eventReceived)
			{
				return TaskStatus.Failure;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x0019C724 File Offset: 0x0019A924
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnBehaviorComplete()
		{
			base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
			this.eventReceived = false;
			this.registered = false;
		}

		// Token: 0x06003778 RID: 14200 RVA: 0x0019C33D File Offset: 0x0019A53D
		private void las(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x0019C7C8 File Offset: 0x0019A9C8
		public virtual void fif()
		{
			base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
			base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
			this.eventReceived = false;
			this.registered = false;
		}

		// Token: 0x0600377B RID: 14203 RVA: 0x0019C366 File Offset: 0x0019A566
		private void dbi()
		{
			this.eventReceived = true;
		}

		// Token: 0x0600377C RID: 14204 RVA: 0x0019C33D File Offset: 0x0019A53D
		private void cco(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x0600377D RID: 14205 RVA: 0x0019C884 File Offset: 0x0019AA84
		public virtual void jpp()
		{
			if (this.eventReceived)
			{
				base.Owner.UnregisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.UnregisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = false;
			}
			this.eventReceived = false;
		}

		// Token: 0x0600377E RID: 14206 RVA: 0x0019C934 File Offset: 0x0019AB34
		private void ltp(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x0600377F RID: 14207 RVA: 0x0019C98C File Offset: 0x0019AB8C
		private void djj(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x06003780 RID: 14208 RVA: 0x0019C9E4 File Offset: 0x0019ABE4
		private void drp(object arg1, object arg2, object arg3)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
			if (this.storedValue3 != null && !this.storedValue3.IsNone)
			{
				this.storedValue3.SetValue(arg3);
			}
		}

		// Token: 0x06003781 RID: 14209 RVA: 0x0019C33D File Offset: 0x0019A53D
		private void knx(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x0019CA5C File Offset: 0x0019AC5C
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public override void OnStart()
		{
			if (!this.registered)
			{
				base.Owner.RegisterEvent(this.eventName.Value, new Action(this.ReceivedEvent));
				base.Owner.RegisterEvent<object>(this.eventName.Value, new Action<object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object>(this.eventName.Value, new Action<object, object>(this.ReceivedEvent));
				base.Owner.RegisterEvent<object, object, object>(this.eventName.Value, new Action<object, object, object>(this.ReceivedEvent));
				this.registered = true;
			}
		}

		// Token: 0x06003783 RID: 14211 RVA: 0x0019CB04 File Offset: 0x0019AD04
		private void frh(object arg1, object arg2)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
			if (this.storedValue2 != null && !this.storedValue2.IsNone)
			{
				this.storedValue2.SetValue(arg2);
			}
		}

		// Token: 0x06003784 RID: 14212 RVA: 0x0019C33D File Offset: 0x0019A53D
		private void iaq(object arg1)
		{
			this.ReceivedEvent();
			if (this.storedValue1 != null && !this.storedValue1.IsNone)
			{
				this.storedValue1.SetValue(arg1);
			}
		}

		// Token: 0x0400100B RID: 4107
		[Tooltip("The name of the event to receive")]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedString eventName = a.s();

		// Token: 0x0400100C RID: 4108
		[Tooltip("Optionally store the first sent argument")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable storedValue1;

		// Token: 0x0400100D RID: 4109
		[Tooltip("Optionally store the second sent argument")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable storedValue2;

		// Token: 0x0400100E RID: 4110
		[Tooltip("Optionally store the third sent argument")]
		[SharedRequired]
		[NotObfuscatedCause("Because of some type skipping settings.")]
		public SharedVariable storedValue3;

		// Token: 0x0400100F RID: 4111
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool eventReceived;

		// Token: 0x04001010 RID: 4112
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private bool registered;
	}
}
