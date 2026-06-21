using BankingApp.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Application.Shared
{

    public interface INotification
    {
        Task<ResponseService<object>> SendAsync(string message);
    }
}

