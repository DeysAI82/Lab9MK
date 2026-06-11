using System;
using System.Collections.Generic;
using System.Text;

namespace Lab9MK.Services.Navigation
{
    public interface INavigationService
    {
        TViewModel NavigateTo<TViewModel>();
    }
}
