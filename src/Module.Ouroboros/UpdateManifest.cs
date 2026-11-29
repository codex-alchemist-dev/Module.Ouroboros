namespace Cdax.Ouroboros;

/// <summary>
/// One release offered by an update feed. The feed is untrusted until the package hash and the signature both
/// check out (see <see cref="UpdateVerifier"/>).
/// </summary>
/// <param name="Version">The SemVer string of the release, as the publisher built it.</param>
/// <param name="PackageUrl">Where to download the package. Must be HTTPS, or HTTP on loopback.</param>
/// <param name="Sha256Hex">Hex SHA-256 of the package bytes.</param>
/// <param name="Signature">Signature over the package bytes, made with the publisher's signing key.</param>
public sealed record UpdateManifest(string Version, Uri PackageUrl, string Sha256Hex, byte[] Signature);
