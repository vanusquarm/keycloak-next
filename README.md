# Next.js + .NET 8 + Keycloak PKCE & mTLS Demo

This project demonstrates a production-grade authentication flow using Keycloak. It features a Next.js frontend using Auth.js (NextAuth) with PKCE and a .NET 8 Web API that performs machine-to-machine calls via mTLS.

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)

## Step 1: Start Keycloak

Run the infrastructure:
    docker-compose up -d

Keycloak will be available at `http://localhost:8080` (Admin: `admin` / `admin`).

## Step 2: Configure Keycloak

1.  Login to Keycloak Admin Console.
2.  Create a **Realm** named `my-realm`.
3.  **Frontend Client**:
    -   Create Client: `frontend-client`.
    -   Client Type: OpenID Connect.
    -   Capability Config: Authentication: On, Authorization: Off.
    -   Authentication Flow: Standard Flow, PKCE.
    -   Redirect URIs: `http://localhost:3000/*`.
    -   Web Origins: `http://localhost:3000`.
4.  **Backend Client (for mTLS)**:
    -   Create Client: `backend-client`.
    -   Access Type: Confidential.
    -   Service Accounts: Enabled.
    -   Client Authenticator: `X509 Certificate`.
    -   Subject DN: Needs to match your generated certificate (e.g., `CN=backend-client`).
5.  **Create a User**:
    -   Create a test user in `my-realm` and set a password in the 'Credentials' tab.

## Step 3: Setup mTLS Certificates (Manual Step)

To enable mTLS between the .NET Backend and Keycloak:
1.  Generate a self-signed certificate:
    `openssl req -x509 -newkey rsa:4096 -keyout key.pem -out cert.pem -days 365 -nodes -subj "/CN=backend-client"`
2.  Export to PFX:
    `openssl pkcs12 -export -out backend-client.pfx -inkey key.pem -in cert.pem`
3.  Place `backend-client.pfx` in `BackendAPI/certs/`.

## Step 4: Run the Backend

    cd BackendAPI
    dotnet restore
    dotnet run

The API will start on `http://localhost:5000` (check `Properties/launchSettings.json`).

## Step 5: Run the Frontend

    cd frontend-nextjs
    npm install
    npm run dev

The app will start on `http://localhost:3000`.

## Architecture Explanation

### Frontend (Next.js)
-   **PKCE Flow**: Secured via `next-auth`, which handles the code exchange and session management server-side.
-   **Refresh Token Rotation**: Implemented in `authOptions.ts` to ensure users stay logged in without manual re-auth until the refresh token expires.
-   **Axios Interceptor**: Automatically attaches the current `accessToken` to outgoing API requests to the .NET backend.

### Backend (.NET 8)
-   **JWT Bearer**: Validates the tokens issued by Keycloak.
-   **mTLS Client**: The `KeycloakMtlsService` uses a custom `HttpClientHandler` to attach an X509 certificate. Keycloak validates this certificate when the backend requests a service-account token.
-   **Secure Endpoints**: `GetUserInfo` demonstrates user-level access; `GetAdminData` demonstrates system-level (mTLS) access.

## Troubleshooting

-   **CORS Errors**: Ensure the `Web Origins` in Keycloak are set to `http://localhost:3000`.
-   **SSL Errors**: The backend is configured to ignore SSL errors for `localhost` Keycloak in the `MtlsHttpClientHandler` for development ease.
-   **Issuer Mismatch**: Ensure `KEYCLOAK_ISSUER` in `.env.local` matches the Keycloak authority exactly (no trailing slash).
