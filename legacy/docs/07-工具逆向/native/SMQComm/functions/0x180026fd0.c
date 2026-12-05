// rea decompile_all
// name: FUN_180026fd0
// address: 0x180026fd0
// body: available
// range: 0x180026fd0-0x180027160 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180026fd0(longlong param_1,undefined8 *param_2,ushort param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  char *pcVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  char *local_50;
  undefined4 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  undefined8 *local_30;
  LPCRITICAL_SECTION local_28;
  ulonglong local_20;
  
  local_38 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_78;
  local_48 = 0;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  local_30 = param_2;
  local_28 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  *param_2 = 0;
  param_2[1] = 0;
  param_2[2] = 0;
  param_2[3] = 0;
  param_2[4] = 0;
  param_2[5] = 0;
  FUN_1800383d0(param_2 + 1);
  *param_2 = 0;
  local_48 = 1;
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  cVar3 = *(char *)((longlong)puVar1[1] + 0x19);
  local_40 = puVar1;
  puVar6 = (undefined8 *)puVar1[1];
  while (cVar3 == '\0') {
    if (*(ushort *)(puVar6 + 4) < param_3) {
      puVar5 = (undefined8 *)puVar6[2];
      puVar6 = local_40;
    }
    else {
      puVar5 = (undefined8 *)*puVar6;
    }
    local_40 = puVar6;
    puVar6 = puVar5;
    cVar3 = *(char *)((longlong)puVar5 + 0x19);
  }
  if ((local_40 == puVar1) || (param_3 < *(ushort *)(local_40 + 4))) {
    local_40 = puVar1;
  }
  puVar1 = local_40;
  cVar3 = FUN_180002bf0(1);
  if (cVar3 != '\0') {
    pcVar2 = *(char **)(param_1 + 0x38);
    uVar4 = FUN_180002910();
    local_58 = 0x24;
    local_50 = pcVar2;
    FUN_180002af0(uVar4,1,"[%s@%d] m_mapContext=%d","CContextAssist::FindContext");
  }
  if (puVar1 == *(undefined8 **)(param_1 + 0x30)) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_180002910();
      local_50 = "iter == m_mapContext.end()";
      local_58 = 0x2b;
      FUN_180002af0(uVar4,4,"[%s@%d] %s","CContextAssist::FindContext");
    }
  }
  else {
    FUN_180027730(param_2,puVar1 + 5);
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return param_2;
}

