--
-- PostgreSQL database dump
--

\restrict usQnyBJql1pCQIeYXZ97RnFofqBKzDmz375VGWoIKk62jXeutHoJuK6q2bLU0rI

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

-- Started on 2026-12-07 22:35:56

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 228 (class 1259 OID 16788)
-- Name: analysis_results; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.analysis_results (
    id integer NOT NULL,
    submission_id uuid,
    analyzed_at timestamp without time zone DEFAULT now() NOT NULL,
    confidence numeric(3,2),
    passed boolean DEFAULT false NOT NULL
);


ALTER TABLE public.analysis_results OWNER TO postgres;

--
-- TOC entry 227 (class 1259 OID 16787)
-- Name: analysis_results_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.analysis_results_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.analysis_results_id_seq OWNER TO postgres;

--
-- TOC entry 5072 (class 0 OID 0)
-- Dependencies: 227
-- Name: analysis_results_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.analysis_results_id_seq OWNED BY public.analysis_results.id;


--
-- TOC entry 220 (class 1259 OID 16717)
-- Name: groups; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.groups (
    id integer NOT NULL,
    name character varying(50) NOT NULL,
    dean character varying(100)
);


ALTER TABLE public.groups OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 16716)
-- Name: groups_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.groups_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.groups_id_seq OWNER TO postgres;

--
-- TOC entry 5073 (class 0 OID 0)
-- Dependencies: 219
-- Name: groups_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.groups_id_seq OWNED BY public.groups.id;


--
-- TOC entry 221 (class 1259 OID 16725)
-- Name: students; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.students (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    full_name character varying(100) NOT NULL,
    email character varying(100) NOT NULL,
    group_id integer,
    enrollment_year integer NOT NULL,
    is_active boolean DEFAULT true NOT NULL
);


ALTER TABLE public.students OWNER TO postgres;

--
-- TOC entry 225 (class 1259 OID 16756)
-- Name: subjects; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.subjects (
    id integer NOT NULL,
    title character varying(100) NOT NULL,
    credits numeric(4,1),
    is_active boolean DEFAULT true NOT NULL
);


ALTER TABLE public.subjects OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 16755)
-- Name: subjects_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.subjects_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.subjects_id_seq OWNER TO postgres;

--
-- TOC entry 5074 (class 0 OID 0)
-- Dependencies: 224
-- Name: subjects_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.subjects_id_seq OWNED BY public.subjects.id;


--
-- TOC entry 226 (class 1259 OID 16766)
-- Name: submissions; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.submissions (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    student_id uuid,
    subject_id integer,
    submitted_at timestamp without time zone DEFAULT now() NOT NULL,
    score numeric(5,2),
    is_late boolean DEFAULT false NOT NULL
);


ALTER TABLE public.submissions OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16744)
-- Name: teachers; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.teachers (
    id integer NOT NULL,
    full_name character varying(100) NOT NULL,
    email character varying(100) NOT NULL,
    rating numeric(3,2)
);


ALTER TABLE public.teachers OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16743)
-- Name: teachers_id_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

CREATE SEQUENCE public.teachers_id_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.teachers_id_seq OWNER TO postgres;

--
-- TOC entry 5075 (class 0 OID 0)
-- Dependencies: 222
-- Name: teachers_id_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: postgres
--

ALTER SEQUENCE public.teachers_id_seq OWNED BY public.teachers.id;


--
-- TOC entry 4888 (class 2604 OID 16791)
-- Name: analysis_results id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.analysis_results ALTER COLUMN id SET DEFAULT nextval('public.analysis_results_id_seq'::regclass);


--
-- TOC entry 4879 (class 2604 OID 16720)
-- Name: groups id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.groups ALTER COLUMN id SET DEFAULT nextval('public.groups_id_seq'::regclass);


--
-- TOC entry 4883 (class 2604 OID 16759)
-- Name: subjects id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.subjects ALTER COLUMN id SET DEFAULT nextval('public.subjects_id_seq'::regclass);


--
-- TOC entry 4882 (class 2604 OID 16747)
-- Name: teachers id; Type: DEFAULT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.teachers ALTER COLUMN id SET DEFAULT nextval('public.teachers_id_seq'::regclass);


--
-- TOC entry 5066 (class 0 OID 16788)
-- Dependencies: 228
-- Data for Name: analysis_results; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.analysis_results (id, submission_id, analyzed_at, confidence, passed) FROM stdin;
1	7eeac263-2213-4dbd-bebb-625807e689e4	2026-11-01 11:00:00	0.97	t
2	34ca18b4-2cd9-4ae2-9901-e044ebea1f69	2026-11-02 10:00:00	0.81	t
\.


--
-- TOC entry 5058 (class 0 OID 16717)
-- Dependencies: 220
-- Data for Name: groups; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.groups (id, name, dean) FROM stdin;
1	ИВТб-2302	Иванов И.И.
2	ИВТб-2301	Петров П.П.
\.


--
-- TOC entry 5059 (class 0 OID 16725)
-- Dependencies: 221
-- Data for Name: students; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.students (id, full_name, email, group_id, enrollment_year, is_active) FROM stdin;
dc36830c-00b3-4a57-acbe-942340e7d7b5	Аня Смирнова	anya@vyatsu.ru	1	2023	t
50c97839-0f68-4359-918d-278a8d07c738	Боря Козлов	borya@vyatsu.ru	1	2023	t
67544ad4-d741-4673-83db-fcbc4b4d9403	Глеб Орлов	gleb@vyatsu.ru	2	2024	t
e7ed530a-8412-4bb4-94e4-7227f0bf11ae	Вера Волкова	vera@vyatsu.ru	2	2023	t
\.


