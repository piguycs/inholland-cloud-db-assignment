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

## License

This codebase is licensed under the GNU Affero Public License v3.0
