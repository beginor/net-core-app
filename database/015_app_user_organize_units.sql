-- Table: public.app_user_organize_units

-- DROP TABLE IF EXISTS public.app_user_organize_units;

CREATE TABLE IF NOT EXISTS public.app_user_organize_units
(
    user_id character varying(32) COLLATE pg_catalog."default" NOT NULL,
    organize_unit_id bigint NOT NULL,
    CONSTRAINT pk_app_user_organize_units PRIMARY KEY (user_id, organize_unit_id),
    CONSTRAINT fk_app_user_organize_units_user_id FOREIGN KEY (user_id)
        REFERENCES public.app_users (id) MATCH SIMPLE
        ON UPDATE CASCADE
        ON DELETE CASCADE,
    CONSTRAINT fk_app_user_organize_units_organize_unit_id FOREIGN KEY (organize_unit_id)
        REFERENCES public.app_organize_units (id) MATCH SIMPLE
        ON UPDATE CASCADE
        ON DELETE CASCADE
)

TABLESPACE pg_default;

ALTER TABLE IF EXISTS public.app_user_organize_units
    OWNER to postgres;

COMMENT ON TABLE public.app_user_organize_units
    IS '用户组织单元关联';

COMMENT ON COLUMN public.app_user_organize_units.user_id
    IS '用户ID';

COMMENT ON COLUMN public.app_user_organize_units.organize_unit_id
    IS '组织单元ID';

-- Index: ix_app_user_organize_units_organize_unit_id

-- DROP INDEX IF EXISTS public.ix_app_user_organize_units_organize_unit_id;

CREATE INDEX IF NOT EXISTS ix_app_user_organize_units_organize_unit_id
    ON public.app_user_organize_units USING btree
    (organize_unit_id ASC NULLS LAST)
    TABLESPACE pg_default;
