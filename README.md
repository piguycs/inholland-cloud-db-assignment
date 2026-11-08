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

## Deployment notes

Since Azure functions are used for all parts of the application, they can be individually scaled. IT uses the CQRS
pattern, so all the read operations can work on a read replica of the database.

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
