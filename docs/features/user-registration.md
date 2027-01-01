# User registration

New users register with an email and a password. Registration does not require an access token. To get one, the new user [logs in](user-management.md#logging-in).

This page is for developers who call the API. The feature was planned in [#287](https://github.com/gritcsenko/HomeInventory/issues/287). For the other things that users can do, see [User management](user-management.md).

## API

- Endpoint: `POST /api/users/manage/register`
- Body:

    ```json
    {
        "email": "e-mail@server.org",
        "password": "Correct-Horse-7"
    }
    ```

The password has at least 8 characters and contains at least one digit, one uppercase letter, one lowercase letter and one other character, such as a hyphen.

| Response | When |
| :--- | :--- |
| `200 OK` | The user is registered |
| `400 Bad Request` | The email or the password is missing or not valid, or the body has unknown or repeated properties |
| `409 Conflict` | A user with this email exists |

A successful response contains the ID of the new user:

```json
{
    "userId": "01MB2DM405KHM0YYC4NMQWB06V"
}
```

Errors are returned as [problem details](https://www.rfc-editor.org/rfc/rfc9457).

The [architecture page](../architecture/README.adoc#user-registration) shows how the request flows through the application.
