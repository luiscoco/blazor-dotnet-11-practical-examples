# Restore interactive Server component state after circuit pause and resume

Serializable persisted component state can participate in configured Interactive Server circuit pause/resume. It avoids depending solely on live object memory.

1. **Enter a draft and pause the circuit** Browser-owned controls still work after disconnecting the server circuit.
2. **Resume without reloading** The serializable PersistentState draft is restored within the retained circuit.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
