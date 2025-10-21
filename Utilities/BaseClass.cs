using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReqnrollProject1.Utilities
{
    public class BaseClass
    {
        protected readonly IWebDriver driver;

        public BaseClass(IWebDriver driver)
        {
            this.driver = driver;
        }
    }
}
