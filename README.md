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

## License

This codebase is licensed under the GNU Affero Public License v3.0
