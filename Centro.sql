
CREATE DATABASE centro;
use centro;
drop table pessoa;

create table usuario (
id int not null primary key auto_increment,
nome varchar(30),
senha varchar(20)
);

insert into usuario values(default, 'matumona','1234');

CREATE TABLE pessoa (
    id_pessoa INT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE
);


CREATE TABLE formando (
    id_pessoa INT PRIMARY KEY,
    documento VARCHAR(50) NOT NULL UNIQUE,
    FOREIGN KEY(id_pessoa)
    REFERENCES pessoa(id_pessoa)
);

CREATE TABLE formador (
id_pessoa INT PRIMARY KEY,
habilitacao VARCHAR(150) NOT NULL,
area_competencia VARCHAR(150) NOT NULL,
FOREIGN KEY(id_pessoa)
REFERENCES pessoa(id_pessoa)
);

CREATE TABLE curso (
    id_curso int PRIMARY KEY  auto_increment,
    nome VARCHAR(150) NOT NULL,
    duracao INT NOT NULL CHECK (duracao > 0),
    carga_horaria INT NOT NULL CHECK (carga_horaria >= 0),
    modalidade  varchar(100) NOT NULL
);

CREATE TABLE modulo (
    id_modulo INT PRIMARY KEY  auto_increment,
    id_curso INT,
    nome VARCHAR(150) NOT NULL,
    carga_horaria INT NOT NULL CHECK (carga_horaria >= 0),
    FOREIGN KEY (id_curso) REFERENCES curso (id_curso) 
);

CREATE TABLE inscricao (
    id_inscricao INT PRIMARY KEY auto_increment,
	id_formando INT,
	id_curso INT,
    estado varchar(20) NOT NULL DEFAULT 'Pendente',
    data_inscricao date NOT NULL,
    foreign key (id_formando) REFERENCES formando(id_pessoa),
    foreign key (id_curso) REFERENCES curso(id_curso)
);

CREATE TABLE certificado (
    id_certificado INT not null PRIMARY KEY auto_increment,
	id_inscricao INT,
    codigo int (50) NOT NULL UNIQUE,
    data_emissao date NOT NULL,
    foreign key (id_inscricao) REFERENCES inscricao(id_inscricao)
);  
SELECT
    c.id_certificado,
    c.codigo,
    c.data_emissao,

    i.id_inscricao,
    p.nome AS formando,
    cu.nome AS curso,

    i.estado,
    i.data_inscricao

FROM certificado c
INNER JOIN inscricao i
    ON c.id_inscricao = i.id_inscricao
INNER JOIN formando f
    ON i.id_formando = f.id_pessoa
INNER JOIN pessoa p
    ON f.id_pessoa = p.id_pessoa
INNER JOIN curso cu
    ON i.id_curso = cu.id_curso;
CREATE TABLE avaliacao (
    id_avaliacao INT PRIMARY KEY auto_increment,
	id_inscricao INT, 
    id_modulo INT,
    nota float(5,2) NOT NULL,
    data_avaliacao date NOT NULL,
    foreign key(id_inscricao) REFERENCES inscricao(id_inscricao),
	foreign key (id_modulo) REFERENCES modulo(id_modulo)
);


CREATE TABLE presenca (
    id_presenca  INT PRIMARY KEY auto_increment,
	id_inscricao INT,
	id_modulo    INT,
	data_sessao  DATE,
    presenca     varchar(20) not null,
    foreign key(id_inscricao) REFERENCES inscricao(id_inscricao),
    foreign key (id_modulo) REFERENCES modulo(id_modulo)
);
describe presenca;
SELECT 
    pr.id_presenca,
    pr.data_sessao,
    pr.presente,

    pe.nome AS formando,

    i.id_inscricao,
    i.estado,
    i.data_inscricao,

    m.id_modulo,
    m.nome AS modulo,
    m.carga_horaria,
    
    c.nome AS curso

FROM presenca pr

INNER JOIN inscricao i
    ON pr.id_inscricao = i.id_inscricao

INNER JOIN formando f
    ON i.id_formando = f.id_pessoa

INNER JOIN pessoa pe
    ON f.id_pessoa = pe.id_pessoa

INNER JOIN modulo m
    ON pr.id_modulo = m.id_modulo

INNER JOIN curso c
    ON m.id_curso = c.id_curso;
    

#inserção dos dados

INSERT INTO pessoa (nome,email)
VALUES
('João Manuel','joao@gmail.com'),
('Maria José','maria@gmail.com'),
('Carlos António','carlos@gmail.com'),
('Ana Paulo','ana@gmail.com');


INSERT INTO formando(id_pessoa, documento)
VALUES
(1,'DOC001'),
(2,'DOC002');

INSERT INTO formador
(id_pessoa,habilitacao,area_competencia)
VALUES
(3,'Licenciatura em Informática','Programação'),
(4,'Mestrado em Gestão','Gestão de Projectos');


INSERT INTO curso
(nome,duracao,carga_horaria,modalidade)
VALUES

('Programação C#',6,120,'Presencial'),

('Base de Dados SQL',4,80,'Online');


INSERT INTO modulo
(id_curso,nome,carga_horaria)
VALUES

(1,'Fundamentos C#',40),

(1,'Programação Orientada a Objectos',50),

(1,'Windows Forms',30);

INSERT INTO modulo
(id_curso,nome,carga_horaria)
VALUES

(2,'Introdução SQL',40),

(2,'Modelação Relacional',40);

INSERT INTO inscricao
(id_formando,id_curso,estado,data_inscricao)

VALUES

(1,1,'Ativa','2026-06-14'),

(2,2,'Ativa','2026-06-14');


INSERT INTO avaliacao
(id_inscricao,id_modulo,nota,data_avaliacao)

VALUES

(1,1,16.5,'2026-06-20'),

(1,2,18.0,'2026-07-01'),

(2,4,15.0,'2026-07-10');

INSERT INTO presenca
(id_inscricao,id_modulo,data_sessao,presente)

VALUES

(1,1,'2026-06-15','Sim'),

(1,1,'2026-06-16','Sim'),

(1,2,'2026-06-20','Nao'),

(2,4,'2026-07-11','Sim');

UPDATE inscricao
SET estado='Concluida'
WHERE id_inscricao=1;

INSERT INTO certificado
(id_inscricao,codigo,data_emissao)

VALUES

(1,'CERT-001','2026-07-30');


INSERT INTO formador_modulo
(id_pessoa,id_modulo)

VALUES

(3,1),

(3,2),

(4,4);



SELECT 
p.nome AS Formando,
c.nome AS Curso,
i.estado

FROM inscricao i

INNER JOIN formando f
ON i.id_formando=f.id_pessoa

INNER JOIN pessoa p
ON f.id_pessoa=p.id_pessoa

INNER JOIN curso c
ON i.id_curso=c.id_curso;