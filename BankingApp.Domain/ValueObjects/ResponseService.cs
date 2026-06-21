using BankingApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Domain.ValueObjects
{
    public class ResponseService<T>
    {
        public int Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ResponseService<T> Success(string message, T? data = default)
        {
            return new ResponseService<T>
            {
                Status = (int)ResponseStatus.Success,
                Message = message,
                Data = data
            };
        }

        public static ResponseService<T> Failed(string message, T? data = default)
        {
            return new ResponseService<T>
            {
                Status = (int)ResponseStatus.Failed,
                Message = message,
                Data = data
            };
        }

        public static ResponseService<T> Info(string message, T? data = default)
        {
            return new ResponseService<T>
            {
                Status = (int)ResponseStatus.Info,
                Message = message,
                Data = data
            };
        }
    }
}
