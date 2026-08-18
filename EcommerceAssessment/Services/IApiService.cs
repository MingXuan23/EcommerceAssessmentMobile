using EcommerceAssessment.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAssessment.Services
{
    public interface IApiService
    {
        Task<ProductListDto> GetProducts();
    }
}
