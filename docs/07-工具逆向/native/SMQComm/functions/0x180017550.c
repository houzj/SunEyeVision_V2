// rea decompile_all
// name: FUN_180017550
// address: 0x180017550
// body: available
// range: 0x180017550-0x1800176e4 inclusive
// range: 0x1800176e6-0x180017707 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800176e0 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180017550(int *param_1,wchar_t *param_2,char param_3)

{
  wchar_t *pwVar1;
  FILE *pFVar2;
  undefined8 uVar3;
  int *piVar4;
  wchar_t *_Filename;
  wchar_t *_Mode;
  short *psVar5;
  ulonglong uVar6;
  uint uVar7;
  ulonglong uVar8;
  wchar_t local_b8;
  undefined6 uStack_b6;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined8 local_98;
  undefined1 local_90 [56];
  undefined1 local_58 [32];
  undefined1 local_38 [32];
  
  local_98 = 0xfffffffffffffffe;
  if (*(FILE **)(param_1 + 2) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 2));
    param_1[2] = 0;
    param_1[3] = 0;
  }
  psVar5 = (short *)&DAT_1800475a8;
  if (param_3 != '\0') {
    psVar5 = &DAT_1800475a0;
  }
  pwVar1 = (wchar_t *)(param_1 + 4);
  if (pwVar1 != param_2) {
    FUN_18001c460(pwVar1,param_2,0,0xffffffffffffffff);
  }
  uVar8 = 0;
  if (0 < *param_1) {
    do {
      local_a0 = 7;
      local_a8 = 0;
      local_b8 = L'\0';
      uVar6 = 0;
      if (*psVar5 != 0) {
        uVar6 = 0xffffffffffffffff;
        do {
          uVar6 = uVar6 + 1;
        } while (psVar5[uVar6] != 0);
      }
      FUN_18001c550(&local_b8,psVar5,uVar6);
      _Mode = &local_b8;
      if (7 < local_a0) {
        _Mode = (wchar_t *)CONCAT62(uStack_b6,local_b8);
      }
      _Filename = param_2;
      if (7 < *(ulonglong *)(param_2 + 0xc)) {
        _Filename = *(wchar_t **)param_2;
      }
      pFVar2 = _wfsopen(_Filename,_Mode,0x40);
      *(FILE **)(param_1 + 2) = pFVar2;
      if (7 < local_a0) {
        operator_delete((void *)CONCAT62(uStack_b6,local_b8));
      }
      if (pFVar2 != (FILE *)0x0) {
        return;
      }
      Sleep(param_1[1]);
      uVar7 = (int)uVar8 + 1;
      uVar8 = (ulonglong)uVar7;
    } while ((int)uVar7 < *param_1);
  }
  uVar3 = FUN_1800111a0(&local_b8,pwVar1);
  uVar3 = FUN_18001e2a0(local_58,"Failed opening file ",uVar3);
  uVar3 = FUN_18001e2f0(local_38,uVar3," for writing");
  piVar4 = _errno();
  FUN_180010cd0(local_90,uVar3,*piVar4);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_90,(ThrowInfo *)&DAT_18005a640);
}

