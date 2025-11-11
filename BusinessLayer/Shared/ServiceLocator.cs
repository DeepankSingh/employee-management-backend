using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Shared
{
    public class ServiceLocator
    {
        public BaseResponse Execute(BaseRequest request)
        {
            Type classType = Type.GetType(request.BehaviorType);
            BaseBehavior instance = (BaseBehavior)Activator.CreateInstance(classType);
            BaseResponse responseObj = instance.Execute(request);

            return responseObj;
        }

    }
}
