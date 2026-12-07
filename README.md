\# Activity 2 - ASP.NET Core MVC : Student Information Management System







\*\*Name:\*\* \*Rumbaoa, Aliza Joie R.\*



\*\*Section:\*\* \*BSCS 3-2\*



\*\*Project Name:\*\* \*StudentManagementSystem\*







\\---------------------------------------------------------------------------------------











\#### \*\*How to Open and Run the Project:\*\*







1\. Extract the Zip File to a local folder.

2\. Open Visual Studio and click "\*\*\*Open a project or solution\*\*\*".

3\. Navigate to the extracted folder and open '\*\*\*StudentManagementSystem.slnx\*\*\*' (or '\*\*\*StudentManagementSystem.csproj\*\*\*').

4\. Build and run the web application (Click on the green play button).











\\---------------------------------------------------------------------------------------











\*\*NOTE:\*\* \*Valid student records are stored in an in-memory collection (`List<Student>`) for the duration of the application run and are cleared when the application stops. After a valid registration, the application redirects to the `Index` view (`/Student` or `/Student/Index`) displaying all registered students in a table.\*











\\--------------------------------------------------------------------------------------- 







\#### 



\#### \*\*Testing the Code:\*\*







\\---



\##### \*\*Test Case 1 - Register a valid student and show the record in the list.\*\*







\*\*Input:\*\* 



\&#x09;Student ID: 1



\&#x09;Full Name: Carlos, Juan A.



\&#x09;Course: Bachelor of Science in Computer Science



\&#x09;Year Level: 1



\&#x09;Email: juancarlos@gmail.com











\*\*Expected Output:\*\*



\&#x09;Redirects to `/Student` (`Index` view) and displays the newly registered student (`1`, `Carlos, Juan A.`, `Bachelor of Science in Computer Science`, `1`, `juancarlos@gmail.com`) in the \*\*Registered Students\*\* table.











\*\*Actual Output:\*\* 



\&#x09;Redirected to `localhost:7071/Student` and displayed `1 | Carlos, Juan A. | Bachelor of Science in Computer Science | 1 | juancarlos@gmail.com` in the \*\*Registered Students\*\* table.











\\---



\##### \*\*Test Case 2 - Submit an invalid email address.\*\*







\*\*Input:\*\*



\&#x09;Student ID: 2



\&#x09;Full Name: Berdine, Janine



\&#x09;Course: Bachelor of Arts in Performing Arts



\&#x09;Year Level: 3



\&#x09;Email: \*INCORRECT Input sample used - jberdine@gmail\* || \*\*CORRECT Input sample used - jberdine@gmail.com\*\*











\*\*Expected Output:\*\*



\&#x09;Rejects the submission on `Create`, displays validation error `"Enter a valid email address with a domain (e.g., name@example.com)."`, and does not save the invalid record until a valid email is entered. || \*\*Output sample from CORRECT input samples:\*\* Redirects to `/Student` and shows `2 | Berdine, Janine | Bachelor of Arts in Performing Arts | 3 | jberdine@gmail.com` in the table.











\*\*Actual Output:\*\*



\&#x09;Rejected `jberdine@gmail` on the \*\*Register Student\*\* page with `"Enter a valid email address with a domain (e.g., name@example.com)."` and, once corrected to `jberdine@gmail.com`, redirected to `localhost:7071/Student` showing `2 | Berdine, Janine | Bachelor of Arts in Performing Arts | 3 | jberdine@gmail.com` in the table.











\\---



\##### \*\*Test Case 3 - Submit Year Level 5.\*\*







\*\*Input:\*\*



\&#x09;Student ID: 3



\&#x09;Full Name: Miranda, Lin Manuel



\&#x09;Course: Bachelor of Arts in Theatre Arts



\&#x09;Year Level: \*INCORRECT Input sample used - 5\* || \*\*CORRECT Input sample used - 2\*\*



\&#x09;Email: linmanm@gmail.com











\*\*Expected Output:\*\*



\&#x09;Rejects Year Level `5` with validation message (`"Value must be less than or equal to 4."` / `"Year Level must be from 1 to 4."`) and prevents saving until a year level from `1` to `4` is entered. || \*\*Output sample from CORRECT input samples:\*\* Redirects to `/Student` and shows `3 | Miranda, Lin Manuel | Bachelor of Arts in Theatre Arts | 2 | linmanm@gmail.com` in the table.











\*\*Actual Output:\*\*



\&#x09;Rejected Year Level `5` on the \*\*Register Student\*\* page (`"Value must be less than or equal to 4."`) and, after entering valid Year Level `2`, redirected to `localhost:7071/Student` showing `3 | Miranda, Lin Manuel | Bachelor of Arts in Theatre Arts | 2 | linmanm@gmail.com` in the table.











\*\*---\*\*