--
-- TOC entry 5063 (class 0 OID 16756)
-- Dependencies: 225
-- Data for Name: subjects; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.subjects (id, title, credits, is_active) FROM stdin;
1	Управление данными	4.0	t
2	Программирование на C#	5.5	t
3	Веб-технологии	3.0	f
\.


--
-- TOC entry 5064 (class 0 OID 16766)
-- Dependencies: 226
-- Data for Name: submissions; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.submissions (id, student_id, subject_id, submitted_at, score, is_late) FROM stdin;
7eeac263-2213-4dbd-bebb-625807e689e4	dc36830c-00b3-4a57-acbe-942340e7d7b5	1	2026-11-01 10:00:00	92.50	f
e0e69941-cbee-47ac-b5a5-bc876b7c5a1b	dc36830c-00b3-4a57-acbe-942340e7d7b5	2	2026-11-05 12:30:00	85.00	f
34ca18b4-2cd9-4ae2-9901-e044ebea1f69	50c97839-0f68-4359-918d-278a8d07c738	1	2026-11-02 09:00:00	61.00	t
f7262592-536b-4ef0-a60b-586df0e26447	e7ed530a-8412-4bb4-94e4-7227f0bf11ae	2	2026-11-06 18:45:00	45.50	t
5e5aa0cf-70be-4889-a6ed-989336790aa8	67544ad4-d741-4673-83db-fcbc4b4d9403	1	2026-11-03 14:20:00	78.00	f
\.


--
-- TOC entry 5061 (class 0 OID 16744)
-- Dependencies: 223
-- Data for Name: teachers; Type: TABLE DATA; Schema: public; Owner: postgres
--

COPY public.teachers (id, full_name, email, rating) FROM stdin;
1	Сергей Преподавателев	sergey@vyatsu.ru	4.75
2	Ольга Наставникова	olga@vyatsu.ru	4.20
\.


--
-- TOC entry 5076 (class 0 OID 0)
-- Dependencies: 227
-- Name: analysis_results_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.analysis_results_id_seq', 3, true);


--
-- TOC entry 5077 (class 0 OID 0)
-- Dependencies: 219
-- Name: groups_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.groups_id_seq', 2, true);


--
-- TOC entry 5078 (class 0 OID 0)
-- Dependencies: 224
-- Name: subjects_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.subjects_id_seq', 3, true);


--
-- TOC entry 5079 (class 0 OID 0)
-- Dependencies: 222
-- Name: teachers_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.teachers_id_seq', 2, true);


--
-- TOC entry 4905 (class 2606 OID 16798)
-- Name: analysis_results analysis_results_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.analysis_results
    ADD CONSTRAINT analysis_results_pkey PRIMARY KEY (id);


--
-- TOC entry 4892 (class 2606 OID 16724)
-- Name: groups groups_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.groups
    ADD CONSTRAINT groups_pkey PRIMARY KEY (id);


--
-- TOC entry 4895 (class 2606 OID 16736)
-- Name: students students_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.students
    ADD CONSTRAINT students_pkey PRIMARY KEY (id);


--
-- TOC entry 4901 (class 2606 OID 16765)
-- Name: subjects subjects_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.subjects
    ADD CONSTRAINT subjects_pkey PRIMARY KEY (id);


--
-- TOC entry 4903 (class 2606 OID 16776)
-- Name: submissions submissions_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.submissions
    ADD CONSTRAINT submissions_pkey PRIMARY KEY (id);


--
-- TOC entry 4897 (class 2606 OID 16754)
-- Name: teachers teachers_email_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.teachers
    ADD CONSTRAINT teachers_email_key UNIQUE (email);


--
-- TOC entry 4899 (class 2606 OID 16752)
-- Name: teachers teachers_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.teachers
    ADD CONSTRAINT teachers_pkey PRIMARY KEY (id);


--
-- TOC entry 4893 (class 1259 OID 16742)
-- Name: ix_students_email; Type: INDEX; Schema: public; Owner: postgres
--

CREATE UNIQUE INDEX ix_students_email ON public.students USING btree (email);


--
-- TOC entry 4909 (class 2606 OID 16799)
-- Name: analysis_results analysis_results_submission_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.analysis_results
    ADD CONSTRAINT analysis_results_submission_id_fkey FOREIGN KEY (submission_id) REFERENCES public.submissions(id);


--
-- TOC entry 4906 (class 2606 OID 16737)
-- Name: students students_group_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.students
    ADD CONSTRAINT students_group_id_fkey FOREIGN KEY (group_id) REFERENCES public.groups(id);


--
-- TOC entry 4907 (class 2606 OID 16777)
-- Name: submissions submissions_student_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.submissions
    ADD CONSTRAINT submissions_student_id_fkey FOREIGN KEY (student_id) REFERENCES public.students(id);


--
-- TOC entry 4908 (class 2606 OID 16782)
-- Name: submissions submissions_subject_id_fkey; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.submissions
    ADD CONSTRAINT submissions_subject_id_fkey FOREIGN KEY (subject_id) REFERENCES public.subjects(id);


-- Completed on 2026-12-07 22:35:56

--
-- PostgreSQL database dump complete
--

\unrestrict usQnyBJql1pCQIeYXZ97RnFofqBKzDmz375VGWoIKk62jXeutHoJuK6q2bLU0rI

