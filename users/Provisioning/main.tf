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
}

variable "db_password" {
  description = "PostgreSQL password"
  type        = string
}

resource "aws_db_instance" "users_db" {
  db_name = "users"
  allocated_storage   = 5
  engine              = "postgres"
  engine_version      = "16"
  instance_class      = "db.t3.micro"
  username            = var.db_username
  password            = var.db_password
  publicly_accessible = true
  skip_final_snapshot = true
}

resource "aws_s3_bucket" "users" {
  bucket = "users"
}

resource "aws_s3_bucket_cors_configuration" "users" {
  bucket = aws_s3_bucket.users.id

  cors_rule {
    allowed_headers = ["*"]
    allowed_methods = ["GET", "PUT"]
    allowed_origins = ["http://localhost:5173"]
  }
}
