Feature:Employee
Login to Turn Up Portal 1


@regressiontest
Scenario: Verify whether the user is able to navigate to employee page
	Given The user opens the TurnUp Website
	When The user enters the username as "<username>"
	And The user enters the password as "<password>"
	And The user clicks on the login button
	Then The user should be in the homepage and see "<expected_profile_name>"
	When The user navigates to employee page
	Then The user should be displayed with employee list page 

Examples: 
| username | password | expected_profile_name |
| hari     | 123123   | Hello hari!           |

@regressiontest
Scenario: Verify whether the user is able to login  with invalid login credentials1
	Given The user opens the TurnUp Website
	When The user enters the username as "<username>"
	And The user enters the password as "<password>"
	And The user clicks on the login button
	Then The user should be displayed with "<error_message>"

Examples: 
| username | password | error_message                |
| lija     | 123      | Invalid username or password. |