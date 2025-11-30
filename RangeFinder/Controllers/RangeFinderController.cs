using Microsoft.AspNetCore.Mvc;
using RangeFinder.DTO.Requests;
using RangeFinder.Exceptions;
using System.Net;
//using System.Web.Http;

namespace RangeFinder.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RangeFinderController : ControllerBase
    {
        private readonly ILogger<RangeFinderController> _logger;

        public RangeFinderController(ILogger<RangeFinderController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public double FindDistance([FromBody] FindDistanceRequest request)
        {
                var firstPoint = request.firstPoint.ToDomainModel();
                var secondPoint = request.secondPoint.ToDomainModel();
                return firstPoint.GetDistance(secondPoint);
        }
    }
}
