using Microsoft.Toolkit.Uwp.Notifications;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace PingTest.Utils
{
    internal static class Helper
    {
        internal static void ShowToast(string caption, string message)
        {
            // Requires Microsoft.Toolkit.Uwp.Notifications NuGet package version 7.0 or greater
            new ToastContentBuilder()
                // .AddArgument("action", "viewConversation")
                // .AddArgument("conversationId", 9813)
                .AddText(caption)
                .AddText(message)
                .Show(); // Not seeing the Show() method? Make sure you have version 7.0, and if you're using .NET 6 (or later), then your TFM must be net6.0-windows10.0.17763.0 or greater

        }

        internal static void ShowToast(string message)
        {
            new ToastContentBuilder()
                // .AddArgument("action", "viewConversation")
                // .AddArgument("conversationId", 9813)
                // .AddText(caption)
                .AddText(message)
                .Show(); // Not seeing the Show() method? Make sure you have version 7.0, and if you're using .NET 6 (or later), then your TFM must be net6.0-windows10.0.17763.0 or greater
        }

        internal static string GetIPStatusText(IPStatus status)
        {
            switch (status)
            {
                case IPStatus.Unknown:
                    return "The ICMP echo request failed for an unknown reason.";

                case IPStatus.Success:
                    return "The ICMP echo request succeeded";

                case IPStatus.DestinationNetworkUnreachable: 
                    return "The ICMP echo request failed because the network that contains the destination computer is not reachable.";
                
                case IPStatus.DestinationHostUnreachable: 
                    return "The ICMP echo request failed because the destination computer is not reachable.";
                
                //case IPStatus.DestinationProhibited: 
                //    return "The ICMPv6 echo request failed because contact with the destination computer is administratively prohibited. This value applies only to IPv6.";

                case IPStatus.DestinationProtocolUnreachable:
                    return "The ICMP echo request failed because the destination computer that is specified in an ICMP echo message is not reachable, because it does not support the packet's protocol.";
                
                case IPStatus.DestinationPortUnreachable: 
                    return "The ICMP echo request failed because the port on the destination computer is not available.";
                
                case IPStatus.NoResources: 
                    return "The ICMP echo request failed because of insufficient network resources.";
                
                case IPStatus.BadOption: 
                    return "The ICMP echo request failed because it contains an invalid option.";
                
                case IPStatus.HardwareError: 
                    return "The ICMP echo request failed because of a hardware error.";
                
                case IPStatus.PacketTooBig: 
                    return "The ICMP echo request failed because the packet containing the request is larger than the maximum transmission unit (MTU) of a node (router or gateway) located between the source and destination.";
                
                case IPStatus.TimedOut: 
                    return "The ICMP echo Reply was not received within the allotted time.";
                
                case IPStatus.BadRoute: 
                    return "The ICMP echo request failed because there is no valid route between the source and destination computers.";
                
                case IPStatus.TtlExpired: 
                    return "The ICMP echo request failed because its Time to Live (TTL) value reached zero, causing the forwarding node (router or gateway) to discard the packet." ;
                
                case IPStatus.TtlReassemblyTimeExceeded: 
                    return "The ICMP echo request failed because the packet was divided into fragments for transmission and all of the fragments were not received within the time allotted for reassembly.";
                
                case IPStatus.ParameterProblem: 
                    return "The ICMP echo request failed because a node (router or gateway) encountered problems while processing the packet header.";
                
                case IPStatus.SourceQuench: 
                    return "The ICMP echo request failed because the packet was discarded.";
                
                case IPStatus.BadDestination: 
                    return "The ICMP echo request failed because the destination IP address cannot receive ICMP echo requests or should never appear in the destination address field of any IP datagram.";
                
                case IPStatus.DestinationUnreachable: 
                    return "The ICMP echo request failed because the destination computer that is specified in an ICMP echo message is not reachable; the exact cause of problem is unknown.";
                
                case IPStatus.TimeExceeded: 
                    return "The ICMP echo request failed because its Time to Live (TTL) value reached zero, causing the forwarding node (router or gateway) to discard the packet.";
                
                case IPStatus.BadHeader: 
                    return "The ICMP echo request failed because the header is invalid.";
                
                case IPStatus.UnrecognizedNextHeader: 
                    return "The ICMP echo request failed because the Next Header field does not contain a recognized value.";
                
                case IPStatus.IcmpError: 
                    return "The ICMP echo request failed because of an ICMP protocol error.";
                
                case IPStatus.DestinationScopeMismatch:
                    return "The ICMP echo request failed because the source address and destination address that are specified in an ICMP echo message are not in the same scope.";
            }

            return string.Empty;
        }
    }
}
