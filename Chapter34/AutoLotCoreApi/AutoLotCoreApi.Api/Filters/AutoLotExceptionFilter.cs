using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;

namespace AutoLotCoreApi.Api.Filters
{
    public class AutoLotExceptionFilter : IExceptionFilter
    {
        readonly bool IsDevelopment;

        public AutoLotExceptionFilter(IHostingEnvironment hostingEnvironment)
        {
            IsDevelopment = hostingEnvironment.IsDevelopment();
        }

        public void OnException(ExceptionContext context)
        {
            Exception ex = context.Exception;
            string stackTrace = IsDevelopment ? ex.StackTrace : string.Empty;
            IActionResult actionResult;
            string message = ex.Message;
            if (ex is DbUpdateConcurrencyException)
            {
                // Возвратить код 400.
                if (!IsDevelopment)
                    message = "При обновлении базы данных возникла ошибка. Запись была изменена другим пользователем.";

                actionResult = new BadRequestObjectResult(new { Error = "Проблема параллелизма.", Message = message, StackTrace = stackTrace });
            }
            else
            {
                if (!IsDevelopment)
                    message = "Возникла неизвестная ошибка. Повторите действие.";

                actionResult = new ObjectResult(new { Error = "Ошибка общего характера.", Message = message, StackTrace = stackTrace })
                {
                    StatusCode = 500
                };
            }
            context.Result = actionResult;
        }
    }
}
