# [Project Name] - Greenfield Data Project

## Overview
[Brief description of the project]

**Purpose**: [ETL, Analytics, Data Warehouse, Real-time Pipeline, ML Pipeline]
**Data Sources**: [List sources]
**Target Audience**: [Who uses this data]
**Freshness**: [How often updated - real-time, daily, weekly]

---

## Project Setup

### Prerequisites
- Python 3.11+ (`python --version`)
- Docker & Docker Compose
- SQL database (PostgreSQL, Snowflake, BigQuery, etc.)
- Cloud credentials (if using cloud services)
- Git

### Development Environment Setup

```bash
# Clone repository
git clone [repository-url]
cd [project-name]

# Create virtual environment
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate

# Install dependencies
pip install -r requirements.txt
# Or with Poetry:
poetry install

# Set up environment
cp .env.example .env

# Run database migrations (if applicable)
alembic upgrade head

# Run tests
pytest

# Run pipeline locally
python -m src.pipelines.main
```

### Environment Configuration

Create `.env`:
```
# Data warehouse connection
WAREHOUSE_TYPE=postgresql  # or snowflake, bigquery, etc.
DATABASE_URL=postgresql://user:pass@localhost/data_db

# Cloud credentials (if using)
AWS_ACCESS_KEY_ID=your_key
AWS_SECRET_ACCESS_KEY=your_secret
GCP_PROJECT_ID=your_project

# Pipeline config
ENVIRONMENT=development
LOG_LEVEL=INFO
NOTIFICATION_EMAIL=team@example.com
```

---

## Project Structure

```
data/[project-type]/[project-name]/
├── src/
│   ├── pipelines/                  # ETL/ELT code
│   │   ├── extractors/             # Data extraction
│   │   │   ├── api_extractor.py
│   │   │   ├── database_extractor.py
│   │   │   └── file_extractor.py
│   │   ├── transformers/           # Data transformation
│   │   │   ├── customer_transformer.py
│   │   │   ├── order_transformer.py
│   │   │   └── aggregation.py
│   │   ├── loaders/                # Data loading
│   │   │   ├── data_warehouse_loader.py
│   │   │   ├── data_lake_loader.py
│   │   │   └── analytics_loader.py
│   │   ├── validation/             # Data quality checks
│   │   │   ├── schema_validator.py
│   │   │   └── business_rules.py
│   │   ├── orchestration/          # Workflow files (Airflow/dbt)
│   │   │   ├── dags/               # Airflow DAGs
│   │   │   └── dbt/                # dbt models
│   │   ├── config.py
│   │   ├── main.py                 # Pipeline entry point
│   │   └── __init__.py
│   ├── database/
│   │   ├── models.py               # SQLAlchemy ORM models
│   │   ├── database.py             # DB connections
│   │   └── migrations/             # Alembic migrations
│   ├── schemas/                    # Data schemas
│   │   ├── input_schemas.json
│   │   ├── output_schemas.json
│   │   └── parquet_schemas.py
│   ├── utils/
│   │   ├── logging.py
│   │   ├── helpers.py
│   │   └── decorators.py
│   └── __init__.py
├── tests/
│   ├── unit/
│   │   ├── test_transformers.py
│   │   ├── test_validators.py
│   │   └── test_utils.py
│   ├── integration/
│   │   ├── test_full_pipeline.py
│   │   └── test_data_warehouse.py
│   ├── data_quality/
│   │   ├── test_completeness.py
│   │   ├── test_accuracy.py
│   │   └── test_consistency.py
│   ├── fixtures/
│   │   ├── conftest.py
│   │   ├── sample_data.parquet
│   │   └── test_database.sql
│   └── __init__.py
├── notebooks/
│   ├── exploratory/
│   │   └── data_exploration.ipynb
│   └── validation/
│       └── data_quality_checks.ipynb
├── sql/
│   ├── ddl/                        # CREATE TABLE statements
│   │   ├── customers.sql
│   │   └── orders.sql
│   ├── transformations/            # Transformation logic
│   │   ├── customer_summary.sql
│   │   └── order_metrics.sql
│   └── analytics/                  # Analytical queries
│       └── customer_analytics.sql
├── dbt/                            # If using dbt
│   ├── models/
│   │   ├── staging/
│   │   ├── marts/
│   │   └── intermediate/
│   ├── macros/
│   ├── tests/
│   ├── dbt_project.yml
│   └── packages.yml
├── airflow/                        # If using Airflow
│   ├── dags/
│   │   ├── data_ingestion_dag.py
│   │   └── data_transformation_dag.py
│   ├── plugins/
│   └── airflow.cfg
├── docs/
│   ├── architecture.md             # Data architecture
│   ├── data_dictionary.md          # Field definitions
│   ├── pipeline_guide.md           # How to run
│   ├── sla.md                      # Performance SLAs
│   └── troubleshooting.md
├── scripts/
│   ├── bootstrap.sh                # Initial setup
│   ├── run_pipeline.sh
│   ├── validate_data.sh
│   └── backfill.py
├── docker-compose.yml              # Local dev environment
├── Dockerfile
├── requirements.txt
├── pyproject.toml
├── pytest.ini
├── .env.example
├── README.md
└── .gitignore
```

