import React, { useState } from 'react';
import { Button, Icon, List, Message } from 'semantic-ui-react';
import LocalizedText from '../../Shared/LocalizedText';
import { reviewStorage } from '../../../lib/options';

const permission = (access) => {
  switch (access) {
    case 'readOnly': return <LocalizedText source="Read only" />;
    case 'readWrite': return <LocalizedText source="Read and write" />;
    case 'writeDenied': return <LocalizedText source="Write denied" />;
    default: return <LocalizedText source="Unknown" />;
  }
};

export default function StorageReview() {
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(false);
  const [failed, setFailed] = useState(false);
  const inspect = async () => {
    setLoading(true);
    setFailed(false);
    setRows([]);
    try {
      const result = await reviewStorage();
      if (!Array.isArray(result) || !result.length) throw new Error();
      setRows(result);
    } catch {
      setFailed(true);
    } finally {
      setLoading(false);
    }
  };

  return (
    <section className="setup-storage-review">
      <Button disabled={loading} loading={loading} onClick={inspect} type="button">
        <Icon name="folder open outline" />
        <LocalizedText source="Storage Review" />
      </Button>
      <small><LocalizedText source="Administrator" /> · <LocalizedText source="No file writes" /></small>
      <div aria-live="polite">
        {failed && <Message warning><LocalizedText source="Storage Review" /> · <LocalizedText source="Unavailable" /></Message>}
        {rows.length > 0 && (
          <>
            <Message warning={rows.some((row) => row.incomplete || row.conflicts.length > 0)}>
              <LocalizedText source="Keep downloads and incomplete files outside shared folders." />
            </Message>
            <List divided relaxed>
              {rows.map(({ access, conflicts, incomplete, setting }) => (
                <List.Item key={setting}>
                  <List.Header><code dir="ltr">{setting}</code></List.Header>
                  <LocalizedText source="Permissions" /> · <strong>{permission(access)}</strong>
                  <div>
                    <LocalizedText source="Conflict" /> ·{' '}
                    {conflicts.length > 0 ? (
                      <strong><Icon color="orange" name="warning sign" /><bdi dir="ltr">{conflicts.join(', ')}</bdi></strong>
                    ) : incomplete ? <LocalizedText source="Unknown" /> : <LocalizedText source="None" />}
                  </div>
                </List.Item>
              ))}
            </List>
          </>
        )}
      </div>
    </section>
  );
}
