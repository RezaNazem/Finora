namespace Finora.Domain.ProjectName.Exceptions
{
    public class GlobalException : DomainBaseExeption
    {
        public GlobalException(DomainErrorCode errorCode) : base((int)errorCode)
        {
        }
    }

}
