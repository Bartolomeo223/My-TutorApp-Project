<pre><code>'''mermaid
stateDiagram-v2
    direction TB

    %% Defining States
    state "DRAFT" as draft
    state "SCHEDULED (Active)" as scheduled
    state "COMPLETED" as completed
    state "CANCELLED" as cancelled

    %% Transitions
    [*] --> draft : Tutor opens 'Schedule' form
    
    draft --> scheduled : Tutor submits form
    draft --> [*] : Tutor cancels creation

    scheduled --> completed : Tutor submits 'Complete Lesson' form\n(adds grade & notes)
    
    scheduled --> cancelled : Tutor or Student clicks 'Cancel'
    
    completed --> [*]
    cancelled --> [*]

    %% Styling
    classDef stateStyle fill:#e1f5fe,stroke:#0288d1,stroke-width:2px,color:#000;
    classDef finalStyle fill:#cfd8dc,stroke:#546e7a,stroke-width:2px,color:#000;
    
    class scheduled stateStyle;
    class completed,cancelled finalStyle;
'''</code></pre>