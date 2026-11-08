# BuyMyHouse - Submission for CLC Azure Functions Assignment

Run `docker compose up -d` to start SQL Server 2022 Developer. The `db-init`
service waits for SQL Server, then runs `init.sql` to create the `mortgages`
database, application login, tables, and five sample houses. Check initialization
with `docker compose logs db-init` before starting the function apps.

All seven function apps use `SqlServerConnectionString` in their included
`local.settings.json` files, connecting to `localhost,1433` as `mortgage_backend`.
The included passwords and `TrustServerCertificate=True` are for local development.
For deployment, set `SqlServerConnectionString` in each function app's settings.

Existing PostgreSQL data is not migrated. To reset the local SQL Server database,
run `docker compose down` followed by `docker compose up -d`; the initializer
will create and seed a fresh database.

## Overview of the functions in this repo

|Function Name                      |Function Trigger             |
|-----------------------------------|-----------------------------|
|CollectEligibleApplications        |Timer (08:00 daily)          |
|CollectPendingApplications         |Timer (00:00 daily)          |
|EmailSender                        |Queue (unsent-emails)        |
|ProcessMortgageApplication         |Queue (pending-applications) |
|QueryAvailableHouses               |HTTP                         |
|QueryMortgageApplication           |HTTP                         |
|SubmitMortgageApplication          |HTTP                         |

## CQRS and Mediator

DB operations follow: Function -> Mediator -> command/query handler -> ORM.

Queries perform reads without mutation. Commands perform mutations on the data.

The collectors publish to the Azure queues `pending-applications` and
`unsent-emails`. Their consumers dispatch the processing command and
notification lookup query respectively. The processing command loads the
application and saves its result and processed flag together.

## Email application links

A SMTP server or some other Email API is not used for this PoC. It instead uses
a "fake" email class via dependency injection, and this class logs the email to
console.

`EmailSender` reads `MortgageApplicationQueryUrl` from configuration. For local
runs, set it in `EmailSender/local.settings.json` under `Values`; the included
value matches the query app's launch profile on port 7098. If you start that app
on a different port, update the setting to match.

The query function reads `applicationId` as a result ID (`mortgage_application_results.id`)
and returns the eligibility result, applicant details, and house as JSON. Missing,
invalid, or empty IDs return 400, unknown results return 404, and expired results
return 410. Viewing a result does not delete the stored application or income.
Configure `SqlServerConnectionString` for the query app just as for the other apps.
Example requests are in `QueryMortgageApplication/apitest.http`.

## Local testing with curl

Start the database as described above and run Azurite for the
`UseDevelopmentStorage=true` setting. Start all seven function apps using their
IDE launch profiles (ports in `Properties/launchSettings.json`). With Azure
Functions Core Tools, run `func start --port <port>` from each app's directory
in a separate terminal, using those same ports. For testing, I had used
Jetbrains Rider's "Run multiple projects" feature on the root solution.

1. List the seeded houses. Expect HTTP 200 and five houses on a fresh database:

```sh
curl -i http://localhost:7002/api/QueryAvailableHouses
```

2. Submit an application for seeded house 2. Expect HTTP 200 with an application ID:

```sh
curl -i http://localhost:7053/api/SubmitMortgageApplication \
     -H 'Content-Type: application/json' \
     -d '{"email":"example@example.nl","firstName":"Jane","lastName":"Doe","monthlyIncome":3000,"houseId":2}'
```

3. Trigger the midnight collector manually, then wait for
   `ProcessMortgageApplication` to log the eligibility result:

```sh
curl -i http://localhost:7271/admin/functions/CollectPendingApplications \
     -H 'Content-Type: application/json' \
     -d '{"input":""}'
```

4. Trigger the morning collector, then wait for `EmailSender` to print the fake
   email containing the result link:

```sh
curl -i http://localhost:7118/admin/functions/CollectEligibleApplications \
     -H 'Content-Type: application/json' -d '{"input":""}'
```

   These [local admin endpoints](https://learn.microsoft.com/en-us/azure/azure-functions/functions-run-local)
   let you run the timers without waiting for their schedules. HTTP 202 means
   execution was accepted; check the function logs for completion before continuing.

5. Copy the result ID from the email link into this request. It differs from the
   application ID returned during submission. Expect HTTP 200 with
   `isEligible: true` for this example, or HTTP 410 after the result expires:

```sh
curl -i 'http://localhost:7098/api/QueryMortgageApplication?applicationId=REPLACE_WITH_RESULT_ID'
```

For a quick validation check, query without an ID; expect HTTP 400:

```sh
curl -i http://localhost:7098/api/QueryMortgageApplication
```

## Deployment notes

Since Azure functions are used for all parts of the application, they can be
individually scaled. IT uses the CQRS pattern, so all the read operations can
work on a read replica of the database.

This is a proof of concept with no security measures, and the email sender is
not connected to any real SMTP server either. However, this can be changed
easily through dependency injection, by just swapping out the implementation of
the email sender.

## Additional notes

I am unsure how deterministic the deployments will be. Right now, I have API
test files for the http handlers, and the Jetbrains IDE was also able to
trigger the timer functions by making an API request. I did have to change the
port numbers for the timer triggers, Jetbrains did not manage to pick out the
correct port number. The port numbers are set in the application properties
file. I have also included the user json file, and it should connect to the
database, which you can bring up using docker compose.

## Architecture diagram

This diagram helped me with the implementation of this PoC.

![](./assets/IMG_20261025_175039003.jpg)

## License

This codebase is licensed under the GNU Affero Public License v3.0
