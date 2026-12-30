// <copyright file="SharesControllerTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Shares.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using slskd.Shares;
using slskd.Shares.API;
using Xunit;

public class SharesControllerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Rescan_WhenBusy_ReturnsConflict(bool throwsSynchronously)
    {
        var service = new Mock<IShareService>();
        var scan = service.Setup(s => s.ScanAsync());
        var error = new ShareScanInProgressException();
        if (throwsSynchronously)
        {
            scan.Throws(error);
        }
        else
        {
            scan.Returns(Task.FromException(error));
        }

        var controller = new SharesController(service.Object, NullLogger<SharesController>.Instance);
        Assert.IsType<ConflictObjectResult>(controller.RescanSharesAsync());
        service.Verify(s => s.ScanAsync(), Times.Once);
    }

    [Fact]
    public void Rescan_WhenAccepted_ReturnsImmediately()
    {
        var service = new Mock<IShareService>();
        var scan = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        service.Setup(s => s.ScanAsync()).Returns(scan.Task);
        var controller = new SharesController(service.Object, NullLogger<SharesController>.Instance);
        try
        {
            Assert.IsType<OkResult>(controller.RescanSharesAsync());
        }
        finally
        {
            scan.SetResult();
        }
    }

    [Fact]
    public void Get_TrimsIdBeforeLookup()
    {
        var share = new Share("C:\\music")
        {
            Id = "share-1",
        };

        var service = new Mock<IShareService>();
        service.SetupGet(s => s.Hosts).Returns(new[] { new Host("local", new[] { share }) });

        var controller = new SharesController(service.Object, NullLogger<SharesController>.Instance);

        var result = controller.Get(" share-1 ");

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Share>(ok.Value);
        Assert.Equal("share-1", returned.Id);
    }

    [Fact]
    public async Task BrowseShare_WithBlankId_ReturnsBadRequest()
    {
        var controller = new SharesController(Mock.Of<IShareService>(), NullLogger<SharesController>.Instance);

        var result = await controller.BrowseShare("   ");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
