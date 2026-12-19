terraform {
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }

    archive = {
      source  = "hashicorp/archive"
      version = "~> 2.0"
    }
  }
}

provider "aws" {
  region = "us-east-1"
}

locals {
  storage_functions = {
    upload_url = {
      function_name = "CreateUploadUrl"
      handler       = "Storage.Lambda::Storage.Lambda.Functions_CreateUploadUrl_Generated::CreateUploadUrl"
    }

    fetch_url = {
      function_name = "CreateFetchUrl"
      handler       = "Storage.Lambda::Storage.Lambda.Functions_CreateFetchUrl_Generated::CreateFetchUrl"
    }

    delete_objects = {
      function_name = "DeleteObjects"
      handler       = "Storage.Lambda::Storage.Lambda.Functions_DeleteObjectsAsync_Generated::DeleteObjectsAsync"
    }
  }
}

resource "aws_iam_role" "storage_role" {
  name = "storage_url"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Action = "sts:AssumeRole"
        Effect = "Allow"
        Principal = {
          Service = "lambda.amazonaws.com"
        }
      }
    ]
  })
}

data "archive_file" "storage_archive" {
  type        = "zip"
  source_dir  = "${path.module}/../Storage.Lambda/bin/Release/publish"
  output_path = "${path.module}/artifacts/storage.zip"
}

resource "aws_lambda_function" "storage" {
  for_each = local.storage_functions

  filename         = data.archive_file.storage_archive.output_path
  source_code_hash = filebase64sha256(data.archive_file.storage_archive.output_path)
  runtime          = "dotnet10"
  role             = aws_iam_role.storage_role.arn
  memory_size      = 128
  timeout          = 30

  function_name = each.value.function_name
  handler       = each.value.handler
}
