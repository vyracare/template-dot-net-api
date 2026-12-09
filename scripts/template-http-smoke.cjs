const crypto = require('node:crypto');
const key = 'synthetic-only-template-test-key-123456789';
function token(tenant, complete = true) {
  const encode = value => Buffer.from(JSON.stringify(value)).toString('base64url');
  const now = Math.floor(Date.now() / 1000);
  const payload = { sub: 'synthetic-user', iss: 'synthetic-issuer', aud: 'synthetic-audience', exp: now + 600, tenant_id: tenant };
  if (complete) { payload.membership_id = 'synthetic-membership'; payload.tenant_role = 'admin'; }
  const content = `${encode({alg:'HS256',typ:'JWT'})}.${encode(payload)}`;
  return `${content}.${crypto.createHmac('sha256', key).update(content).digest('base64url')}`;
}
async function request(path, bearer, method = 'GET', body) {
  const headers = {};
  if (bearer) headers.authorization = `Bearer ${bearer}`;
  if (body) headers['content-type'] = 'application/json';
  const response = await fetch(`http://127.0.0.1:51878${path}`, {method, headers, body: body && JSON.stringify(body)});
  const text = await response.text();
  return { status: response.status, body: text && JSON.parse(text) };
}
(async () => {
  const path = '/api/[table-route-generic]';
  let ready = false;
  for (let i = 0; i < 40; i++) {
    try { await request(path); ready = true; break; } catch { await new Promise(r => setTimeout(r, 500)); }
  }
  if (!ready) throw Error('API did not start');
  const assert = (condition, label) => { if (!condition) throw Error(label); };
  const a = token('tenant-a'), b = token('tenant-b');
  assert((await request(path)).status === 401, 'anonymous access');
  assert((await request(path, token('tenant-a', false))).status === 403, 'incomplete context');
  const created = await request(path, a, 'POST', { name: 'synthetic-a', isActive: true });
  assert(created.status === 201 && created.body.id, `create: ${created.status}`);
  assert((await request(`${path}/${created.body.id}`, a)).status === 200, 'own record');
  assert((await request(`${path}/${created.body.id}`, b)).status === 404, 'cross-tenant record');
  const list = await request(path, b);
  assert(list.status === 200 && Array.isArray(list.body) && list.body.length === 0, 'cross-tenant list');
  console.log('HTTP tenant isolation smoke passed');
})().catch(error => { console.error(error.message); process.exitCode = 1; });
