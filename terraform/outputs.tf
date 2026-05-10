# Network 
output "vpc_id" {
  description = "VPC ID"
  value       = module.vpc.vpc_id
}

# EKS 
output "eks_cluster_name" {
  description = "EKS cluster name"
  value       = module.eks.cluster_name
}

output "eks_cluster_endpoint" {
  description = "EKS cluster API endpoint"
  value       = module.eks.cluster_endpoint
}

output "kubectl_config_command" {
  description = "Command to update kubeconfig for kubectl access"
  value       = "aws eks update-kubeconfig --region ${var.aws_region} --name ${module.eks.cluster_name}"
}

output "eks_oidc_provider_arn" {
  description = "OIDC provider ARN for IRSA roles"
  value       = module.eks.oidc_provider_arn
}

# ECR 
output "ecr_repository_urls" {
  description = "Map of ECR repository URLs by component name"
  value       = module.ecr.repository_urls
}

output "ecr_login_command" {
  description = "Command to authenticate Docker with ECR"
  value       = "aws ecr get-login-password --region ${var.aws_region} | docker login --username AWS --password-stdin ${data.aws_caller_identity.current.account_id}.dkr.ecr.${var.aws_region}.amazonaws.com"
}

# RDS 
output "rds_endpoint" {
  description = "RDS PostgreSQL endpoint"
  value       = module.rds.endpoint
}

output "rds_port" {
  description = "RDS PostgreSQL port"
  value       = module.rds.port
}

output "rds_secret_arn" {
  description = "Secrets Manager ARN containing RDS master password"
  value       = module.rds.secret_arn
}

output "rds_secret_name" {
  description = "Secrets Manager secret name for RDS password"
  value       = module.rds.secret_name
}

output "rds_get_password_command" {
  description = "Command to retrieve RDS master password from Secrets Manager"
  value       = "aws secretsmanager get-secret-value --secret-id ${module.rds.secret_name} --region ${var.aws_region} --query SecretString --output text | jq -r '.password'"
  sensitive   = false
}

# CloudWatch 
output "cloudwatch_dashboard_url" {
  description = "Direct URL to CloudWatch Dashboard"
  value       = module.cloudwatch.dashboard_url
}

output "application_log_group" {
  description = "CloudWatch log group for application logs used by FluentBit"
  value       = module.cloudwatch.application_log_group_name
}

# AWS Account info 
data "aws_caller_identity" "current" {}

output "aws_account_id" {
  description = "AWS Account ID"
  value       = data.aws_caller_identity.current.account_id
}

output "aws_user_id" {
  description = "AWS User ID"
  value       = data.aws_caller_identity.current.user_id
}

output "aws_region" {
  description = "AWS region"
  value       = var.aws_region
}
