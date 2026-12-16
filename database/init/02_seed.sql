BEGIN;

-- System roles
INSERT INTO
    roles (id, name)
VALUES
    (1, 'ZpiOrganizer'),
    (2, 'Supervisor'),
    (3, 'CommissionMember'),
    (4, 'CommissionChair'),
    (5, 'TeamMember'),
    (6, 'EnrollmentCoordinator');

-- Mock SSO users (1 dedicated role per account)
INSERT INTO
    users (
        id,
        first_name,
        last_name,
        email,
        interface_language
    )
VALUES
    (
        1,
        'Anna',
        'Nowak',
        'anna.nowak@pwr.edu.pl',
        'Polish'
    ),
    (
        2,
        'Marek',
        'Nowak',
        'marek.nowak@pwr.edu.pl',
        'Polish'
    ),
    (
        3,
        'Ewa',
        'Zielińska',
        'ewa.zielinska@pwr.edu.pl',
        'Polish'
    ),
    (
        4,
        'Kamil',
        'Nowak',
        'kamil.nowak@pwr.edu.pl',
        'Polish'
    ),
    (
        5,
        'Adam',
        'Nowak',
        'adam.nowak@pwr.edu.pl',
        'Polish'
    ),
    (
        6,
        'Anna',
        'Wiśniewska',
        'anna.wisniewska@pwr.edu.pl',
        'Polish'
    ),
    (
        7,
        'Krzysztof',
        'Mazur',
        'krzysztof.mazur@pwr.edu.pl',
        'Polish'
    ),
    (
        8,
        'Karolina',
        'Lis',
        'karolina.lis@pwr.edu.pl',
        'Polish'
    ),
    (
        9,
        'Artur',
        'Król',
        'artur.krol@pwr.edu.pl',
        'Polish'
    ),
    -- Team ZPI-04 students (full material set in active edition 2026/2027)
    (
        10,
        'Tomasz',
        'Kowalski',
        'tomasz.kowalski@student.pwr.edu.pl',
        'Polish'
    ),
    (
        11,
        'Julia',
        'Wójcik',
        'julia.wojcik@student.pwr.edu.pl',
        'Polish'
    ),
    (
        12,
        'Piotr',
        'Kamiński',
        'piotr.kaminski@student.pwr.edu.pl',
        'Polish'
    ),
    -- Team ZPI-11 students (no summary & no poster yet in 2026/2027 -> creation & empty state testing)
    (
        13,
        'Tomasz',
        'Kot',
        'tomasz.kot@student.pwr.edu.pl',
        'Polish'
    ),
    (
        14,
        'Natalia',
        'Lewandowska',
        'natalia.lewandowska@student.pwr.edu.pl',
        'Polish'
    ),
    (
        15,
        'Michał',
        'Szymański',
        'michal.szymanski@student.pwr.edu.pl',
        'Polish'
    ),
    -- Team ZPI-19 students (active edition 2026/2027)
    (
        16,
        'Jakub',
        'Dąbrowski',
        'jakub.dabrowski@student.pwr.edu.pl',
        'Polish'
    ),
    (
        17,
        'Zofia',
        'Kozłowska',
        'zofia.kozlowska@student.pwr.edu.pl',
        'Polish'
    ),
    (
        18,
        'Kacper',
        'Jankowski',
        'kacper.jankowski@student.pwr.edu.pl',
        'Polish'
    ),
    -- Team ZPI-01 students (archived edition 2025/2026 -> expired deadline testing)
    (
        19,
        'Alicja',
        'Woźniak',
        'alicja.wozniak@student.pwr.edu.pl',
        'Polish'
    ),
    (
        20,
        'Filip',
        'Kaczmarek',
        'filip.kaczmarek@student.pwr.edu.pl',
        'Polish'
    ),
    (
        21,
        'Wiktoria',
        'Piotrowska',
        'wiktoria.piotrowska@student.pwr.edu.pl',
        'Polish'
    );

