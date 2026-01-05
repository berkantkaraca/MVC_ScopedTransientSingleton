
namespace MVC_ScopedTransientSingleton.Services
{
    public class OperationService : ISingletonService,ITransientService, IScopedService
    {

        private Guid _id;

        public OperationService()
        {
            _id = Guid.NewGuid();//23b
        }


        public Guid GetGuid()
        {
           return _id;
        }
    }
}
