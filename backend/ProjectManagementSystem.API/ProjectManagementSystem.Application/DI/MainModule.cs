using Autofac;

namespace ProjectManagementSystem.Application.DI
{
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.Load("ProjectManagementSystem.Application"))
                   .Where(t => t.Name.EndsWith("Service") || t.Name.EndsWith("Manager"))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();

        }
    }
}
