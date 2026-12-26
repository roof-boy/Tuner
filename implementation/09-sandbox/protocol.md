# Sandbox protocol and host

# 1. sandbox.proto

- One call: `Run`. Messages as in design 10.1.
- The generated types live in `Tuner.Sandbox.Protocol`, used by both sides.

# 2. Program.cs

- Should listen only on the Unix socket. No TCP port.
- Should take nothing but limits and the socket path as settings.
- Should offer a gRPC health check for the container.

# 3. SandboxService

- Should allow 4 runs at once. Others wait up to 2 seconds, then get `unavailable`.
- Should lower requested limits to the server's maximum.
- Should never log scripts, input, secrets or output. Only duration and outcome.

