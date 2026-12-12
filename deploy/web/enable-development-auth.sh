#!/bin/sh
set -eu

# Blazor WebAssembly reads appsettings.json in the browser, so container
# environment variables are not automatically visible to the client. Apply
# this opt-in only to the local Aspire container; production defaults to false.
if [ "${AI_GATEWAY_DEVELOPMENT_AUTH_ENABLED:-false}" = "true" ]; then
    sed -i 's/"DevelopmentAuthEnabled": false/"DevelopmentAuthEnabled": true/' \
        /usr/share/nginx/html/appsettings.json
fi
