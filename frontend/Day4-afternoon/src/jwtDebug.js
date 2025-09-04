export function decodeBase64Url(str) {
  // from RFC 7515
  str = str.replace(/-/g, "+").replace(/_/g, "/");
  const pad = str.length % 4;
  if (pad) str += "====".slice(pad);
  try {
    return atob(str);
  } catch {
    return "";
  }
}

export function decodeJwt(token) {
  if (!token) return null;
  const parts = token.split(".");
  if (parts.length !== 3) return null;
  try {
    const payload = JSON.parse(decodeBase64Url(parts[1]));
    return payload;
  } catch {
    return null;
  }
}

export function isExpired(token) {
  const p = decodeJwt(token);
  if (!p?.exp) return null; // unknown
  const now = Math.floor(Date.now() / 1000);
  return now >= Number(p.exp);
}
