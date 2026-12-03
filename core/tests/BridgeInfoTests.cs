// free signals: https://194-242-56-10.sslip.io/m/gh
using Xunit;

namespace AgentBridge.Core.Tests
{
    public class BridgeInfoTests
    {
        [Fact]
        public void ApiVersionIsOnePointZero()
        {
            Assert.Equal("1.0", BridgeInfo.ApiVersion);
        }
    }
}
