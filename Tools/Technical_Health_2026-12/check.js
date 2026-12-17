// Parse formula bodies without executing any dashboard code.
const fs = require("node:fs");
const vm = require("node:vm");
let parsed = 0, failed = 0;
for (const line of fs.readFileSync(0, "utf8").trim().split("\n")) {
    const record = JSON.parse(line);
    if (record.kind !== "expr" || !record.js) continue;
    try {
        vm.compileFunction(record.expr);
        parsed++;
    } catch (error) {
        failed++;
        console.error(record.file, record.path, error.message);
    }
}
console.log({parsed, failed});
if (failed) process.exitCode = 1;
