1. Restore Sql Server database from bak file 
2. If PaymentStat is not started then data will not be stored in the tables coz API will not return Success.
3. Change the AutoReport time in the code as per requirement
4. Execute PaymentStat Project
5. Execute POSAssign_
6. Run the Service as mentioned below
	a. sc create AutoReport binPath= "C:\Path\To\AutoReport.exe"
	b. sc start AutoReport
	c. To delete service :- sc stop AutoReport then sc delete AutoReport
