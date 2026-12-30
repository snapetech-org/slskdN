# Sourced by package-smoke and its offline release matrix test.
archive_cpu() {
  case "$1" in
    x86_64|amd64|x64) echo x64 ;;
    aarch64|arm64) echo arm64 ;;
    *) return 1 ;;
  esac
}

archive_target() {
  local cpu
  cpu="$(archive_cpu "$2")" || return 1
  case "$1-$3-$cpu" in
    Linux-glibc-x64|Linux-glibc-arm64|Linux-musl-x64) echo "linux-$3-$cpu" ;;
    Darwin--*) echo "osx-$cpu" ;;
    MINGW*--x64|MSYS*--x64|CYGWIN*--x64) echo win-x64 ;;
    *) return 1 ;;
  esac
}
