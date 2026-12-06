// rea decompile_all
// name: FUN_18002e840
// address: 0x18002e840
// body: available
// range: 0x18002e840-0x18002eb98 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x00018002eaaf) */
/* WARNING: Removing unreachable block (ram,0x00018002eab4) */
/* WARNING: Removing unreachable block (ram,0x00018002eabd) */
/* WARNING: Removing unreachable block (ram,0x00018002eae1) */
/* WARNING: Removing unreachable block (ram,0x00018002eaeb) */
/* WARNING: Removing unreachable block (ram,0x00018002eaf0) */
/* WARNING: Removing unreachable block (ram,0x00018002eaf6) */
/* WARNING: Removing unreachable block (ram,0x00018002eb03) */
/* WARNING: Removing unreachable block (ram,0x00018002eac7) */
/* WARNING: Removing unreachable block (ram,0x00018002ead3) */
/* WARNING: Removing unreachable block (ram,0x00018002eadf) */
/* WARNING: Removing unreachable block (ram,0x00018002eb06) */

void FUN_18002e840(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  LPCRITICAL_SECTION lpCriticalSection;
  LPCRITICAL_SECTION lpCriticalSection_00;
  undefined1 auVar1 [16];
  char cVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined8 local_70;
  
  *param_1 = CMQCommBase::vftable;
  lVar3 = param_1[0xe];
  if (lVar3 != 0) {
    uVar8 = FUN_180005ca0(param_1,param_2,param_3,param_4,param_1);
    FUN_18002d0b0(uVar8,lVar3,*(undefined4 *)(param_1 + 0xf));
    param_1[0xe] = 0;
    *(undefined4 *)(param_1 + 0xf) = 0;
  }
  plVar6 = param_1 + 5;
  if (*plVar6 != 0) {
    if (plVar6 != (longlong *)0x0) {
      CloseHandle((HANDLE)*plVar6);
    }
    *plVar6 = 0;
  }
  lpCriticalSection_00 = (LPCRITICAL_SECTION)(param_1 + 0x15);
  if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection_00);
  }
  plVar6 = param_1 + 0x1a;
  plVar10 = *(longlong **)*plVar6;
  if (plVar10 != (longlong *)*plVar6) {
    do {
      if (plVar10[5] != 0) {
        uVar8 = FUN_180005ca0();
        FUN_18002d0b0(uVar8,plVar10[5],(int)plVar10[6]);
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar9 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar9 + 0x19);
          plVar10 = plVar9;
          plVar9 = (longlong *)*plVar9;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar9 + 0x19);
            plVar10 = plVar9;
            plVar9 = (longlong *)*plVar9;
          }
        }
        else {
          cVar2 = *(char *)(plVar10[1] + 0x19);
          plVar7 = (longlong *)plVar10[1];
          plVar9 = plVar10;
          while ((plVar10 = plVar7, cVar2 == '\0' && (plVar9 == (longlong *)plVar10[2]))) {
            cVar2 = *(char *)(plVar10[1] + 0x19);
            plVar7 = (longlong *)plVar10[1];
            plVar9 = plVar10;
          }
        }
      }
    } while (plVar10 != (longlong *)*plVar6);
  }
  cVar2 = *(char *)((longlong)*(longlong **)(*plVar6 + 8) + 0x19);
  plVar10 = *(longlong **)(*plVar6 + 8);
  while (cVar2 == '\0') {
    FUN_180029610(plVar6,plVar10[2]);
    plVar9 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar9;
    cVar2 = *(char *)((longlong)plVar9 + 0x19);
  }
  *(longlong *)(*plVar6 + 8) = *plVar6;
  *(longlong *)*plVar6 = *plVar6;
  *(longlong *)(*plVar6 + 0x10) = *plVar6;
  param_1[0x1b] = 0;
  if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection_00);
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 6);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (param_1[0xc] != 0) {
    puVar4 = (undefined8 *)param_1[0xb];
    for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
      auVar1 = *(undefined1 (*) [16])(puVar5 + 4);
      uVar8 = FUN_180005ca0();
      local_70 = auVar1._0_8_;
      FUN_18002d0b0(uVar8,local_70,auVar1._12_4_);
    }
    plVar10 = (longlong *)param_1[0xb];
    plVar9 = (longlong *)*plVar10;
    *plVar10 = (longlong)plVar10;
    *(undefined8 *)(param_1[0xb] + 8) = param_1[0xb];
    param_1[0xc] = 0;
    if (plVar9 != (longlong *)param_1[0xb]) {
      do {
        plVar10 = (longlong *)*plVar9;
        operator_delete(plVar9);
        plVar9 = plVar10;
      } while (plVar10 != (longlong *)param_1[0xb]);
    }
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  cVar2 = *(char *)((longlong)*(longlong **)(*plVar6 + 8) + 0x19);
  plVar10 = *(longlong **)(*plVar6 + 8);
  while (cVar2 == '\0') {
    FUN_180029610(plVar6,plVar10[2]);
    plVar9 = (longlong *)*plVar10;
    operator_delete(plVar10);
    plVar10 = plVar9;
    cVar2 = *(char *)((longlong)plVar9 + 0x19);
  }
  *(longlong *)(*plVar6 + 8) = *plVar6;
  *(longlong *)*plVar6 = *plVar6;
  *(longlong *)(*plVar6 + 0x10) = *plVar6;
  param_1[0x1b] = 0;
  operator_delete((void *)*plVar6);
  if (lpCriticalSection_00 != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection(lpCriticalSection_00);
  }
  plVar6 = (longlong *)param_1[0xb];
  plVar10 = (longlong *)*plVar6;
  *plVar6 = (longlong)plVar6;
  *(undefined8 *)(param_1[0xb] + 8) = param_1[0xb];
  param_1[0xc] = 0;
  if (plVar10 != (longlong *)param_1[0xb]) {
    do {
      plVar6 = (longlong *)*plVar10;
      operator_delete(plVar10);
      plVar10 = plVar6;
    } while (plVar6 != (longlong *)param_1[0xb]);
  }
  operator_delete((void *)param_1[0xb]);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    DeleteCriticalSection(lpCriticalSection);
  }
  return;
}

