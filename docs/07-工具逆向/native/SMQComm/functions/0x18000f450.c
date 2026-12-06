// rea decompile_all
// name: FUN_18000f450
// address: 0x18000f450
// body: available
// range: 0x18000f450-0x18000f749 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000f53d with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18000f566 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018000f598) */
/* WARNING: Removing unreachable block (ram,0x00018000f54c) */
/* WARNING: Removing unreachable block (ram,0x00018000f559) */

ulonglong FUN_18000f450(longlong param_1,longlong param_2,int param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  code *pcVar4;
  undefined8 *puVar5;
  longlong lVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined1 *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined1 *puVar13;
  ulonglong uVar14;
  undefined1 auStack_d8 [48];
  LPCRITICAL_SECTION local_a8;
  int local_a0;
  longlong local_98;
  longlong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_d8;
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  local_a0 = param_3;
  local_98 = param_1;
  local_90 = param_2;
  if ((param_3 == 0) || (param_2 == 0)) {
    if ((&DAT_180047190 < &local_60) || (&local_60 < &UNK_180047191)) {
      local_60 = 0x2a;
      local_50 = 1;
                    /* WARNING: Ignoring partial resolution of indirect */
      uStack_5f._0_1_ = 0;
    }
    else {
      if (&stack0x00000000 != "QCommSubject,this[%p]---end") {
        std::_Xout_of_range("invalid string position");
        pcVar4 = (code *)swi(3);
        uVar8 = (*pcVar4)();
        return uVar8;
      }
      local_50 = 0;
      local_60 = 0;
      FUN_180006560(&DAT_180047190,0);
    }
  }
  else {
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    FUN_180006430(&local_88,param_2,(longlong)param_3);
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    FUN_1800060f0(&local_60,&local_88);
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1c8);
  local_a8 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  uVar14 = local_48;
  uVar8 = local_50;
  puVar2 = *(undefined8 **)(param_1 + 0x1f0);
  puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
  cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar5 = puVar2;
  puVar11 = (undefined8 *)puVar2[1];
  while (cVar1 == '\0') {
    puVar9 = puVar11 + 4;
    puVar10 = &local_60;
    if (0xf < uVar14) {
      puVar10 = puVar13;
    }
    uVar3 = puVar11[6];
    if (0xf < (ulonglong)puVar11[7]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar12 = uVar8;
    if (uVar3 < uVar8) {
      uVar12 = uVar3;
    }
    if (uVar12 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = memcmp(puVar9,puVar10,uVar12);
    }
    if (uVar7 == 0) {
      if (uVar3 < uVar8) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar3 != uVar8);
      }
    }
    if ((int)uVar7 < 0) {
      puVar9 = (undefined8 *)puVar11[2];
      puVar11 = puVar5;
    }
    else {
      puVar9 = (undefined8 *)*puVar11;
    }
    lpCriticalSection = local_a8;
    puVar5 = puVar11;
    puVar11 = puVar9;
    cVar1 = *(char *)((longlong)puVar9 + 0x19);
  }
  if (puVar5 != puVar2) {
    puVar11 = puVar5 + 4;
    uVar3 = puVar5[6];
    if (0xf < (ulonglong)puVar5[7]) {
      puVar11 = (undefined8 *)*puVar11;
    }
    puVar10 = &local_60;
    if (0xf < uVar14) {
      puVar10 = puVar13;
    }
    uVar12 = uVar3;
    if (uVar8 < uVar3) {
      uVar12 = uVar8;
    }
    if (uVar12 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = memcmp(puVar10,puVar11,uVar12);
    }
    if (uVar7 == 0) {
      if (uVar8 < uVar3) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar8 != uVar3);
      }
    }
    local_a8 = (LPCRITICAL_SECTION)puVar5;
    if (-1 < (int)uVar7) goto LAB_18000f6a9;
  }
  local_a8 = (LPCRITICAL_SECTION)puVar2;
LAB_18000f6a9:
  lVar6 = local_98;
  if (local_a8 == (LPCRITICAL_SECTION)*(undefined8 **)(local_98 + 0x1f0)) {
    uVar7 = 2;
  }
  else {
    FUN_18000fa00((undefined8 *)(local_98 + 0x1f0),&local_98);
    uVar7 = 0;
    puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    uVar14 = local_48;
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
    puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    uVar14 = local_48;
  }
  if (uVar7 == 0) {
    uVar7 = FUN_180004230(lVar6,local_90,local_a0,4);
    puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    uVar14 = local_48;
  }
  if (0xf < uVar14) {
    operator_delete(puVar13);
  }
  return (ulonglong)uVar7;
}

