using System;
using System.Text.RegularExpressions;

internal static class TcpIpVisaResource
{
    internal static string Normalize(string value)
    {
        if (String.IsNullOrEmpty(value)) throw new ArgumentException("Enter a VISA resource.");
        Match m = Regex.Match(value.Trim(),
            @"^TCPIP([0-9]*)::([a-z0-9_.-]+)(?:::(\w[\w.-]*))?::(INSTR|SOCKET)$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!m.Success || Uri.CheckHostName(m.Groups[2].Value) == UriHostNameType.Unknown)
            throw new ArgumentException("Enter a TCPIP VISA INSTR or SOCKET resource.");
        string board = m.Groups[1].Value;
        ushort boardNumber = 0;
        if (board.Length != 0 && !UInt16.TryParse(board, out boardNumber))
            throw new ArgumentException("Invalid TCPIP board number.");
        string part = m.Groups[3].Value;
        string type = m.Groups[4].Value.ToUpperInvariant();
        if (type == "SOCKET")
        {
            ushort port;
            if (!UInt16.TryParse(part, out port) || port == 0)
                throw new ArgumentException("SOCKET port must be 1 to 65535.");
            part = port.ToString();
        }
        else if (part.Length == 0) part = "inst0";
        return "TCPIP" + boardNumber.ToString() + "::" +
            m.Groups[2].Value.ToLowerInvariant() + "::" + part + "::" + type;
    }
}
