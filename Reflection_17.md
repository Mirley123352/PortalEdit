1.LAB 17 — Lab ID: 20 
MIN_GPA_EDIT = 20 % 5 * 0.3 + 2.0 = 2.0 
MAX_YEAR_EDIT = 20 % 3 + 2 = 4

2.Route Constraints : validates url structure prior to action execution
Model Validation : validates bound model data against attributes prior to processing business logic(where part d [Range] change lives)
Database Constraints : enforces relational integrity within sql server during persistence execution

3.post redirect get
upon completing the post request, the server issues redirect instruction instead of returning a rendered view directly the browser responds by issuing a distinct http get request to the target confirmation url, pressing f5 re-sends the harmless get request rather than re-submitting the post request payload

4.similarity: both are written as declarative attributes above model properties and evaluated during asp.net core ModelState validation
difference: [Required] and [MaxLength] alter the underlying database schema by modifying column nullable and length definitions in generated ef core migrations, [Range] is ignored by ef core schema generators and performs validation solely in application memory
