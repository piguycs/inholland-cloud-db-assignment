# BuyMyHouse - Submission for CLC Azure Functions Assignment

Use docker-compose to start the database server. The applications should be
configured to connect to it via the local.settings.json file. For this
assignment submission, I have included these files in the repo.

## Overview of the functions in this repo

|Function Name                      |Function Trigger|
|-----------------------------------|----------------|
|SubmitMortgageApplication          |HTTP            |
|QueryAvailableHouses               |HTTP            |
|CollectPendingApplications         |Timer (daily)   |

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
Configure `PostgresConnectionString` for the query app just as for the other apps.
Example requests are in `QueryMortgageApplication/apitest.http`.

## License

This codebase is licensed under the GNU Affero Public License v3.0