-- User-role assignments
INSERT INTO
    user_roles (id, user_id, role_id)
VALUES
    (1, 1, 1), -- ZpiOrganizer
    (2, 2, 2), -- Supervisor (assigned to teams)
    (3, 3, 2), -- Supervisor (0 teams -> empty project list testing)
    (4, 4, 4), -- CommissionChair
    (5, 5, 3), -- CommissionMember
    (6, 6, 3), -- CommissionMember
    (7, 7, 3), -- CommissionMember
    (8, 8, 3), -- CommissionMember
    (9, 9, 3), -- CommissionMember
    (10, 10, 5), -- TeamMember (ZPI-04)
    (11, 11, 5),
    (12, 12, 5),
    (13, 13, 5), -- TeamMember (ZPI-11)
    (14, 14, 5),
    (15, 15, 5),
    (16, 16, 5), -- TeamMember (ZPI-19)
    (17, 17, 5),
    (18, 18, 5),
    (19, 19, 5), -- TeamMember (ZPI-01, 2025/2026)
    (20, 20, 5),
    (21, 21, 5);

-- ZPI editions (1 archived read-only + 1 current active)
INSERT INTO
    zpi_editions (
        id,
        academic_year,
        materials_deadline,
        grades_deadline
    )
VALUES
    (
        1,
        '2025/2026',
        '2026-06-05 23:59:00+02',
        '2026-06-19 18:00:00+02'
    ),
    (
        2,
        '2026/2027',
        '2027-06-04 23:59:00+02',
        '2027-06-18 18:00:00+02'
    );

-- Evaluation committees and committee members
INSERT INTO
    evaluation_committees (id, edition_id, chair_id)
VALUES
    (1, 2, 4),
    (2, 1, 4);

INSERT INTO
    committee_members (committee_id, commission_member_id)
VALUES
    (1, 5),
    (1, 6),
    (1, 7),
    (1, 8),
    (1, 9),
    (2, 5),
    (2, 6),
    (2, 7);

-- Project teams (3 members per team)
INSERT INTO
    project_teams (id, edition_id, supervisor_id, name)
VALUES
    (1, 2, 2, 'Zespół ZPI-04'),
    (2, 2, 2, 'Zespół ZPI-11'),
    (3, 2, 2, 'Zespół ZPI-19'),
    (4, 1, 2, 'Zespół ZPI-01');

-- Team members
INSERT INTO
    team_members (user_role_id, team_id, student_index)
VALUES
    (10, 1, '275001'),
    (11, 1, '275002'),
    (12, 1, '275003'),
    (13, 2, '275101'),
    (14, 2, '275102'),
    (15, 2, '275103'),
    (16, 3, '275201'),
    (17, 3, '275202'),
    (18, 3, '275203'),
    (19, 4, '265001'),
    (20, 4, '265002'),
    (21, 4, '265003');

-- Projects
INSERT INTO
    projects (id, team_id, topic)
VALUES
    (
        1,
        1,
        'ZPI Connect — system wsparcia wydarzenia ZPI-Day'
    ),
    (
        2,
        2,
        'IEKG — Analiza sygnału EKG z wykorzystaniem sieci neuronowych'
    ),
    (
        3,
        3,
        'FastDelivery — Optymalizator tras miejskiej floty dostawczej'
    ),
    (
        4,
        4,
        'SmartCampus — Asystent nawigacji po kampusie PWr'
    );

-- File formats and technologies dictionaries
INSERT INTO
    file_formats (id, extension, max_size_mb)
VALUES
    (1, '.pdf', 15.0),
    (2, '.pptx', 50.0),
    (3, '.png', 10.0);

INSERT INTO
    technologies (id, name)
VALUES
    (1, 'React'),
    (2, 'TypeScript'),
    (3, 'PostgreSQL'),
    (4, 'Next.js'),
    (5, 'NestJS'),
    (6, 'CSS'),
    (7, 'Bootstrap'),
    (8, 'Prisma'),
    (9, 'HTML'),
    (10, 'Docker'),
    (11, 'C#'),
    (12, '.NET'),
    (13, 'Python'),
    (14, 'TensorFlow');

