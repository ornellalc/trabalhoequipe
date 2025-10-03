-- Cria o banco de dados
CREATE DATABASE IF NOT EXISTS gerenciamento
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_general_ci;

-- Seleciona o banco
USE gerenciamento;

-- Cria a tabela financeiro
CREATE TABLE IF NOT EXISTS financeiro (
  id INT AUTO_INCREMENT PRIMARY KEY,
  produto VARCHAR(120) NOT NULL,
  `data` DATE NOT NULL,
  `status` VARCHAR(30) NOT NULL,
  nome VARCHAR(120) NOT NULL
);
