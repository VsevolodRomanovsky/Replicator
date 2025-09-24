CREATE OR REPLACE FUNCTION "Replicator"."UpdateAllReplicatorTableSequences"(
	instnumber numeric DEFAULT NULL::numeric)
    RETURNS SETOF sys.log_record 
AS $BODY$
/*******************************************************************************
Все права защищены © АМС.
--------------------------------------------------------------------------------
История создания:
Когда          	Версия   	Кто		Что
2025.04.03   	1.0.0.01  	ГСА		Создание функции
--------------------------------------------------------------------------------
Предназначение:
    Обновление последовательностей в соответствии с идентификаторами записей таблиц
--------------------------------------------------------------------------------
Аргументы:
	instNumber			– Код установки для определения диапазона идентификаторов
--------------------------------------------------------------------------------
Переменные:
	rec					– Текущая запись таблицы INFORMATION_SCHEMA.TABLES в цикле
--------------------------------------------------------------------------------
Константы:
	Отсутствуют
--------------------------------------------------------------------------------
Возвращаемое значение:
	Описание: таблица результатов обновления последовательностей
	NOT NULL: false
********************************************************************************/
	DECLARE rec RECORD;
	BEGIN
    	RAISE NOTICE 'Вызвана функция "Replicator"."UpdateAllReplicatorTableSequences"(instNumber := "%")', instNumber;
		FOR rec in
			SELECT  t.table_schema, t.table_name
			FROM INFORMATION_SCHEMA.TABLES t
			WHERE t.table_schema IN ('Replicator')
			AND t.table_type <> 'VIEW'
		LOOP
			RETURN QUERY SELECT success, COALESCE(message, 'Message was NULL. rec.table_schema = ' || rec.table_schema || '. rec.table_name = ' || rec.table_name) FROM ams."UpdateAmsTableSequences"(rec.table_schema, rec.table_name, instNumber);
   		END LOOP;
	END;
$BODY$
LANGUAGE plpgsql
VOLATILE;

COMMENT ON FUNCTION "Replicator"."UpdateAllReplicatorTableSequences"(numeric)
    IS 'Обновление последовательностей в соответствии с идентификаторами записей таблиц';
