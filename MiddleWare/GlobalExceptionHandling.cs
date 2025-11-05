using Logisticstask.Models.Dtos;

namespace Logisticstask.MiddleWare
{
    public class GlobalExceptionHandling:IMiddleware
    {

        private readonly ILogger<GlobalExceptionHandling> _logger;
        public GlobalExceptionHandling(ILogger<GlobalExceptionHandling> logger)
        {
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context,RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ArgumentException ex)
            
                {
                _logger.LogError(ex, "error fromArgumentException");

                    await context.Response.WriteAsJsonAsync(new ResponseDto<string> { Message = ex.Message, statuscode = 400 });
                }
            catch (KeyNotFoundException ex)
            
                {
                _logger.LogError(ex, "error KeyNotFoundException");
                await context.Response.WriteAsJsonAsync(new ResponseDto<string> { Message = ex.Message, statuscode = 404 });
                }
            
        
                
                catch (Exception ex)

            {
                _logger.LogError(ex, "error internal server error");
                await context.Response.WriteAsJsonAsync(new ResponseDto<string> { Message = ex.Message,statuscode=500 });
            }
        }
            
    }
}
