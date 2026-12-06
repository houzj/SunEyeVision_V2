// rea decompile_all
// name: FUN_1800189b0
// address: 0x1800189b0
// body: available
// range: 0x1800189b0-0x180018ba7 inclusive
// range: 0x180018ba9-0x180018c0f inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180018ba2 to EXTERNAL:0x45 MSVCP120.DLL::std::_Xbad_function_call (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800189b0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 uVar3;
  longlong *plVar4;
  char cVar5;
  longlong lVar6;
  undefined1 auStack_1e8 [32];
  undefined8 local_1c8;
  undefined8 local_1c0;
  undefined8 uStack_1b8;
  undefined1 *local_1b0;
  undefined8 uStack_1a8;
  undefined8 local_1a0;
  int local_198;
  undefined4 local_194;
  undefined8 local_190;
  undefined8 local_188;
  undefined **local_180;
  undefined1 *local_178;
  undefined8 local_170;
  undefined8 local_168;
  undefined1 local_160 [176];
  undefined8 local_b0;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  undefined8 local_a0;
  longlong local_98;
  longlong *plStack_90;
  undefined4 local_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  undefined4 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined4 local_50;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined8 local_40;
  undefined1 *local_38;
  undefined8 uStack_30;
  ulonglong local_28;
  
  local_1a0 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_1e8;
  local_1c8 = 10000;
  do {
    local_190 = 0;
    local_170 = 0;
    local_180 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    local_178 = local_160;
    local_168 = 0xb0;
    local_b0 = 0;
    uStack_a8 = 0;
    local_a0 = 0;
    local_98 = 0;
    plStack_90 = (longlong *)0x0;
    cVar5 = FUN_18001b7b0(param_1,&local_198,local_1c8);
    plVar4 = plStack_90;
    if (cVar5 == '\0') {
      if (*(longlong *)(param_1 + 0x80) != 0) {
        if (*(longlong **)(param_1 + 0x80) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_function_call();
        }
        (**(code **)(**(longlong **)(param_1 + 0x80) + 0x10))();
      }
    }
    else if (local_198 == 0) {
      local_1b0 = local_178;
      uStack_1a8 = local_170;
      if (*(ulonglong *)(local_98 + 0x20) < 0x10) {
        lVar6 = local_98 + 8;
      }
      else {
        lVar6 = *(longlong *)(local_98 + 8);
      }
      uVar3 = *(undefined8 *)(local_98 + 0x18);
      local_1c0._0_4_ = (undefined4)lVar6;
      local_1c0._4_4_ = (undefined4)((ulonglong)lVar6 >> 0x20);
      uStack_1b8._0_4_ = (undefined4)uVar3;
      uStack_1b8._4_4_ = (undefined4)((ulonglong)uVar3 >> 0x20);
      local_88 = (undefined4)local_1c0;
      uStack_84 = local_1c0._4_4_;
      uStack_80 = (undefined4)uStack_1b8;
      uStack_7c = uStack_1b8._4_4_;
      local_78 = local_194;
      local_1c0 = lVar6;
      uStack_1b8 = uVar3;
      local_70 = _Xtime_get_ticks();
      GetCurrentThreadId();
      local_38 = local_1b0;
      uStack_30 = uStack_1a8;
      local_70 = local_190;
      local_68 = local_188;
      local_50 = (undefined4)local_b0;
      uStack_4c = local_b0._4_4_;
      uStack_48 = uStack_a8;
      uStack_44 = uStack_a4;
      local_40 = local_a0;
      local_60 = 0;
      local_58 = 0;
      FUN_180019370(local_98,&local_88);
    }
    else if (local_198 == 1) {
      FUN_180019440(local_98);
    }
    else if (local_198 == 2) {
      if (plStack_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_90)(plStack_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      local_180 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
      if (local_178 != local_160) {
        operator_delete(local_178);
      }
      return;
    }
    plVar4 = plStack_90;
    if (plStack_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_90)(plStack_90);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    local_180 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    if (local_178 != local_160) {
      operator_delete(local_178);
    }
  } while( true );
}

