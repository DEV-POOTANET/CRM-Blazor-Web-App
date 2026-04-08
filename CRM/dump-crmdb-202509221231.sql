--
-- PostgreSQL database dump
--

-- Dumped from database version 17.5 (Debian 17.5-1.pgdg120+1)
-- Dumped by pg_dump version 17.0

-- Started on 2025-09-22 12:31:14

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
-- TOC entry 226 (class 1259 OID 16444)
-- Name: activity; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public.activity (
    activityid integer NOT NULL,
    customerid integer NOT NULL,
    date timestamp without time zone NOT NULL,
    note text
);


ALTER TABLE public.activity OWNER TO admin;

--
-- TOC entry 225 (class 1259 OID 16443)
-- Name: activity_activityid_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

CREATE SEQUENCE public.activity_activityid_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.activity_activityid_seq OWNER TO admin;

--
-- TOC entry 3415 (class 0 OID 0)
-- Dependencies: 225
-- Name: activity_activityid_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: admin
--

ALTER SEQUENCE public.activity_activityid_seq OWNED BY public.activity.activityid;


--
-- TOC entry 218 (class 1259 OID 16390)
-- Name: customers; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public.customers (
    customerid integer NOT NULL,
    name character varying(255) NOT NULL,
    email character varying(255),
    phone character varying(50),
    address text,
    category character varying(50)
);


ALTER TABLE public.customers OWNER TO admin;

--
-- TOC entry 217 (class 1259 OID 16389)
-- Name: customers_customerid_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

CREATE SEQUENCE public.customers_customerid_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.customers_customerid_seq OWNER TO admin;

--
-- TOC entry 3416 (class 0 OID 0)
-- Dependencies: 217
-- Name: customers_customerid_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: admin
--

ALTER SEQUENCE public.customers_customerid_seq OWNED BY public.customers.customerid;


--
-- TOC entry 220 (class 1259 OID 16401)
-- Name: employee; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public.employee (
    employeeid integer NOT NULL,
    name character varying(100) NOT NULL,
    email character varying(150) NOT NULL,
    phone character varying(20),
    role character varying(50) NOT NULL,
    username character varying(50) NOT NULL,
    password character varying(255) NOT NULL
);


ALTER TABLE public.employee OWNER TO admin;

--
-- TOC entry 219 (class 1259 OID 16400)
-- Name: employee_employeeid_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

CREATE SEQUENCE public.employee_employeeid_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.employee_employeeid_seq OWNER TO admin;

--
-- TOC entry 3417 (class 0 OID 0)
-- Dependencies: 219
-- Name: employee_employeeid_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: admin
--

ALTER SEQUENCE public.employee_employeeid_seq OWNED BY public.employee.employeeid;


--
-- TOC entry 224 (class 1259 OID 16423)
-- Name: opportunity; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public.opportunity (
    opportunityid integer NOT NULL,
    customerid integer NOT NULL,
    productid integer NOT NULL,
    name character varying(255) NOT NULL,
    value numeric(18,2) NOT NULL,
    expectedclosedate timestamp without time zone,
    status character varying(50),
    note text,
    CONSTRAINT opportunity_status_check CHECK (((status)::text = ANY ((ARRAY['New'::character varying, 'In Progress'::character varying, 'Won'::character varying, 'Lost'::character varying])::text[])))
);


ALTER TABLE public.opportunity OWNER TO admin;

--
-- TOC entry 223 (class 1259 OID 16422)
-- Name: opportunity_opportunityid_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

CREATE SEQUENCE public.opportunity_opportunityid_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.opportunity_opportunityid_seq OWNER TO admin;

--
-- TOC entry 3418 (class 0 OID 0)
-- Dependencies: 223
-- Name: opportunity_opportunityid_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: admin
--

ALTER SEQUENCE public.opportunity_opportunityid_seq OWNED BY public.opportunity.opportunityid;


--
-- TOC entry 222 (class 1259 OID 16414)
-- Name: product; Type: TABLE; Schema: public; Owner: admin
--

CREATE TABLE public.product (
    productid integer NOT NULL,
    name character varying(255) NOT NULL,
    category character varying(100),
    price numeric(18,2) NOT NULL,
    description text
);


ALTER TABLE public.product OWNER TO admin;

--
-- TOC entry 221 (class 1259 OID 16413)
-- Name: product_productid_seq; Type: SEQUENCE; Schema: public; Owner: admin
--

CREATE SEQUENCE public.product_productid_seq
    AS integer
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1;


ALTER SEQUENCE public.product_productid_seq OWNER TO admin;

--
-- TOC entry 3419 (class 0 OID 0)
-- Dependencies: 221
-- Name: product_productid_seq; Type: SEQUENCE OWNED BY; Schema: public; Owner: admin
--

ALTER SEQUENCE public.product_productid_seq OWNED BY public.product.productid;


--
-- TOC entry 3234 (class 2604 OID 16447)
-- Name: activity activityid; Type: DEFAULT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.activity ALTER COLUMN activityid SET DEFAULT nextval('public.activity_activityid_seq'::regclass);


