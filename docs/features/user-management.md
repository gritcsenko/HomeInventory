# User Management

Users register with an email and a password, and then log in. A new installation has no users.

This page is for developers who call the API. It shows what is available and how to log in.

## Overview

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

See [User registration](user-registration.md).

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
