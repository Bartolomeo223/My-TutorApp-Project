<pre><code>'''mermaid
classDiagram
    %% Enums
    class Role {
        <<enumeration>>
        Tutor
        Student
    }

    class AppointmentStatus {
        <<enumeration>>
        Scheduled
        Completed
        Cancelled
    }

    %% Main Entities
    class User {
        +int Id
        +string FirstName
        +string LastName
        +string Email
        +string PasswordHash
        +Role Role
    }

    class Subject {
        +int Id
        +string Name
        +string Description
    }

    class Enrollment {
        +int Id
        +int TutorId
        +int StudentId
        +int SubjectId
    }

    class Appointment {
        +int Id
        +int TutorId
        +int StudentId
        +int SubjectId
        +DateTime StartTime
        +DateTime EndTime
        +string Topic
        +AppointmentStatus Status
        +int? Grade
        +string TutorNotes
    }

    class Material {
        +int Id
        +string Title
        +string Description
        +string Url
        +DateTime CreatedAt
        +int SubjectId
        +int TutorId
    }

    class Message {
        +int Id
        +string Content
        +DateTime SentAt
        +bool IsRead
        +int SenderId
        +int ReceiverId
    }

    %% Relationships
    User "1" --> "*" Enrollment : acts as Tutor/Student
    Subject "1" --> "*" Enrollment : is enrolled in
    
    User "1" --> "*" Appointment : attends as Tutor/Student
    Subject "1" --> "*" Appointment : is topic of
    
    User "1" --> "*" Material : uploads (Tutor)
    Subject "1" --> "*" Material : assigned to
    
    User "1" --> "*" Message : sends
    User "1" --> "*" Message : receives
    
    %% Enum Dependencies
    User ..> Role : uses
    Appointment ..> AppointmentStatus : uses
    '''</code></pre>