--
-- TOC entry 3230 (class 2604 OID 16393)
-- Name: customers customerid; Type: DEFAULT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.customers ALTER COLUMN customerid SET DEFAULT nextval('public.customers_customerid_seq'::regclass);


--
-- TOC entry 3231 (class 2604 OID 16404)
-- Name: employee employeeid; Type: DEFAULT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.employee ALTER COLUMN employeeid SET DEFAULT nextval('public.employee_employeeid_seq'::regclass);


--
-- TOC entry 3233 (class 2604 OID 16426)
-- Name: opportunity opportunityid; Type: DEFAULT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.opportunity ALTER COLUMN opportunityid SET DEFAULT nextval('public.opportunity_opportunityid_seq'::regclass);


--
-- TOC entry 3232 (class 2604 OID 16417)
-- Name: product productid; Type: DEFAULT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.product ALTER COLUMN productid SET DEFAULT nextval('public.product_productid_seq'::regclass);


--
-- TOC entry 3409 (class 0 OID 16444)
-- Dependencies: 226
-- Data for Name: activity; Type: TABLE DATA; Schema: public; Owner: admin
--

INSERT INTO public.activity VALUES (1, 16, '2025-09-15 10:31:00', 'สอบถามโปรแกรม ERP1');


--
-- TOC entry 3401 (class 0 OID 16390)
-- Dependencies: 218
-- Data for Name: customers; Type: TABLE DATA; Schema: public; Owner: admin
--

INSERT INTO public.customers VALUES (2, 'สมหญิง น่ารัก', 'somying@example.com', '0822222222', '45/12 ถนนรัชดา กรุงเทพฯ', 'ธรรมดา');
INSERT INTO public.customers VALUES (3, 'John Doe', 'john.doe@example.com', '0833333333', '99/1 Bangkok, Thailand', 'VIP');
INSERT INTO public.customers VALUES (4, 'Jane Smith', 'jane.smith@example.com', '0844444444', '88/2 Chiang Mai, Thailand', 'ธรรมดา');
INSERT INTO public.customers VALUES (5, 'Michael Johnson', 'mike.j@example.com', '0855555555', '12/9 Phuket, Thailand', 'VIP');
INSERT INTO public.customers VALUES (6, 'Alice Wonderland', 'alice@example.com', '0866666666', '22/7 Pattaya, Thailand', 'ธรรมดา');
INSERT INTO public.customers VALUES (7, 'บัวลอย หวานเย็น', 'bualoy@example.com', '0877777777', '77/5 ขอนแก่น', 'VIP');
INSERT INTO public.customers VALUES (8, 'สุชาติ ใจบุญ', 'suchat@example.com', '0888888888', '50/3 โคราช', 'ธรรมดา');
INSERT INTO public.customers VALUES (9, 'Emily Davis', 'emily@example.com', '0899999999', '14/8 Hua Hin, Thailand', 'VIP');
INSERT INTO public.customers VALUES (10, 'David Miller', 'david@example.com', '0801234567', '101/12 Rayong, Thailand', 'ธรรมดา');
INSERT INTO public.customers VALUES (16, 'dave', 'dave@gamil.com', '0612161312', 'wqwqdfdf dfsdfsd sfsds', 'VIP');
INSERT INTO public.customers VALUES (22, 'สมชาย ใจดี1', '1somchai@example.com', '1811111111', '1123 ถนนสุขุมวิท กรุงเทพฯ', 'VIP1');
INSERT INTO public.customers VALUES (1, 'สมชาย ใจดี1', 'somchai1@example.com', '10811111111', '1123 ถนนสุขุมวิท กรุงเทพฯ', 'VIP1');
INSERT INTO public.customers VALUES (23, 'dave', 'davePooo@gmail.com', '0612161312', 'dadasdasdas dasdasda sdadsasdasd sadasd', 'VIP');


--
-- TOC entry 3403 (class 0 OID 16401)
-- Dependencies: 220
-- Data for Name: employee; Type: TABLE DATA; Schema: public; Owner: admin
--

