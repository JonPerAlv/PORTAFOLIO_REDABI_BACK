using Microsoft.AspNetCore.Mvc;

namespace REDABI.Utility
{
    public class ResponseHelper
    {
        public static IActionResult GetErrorResponse(Exception ex)
        {
            return new OkObjectResult(new Response<bool>
            {
                status = false,
                msg = ex.Message
            });
        }

        public static IActionResult GetSuccessResponse<T>(T value, string msg = "")
        {
            return new OkObjectResult(new Response<T>
            {
                status = true,
                value = value,
                msg = msg
            });
        }

        public static IActionResult GetErrorValidacion(string message)
        {
            return new OkObjectResult(new Response<bool>
            {
                status = true,
                msg = message
            }); ;
        }
    }
}
