// rea decompile_all
// name: FUN_18002c5b0
// address: 0x18002c5b0
// body: available
// range: 0x18002c5b0-0x18002c8fd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002c73c with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18002c7ac with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18002c84c with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002c5b0(longlong param_1,int param_2,int param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  void **ppvVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 **ppuVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  code *pcVar7;
  void **ppvVar8;
  undefined8 *puVar9;
  longlong lVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  longlong lVar13;
  int iVar14;
  undefined1 auStack_98 [32];
  void *local_78;
  undefined8 local_70;
  void *local_68 [2];
  undefined8 *local_58;
  longlong local_50;
  LPCRITICAL_SECTION local_48;
  ulonglong local_40;
  
  local_70 = 0xfffffffffffffffe;
  local_40 = DAT_18005c000 ^ (ulonglong)auStack_98;
  local_68[0] = (void *)CONCAT44(local_68[0]._4_4_,param_3);
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x10);
  local_48 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  ppvVar1 = *(void ***)(param_1 + 0x58);
  for (ppvVar8 = *(void ***)(param_1 + 0x50); ppvVar8 != ppvVar1;
      ppvVar8 = (void **)((longlong)ppvVar8 + 4)) {
    if (*(int *)ppvVar8 == param_3) goto LAB_18002c8cb;
  }
  if ((local_68 < ppvVar1) && (ppvVar8 = *(void ***)(param_1 + 0x50), ppvVar8 <= local_68)) {
    if (ppvVar1 == *(void ***)(param_1 + 0x60)) {
      FUN_18002d6c0(param_1 + 0x50);
    }
    if (*(undefined4 **)(param_1 + 0x58) != (undefined4 *)0x0) {
      **(undefined4 **)(param_1 + 0x58) =
           *(undefined4 *)
            (*(longlong *)(param_1 + 0x50) + ((longlong)local_68 - (longlong)ppvVar8 >> 2) * 4);
    }
  }
  else {
    if (ppvVar1 == *(void ***)(param_1 + 0x60)) {
      FUN_18002d6c0(param_1 + 0x50);
    }
    if (*(int **)(param_1 + 0x58) != (int *)0x0) {
      **(int **)(param_1 + 0x58) = param_3;
    }
  }
  *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 4;
  local_58 = (undefined8 *)0x0;
  lVar13 = 0;
  local_50 = 0;
  puVar9 = (undefined8 *)FUN_180029670();
  iVar14 = 0;
  local_58 = puVar9;
  if (0 < param_2) {
    do {
      local_68[0] = (void *)thunk_FUN_18003ef84((longlong)(param_3 + 2));
      if (local_68[0] != (void *)0x0) {
        memset(local_68[0],0,(longlong)(param_3 + 2));
        lVar10 = FUN_18002d9b0();
        if (lVar13 == 0xaaaaaaaaaaaaaa9) {
          std::_Xlength_error("list<T> too long");
          pcVar7 = (code *)swi(3);
          (*pcVar7)();
          return;
        }
        lVar13 = lVar13 + 1;
        puVar9[1] = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
        local_50 = lVar13;
      }
      iVar14 = iVar14 + 1;
    } while (iVar14 < param_2);
  }
  ppuVar2 = *(undefined8 ***)(param_1 + 0x40);
  if ((&local_58 < ppuVar2) && (ppuVar3 = *(undefined8 ***)(param_1 + 0x38), ppuVar3 <= &local_58))
  {
    ppuVar4 = *(undefined8 ***)(param_1 + 0x48);
    if ((ppuVar2 == ppuVar4) && ((longlong)ppuVar4 - (longlong)ppuVar2 >> 4 == 0)) {
      lVar13 = (longlong)ppuVar2 - (longlong)ppuVar3 >> 4;
      if (lVar13 == 0xfffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar7 = (code *)swi(3);
        (*pcVar7)();
        return;
      }
      uVar11 = lVar13 + 1;
      uVar12 = (longlong)ppuVar4 - (longlong)ppuVar3 >> 4;
      if (0xfffffffffffffff - (uVar12 >> 1) < uVar12) {
        uVar12 = 0;
      }
      else {
        uVar12 = uVar12 + (uVar12 >> 1);
      }
      if (uVar12 < uVar11) {
        uVar12 = uVar11;
      }
      FUN_18002d7a0(param_1 + 0x38,uVar12);
    }
    local_78 = *(void **)(param_1 + 0x40);
    local_68[0] = local_78;
    if (local_78 != (void *)0x0) {
      FUN_18002d530(local_78,((longlong)&local_58 - (longlong)ppuVar3 & 0xfffffffffffffff0U) +
                             *(longlong *)(param_1 + 0x38));
    }
  }
  else {
    ppuVar3 = *(undefined8 ***)(param_1 + 0x48);
    if ((ppuVar2 == ppuVar3) && ((longlong)ppuVar3 - (longlong)ppuVar2 >> 4 == 0)) {
      lVar13 = (longlong)ppuVar2 - *(longlong *)(param_1 + 0x38) >> 4;
      if (lVar13 == 0xfffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar7 = (code *)swi(3);
        (*pcVar7)();
        return;
      }
      uVar11 = lVar13 + 1;
      uVar12 = (longlong)ppuVar3 - *(longlong *)(param_1 + 0x38) >> 4;
      if (0xfffffffffffffff - (uVar12 >> 1) < uVar12) {
        uVar12 = 0;
      }
      else {
        uVar12 = uVar12 + (uVar12 >> 1);
      }
      if (uVar12 < uVar11) {
        uVar12 = uVar11;
      }
      FUN_18002d7a0(param_1 + 0x38,uVar12);
    }
    local_78 = *(void **)(param_1 + 0x40);
    local_68[0] = local_78;
    if (local_78 != (void *)0x0) {
      FUN_18002d530(local_78,&local_58);
    }
  }
  *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 0x10;
  puVar5 = (undefined8 *)*puVar9;
  *puVar9 = puVar9;
  puVar9[1] = puVar9;
  while (puVar5 != puVar9) {
    puVar6 = (undefined8 *)*puVar5;
    operator_delete(puVar5);
    puVar5 = puVar6;
  }
  operator_delete(puVar9);
LAB_18002c8cb:
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return;
}

