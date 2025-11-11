using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Shared
{
    public abstract class BaseBehavior
    {
        public abstract BaseResponse Execute(BaseRequest request);
    }
}
