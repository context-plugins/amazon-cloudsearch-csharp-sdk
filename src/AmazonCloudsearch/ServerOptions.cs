using AmazonCloudsearch.Servers;

namespace AmazonCloudsearch;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
