terraform {
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
  }
}

provider "aws" {
  region = "us-east-1"
}

variable "db_username" {
  description = "PostgreSQL username"
  type        = string
  sensitive   = true
}

variable "db_password" {
  description = "PostgreSQL password"
  type        = string
  sensitive   = true
}

resource "aws_db_instance" "users_db" {
  db_name             = "users"
  allocated_storage   = 5
  engine              = "postgres"
  engine_version      = "16"
  instance_class      = "db.t3.micro"
  username            = var.db_username
  password            = var.db_password
  publicly_accessible = true
  skip_final_snapshot = true
}

variable "users_bucket" {
  description = "Users bucket name"
  type        = string
  default     = "users"
}

resource "aws_s3_bucket" "users" {
  bucket = var.users_bucket
}

resource "aws_s3_bucket_cors_configuration" "users" {
  bucket = aws_s3_bucket.users.id

  cors_rule {
    allowed_headers = ["*"]
    allowed_methods = ["GET", "PUT"]
    allowed_origins = ["http://localhost:5173"]
  }
}

variable "db_connection_string" {
  description = "PostgreSQL connection string"
  type        = string
  sensitive   = true
}

resource "aws_secretsmanager_secret" "db_connection_string" {
  name = "DbConnectionString"
}

resource "aws_secretsmanager_secret_version" "db_connection_string" {
  secret_id                = aws_secretsmanager_secret.db_connection_string.id
  secret_string_wo         = var.db_connection_string
  secret_string_wo_version = 1
}

variable "rabbit_mq_user" {
  description = "RabbitMQ user"
  type        = string
  sensitive   = true
}

variable "rabbit_mq_password" {
  description = "RabbitMQ password"
  type        = string
  sensitive   = true
}

resource "aws_secretsmanager_secret" "rabbit_mq" {
  name = "RabbitMq"
}

resource "aws_secretsmanager_secret_version" "rabbit_mq" {
  secret_id = aws_secretsmanager_secret.rabbit_mq.id
  secret_string_wo = jsonencode({
    Host     = "localhost"
    Port     = 5672
    Username = var.rabbit_mq_user
    Password = var.rabbit_mq_password
  })
  secret_string_wo_version = 1
}

variable "storage_url" {
  description = "Storage URL"
  type        = string
  sensitive   = true
}

resource "aws_secretsmanager_secret" "storage" {
  name = "Storage"
}

resource "aws_secretsmanager_secret_version" "storage" {
  secret_id = aws_secretsmanager_secret.storage.id
  secret_string_wo = jsonencode({
    Url    = var.storage_url
    Bucket = var.users_bucket
  })
  secret_string_wo_version = 1
}

variable "keycloak_secret" {
  description = "Keycloak secret"
  type        = string
  sensitive   = true
}

resource "aws_secretsmanager_secret" "keycloak_secret" {
  name = "Keycloak"
}

resource "aws_secretsmanager_secret_version" "keycloak_secret" {
  secret_id = aws_secretsmanager_secret.keycloak_secret.id
  secret_string_wo = jsonencode({
    "realm" : "users",
    "auth-server-url" : "http://localhost:8080/",
    "ssl-required" : "none",
    "resource" : "user",
    "verify-token-audience" : true,
    "credentials" : {
      "secret" : var.keycloak_secret
    },
    "enableRolesMapping" : 2,
    "roleClaimType" : "resource_access.user.roles"
  })
  secret_string_wo_version = 2
}

variable "keycloak_admin_secret" {
  description = "Keycloak admin secret"
  type        = string
  sensitive   = true
}

resource "aws_secretsmanager_secret" "keycloak_admin_secret" {
  name = "KeycloakAdmin"
}

resource "aws_secretsmanager_secret_version" "keycloak_admin_secret" {
  secret_id = aws_secretsmanager_secret.keycloak_admin_secret.id
  secret_string_wo = jsonencode({
    "realm" : "master",
    "auth-server-url" : "http://localhost:8080/",
    "ssl-required" : "none",
    "resource" : "users-admin",
    "verify-token-audience" : true,
    "credentials" : {
      "secret" : var.keycloak_admin_secret
    }
  })
  secret_string_wo_version = 1
}

resource "aws_secretsmanager_secret" "open_telemetry_url" {
  name = "OpenTelemetryUrl"
}

resource "aws_secretsmanager_secret_version" "open_telemetry_url" {
  secret_id                = aws_secretsmanager_secret.open_telemetry_url.id
  secret_string_wo         = "http://localhost:4317"
  secret_string_wo_version = 1
}
