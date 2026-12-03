# TopStock360 production deployment

The stack runs Website, Panel, API, PostgreSQL, MinIO, and Caddy on one server. Caddy terminates HTTPS and routes the public domains; PostgreSQL, MinIO, and application data are stored in named Docker volumes.

## Server prerequisites

- Install Docker Engine with the Compose plugin.
- Allow inbound TCP 22, 80, and 443.
- Add the deployment user to the `docker` group.
- Create the deployment directory and make the deployment user its owner.

Example deployment directory:

```bash
sudo mkdir -p /opt/store
sudo chown "$USER:$USER" /opt/store
```

## GitHub Actions configuration

Create an Actions environment named `production`.

Create these repository-level Actions variables under `Settings > Secrets and variables > Actions > Variables`:

- `SERVER_HOST`: server IP or SSH hostname
- `SERVER_PORT`: usually `22`
- `SERVER_USER`: non-root deployment user
- `DEPLOY_PATH`: usually `/opt/store`
- `WEBSITE_API_BASE_URL`: `https://api.topstock360.com/api`
- `WEBSITE_MINIO_BASE_URL`: `https://files.topstock360.com`
- `WEBSITE_PANEL_BASE_URL`: `https://panel.topstock360.com`
- `PANEL_API_BASE_URL`: `https://api.topstock360.com`
- `PANEL_MINIO_BASE_URL`: `https://files.topstock360.com`

Environment secrets:

- `SERVER_SSH_KEY`: private key accepted by the server
- `SERVER_KNOWN_HOSTS`: pinned SSH host key line
- `GHCR_USERNAME`: GitHub username owning the packages
- `GHCR_TOKEN`: classic PAT with `read:packages`
- `PRODUCTION_ENV`: full contents based on `.env.example`

Create the secrets under the `production` environment. Add the Kavenegar API key to `PRODUCTION_ENV` based on `.env.example`; do not create it as a Docker build argument. Generate dotenv-safe application secrets with `openssl rand -hex 32`. If the PostgreSQL volume already contains data, changing `POSTGRES_PASSWORD` in `PRODUCTION_ENV` does not change the existing database role password; rotate that role inside PostgreSQL first.

Generate `SERVER_KNOWN_HOSTS` from a trusted network and verify its fingerprint before saving it:

```bash
ssh-keyscan -p 22 your-server.example.com
```

After the first push, all three workflows run because all deployment files are new. Later pushes only publish the service whose directory changed. Infrastructure changes under `deploy/` intentionally publish all services.

The public services are available at:

- Website: `https://topstock360.com`
- Panel: `https://panel.topstock360.com`
- API: `https://api.topstock360.com`
- API health: `https://api.topstock360.com/health`
- Public files: `https://files.topstock360.com`

Caddy obtains and renews Let's Encrypt certificates automatically. The Website, Panel, and API host ports bind only to loopback. MinIO remains available directly on ports `9000` and `9001` for remote administration and is also routed through `https://files.topstock360.com`.