-- Project materials
INSERT INTO
    project_materials (id, project_id, material_type, uploaded_at)
VALUES
    (1, 1, 'ProjectSummary', '2026-11-18 14:20:00+01'),
    (2, 1, 'ProjectPoster', '2026-11-19 10:05:00+01'),
    (
        3,
        1,
        'MultimediaPresentation',
        '2026-11-20 09:15:00+01'
    ),
    (
        4,
        2,
        'MultimediaPresentation',
        '2026-11-21 11:30:00+01'
    ),
    (5, 3, 'ProjectSummary', '2026-11-22 15:10:00+01'),
    (6, 3, 'ProjectPoster', '2026-11-23 12:00:00+01'),
    (
        7,
        3,
        'MultimediaPresentation',
        '2026-11-24 16:45:00+01'
    ),
    (8, 4, 'ProjectSummary', '2026-05-20 10:00:00+02');

-- Project summaries
INSERT INTO
    project_summaries (
        material_id,
        assumptions_pl,
        assumptions_en,
        objectives_pl,
        objectives_en,
        results_pl,
        results_en
    )
VALUES
    (
        1,
        'System zakłada wsparcie realizacji kursu ZPI na Wydziale Informatyki i Telekomunikacji PWr, począwszy od importu uformowanych zespołów, tematów, opiekunów oraz składu komisji. Użytkownicy uwierzytelniani są poprzez centralny system logowania uczelni.',
        'The system supports the ZPI course at the Faculty of Information and Communication Technology, WUST, starting from importing pre-formed teams, project topics, supervisors, and jury members. Users authenticate via the central university login system.',
        'Głównym celem projektu jest centralizacja i cyfryzacja obiegu materiałów projektowych (fiszek, plakatów i prezentacji), organizacji harmonogramu konferencji ZPI-Day oraz procesu oceniania przez komisję.',
        'The primary objective is to centralize and digitize the workflow of project materials (summary sheets, posters, and presentations), ZPI-Day schedule management, and jury grading.',
        'Wytworzono responsywną aplikację webową obsługującą role studenta, opiekuna, członka i przewodniczącego komisji oraz organizatora. System zapewnia walidację materiałów, bezkonfliktowe planowanie harmonogramu oraz dwujęzyczną bazę projektów.',
        'A responsive web application has been delivered supporting students, supervisors, jury members and chairs, and organizers. The platform provides material validation, conflict-free schedule planning, and a bilingual project showcase.'
    ),
    (
        5,
        'System wykorzystuje dane historyczne o natężeniu ruchu drogowego w dużym mieście w celu predykcji czasu przejazdu na poszczególnych odcinkach tras kurierskich.',
        'The system uses historical urban traffic data to predict travel times across courier route segments.',
        'Celem projektu jest skrócenie średniego czasu dostawy przesyłek o minimum 12% względem klasycznych algorytmów statycznych.',
        'The objective is to reduce average parcel delivery time by at least 12% compared to classic static routing algorithms.',
        'Zaimplementowano silnik wyznaczania tras oparty o algorytmy heurystyczne oraz moduł wizualizacji floty w czasie rzeczywistym.',
        'Implemented a heuristic routing engine together with a real-time fleet visualization module.'
    ),
    (
        8,
        'Aplikacja mobilna wspiera nowych studentów oraz gości uczelni w odnajdywaniu sal wykładowych i laboratoriów na terenie kampusu.',
        'The mobile application helps new students and visitors locate lecture halls and laboratories across the campus.',
        'Dostarczenie intuicyjnej mapy budynków połączonej z wyszukiwarką sal oraz planem zajęć.',
        'Deliver an intuitive building map integrated with a room search engine and class schedule.',
        'Wdrożono prototyp aplikacji nawigacyjnej obejmujący budynki C-13, D-1 oraz A-1.',
        'Delivered a navigation prototype covering buildings C-13, D-1, and A-1.'
    );

