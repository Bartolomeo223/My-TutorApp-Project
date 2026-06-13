<pre><code>'''mermaid
sequenceDiagram
    autonumber
    actor Tutor as Tutor (User)
    participant Browser as Web Browser
    participant Controller as TutorController (ASP.NET Core)
    participant DB as ApplicationDbContext (EF Core & SQL)

    Note over Tutor, Browser: GET Request (Opening the form)
    Tutor->>Browser: Clicks "Add Material" button
    Browser->>Controller: GET /Tutor/AddMaterial
    activate Controller
    Controller->>DB: Fetch Tutor's Subjects (Enrollments)
    activate DB
    DB-->>Controller: Return List of Subjects
    deactivate DB
    Controller-->>Browser: Render AddMaterial View (with Subject List)
    deactivate Controller

    Note over Tutor, Browser: POST Request (Submitting data)
    Tutor->>Browser: Fills form (Title, URL, SubjectId) & clicks "Add"
    Browser->>Controller: POST /Tutor/AddMaterial (FormData)
    activate Controller
    
    Note right of Controller: Validates ModelState

    alt Data is Valid
        Controller->>DB: Map ViewModel to Material Entity & Save
        activate DB
        DB-->>Controller: SaveChanges Success
        deactivate DB
        Controller-->>Browser: RedirectToAction("Index")
        Browser-->>Tutor: View Updated Tutor Dashboard (with new material)
    else Data is Invalid
        Controller->>DB: Fetch Tutor's Subjects again (for dropdown)
        activate DB
        DB-->>Controller: Return List of Subjects
        deactivate DB
        Controller-->>Browser: Render AddMaterial View (with validation errors)
        deactivate Controller
        Browser-->>Tutor: Show error messages on form
    end 
'''</code></pre>