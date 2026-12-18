use DOC_INOUT_NEW
select * from TransactionType

ALTER TABLE TransactionType
ADD Type_Code VARCHAR(10);

UPDATE TransactionType set Type_Code = 'I' where [Value] = 'Internal'

UPDATE TransactionType set Type_Code = 'E' where [Value] = 'Eksternal'