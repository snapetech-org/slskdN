"""Check inventory evidence references offline. Reviewers verify the linked results."""
from collections import Counter
from datetime import date
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[1]
JOB = re.compile(r'\]\(https://github\.com/snapetech-org/slskdN/actions/runs/\d+/job/\d+\)')


def check(document):
    review = re.search(r'^### Evidence reviewed (\d{4}-\d{2}-\d{2})$', document, re.M)
    if not review or not JOB.search(document.partition('## Status values')[0]):
        raise ValueError('A dated review and CI job link are required')
    date.fromisoformat(review[1])
    section = ''
    counts = Counter()
    seen = set()
    for line in document.splitlines():
        if line.startswith('## '):
            section = line[3:]
        if not line.startswith('| ') or line.startswith('| Feature |'):
            continue
        cells = [field.strip() for field in line.strip('|').split('|')]
        if len(cells) != 12 or cells[0] in seen:
            raise ValueError(f'Malformed or duplicate row for {cells[0]}')
        seen.add(cells[0])
        feature = cells[0]
        tests, smoke, status = cells[7:10]
        if section == 'Inventory':
            counts[status] += 1
        elif section == 'Designs and handoffs':
            if status not in {'design-only', 'moved-to-slskr'}:
                raise ValueError(f'{feature} needs runtime evidence')
            continue
        elif section != 'Engineering controls':
            raise ValueError(f'Unexpected table in {section}')
        links = re.findall(r'\]\(([^)]+)\)', tests)
        if not links or any(not (ROOT / link).is_file() for link in links):
            raise ValueError(f'{feature} needs existing evidence files')
        if section == 'Inventory' and not any(
            path.startswith('tests/') or '.test.' in path for path in links
        ):
            raise ValueError(f'{feature} needs a test link')
        if status == 'stable' and not JOB.search(smoke):
            raise ValueError(f'{feature} needs a successful job reference')
    summary = (f"The {sum(counts.values())} user features include {counts['stable']} stable, "
               f"{counts['experimental']} experimental and {counts['broken']} broken.")
    if not counts or summary not in document:
        raise ValueError(f'Check the feature totals. Expected {summary}')
    return summary


if __name__ == '__main__':
    print(check((ROOT / 'FEATURE_INVENTORY.md').read_text(encoding='utf-8')))
