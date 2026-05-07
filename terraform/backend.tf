terraform {
  backend "s3" {
    bucket         = "pastebin-tfstate-4895"
    key            = "dev/terraform.tfstate"
    region         = "eu-central-1"
    dynamodb_table = "pastebin-tfstate-lock"
    encrypt        = true
  }
}
