// rea decompile_all
// name: FUN_1800191b0
// address: 0x1800191b0
// body: available
// range: 0x1800191b0-0x180019341 inclusive
// range: 0x180019343-0x180019363 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001933d to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800191b0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_e8 [32];
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 *local_a8;
  longlong *local_a0;
  undefined8 local_98;
  undefined **local_90 [3];
  undefined1 local_78 [16];
  undefined8 local_68;
  undefined8 local_60;
  undefined **local_58 [3];
  undefined1 local_40 [32];
  longlong local_20;
  longlong *local_18;
  ulonglong local_10;
  
  local_98 = 0xfffffffffffffffe;
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_e8;
  local_20 = 0;
  local_18 = (longlong *)0x0;
  FUN_18001b4b0(param_1 + 0x78,&local_20);
  lVar4 = local_20;
  if (local_20 != 0) {
    uVar5 = FUN_18001b460(param_1 + 0x68,&local_a8);
    FUN_180018800(lVar4,uVar5,*(undefined4 *)(param_1 + 0x88));
    if (local_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_a0)(local_a0);
        LOCK();
        piVar2 = (int *)((longlong)local_a0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_a0 + 8))(local_a0);
        }
      }
    }
    plVar1 = local_18;
    if (local_18 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_18 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*local_18)(local_18);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_18 + 8))();
        }
      }
    }
    return;
  }
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  FUN_180006430(&local_c8,"async flush: thread pool doesn\'t exist anymore",0x2e);
  local_a8 = &local_c8;
  std::exception::exception((exception *)local_58);
  local_58[0] = spdlog::spdlog_ex::vftable;
  FUN_18001aad0(local_40,&local_c8);
  if (0xf < local_b0) {
    operator_delete((void *)CONCAT71(uStack_c7,local_c8));
  }
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  std::exception::exception((exception *)local_90,(exception *)local_58);
  local_90[0] = spdlog::spdlog_ex::vftable;
  local_60 = 0xf;
  local_68 = 0;
  local_78[0] = 0;
  FUN_180006350(local_78,local_40,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_90,(ThrowInfo *)&DAT_18005a640);
}

