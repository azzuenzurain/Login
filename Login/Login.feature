Feature: Success login with valid credentials

As a user, I would like to login to Stock Market Dashboard using valid username and password

Scenario: Successfully login using valid username and password
	Given that I access login page
	When enter valid username and password
	When click on the login button
	Then it should be redirected to the dashboard page