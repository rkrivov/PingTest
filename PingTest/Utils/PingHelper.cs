using PingTest.Results;
using System.Net.NetworkInformation;
using System.Text;

namespace PingTest.Utils
{
    public static class PingHelper
    {
        async public static Task<Result<string>> CheckPingAsync(string hostNameOrAddress)
        {
            if (string.IsNullOrEmpty(hostNameOrAddress))
            {
                return Result<string>.Failure(new ArgumentNullException(nameof(hostNameOrAddress)));
            }

            using (var ping = new Ping())
            {
                try
                {
                    bool success = false;
                    PingReply reply = await ping.SendPingAsync(hostNameOrAddress, 15000);
                        
                    StringBuilder stringBuilder = new();

                    switch (reply.Status)
                    {
                        case IPStatus.Success:
                            stringBuilder.Append($"RoundTrip time: {reply.RoundtripTime} ms. ");
                            stringBuilder.Append($"Time to live: {reply.Options?.Ttl ?? 0} ms. ");

                            success = true;
                            break;

                        case IPStatus.TimedOut:
                            stringBuilder.Append("Time out.");
                            break;

                        case IPStatus.DestinationHostUnreachable:
                            stringBuilder.Append("Destination host unreachable.");
                            break;

                        case IPStatus.DestinationNetworkUnreachable:
                            stringBuilder.Append("Destination network unreachable.");
                            break;

                        case IPStatus.DestinationPortUnreachable:
                            stringBuilder.Append("Destination port unreachable.");
                            break;

                        case IPStatus.DestinationProhibited:
                            stringBuilder.Append("Destination prohibited.");
                            break;

                        case IPStatus.BadDestination:
                            stringBuilder.Append("Bad destination.");
                            break;

                        case IPStatus.IcmpError:
                            stringBuilder.Append("Icmp error.");
                            break;

                        case IPStatus.BadHeader:
                            stringBuilder.Append("Bad header.");
                            break;
                    }

                    if (success)
                    {
                        return Result<string>.Success(stringBuilder.ToString().Trim());
                    }

                    return Result<string>.Failure($"ERROR: {stringBuilder.ToString().Trim()}");
                }
                catch (Exception exception)
                {
                    return Result<string>.Failure(exception);
                }
            }
        }
        async public static Task CheckPingAsync(string hostNameOrAddress, Action<bool, string>? action)
        {
            var result = await CheckPingAsync(hostNameOrAddress);

            if (result.IsSuccess)
            {
                action?.Invoke(true, result?.Data ?? string.Empty);
            }
            else
            {

                action?.Invoke(true, !string.IsNullOrEmpty(result.Data) ? result.Data : result.Message);
            }
        }
    }
}
