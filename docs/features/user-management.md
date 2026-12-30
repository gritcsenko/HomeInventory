# User Management

This feature is to support the user management.

## Overview

After initial deployment system will have no users. We need to have a way to add a user to the empty system.
After we have users we need to have the ability to login, logoff, update, and remove users from the system.

| Ability | Status |
| :--- | :--- |
| [Register a user](user-registration.md) | Available |
| [Log in](#logging-in) | Available |
| Log off | Not implemented |
| Update a user | Not implemented |
| Remove a user | Not implemented |

### API

| Endpoint | Purpose |
| :--- | :--- |
| `POST /api/users/manage/register` | Register a user |
| `POST /api/authentication/login` | Log in |

### Registering users

Details described in [user-registration.md](user-registration.md)

### Logging in

- Endpoint: `POST /api/authentication/login`
- Body:

    ```json
    {
        "email": "e-mail@server.org",
        "password": "Correct-Horse-7"
    }
    ```

| Response | When |
| :--- | :--- |
| `200 OK` | The email and the password match a registered user |
| `400 Bad Request` | The email or the password is missing, or the email is not valid |
| `403 Forbidden` | No user has this email, or the password is wrong |

A successful response contains the ID of the user and an access token:

```json
{
    "id": "01MB2DM405KHM0YYC4NMQWB06V",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Send the token with each request to an endpoint that requires a user:

```http
Authorization: Bearer <token>
```

The token expires after 10 minutes, or after 1 hour in the `Development` environment. The `JwtOptions:Expiry` setting changes this. Log in again to get a new token.