---

## Pipeline Architecture

### Data Flow
```
Source Systems → Extract → Validate → Transform → Load → Serve
```

### Extract Phase
```python
# src/pipelines/extractors/api_extractor.py
class APIExtractor:
    async def extract_customers(self, page_size: int = 1000) -> pd.DataFrame:
        """Extract customer data from API in batches."""
        all_data = []
        page = 0
        while True:
            response = await self._fetch_page(page, page_size)
            if not response['data']:
                break
            all_data.append(pd.DataFrame(response['data']))
            page += 1
        return pd.concat(all_data, ignore_index=True)
```

### Transform Phase
```python
# src/pipelines/transformers/customer_transformer.py
class CustomerTransformer:
    @staticmethod
    def clean_and_prepare(df: pd.DataFrame) -> pd.DataFrame:
        """Clean customer data and add calculated fields."""
        return (
            df
            .drop_duplicates(subset=['customer_id'])
            .assign(
                created_at=pd.to_datetime(df['created_at']),
                updated_at=pd.to_datetime(df['updated_at']),
                is_active=(df['status'] == 'active'),
                lifetime_value=df['total_purchase_amount'].astype(float)
            )
            .dropna(subset=['customer_id', 'email'])
        )
```

### Load Phase
```python
# src/pipelines/loaders/data_warehouse_loader.py
class DataWarehouseLoader:
    def load_to_warehouse(self, df: pd.DataFrame, table_name: str):
        """Load data to data warehouse with error handling."""
        try:
            df.to_sql(
                table_name,
                self.engine,
                method='multi',
                if_exists='append',
                index=False,
                chunksize=1000
            )
            logger.info(f"Loaded {len(df)} rows to {table_name}")
        except Exception as e:
            logger.error(f"Failed to load {table_name}: {str(e)}")
            raise
```

### Validation Phase
```python
# src/pipelines/validation/business_rules.py
class DataValidator:
    @staticmethod
    def validate_customer_data(df: pd.DataFrame) -> bool:
        """Validate customer data against business rules."""
        assert (df['customer_id'] > 0).all(), "customer_id must be positive"
        assert df['email'].str.contains('@').all(), "Invalid email format"
        assert (df['created_at'] <= df['updated_at']).all(), "Invalid timestamps"
        return True
```

---

## Main Pipeline Execution

```python
# src/pipelines/main.py
from src.pipelines.extractors import APIExtractor, DatabaseExtractor
from src.pipelines.transformers import CustomerTransformer
from src.pipelines.loaders import DataWarehouseLoader
from src.pipelines.validation import DataValidator

async def run_pipeline():
    # Extract
    extractor = APIExtractor(api_url=config.API_URL)
    raw_data = await extractor.extract_customers()
    
    # Validate input
    DataValidator.validate_input_schema(raw_data)
    
    # Transform
    transformer = CustomerTransformer()
    clean_data = transformer.clean_and_prepare(raw_data)
    
    # Validate output
    DataValidator.validate_customer_data(clean_data)
    
    # Load
    loader = DataWarehouseLoader(engine)
    loader.load_to_warehouse(clean_data, 'customers')
    
    logger.info("Pipeline execution completed successfully")

if __name__ == "__main__":
    asyncio.run(run_pipeline())
```

