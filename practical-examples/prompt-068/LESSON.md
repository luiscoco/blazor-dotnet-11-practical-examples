# Prevent accidental navigation using NavigationLock

NavigationLock observes navigation while the component exists. Internal navigation can be prevented; external navigation can use the browser's confirmation UI.

1. **Edit the draft then try internal navigation** NavigationLock reports that it prevented leaving.
2. **Save and navigate again** The navigation succeeds after the dirty flag is cleared.

The running application displays this guide, its matching infographic and excerpts from its own implementation.
