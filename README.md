# Guvi-DotNet-Assignment-15Nov

## Test


###
GET http://localhost:5239/api/students


###
POST http://localhost:5239/api/students
Content-Type: application/json

{"name":"Alice","course":"C#","marks":85}




###
PUT http://localhost:5239/api/students/1
Content-Type: application/json

{"id":1,
"name":"Alice Updated",
"course":"C# Advanced",
"marks":90}



###
DELETE http://localhost:5239/api/students/1