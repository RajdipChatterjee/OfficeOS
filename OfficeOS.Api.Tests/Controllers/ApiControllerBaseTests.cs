using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace OfficeOS.Api.Tests.Controllers
{
    public class ApiControllerBaseTests
    {
        [Fact]
        public void RemoteIpAddress_ShouldReturnRemoteIpAddress()
        {
            // Arrange
            var context = new DefaultHttpContext();

            var expectedIpAddress = IPAddress.Parse("192.168.1.10");

            context.Connection.RemoteIpAddress = expectedIpAddress;

            var controller = new TestApiController
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = context
                }
            };

            // Act
            var result = controller.GetRemoteIpAddress();

            // Assert
            Assert.Equal(expectedIpAddress, result);
        }
    }
}
