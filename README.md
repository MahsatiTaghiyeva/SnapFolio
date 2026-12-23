# SnapFolio

## Configure the administrator

The application creates the `Admin` role and configured admin user at startup.
Keep the account credentials out of `appsettings*.json` and source control.

For local development, set them in .NET User Secrets:

```sh
dotnet user-secrets set "AdminAccount:Email" "admin@example.com"
dotnet user-secrets set "AdminAccount:Password" "Use-a-unique-strong-password-1!"
```

Replace both sample values with credentials you control. User Secrets are stored
outside the project directory. For deployment, provide `AdminAccount__Email`
and `AdminAccount__Password` as protected environment secrets through the host's
secret manager. Do not put the production password in this file or in an
appsettings file.

Sign in at `/Identity/Account/Login`. The configured account is assigned the
`Admin` role; admin pages require that role. Public account registration is
restricted to signed-in users and does not grant the Admin role.
