SELECT * FROM student_add_update(
  '{
    "name": "Jane Student",
    "gender": "Female",
    "phone": "1234567890",
    "email": "student1@school.com",
    "dob": "2010-01-01",
    "currentAddress": "Current St",
    "permanentAddress": "Permanent St",
    "fatherName": "John Parent",
    "guardianName": "Guardian One",
    "guardianPhone": "9999999999",
    "relationOfGuardian": "Uncle",
    "systemAccess": true,
    "class": "10",
    "section": "A",
    "admissionDate": "2024-01-01",
    "roll": "101"
  }'::jsonb
);

SELECT id, name, email, role_id FROM users WHERE email = 'student1@school.com';
