# Data Projects

## Overview
This directory contains data-focused projects under the AI-DLC framework. These projects handle data pipelines, analytics, data warehousing, ETL/ELT processes, and data science workflows.

---

## Project Types

### 1. Greenfield / New Development
**Location**: `greenfield/`

Building data solutions from scratch:
- Modern data architectures
- Cloud-native data platforms
- Real-time data pipelines
- Data warehouse design
- Analytics platforms
- Data lake infrastructure

**Common Use Cases:**
- New data warehouse implementation
- Analytics platform creation
- Real-time reporting systems
- Data integration platforms
- Machine learning pipelines

**Tech Stack Recommendations:**
- **Orchestration**: Apache Airflow, Prefect, dbt
- **Processing**: Apache Spark, Polars, Pandas
- **Data Store**: DuckDB, Snowflake, BigQuery, Redshift
- **Streaming**: Kafka, Apache Flink, Spark Streaming
- **Visualization**: Power BI, Tableau, Metabase
- **Languages**: Python, SQL, Scala
- **IaC**: Terraform, Bicep

---

### 2. Legacy Modernization & Maintenance
**Location**: `legacy-modernization/`

Upgrading existing data systems:
- Migrating from legacy warehouses
- Modernizing ETL to ELT
- Performance optimization
- Data quality improvements
- Reducing operational complexity
- Modernizing tools and infrastructure

**Common Use Cases:**
- Moving from traditional DWH to cloud
- Modernizing batch jobs to streaming
- Migrating custom ETL to dbt
- Consolidating multiple data platforms
- Improving SLAs and reliability

**Considerations:**
- Data continuity and no data loss
- Gradual migration strategies
- Backward compatibility for downstream
- Historical data preservation

---

### 3. Digital Transformation Projects
**Location**: `digital-transformation/`

Enabling new data-driven business capabilities:
- Advanced analytics and insights
- Real-time dashboards and alerts
- Predictive analytics models
- Customer analytics platforms
- Operational intelligence
- Data-driven decision making

**Common Use Cases:**
- Real-time customer analytics
- Predictive maintenance systems
- Supply chain optimization
- Dynamic pricing engines
- Fraud detection systems
- Personalization platforms

**Tech Stack Recommendations:**
- **Real-time**: Apache Kafka, Spark Streaming
- **ML/AI**: TensorFlow, scikit-learn, LightGBM
- **Analytics**: Python, R, SQL
- **Dashboards**: Tableau, Looker, Metabase
- **Workflow**: Airflow, dbt, Prefect

---

### 4. Cloud Migration & Optimization
**Location**: `cloud-migration/`

Moving data infrastructure to cloud:
- Cloud data warehouse setup (Snowflake, BigQuery, Redshift)
- Cloud storage optimization (S3, Azure Blob, GCS)
- Managed service adoption
- Cost optimization
- Performance optimization for cloud
- Infrastructure as Code for data

**Common Use Cases:**
- On-premises DWH to cloud migration
- Hadoop to cloud transition
- Data lake setup in cloud
- Serverless data processing
- Multi-cloud data strategies

**Cloud Platforms:**
- **AWS**: Redshift, S3, Kinesis, Glue, EMR
- **Azure**: Synapse, Data Lake, Databricks
- **GCP**: BigQuery, Dataflow, Cloud Storage
- **Snowflake**: Platform-agnostic cloud DWH

---

## Folder Structure Template

```
data/[project-type]/[project-name]/
├── src/
│   ├── dbt/                            # dbt project (if using dbt)
│   │   ├── models/
│   │   │   ├── staging/
│   │   │   ├── marts/
│   │   │   └── intermediate/
│   │   ├── macros/
│   │   ├── tests/
│   │   ├── dbt_project.yml
│   │   └── packages.yml
│   ├── airflow/                        # Airflow DAGs (if using Airflow)
│   │   ├── dags/
│   │   │   ├── data_ingestion.py
│   │   │   └── data_transformation.py
│   │   ├── plugins/
│   │   └── airflow.cfg
│   ├── pipelines/                      # Python pipeline code
│   │   ├── extractors/
│   │   │   └── [source]_extractor.py
│   │   ├── transformers/
│   │   │   └── [domain]_transformer.py
│   │   ├── loaders/
│   │   │   └── [destination]_loader.py
│   │   ├── utils/
│   │   └── config.py
│   ├── sql/                            # SQL scripts
│   │   ├── ddl/                        # Create tables
│   │   ├── transformations/            # Transform logic
│   │   └── analytics/                  # Analytical queries
│   ├── schemas/                        # Data schemas
│   │   ├── json_schema/
│   │   └── parquet_schema/
│   └── __init__.py
├── tests/
│   ├── unit/
│   │   └── test_transformers.py
│   ├── integration/
│   │   └── test_pipelines.py
│   ├── data_quality/
│   │   └── test_data_contracts.py
│   ├── fixtures/
│   │   ├── conftest.py
│   │   └── sample_data.parquet
│   └── __init__.py
├── notebooks/                          # Exploratory analysis
│   ├── exploratory/
│   └── validation/
├── docs/
│   ├── architecture.md                 # Data architecture
│   ├── data_dictionary.md              # Data definitions
│   ├── pipeline_guide.md               # How pipelines work
│   └── sla.md                          # Performance SLAs
├── scripts/
│   ├── bootstrap.sh                    # Initial setup
│   ├── run_pipeline.sh
│   └── validate_data.sh
├── docker-compose.yml                  # Local dev environment
├── requirements.txt
├── pyproject.toml
├── Dockerfile
├── .dbt/profiles.yml                   # dbt configuration
├── pytest.ini
├── README.md
└── .gitignore
```

