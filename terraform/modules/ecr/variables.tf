variable "name_prefix" {
  description = "Name prefix for repositories"
  type        = string
}

variable "repositories" {
  description = "List of repository names to create"
  type        = list(string)
  default     = ["backend", "frontend", "migrator"]
}

variable "image_retention_count" {
  description = "Number of recent images to keep - older will be deleted"
  type        = number
  default     = 10
}