---

## Testing Strategy

### Unit Tests
**Location**: `tests/unit/`

```python
def test_customer_transformer_cleans_data():
    # Arrange
    input_data = {
        'customer_id': [1, 2, 2],  # Duplicate
        'email': ['test@test.com', 'invalid', 'test2@test.com'],
        'created_at': ['2024-01-01', '2024-01-02', '2024-01-03'],
        'status': ['active', 'inactive', 'active']
    }
    df = pd.DataFrame(input_data)
    
    # Act
    result = CustomerTransformer.clean_and_prepare(df)
    
    # Assert
    assert len(result) == 2  # Duplicate removed
    assert (result['is_active'] == [True, True]).all()
```

### Data Quality Tests
```python
def test_data_completeness():
    """Verify no unexpected nulls."""
    result = load_latest_data('customers')
    assert result[['customer_id', 'email']].notna().all().all()
```

### Test Coverage
- Target: 80%+ coverage
- Run: `pytest --cov=src tests/`

---

## Data Dictionary

### Customers Table
| Column | Type | Description | Source |
|--------|------|-------------|--------|
| `customer_id` | INT | Unique customer identifier | API |
| `email` | STRING | Customer email | API |
| `created_at` | TIMESTAMP | Account creation date | API |
| `is_active` | BOOLEAN | Current status | Derived |
| `lifetime_value` | DECIMAL | Total spending | Derived |

**Source**: Customer API System
**Freshness**: Daily (9 AM UTC)
**Owner**: Analytics Team
**Last Updated**: 2024-03-20

---

## Performance & Optimization

### Targets
- Daily pipeline: < 1 hour
- Report generation: < 5 minutes
- Query latency: < 10 seconds
- Data freshness: < 24 hours

### Optimization Tips
- Partition by date
- Index on frequently filtered columns
- Use appropriate data types
- Materialize aggregations
- Archive old data

---

## Monitoring & Alerting

### Key Metrics
- Last successful run (freshness)
- Total records processed
- Error rate
- Pipeline latency
- Data quality score

### Example Alert
```python
if pipeline_latency > SLA_THRESHOLD:
    send_alert(
        recipients=config.ALERT_RECIPIENTS,
        subject=f"Pipeline Latency Alert: {pipeline_latency}s",
        message=f"Pipeline exceeded SLA of {SLA_THRESHOLD}s"
    )
```

---

## Documentation Requirements

### Data Dictionary
- All tables and fields documented
- Business definitions
- Data types and classifications
- Ownership and freshness

### Lineage Documentation
- Where data comes from
- Transformation rules
- Where data goes
- Dependencies

### Runbook
- How to run pipeline
- Expected duration
- Error handling
- Troubleshooting guide

---

## Contributing

1. Create feature branch: `git checkout -b feature/pipeline-name`
2. Develop pipeline in isolation
3. Write tests: `pytest`
4. Validate data quality
5. Update documentation
6. Push and create PR
7. Code review and merge

---

## Troubleshooting

### Pipeline Failures
- Check data source availability
- Validate schema changes
- Review error logs
- Check for disk space
- Verify credentials

### Data Quality Issues
- Run validation tests
- Check source system for anomalies
- Review transformation logic
- Compare with historical data

### Performance Issues
- Profile slow queries
- Check table statistics
- Review partition strategy
- Consider caching

---

## Resources

- [Pandas Documentation](https://pandas.pydata.org/docs/)
- [Polars Documentation](https://www.pola.rs/docs/)
- [dbt Documentation](https://docs.getdbt.com/)
- [Apache Airflow Docs](https://airflow.apache.org/docs/)
- [Great Expectations](https://greatexpectations.io/)
- [Data Engineering Fundamentals](https://www.fundamentals.data.org/)

---

## Team Contacts

- **Pipeline Owner**: [Name]
- **Data Architect**: [Name]
- **Analytics Lead**: [Name]

---

**Last Updated**: [DATE]

See also:
- [Data Architecture](docs/architecture.md)
- [Data Dictionary](docs/data_dictionary.md)
- [Pipeline Guide](docs/pipeline_guide.md)
