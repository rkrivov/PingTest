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
                    PingReply? reply = null;
                    IPStatus lastStatus = IPStatus.Unknown;
                    bool success = false;

                    double totalRoundtripTime = 0.0;
                    double avgRoundtripTime = 0.0;
                    double countRoundtripTime = 0.0;
                    int errors = 0;

                    for (int attemptIdx = 0; attemptIdx < 8; attemptIdx++)
                    {
                        reply = await ping.SendPingAsync(hostNameOrAddress, 15000);
                        
                        lastStatus = reply?.Status ?? IPStatus.Unknown;

                        if (lastStatus == IPStatus.Success)
                        {
                            countRoundtripTime += 1.0;
                            totalRoundtripTime += reply?.RoundtripTime ?? 0.0;
                        }
                        else
                        {
                            errors++;
                        }
                    }

                    StringBuilder stringBuilder = new();

                    if (countRoundtripTime > 0)
                    {
                        avgRoundtripTime = totalRoundtripTime / countRoundtripTime;

                        stringBuilder.Append($"Response delay: {avgRoundtripTime:f2} ms.");
                    }                    

                    switch (lastStatus)
                    {
                        case IPStatus.Success:                           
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

                    if (lastStatus != IPStatus.Success)
                    {
                        stringBuilder.Append($" Last status: {lastStatus}.");
                    }

                    if (errors > 0)
                    {
                        stringBuilder.Append($" {errors} error(s).");
                    }

                    if (success)
                    {
                        return Result<string>.Success(stringBuilder.ToString());
                    }

                    return Result<string>.Failure(stringBuilder.ToString());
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
