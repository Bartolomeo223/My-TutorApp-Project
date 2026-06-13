<pre><code>'''mermaid
flowchart LR
    %% Defining Actors (represented as circles)
    Tutor((Tutor))
    Student((Student))

    %% System Boundary
    subgraph My-TutorApp [My-TutorApp Platform]
        direction TB
        
        %% General Use Cases
        UC_Auth([Log In / Register])
        UC_Chat([Use Live Messenger])
        
        %% Tutor Specific Use Cases
        UC_ManageSubjects([Add & Manage Subjects])
        UC_ManageStudents([Enroll Students])
        UC_Schedule([Schedule Appointments])
        UC_Complete([Complete Lesson & Assign Grade])
        UC_ShareMaterials([Share Educational Materials])
        UC_TutorDash([View Tutor Dashboard])
        
        %% Student Specific Use Cases
        UC_StudentDash([View Upcoming Lessons])
        UC_ViewHistory([View Lesson History & Grades])
        UC_AccessMaterials([Access Shared Materials])
    end

    %% Relationships for Tutor
    Tutor ===> UC_Auth
    Tutor --> UC_TutorDash
    Tutor --> UC_ManageSubjects
    Tutor --> UC_ManageStudents
    Tutor --> UC_Schedule
    Tutor --> UC_Complete
    Tutor --> UC_ShareMaterials
    Tutor --> UC_Chat

    %% Relationships for Student
    Student ===> UC_Auth
    Student --> UC_StudentDash
    Student --> UC_ViewHistory
    Student --> UC_AccessMaterials
    Student --> UC_Chat

    %% Internal Includes/Extends (Optional for better logic)
    UC_Complete -.-> |includes| UC_ViewHistory
    UC_ShareMaterials -.-> |includes| UC_AccessMaterials
    
    %% Styling
    classDef actorStyle fill:#f9f9f9,stroke:#333,stroke-width:2px,color:#000;
    classDef useCaseStyle fill:#e1f5fe,stroke:#0288d1,stroke-width:2px,color:#000,rx:15px,ry:15px;
    classDef systemStyle fill:#ffffff,stroke:#757575,stroke-width:2px,stroke-dasharray: 5 5;
    
    class Tutor,Student actorStyle;
    class UC_Auth,UC_Chat,UC_ManageSubjects,UC_ManageStudents,UC_Schedule,UC_Complete,UC_ShareMaterials,UC_TutorDash,UC_StudentDash,UC_ViewHistory,UC_AccessMaterials useCaseStyle;
    class My-TutorApp systemStyle;
'''</code></pre>