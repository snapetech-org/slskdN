# Scene and pod bridging

<!-- manual-nav -->
[Manual](../README.md) · [Messages and community](README.md) · [A–Z](../index.md)

[Enabling the Feature](#enabling-the-feature) · [Using Unified Search](#using-unified-search) · [Privacy](#privacy)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

Unified search across Pod/Mesh and Soulseek Scene networks.

## Enabling the Feature

**Configuration:**
```yaml
feature:
  ScenePodBridge: true
```

**Web UI:**
- System -> Policies -> Search and Network Policy -> Enable Scene Pod Bridge

## Using Unified Search

1. **Select Sources**: Choose which networks to search:
   - ☑ Pod/Mesh (mesh network content)
   - ☑ Soulseek Scene (Soulseek network content)

2. **Search Results**: Results show source badges:
   - **POD**: Content from Pod/Mesh network
   - **SCENE**: Content from Soulseek Scene network
   - **POD+SCENE**: Available on both networks

3. **Actions**:
   - **Download**: Works for both sources
   - **Stream**: Only available for Pod/Mesh content

## Privacy

Only enable this bridge if you intend to search across both networks. Check source badges and permissions before sharing. See [network exposure](../networking/privacy.md).