INSERT INTO public.employee VALUES (2, 'sdasdasd', 'sdasdasd@gmail.com', 'asdasdasd', 'Administrator', 'asdasdasd', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (3, 'Alice Johnson', 'alice.johnson@example.com', '0801111111', 'Administrator', 'alice', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (4, 'Bob Smith', 'bob.smith@example.com', '0802222222', 'Manager', 'bob', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (5, 'Charlie Lee', 'charlie.lee@example.com', '0803333333', 'Marketing', 'charlie', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (6, 'Diana Prince', 'diana.prince@example.com', '0804444444', 'Sales Representative', 'diana', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (7, 'Ethan Hunt', 'ethan.hunt@example.com', '0805555555', 'Sales Representative', 'ethan', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (8, 'Fiona Gallagher', 'fiona.gallagher@example.com', '0806666666', 'HR Representative', 'fiona', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (9, 'George Michael', 'george.michael@example.com', '0807777777', 'Accountant', 'george', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (10, 'Hannah Baker', 'hannah.baker@example.com', '0808888888', 'IT Support', 'hannah', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (11, 'Ian Somerhalder', 'ian.somerhalder@example.com', '0809999999', 'IT Support', 'ian', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (12, 'Julia Roberts', 'julia.roberts@example.com', '0801010101', 'IT Support', 'julia', 'vLFfghR5tNV3K9DKhmwArV+SbjWAcgZZzIDTnJ0JgCo=');
INSERT INTO public.employee VALUES (13, 'Pro', 'Pro@gmail.com', '191', 'Administrator', 'pro', 'jZae727K08KaOmKSgOaGzww/XVqGr/PKEgIMkjrcbJI=');


--
-- TOC entry 3407 (class 0 OID 16423)
-- Dependencies: 224
-- Data for Name: opportunity; Type: TABLE DATA; Schema: public; Owner: admin
--

INSERT INTO public.opportunity VALUES (1, 2, 1, 'ขาย ERP K somying', 200000.00, '2025-10-11 00:00:00', 'New', 'ขาย ERP K somying ขาย ERP K somying');


--
-- TOC entry 3405 (class 0 OID 16414)
-- Dependencies: 222
-- Data for Name: product; Type: TABLE DATA; Schema: public; Owner: admin
--

INSERT INTO public.product VALUES (1, 'Program ERP', 'Software', 100000.00, 'ERP Program Web Mobile');


--
-- TOC entry 3420 (class 0 OID 0)
-- Dependencies: 225
-- Name: activity_activityid_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public.activity_activityid_seq', 1, true);


--
-- TOC entry 3421 (class 0 OID 0)
-- Dependencies: 217
-- Name: customers_customerid_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public.customers_customerid_seq', 23, true);


--
-- TOC entry 3422 (class 0 OID 0)
-- Dependencies: 219
-- Name: employee_employeeid_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public.employee_employeeid_seq', 13, true);


--
-- TOC entry 3423 (class 0 OID 0)
-- Dependencies: 223
-- Name: opportunity_opportunityid_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public.opportunity_opportunityid_seq', 1, true);


--
-- TOC entry 3424 (class 0 OID 0)
-- Dependencies: 221
-- Name: product_productid_seq; Type: SEQUENCE SET; Schema: public; Owner: admin
--

SELECT pg_catalog.setval('public.product_productid_seq', 2, true);


--
-- TOC entry 3251 (class 2606 OID 16451)
-- Name: activity activity_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.activity
    ADD CONSTRAINT activity_pkey PRIMARY KEY (activityid);


--
-- TOC entry 3237 (class 2606 OID 16399)
-- Name: customers customers_email_key; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.customers
    ADD CONSTRAINT customers_email_key UNIQUE (email);


--
-- TOC entry 3239 (class 2606 OID 16397)
-- Name: customers customers_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.customers
    ADD CONSTRAINT customers_pkey PRIMARY KEY (customerid);


--
-- TOC entry 3241 (class 2606 OID 16410)
-- Name: employee employee_email_key; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.employee
    ADD CONSTRAINT employee_email_key UNIQUE (email);


--
-- TOC entry 3243 (class 2606 OID 16408)
-- Name: employee employee_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.employee
    ADD CONSTRAINT employee_pkey PRIMARY KEY (employeeid);


--
-- TOC entry 3245 (class 2606 OID 16412)
-- Name: employee employee_username_key; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.employee
    ADD CONSTRAINT employee_username_key UNIQUE (username);


--
-- TOC entry 3249 (class 2606 OID 16431)
-- Name: opportunity opportunity_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.opportunity
    ADD CONSTRAINT opportunity_pkey PRIMARY KEY (opportunityid);


--
-- TOC entry 3247 (class 2606 OID 16421)
-- Name: product product_pkey; Type: CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.product
    ADD CONSTRAINT product_pkey PRIMARY KEY (productid);


--
-- TOC entry 3254 (class 2606 OID 16452)
-- Name: activity fk_activity_customer; Type: FK CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.activity
    ADD CONSTRAINT fk_activity_customer FOREIGN KEY (customerid) REFERENCES public.customers(customerid) ON DELETE CASCADE;


--
-- TOC entry 3252 (class 2606 OID 16432)
-- Name: opportunity fk_opportunity_customer; Type: FK CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.opportunity
    ADD CONSTRAINT fk_opportunity_customer FOREIGN KEY (customerid) REFERENCES public.customers(customerid) ON DELETE CASCADE;


--
-- TOC entry 3253 (class 2606 OID 16437)
-- Name: opportunity fk_opportunity_product; Type: FK CONSTRAINT; Schema: public; Owner: admin
--

ALTER TABLE ONLY public.opportunity
    ADD CONSTRAINT fk_opportunity_product FOREIGN KEY (productid) REFERENCES public.product(productid) ON DELETE SET NULL;


-- Completed on 2025-09-22 12:31:14

--
-- PostgreSQL database dump complete
--

