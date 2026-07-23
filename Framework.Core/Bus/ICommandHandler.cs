namespace Framework.Core.Bus
{
    public interface ICommandHandler<TCommand>
    {
        void Handle(TCommand command);
    }
}