INSERT INTO
    project_summary_technologies (summary_id, technology_id)
VALUES
    (1, 1),
    (1, 2),
    (1, 3),
    (1, 4),
    (1, 5),
    (1, 6),
    (1, 7),
    (1, 8),
    (1, 9),
    (1, 10),
    (5, 13),
    (5, 3),
    (5, 10),
    (8, 11),
    (8, 12),
    (8, 3);

-- Project files (posters and presentations)
INSERT INTO
    project_files (
        material_id,
        file_format_id,
        size_mb,
        file_name,
        file_path
    )
VALUES
    (
        2,
        1,
        4.2,
        'plakat_zpi04.pdf',
        'Storage/samples/plakat_zpi04.pdf'
    ),
    (
        3,
        2,
        18.5,
        'prezentacja_zpi04.pptx',
        'Storage/samples/prezentacja_zpi04.pptx'
    ),
    (
        4,
        2,
        12.1,
        'prezentacja_zpi11.pptx',
        'Storage/samples/prezentacja_zpi11.pptx'
    ),
    (
        6,
        1,
        3.8,
        'plakat_zpi19.pdf',
        'Storage/samples/plakat_zpi19.pdf'
    ),
    (
        7,
        2,
        21.0,
        'prezentacja_zpi19.pptx',
        'Storage/samples/prezentacja_zpi19.pptx'
    );

INSERT INTO
    multimedia_presentations (material_id, share_consent)
VALUES
    (3, TRUE),
    (4, FALSE),
    (7, FALSE);

-- Event schedules, rooms and presentation slots
INSERT INTO
    event_schedules (id, edition_id, is_published, published_at)
VALUES
    (1, 2, TRUE, '2026-12-01 12:00:00+01'), -- 2026/2027
    (2, 1, TRUE, '2026-06-01 12:00:00+02');

-- 2025/2026 (0 slots -> empty state testing)
INSERT INTO
    presentation_rooms (id, building, room_number)
VALUES
    (1, 'C-13', 'S. 1.25'),
    (2, 'C-13', 'S. 2.16');

INSERT INTO
    presentation_slots (
        id,
        schedule_id,
        room_id,
        team_id,
        start_time,
        end_time
    )
VALUES
    (
        1,
        1,
        1,
        1,
        '2027-06-15 10:00:00+02',
        '2027-06-15 10:20:00+02'
    ),
    (
        2,
        1,
        1,
        2,
        '2027-06-15 10:30:00+02',
        '2027-06-15 10:50:00+02'
    ),
    (
        3,
        1,
        2,
        3,
        '2027-06-15 10:00:00+02',
        '2027-06-15 10:20:00+02'
    );

-- Jury assignments (3 distinct members per slot, no time overlaps, no self-supervised teams)
INSERT INTO
    presentation_slot_jury_members (slot_id, commission_member_id)
VALUES
    (1, 4),
    (1, 5),
    (1, 6),
    (2, 4),
    (2, 5),
    (2, 7),
    (3, 7),
    (3, 8),
    (3, 9);

-- Reset all IDENTITY sequences to prevent PK collisions on future inserts
SELECT
    setval (
        pg_get_serial_sequence ('users', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                users
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('roles', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                roles
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('user_roles', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                user_roles
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('zpi_editions', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                zpi_editions
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('evaluation_committees', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                evaluation_committees
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('project_teams', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                project_teams
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('projects', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                projects
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('file_formats', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                file_formats
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('technologies', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                technologies
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('project_materials', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                project_materials
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('event_schedules', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                event_schedules
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('presentation_rooms', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                presentation_rooms
        )
    );

SELECT
    setval (
        pg_get_serial_sequence ('presentation_slots', 'id'),
        (
            SELECT
                COALESCE(MAX(id), 1)
            FROM
                presentation_slots
        )
    );

COMMIT;