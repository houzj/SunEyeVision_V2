// rea decompile_all
// name: FUN_180026dd0
// address: 0x180026dd0
// body: available
// range: 0x180026dd0-0x180026fcf inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180026dd0(longlong param_1,ushort param_2,undefined8 param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  ushort *puVar1;
  char *pcVar2;
  ushort uVar3;
  char cVar4;
  undefined8 uVar5;
  ushort *puVar6;
  ushort *puVar7;
  ushort *puVar8;
  undefined1 auStack_88 [32];
  longlong local_68;
  char *local_60;
  ushort *local_58;
  undefined8 local_50;
  ushort local_48 [4];
  LPCRITICAL_SECTION local_40;
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_88;
  local_48[0] = param_2;
  cVar4 = FUN_180002bf0(1);
  uVar3 = local_48[0];
  if (cVar4 != '\0') {
    uVar5 = FUN_180002910();
    local_60 = (char *)CONCAT44(local_60._4_4_,(uint)uVar3);
    local_68 = CONCAT44(local_68._4_4_,0xd);
    FUN_180002af0(uVar5,1,"[%s@%d] AddContext nSeq=%d","CContextAssist::AddContext");
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  local_40 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  puVar1 = *(ushort **)(param_1 + 0x30);
  cVar4 = *(char *)((longlong)*(ushort **)(puVar1 + 4) + 0x19);
  local_58 = puVar1;
  puVar8 = *(ushort **)(puVar1 + 4);
  while (cVar4 == '\0') {
    if (puVar8[0x10] < local_48[0]) {
      puVar7 = *(ushort **)(puVar8 + 8);
      puVar8 = local_58;
    }
    else {
      puVar7 = *(ushort **)puVar8;
    }
    local_58 = puVar8;
    puVar8 = puVar7;
    cVar4 = *(char *)((longlong)puVar7 + 0x19);
  }
  if ((local_58 == puVar1) || (local_48[0] < local_58[0x10])) {
    local_58 = puVar1;
  }
  if ((local_58 != puVar1) && (cVar4 = FUN_180002bf0(4), cVar4 != '\0')) {
    uVar5 = FUN_180002910();
    local_60 = "The same ehome seq context!";
    local_68 = CONCAT44(local_68._4_4_,0x14);
    FUN_180002af0(uVar5,4,"[%s@%d] %s","CContextAssist::AddContext");
  }
  puVar1 = *(ushort **)(param_1 + 0x30);
  cVar4 = *(char *)((longlong)*(ushort **)(puVar1 + 4) + 0x19);
  puVar8 = puVar1;
  puVar7 = *(ushort **)(puVar1 + 4);
  while (cVar4 == '\0') {
    if (puVar7[0x10] < local_48[0]) {
      puVar6 = *(ushort **)(puVar7 + 8);
      puVar7 = puVar8;
    }
    else {
      puVar6 = *(ushort **)puVar7;
    }
    puVar8 = puVar7;
    puVar7 = puVar6;
    cVar4 = *(char *)((longlong)puVar6 + 0x19);
  }
  if ((puVar8 == puVar1) || (local_48[0] < puVar8[0x10])) {
    local_58 = local_48;
    local_68 = FUN_180027a50(param_1 + 0x30);
    FUN_180027ab0(param_1 + 0x30,&local_58,puVar8,local_68 + 0x20);
    puVar8 = local_58;
  }
  FUN_180027730(puVar8 + 0x14,param_3);
  cVar4 = FUN_180002bf0(1);
  if (cVar4 != '\0') {
    pcVar2 = *(char **)(param_1 + 0x38);
    uVar5 = FUN_180002910();
    local_68 = CONCAT44(local_68._4_4_,0x18);
    local_60 = pcVar2;
    FUN_180002af0(uVar5,1,"[%s@%d] m_mapContext=%d","CContextAssist::AddContext");
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return;
}

