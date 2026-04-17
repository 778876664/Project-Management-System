using Autofac;
using Logix.Application.Common;
using ProjectManagementSystem.Application.Interfaces.IRepositories;
using ProjectManagementSystem.Infrastructure.Repositories;

namespace ProjectManagementSystem.Infrastructure.DI
{
    public class MainModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            //builder.RegisterType<MainRepositoryManager>().As<IMainRepositoryManager>().InstancePerLifetimeScope();
            builder.RegisterGeneric(typeof(QueryRepository<>)).As(typeof(IQueryRepository<>));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>();
            //builder.RegisterType<SessionHelper>().As<ISessionHelper>().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(AppDomain.CurrentDomain.Load("ProjectManagementSystem.Infrastructure"))
                   .Where(t => t.Name.EndsWith("Repository") || t.Name.EndsWith("Manager"))
                   .AsImplementedInterfaces()
                   .InstancePerLifetimeScope();
        }
    }
}
