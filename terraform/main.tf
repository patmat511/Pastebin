# VPC Module
module "vpc" {
  source = "./modules/vpc"

  name_prefix           = local.name_prefix
  vpc_cidr              = var.vpc_cidr
  availability_zones    = var.availability_zones
  public_subnet_cidrs   = var.public_subnet_cidrs
  private_subnet_cidrs  = var.private_subnet_cidrs
  isolated_subnet_cidrs = var.isolated_subnet_cidrs
  single_nat_gateway    = var.single_nat_gateway

  cluster_name = "${local.name_prefix}-eks"
}

# ECR Module 
module "ecr" {
  source = "./modules/ecr"

  name_prefix           = local.name_prefix
  repositories          = ["backend", "frontend", "migrator"]
  image_retention_count = 10
}

# EKS Module
module "eks" {
  source = "./modules/eks"

  cluster_name       = "${local.name_prefix}-eks"
  kubernetes_version = var.kubernetes_version
  vpc_id             = module.vpc.vpc_id
  subnet_ids         = concat(module.vpc.public_subnet_ids, module.vpc.private_subnet_ids)
  node_subnet_ids    = module.vpc.private_subnet_ids
  node_instance_type = var.node_instance_type
  node_desired_size  = var.node_desired_size
  node_min_size      = var.node_min_size
  node_max_size      = var.node_max_size

  tags = local.common_tags
}

# Get EKS node security group for RDS firewall
data "aws_eks_cluster" "this" {
  name       = module.eks.cluster_name
  depends_on = [module.eks]
}

# RDS Module
module "rds" {
  source = "./modules/rds"

  name_prefix               = local.name_prefix
  vpc_id                    = module.vpc.vpc_id
  subnet_ids                = module.vpc.isolated_subnet_ids
  allowed_security_group_id = data.aws_eks_cluster.this.vpc_config[0].cluster_security_group_id
  db_name                   = var.db_name
  db_username               = var.db_username
  instance_class            = var.rds_instance_class
  allocated_storage         = var.rds_allocated_storage
  multi_az                  = var.rds_multi_az
  skip_final_snapshot       = var.rds_skip_final_snapshot

  tags = local.common_tags
}

# CloudWatch Module 
module "cloudwatch" {
  source = "./modules/cloudwatch"

  name_prefix        = local.name_prefix
  aws_region         = var.aws_region
  cluster_name       = module.eks.cluster_name
  rds_instance_id    = module.rds.identifier
  log_retention_days = var.log_retention_days

  tags = local.common_tags
}
