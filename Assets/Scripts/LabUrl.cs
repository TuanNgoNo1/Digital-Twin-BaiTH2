using System;
using UnityEngine;

/// Đổi địa chỉ lab thành địa chỉ theo trang đang chạy (http hoặc https).
public static class LabUrl
{
    private const string LegacyCameraHost = "unacquiescent-quiana-excepable.ngrok-free.dev";

    public static readonly string FallbackOrigin =
        new Uri(PLCController_v2.DefaultPiBaseUrl).GetLeftPart(UriPartial.Authority);

    public static string Origin()
    {
        if (!string.IsNullOrWhiteSpace(Application.absoluteURL) &&
            Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out Uri u) &&
            (u.Scheme == "http" || u.Scheme == "https"))
            return u.Scheme + "://" + u.Authority;
        return FallbackOrigin;   // Unity Editor
    }

    public static string Resolve(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        string v = value.Trim();

        if (Uri.TryCreate(v, UriKind.Absolute, out Uri legacyUrl) &&
            legacyUrl.Host.Equals(LegacyCameraHost, StringComparison.OrdinalIgnoreCase))
            return Origin() + "/cam1/snapshot.jpg";

        if (v.StartsWith(FallbackOrigin, StringComparison.OrdinalIgnoreCase))
            v = v.Substring(FallbackOrigin.Length);
        return v.StartsWith("/") ? Origin() + v : v;
    }
}
