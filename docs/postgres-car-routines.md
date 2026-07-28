# PostgreSQL car routine contract

The API uses the `public` schema by default. Create the following routines with exactly these names and parameter names. The API sends `features` as a JSONB array, for example `["DRS","Halo"]`.

## Read functions

```sql
create function car_get_all()
returns table (
  id text, make text, model text, year integer, type text, driver text,
  engine text, horsepower integer, top_speed_kmh integer, weight_kg integer,
  features jsonb, is_engine_running boolean
);

create function car_get_by_id(p_id text)
returns table (
  id text, make text, model text, year integer, type text, driver text,
  engine text, horsepower integer, top_speed_kmh integer, weight_kg integer,
  features jsonb, is_engine_running boolean
);
```

`car_get_by_id` must return zero rows when the car does not exist.

## Write procedures

```sql
create procedure car_create(
  p_id text, p_make text, p_model text, p_year integer, p_type text, p_driver text,
  p_engine text, p_horsepower integer, p_top_speed_kmh integer, p_weight_kg integer,
  p_features jsonb, p_is_engine_running boolean
);

create procedure car_update(
  p_id text, p_make text, p_model text, p_year integer, p_type text, p_driver text,
  p_engine text, p_horsepower integer, p_top_speed_kmh integer, p_weight_kg integer,
  p_features jsonb, p_is_engine_running boolean
);

create procedure car_delete(p_id text);
```

`car_create`, `car_update`, and `car_delete` are invoked with `CALL`. The API checks existence before update/delete; the procedures do not need to return a value. Ensure `id` is unique, ideally as the primary key of your car table.
