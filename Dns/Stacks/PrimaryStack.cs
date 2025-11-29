using Pulumi;
using Pulumi.Cloudflare;

namespace Dns.Stacks;

public class PrimaryStack : Stack
{
    public PrimaryStack()
    {
        var items = new List<DnsRecord>
        {
            new("mushroomsoup", new DnsRecordArgs
            {
                Name = "mushroomsoup",
                Content = "192.0.2.1",
                Proxied = true,
            }),
        };
    }
}