---

## Data Pipeline Development Workflow

### Typical Pipeline Architecture
```
Extract → Validate → Transform → Load → Validate → Serve
```

### Extract (Data Ingestion)

**Python Example:**
```python
class DataExtractor:
    async def extract_from_api(self, endpoint: str) -> pd.DataFrame:
        async with aiohttp.ClientSession() as session:
            async with session.get(endpoint) as resp:
                data = await resp.json()
                return pd.DataFrame(data)
    
    def extract_from_file(self, filepath: str) -> pd.DataFrame:
        if filepath.endswith('.parquet'):
            return pd.read_parquet(filepath)
        elif filepath.endswith('.csv'):
            return pd.read_csv(filepath)
```

### Transform (Data Transformation)

**dbt Example:**
```sql
-- models/marts/customer_summary.sql
with customer_data as (
    select * from {{ ref('stg_customers') }}
)
select
    customer_id,
    count(*) as order_count,
    sum(amount) as total_spent
from customer_data
group by customer_id
```

**Python Example:**
```python
class DataTransformer:
    @staticmethod
    def clean_customer_data(df: pd.DataFrame) -> pd.DataFrame:
        return (
            df
            .drop_duplicates(subset=['customer_id'])
            .assign(
                created_at=pd.to_datetime(df['created_at']),
                is_active=(df['status'] == 'active')
            )
            .dropna(subset=['email'])
        )
```

### Load (Data Loading)

**Python Example:**
```python
class DataLoader:
    def __init__(self, connection_string: str):
        self.engine = create_engine(connection_string)
    
    def load_to_database(self, df: pd.DataFrame, table_name: str):
        df.to_sql(table_name, self.engine, if_exists='append', index=False)
    
    async def load_to_data_lake(self, df: pd.DataFrame, path: str):
        df.to_parquet(f"s3://{path}")
```

### Validation (Data Quality)

**Great Expectations Example:**
```python
import great_expectations as gx

context = gx.get_context()
validator = context.get_validator(
    batch_request=batch_request
)

validator.expect_column_values_to_be_in_set(
    column="status",
    value_set=["active", "inactive", "pending"]
)

validator.expect_column_values_to_not_be_null(column="customer_id")
```

---

## Key Technologies

### Orchestration
| Tool | Best For | Cloud |
|------|----------|-------|
| **dbt** | SQL transformations | Cloud-native |
| **Airflow** | Complex workflows | Self-hosted or managed |
| **Prefect** | Modern data workflows | Cloud-first |
| **Dagster** | Data-aware workflows | Cloud-native |

### Processing
| Tool | Best For | Scalability |
|------|----------|-------------|
| **Pandas** | Small to medium data | Single machine |
| **Polars** | Fast processing | Single machine |
| **Spark** | Distributed processing | Cluster/cloud |
| **Flink** | Streaming | Distributed |

### Storage
| System | Type | Best For |
|--------|------|----------|
| **DuckDB** | Analytical DB | Local/single machine |
| **Snowflake** | Cloud DWH | Enterprise data |
| **BigQuery** | Cloud data warehouse | Google Cloud |
| **Redshift** | Cloud DWH | AWS |
| **Data Lake** | Raw data storage | All raw data |

---

## Data Quality & Testing

### Test Strategy

1. **Schema Validation**
   ```python
   assert df.columns.tolist() == expected_columns
   assert df['customer_id'].dtype == 'int64'
   ```

2. **Data Quality Tests**
   ```python
   assert df['customer_id'].is_unique
   assert df['created_at'].min() > cutoff_date
   assert (df['amount'] >= 0).all()
   ```

3. **Pipeline Tests**
   ```python
   @pytest.mark.asyncio
   async def test_extract_transform_load():
       data = await extractor.extract()
       transformed = transformer.transform(data)
       assert len(transformed) > 0
   ```

