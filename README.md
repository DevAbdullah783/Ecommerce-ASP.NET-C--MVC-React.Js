cat << 'EOF' >> .gitignore

# React / Vite / Node
node_modules/
**/node_modules/
dist/
.vite/

# Local Secret & Environment Overrides
appsettings.Development.json
**/appsettings.Development.json
.env
.env.local

# macOS & VS Code
.DS_Store
.vscode/
EOF
