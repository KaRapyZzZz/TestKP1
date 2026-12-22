Feature: Feature2

A short summary of the feature

@tag1
Scenario: Check how system react on close Dialog
	When I open the main page
	Then Main page is open
    When I open the JavaScript Alerts page
    Then JavaScript Alerts page is open
    When I open Dialog and click dismiss button
    Then Message "You clicked: Cancel" appears