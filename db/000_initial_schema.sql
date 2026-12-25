--create database University;
use University

create table Аудитории (
    Код int primary key identity (1,1) not null,
    Номер int not null,
    Название nvarchar(50)
);

create table ВидыЗанятий (
    Код int primary key identity (1,1) not null,
    Название nvarchar(50) not null
);

create table ВидыОбразования (
    Код int primary key identity (1,1) not null,
    Название nvarchar(50) not null
);

create table Группы (
    Код int primary key identity (1,1) not null,
    Название nvarchar(50) not null,
    КодСпециальности int not null,
    Курс tinyint not null,
    ГодПоступления smallint null
);

create table Дисциплина (
    Код int primary key identity (1,1) not null,
    КодПредмета int not null,
    КодПреподавателя int not null,
    КодГруппы int not null,
    КодФормыКонтроля int null,
    Семестр tinyint not null
);

create table ДокументыПреподавателей (
    Код int primary key identity (1,1) not null,
    КодПреподавателя int not null,
    ВидДокумента nvarchar(100) not null,
    Серия nvarchar(50) null,
    Номер nvarchar(50) null,
    ДатаВыдачи date null,
    МестоВыдачи nvarchar(250) null,
    КодВидаОбразования int null,
    УчебноеЗаведение nvarchar(250) null
);

create table ДокументыСтудентов (
    Код int primary key identity (1,1) not null,
    КодСтудента int not null,
    ВидДокумента nvarchar(100) not null,
    Серия nvarchar(30) null,
    Номер nvarchar(50) null,
    ДатаВыдачи date null,
    МестоВыдачи nvarchar(250) null,
    КодВидаОбразования int null,
    УчебноеЗаведение nvarchar(250) null
);

create table Национальности (
    Код int primary key identity (1,1) not null,
    Название nvarchar(100) not null
);

create table Предметы (
    Код int primary key identity (1,1) not null,
    Название nvarchar(200) not null,
    Лекции smallint not null,
    Практическое smallint not null,
    Семинары smallint not null,
    Лабораторные smallint not null,
    Зачет smallint not null,
    Консультация smallint not null,
    Экзамен smallint not null,
    Рейтинг smallint not null,
    ДругиеРаботы smallint not null,
    Курсовые bit not null
);


create table Преподаватели (
    Код int primary key identity (1,1) not null,
    Фамилия nvarchar(100) not null,
    Имя nvarchar(100) not null,
    Отчество nvarchar(100) null,
    ДатаРождения date null,
    Пол nvarchar(10) null,
    КодНациональности int null,
    Адрес nvarchar(300) null,
    Телефон nvarchar(30) null,
    ЭлектроннаяПочта nvarchar(150) null,
    СемейноеПоложение nvarchar(50) null,
    КоличествоДетей smallint not null,
    УченаяСтепень nvarchar(100) null,
    УченоеЗвание nvarchar(100) null,
    Должность nvarchar(150) null
	);

	create table РасписаниеЗанятий (
    Код int primary key identity (1,1) not null,
    Неделя TinyInt not null,
	Дата Date not null,
	Пара TinyInt not null,
	КодГруппы Int not null,
	КодПреподавателя int not null,
	КодДисциплины int not null,
	КодАудитории int not null,
	КодВидаЗанятия int not null
	);

	create table РодителиСтудентов (
    Код int primary key identity (1,1) not null,
    Фамилия nvarchar(100) not null,
    Имя nvarchar(100) not null,
    Отчество nvarchar(100) null,
    КодСтудента Int not null,
	СтепеньРодства nvarchar(20) not null,
	Адрес nvarchar(300) null,
	Телефон nvarchar(30) null,
	ЭлектроннаяПочта nvarchar(50)
	);

	Create Table Специальности (
	Код int primary key identity (1,1) not null,
	Название nvarchar(200) not null
	);

	Create Table Страны (
	Код int primary key identity (1,1) not null,
	Название nvarchar(100) not null
	);

	Create Table Студенты (
	Код int primary key identity (1,1) not null,
	Фамилия nvarchar(100) not null,
    Имя nvarchar(100) not null,
    Отчество nvarchar(100) null,
	ДатаРождения date not null,
	Пол nvarchar(10) not null,
	КодНациональсти int null,
	КодСтраныРождения int null,
	Область nvarchar(100) null,
	Город nvarchar(100)  null,
	Район nvarchar(100) null,
	СельСовет nvarchar(100) null,
	Село nvarchar(100) null,
	Адрес nvarchar(300) null,
	Телефон nvarchar(30) null,
	ЭлектроннаяПочта nvarchar(150) null,
	Фото varbinary(max) null,
	Образование nvarchar(150) null,
	ВоенноОбязанный bit not null,
	ТипВойска nvarchar(100) null,
	ВоинскаяЧасть nvarchar(100) null,
	ВоинскоеЗвание nvarchar(100) null,
	Сирота bit null,
	Инвалид bit null,
	СемейноеПоложение nvarchar(50) null,
	КоличествоДетей SmallInt not null,
	ФормаОбучения nvarchar(50) null
	);

	Create Table СтудентыГрупп (
	Код int primary key identity (1,1) not null,
	КодСтудента int not null,
	КодГруппы int not null,
	ДатаЗачисления date not null,
	ДатаОтчисления date null
	);

	Create Table ТипыАудиторий (
	Код int primary key identity (1,1) not null,
	Название nvarchar(100) not null
	);

	Create Table ФормыКонтроля(
	Код int primary key identity (1,1) not null,
	Название nvarchar (50) not null
	);