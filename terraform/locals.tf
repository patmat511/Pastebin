locals {
  # Prefix for all resources
  name_prefix = "${var.project_name}-${var.environment}"

  # Common tags applied to every resource via provider default_tags
  common_tags = {
    Project     = var.project_name
    Environment = var.environment
    ManagedBy   = "Terraform"
    Owner       = "Patryk Matusiak"
  }
}
