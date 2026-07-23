using Framework.Core.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Framework.Core.Bus
{
    public class Bus : ICommandBus
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IUnitOfWork _unitOfWork;

        public Bus(IServiceProvider serviceProvider,IUnitOfWork unitOfWork)
        {
            this.serviceProvider = serviceProvider;
            _unitOfWork = unitOfWork;
        }

        public void Send<TCommand>(TCommand command) where TCommand : ICommand

        {
            var handler = serviceProvider.GetService<ICommandHandler<TCommand>>();
            try
            {
                _unitOfWork.BeginTransaction();

                handler.Handle(command);
                _unitOfWork.Commit();
            }
            catch (Exception e)
            {
                _unitOfWork.Rollback();
                throw;
            }

        }
    }
}