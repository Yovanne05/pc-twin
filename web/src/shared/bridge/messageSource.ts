/** Where the page gets its messages from. Content is untrusted until a feature has parsed it. */
export interface MessageSource {
  /** Calls the listener for each message; returns the function that stops it. */
  subscribe(listener: (message: unknown) => void): () => void
}
