#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 변경에 Assets/01_Script/**/4.Domain 파일이 있으면
# 스크립트를 다시 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 Claude를 멈추지 않게 하고 이유를 stderr에 적는다.
# jq 없이 bash, git, grep, awk만 쓴다.

REMINDER="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 1. 훅 입력(JSON)을 읽는다. 이미 이 훅 때문에 다시 도는 중이면 같은 실패로 계속 막히지 않게 바로 끝낸다.
input="$(cat)"
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2. 프로젝트 루트로 옮겨 간다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 3. 커밋하지 않은 변경(추적 안 된 파일 포함)에 4.Domain 파일이 없으면 아무것도 하지 않는다.
if ! git status --porcelain --untracked-files=all 2>/dev/null \
    | grep -Eq 'Assets/01_Script/(.*/)?4\.Domain/'; then
    exit 0
fi

tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT

# 4. Unity Editor에서 스크립트를 다시 컴파일한다.
unity recompile --json --no-banner --non-interactive >"$tmp/recompile.json" 2>"$tmp/recompile.err"
recompile_exit=$?

# Editor에 닿지 못해 결과 JSON이 없으면 오류가 아니므로 사용자에게만 알리고 끝낸다.
if ! grep -q '"command": "recompile"' "$tmp/recompile.json"; then
    printf '{"systemMessage": "domain-tests 훅: Unity Editor에 연결하지 못해 EditMode 테스트를 건너뛰었습니다."}\n'
    exit 0
fi

# 컴파일이 실패했으면 errors 배열의 메시지를 모아 알리고 종료 코드 2로 끝낸다.
if [ "$recompile_exit" -ne 0 ] \
    || grep -Eq '"(failed|compilationFailed)": true' "$tmp/recompile.json"; then
    {
        echo "4.Domain 변경 뒤 컴파일 오류가 있습니다."
        awk '
            /"errors": \[/ { inErrors = 1; next }
            inErrors && /^    \]/ { inErrors = 0 }
            inErrors && /"(message|file|line)":/ { sub(/^[[:space:]]+/, "  "); print }
        ' "$tmp/recompile.json"
        echo "$REMINDER"
    } >&2
    exit 2
fi

# 5. EditMode 테스트를 돌린다.
unity command test run --mode editor --result-only --no-banner --non-interactive \
    >"$tmp/tests.json" 2>"$tmp/tests.err"

# 결과 배열이 아니면 테스트를 돌리지 못한 것이므로 사용자에게만 알리고 끝낸다.
if ! grep -q '"fullName":' "$tmp/tests.json"; then
    printf '{"systemMessage": "domain-tests 훅: EditMode 테스트 결과를 받지 못했습니다. Unity Editor 상태를 확인하세요."}\n'
    exit 0
fi

# 6. 실패한 테스트마다 이름과 메시지를 한 줄씩 뽑는다.
failures="$(awk '
    /"fullName":/ { name = $0; sub(/^[^:]*: "/, "", name); sub(/",?[[:space:]]*$/, "", name); failed = 0; msg = "" }
    /"status": "Failed"/ { failed = 1 }
    /"message":/ { msg = $0; sub(/^[^:]*: /, "", msg); sub(/,[[:space:]]*$/, "", msg); gsub(/^"|"$/, "", msg); gsub(/\\n/, " ", msg); gsub(/[[:space:]]+/, " ", msg) }
    /^  \}/ { if (failed) print "- " name ": " msg; failed = 0 }
' "$tmp/tests.json")"

# 7. 실패한 테스트가 있으면 stderr에 적고 종료 코드 2로 끝낸다.
if [ -n "$failures" ]; then
    {
        echo "4.Domain 변경 뒤 실패한 EditMode 테스트가 있습니다."
        echo "$failures"
        echo "$REMINDER"
    } >&2
    exit 2
fi

exit 0