### Monitoring & Alerting

**Key Metrics to Monitor:**
- Data freshness (time since last update)
- Row counts (unexpected changes)
- Null values (data quality issues)
- Pipeline latency (SLA breaches)
- Error rates (pipeline failures)

---

## Performance & Scalability

### Query Optimization
- **Partitioning**: By date, region, or other dimension
- **Indexing**: On frequently filtered columns
- **Materialized Views**: Pre-computed aggregations
- **Denormalization**: Strategic for analytics

### Data Partitioning Example
```
s3://data-lake/customers/
├── year=2023/month=01/customers_data.parquet
├── year=2023/month=02/customers_data.parquet
└── year=2024/month=01/customers_data.parquet
```

### Performance Targets
- Daily pipeline execution: < 1 hour
- Report generation: < 5 minutes
- Query latency: < 10 seconds
- Data freshness: < 24 hours (or specified SLA)

---

## Documentation Requirements

### For Every Pipeline

1. **Data Dictionary**: Field names, types, definitions
2. **Lineage**: Where data comes from and goes to
3. **SLAs**: Refresh frequency, latency targets
4. **Runbook**: How to troubleshoot issues
5. **Ownership**: Who maintains this pipeline

### Example Data Dictionary
```markdown
## Customer Events Table

| Column | Type | Description | Example |
|--------|------|-------------|---------|
| event_id | STRING | Unique event identifier | evt_12345 |
| customer_id | INT | Customer reference | 98765 |
| event_type | STRING | Type of event | purchase, click |
| event_ts | TIMESTAMP | When event occurred | 2024-03-20 10:30:00 |
| amount | DECIMAL | Transaction amount | 99.99 |

**Source**: Customer tracking system
**Freshness**: Real-time
**Owner**: Analytics team
```

---

## Cloud Deployment

### AWS Example
```python
# Using boto3 for S3
import boto3

s3_client = boto3.client('s3')
df.to_parquet('data.parquet')
s3_client.upload_file('data.parquet', 'my-bucket', 'data/data.parquet')
```

### Azure Example
```python
# Using Azure SDK
from azure.storage.blob import BlobServiceClient

blob_service_client = BlobServiceClient.from_connection_string(connection_string)
blob_client = blob_service_client.get_blob_client(
    container="data",
    blob="data/data.parquet"
)
blob_client.upload_blob(data)
```

### GCP Example
```python
# Using Google Cloud Storage
from google.cloud import storage

client = storage.Client()
bucket = client.bucket('my-bucket')
blob = bucket.blob('data/data.parquet')
blob.upload_from_filename('data.parquet')
```

---

## Testing & Quality Assurance

### Testing Pyramid for Data
```
      Contracts (5%)
     /          \
   Metrics      Quality (25%)
  /                    \
Integration Tests (30%)
/                       \
Unit Tests (40%)
```

### Unit Tests
```python
def test_customer_transform():
    input_df = pd.DataFrame({
        'customer_id': [1, 2],
        'name': ['Alice', 'Bob']
    })
    output = transform_customer_data(input_df)
    assert len(output) == 2
    assert output['name'].str.len().min() > 0
```

### Integration Tests
```python
@pytest.fixture
def test_database():
    # Setup test database
    yield db
    # Cleanup
```

---

## Contributing

1. Create feature branch: `git checkout -b feature/pipeline-name`
2. Develop pipeline in isolated environment
3. Write tests: `pytest tests/`
4. Validate data quality
5. Document changes
6. Push and create PR
7. Code review and merge

---

## Troubleshooting

### Pipeline Performance Issues
- Check data volume growth
- Verify table statistics are up-to-date
- Profile slow queries
- Consider partitioning strategy

### Data Quality Issues
- Review recent source system changes
- Check for increased null values
- Validate transformation logic
- Review data contracts

### Scaling Issues
- Distribute processing across cluster
- Optimize resource allocation
- Implement caching strategies
- Consider pushing compute to warehouse

---

## Resources

- [dbt Documentation](https://docs.getdbt.com/)
- [Apache Airflow Docs](https://airflow.apache.org/docs/)
- [Spark Documentation](https://spark.apache.org/docs/latest/)
- [Great Expectations](https://greatexpectations.io/)
- [Data Engineering Best Practices](https://www.fundamentals.data.org/)

---

## Quick Links

- [Mob Elaboration Template](../templates/mob-elaboration-template.md)
- [Bolt Sprint Template](../templates/bolt-sprint-template.md)
- [Framework Principles](../docs/framework/ai-dlc-principles.md)

---

**Ready to start?** Choose your project type and build your data solution!
