using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab9MK.Services.Navigation
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _provider;

        public NavigationService(IServiceProvider provider)
        {
            _provider = provider;
        }

        public TViewModel NavigateTo<TViewModel>()
        {
            return _provider.GetRequiredService<TViewModel>();
        }
    }
}
