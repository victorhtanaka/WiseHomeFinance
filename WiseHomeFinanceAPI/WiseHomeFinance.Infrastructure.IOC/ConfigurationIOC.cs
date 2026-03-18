using Autofac;
using WiseHomeFinance.Application;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Infrastructure.Data.Repositories;
using WiseHomeFinance.Services;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Infrastructure.IOC
{
    // Centraliza o registro de dependências da aplicação no contêiner Autofac.
    public class ConfigurationIOC
    {
        // Registra serviços de aplicação, serviços de domínio e repositórios.
        public static void Load(ContainerBuilder builder)
        {
            // Camada Application
            builder.RegisterType<PersonApplicationService>().As<IPersonApplicationService>();
            builder.RegisterType<CategoryApplicationService>().As<ICategoryApplicationService>();
            builder.RegisterType<TransactionApplicationService>().As<ITransactionApplicationService>();

            // Camada Services (regras de negócio)
            builder.RegisterType<PersonService>().As<IPersonService>();
            builder.RegisterType<CategoryService>().As<ICategoryService>();
            builder.RegisterType<TransactionService>().As<ITransactionService>();

            // Camada Infrastructure (acesso a dados)
            builder.RegisterType<PersonRepository>().As<IPersonRepository>();
            builder.RegisterType<CategoryRepository>().As<ICategoryRepository>();
            builder.RegisterType<TransactionRepository>().As<ITransactionRepository>();
        }
    }
}
