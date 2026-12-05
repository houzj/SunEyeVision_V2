// rea decompile_all
// name: FUN_180020740
// address: 0x180020740
// body: available
// range: 0x180020740-0x18002092f inclusive
// range: 0x180020931-0x180020961 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002092b to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180020740(longlong param_1)

{
  longlong lVar1;
  DWORD DVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  int *piVar6;
  wchar_t *pwVar7;
  LPCWSTR **pppWVar8;
  longlong lVar9;
  undefined1 auStack_178 [32];
  undefined8 local_158;
  undefined1 local_150 [56];
  undefined1 local_118 [32];
  undefined1 local_f8 [32];
  undefined1 local_d8 [32];
  undefined1 local_b8 [32];
  undefined1 local_98 [32];
  wchar_t local_78;
  undefined6 uStack_76;
  undefined8 local_68;
  ulonglong local_60;
  LPCWSTR *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_158 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_178;
  if (*(FILE **)(param_1 + 0x60) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 0x60));
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  lVar9 = *(longlong *)(param_1 + 0x48);
  do {
    if (lVar9 == 0) {
      FUN_180017710(param_1 + 0x58);
      return;
    }
    lVar1 = lVar9 + -1;
    FUN_180021070(local_58,param_1 + 0x20,lVar1);
    pppWVar8 = local_58;
    if (7 < local_40) {
      pppWVar8 = (LPCWSTR **)local_58[0];
    }
    DVar2 = GetFileAttributesW((LPCWSTR)pppWVar8);
    if ((DVar2 != 0xffffffff) && ((DVar2 & 0x10) == 0)) {
      FUN_180021070(&local_78,param_1 + 0x20,lVar9);
      pwVar7 = &local_78;
      if (7 < local_60) {
        pwVar7 = (wchar_t *)CONCAT62(uStack_76,local_78);
      }
      _wremove(pwVar7);
      pwVar7 = &local_78;
      if (7 < local_60) {
        pwVar7 = (wchar_t *)CONCAT62(uStack_76,local_78);
      }
      pppWVar8 = local_58;
      if (7 < local_40) {
        pppWVar8 = (LPCWSTR **)local_58[0];
      }
      iVar3 = _wrename((wchar_t *)pppWVar8,pwVar7);
      if (iVar3 != 0) {
        Sleep(100);
        pwVar7 = &local_78;
        if (7 < local_60) {
          pwVar7 = (wchar_t *)CONCAT62(uStack_76,local_78);
        }
        _wremove(pwVar7);
        pwVar7 = &local_78;
        if (7 < local_60) {
          pwVar7 = (wchar_t *)CONCAT62(uStack_76,local_78);
        }
        pppWVar8 = local_58;
        if (7 < local_40) {
          pppWVar8 = (LPCWSTR **)local_58[0];
        }
        iVar3 = _wrename((wchar_t *)pppWVar8,pwVar7);
        if (iVar3 != 0) {
          FUN_180017710(param_1 + 0x58);
          *(undefined8 *)(param_1 + 0x50) = 0;
          uVar4 = FUN_1800111a0(local_98,&local_78);
          uVar5 = FUN_1800111a0(local_118,local_58);
          uVar5 = FUN_18001e2a0(local_f8,"rotating_file_sink: failed renaming ",uVar5);
          uVar5 = FUN_18001e2f0(local_d8,uVar5,&DAT_180047a44);
          uVar4 = FUN_1800213a0(local_b8,uVar5,uVar4);
          piVar6 = _errno();
          FUN_180010cd0(local_150,uVar4,*piVar6);
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_150,(ThrowInfo *)&DAT_18005a640);
        }
      }
      if (7 < local_60) {
        operator_delete((void *)CONCAT62(uStack_76,local_78));
      }
      local_60 = 7;
      local_68 = 0;
      local_78 = L'\0';
    }
    lVar9 = lVar1;
    if (7 < local_40) {
      operator_delete(local_58[0]);
    }
  } while( true );
}

