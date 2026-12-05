// rea decompile_all
// name: FUN_180018350
// address: 0x180018350
// body: available
// range: 0x180018350-0x180018519 inclusive
// range: 0x180018521-0x180018586 inclusive
// range: 0x180018588-0x1800185fa inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180018581 to EXTERNAL:0xbd MSVCR120.DLL::terminate (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180018350(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 *puVar3;
  longlong *plVar4;
  void *pvVar5;
  int iVar6;
  undefined8 *puVar7;
  void *pvVar8;
  undefined4 *puVar9;
  ulonglong uVar10;
  undefined4 local_178;
  undefined4 uStack_174;
  undefined4 uStack_170;
  undefined4 uStack_16c;
  undefined4 local_168;
  undefined4 uStack_164;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  undefined8 local_158;
  undefined8 uStack_150;
  undefined8 local_148;
  undefined4 local_138;
  undefined4 local_134;
  undefined8 local_130;
  undefined8 local_128;
  undefined **local_120;
  undefined1 *local_118;
  undefined8 local_110;
  undefined8 local_108;
  undefined1 local_100 [176];
  undefined8 local_50;
  undefined4 local_48;
  undefined8 local_40;
  undefined8 local_38;
  longlong *local_30;
  undefined1 local_28 [16];
  
  local_148 = 0xfffffffffffffffe;
  for (uVar10 = 0;
      uVar10 < (ulonglong)(*(longlong *)(param_1 + 0x58) - *(longlong *)(param_1 + 0x50) >> 4);
      uVar10 = uVar10 + 1) {
    local_138 = 2;
    local_134 = 6;
    local_130 = 0;
    local_128 = 0;
    local_110 = 0;
    local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    local_118 = local_100;
    local_108 = 0xb0;
    local_50 = 0;
    local_48 = 0;
    local_40 = 0;
    local_30 = (longlong *)0x0;
    local_38 = 0;
    FUN_18001b680(param_1,&local_138);
    plVar4 = local_30;
    if (local_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_30)(local_30);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    local_120 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
    if (local_118 != local_100) {
      operator_delete(local_118);
    }
  }
  puVar3 = *(undefined4 **)(param_1 + 0x58);
  for (puVar9 = *(undefined4 **)(param_1 + 0x50); puVar9 != puVar3; puVar9 = puVar9 + 4) {
    if ((puVar9[2] == 0) && (std::_Throw_Cpp_error(1), puVar9[2] == 0)) {
      std::_Throw_Cpp_error(1);
    }
    puVar7 = (undefined8 *)_Thrd_current(local_28);
    local_158 = *puVar7;
    uStack_150 = puVar7[1];
    local_178 = *puVar9;
    uStack_174 = puVar9[1];
    uStack_170 = puVar9[2];
    uStack_16c = puVar9[3];
    iVar6 = _Thrd_equal(&local_178,&local_158);
    if (iVar6 != 0) {
      std::_Throw_Cpp_error(5);
    }
    local_168 = *puVar9;
    uStack_164 = puVar9[1];
    uStack_160 = puVar9[2];
    uStack_15c = puVar9[3];
    iVar6 = _Thrd_join(&local_168,0);
    if (iVar6 != 0) {
      std::_Throw_Cpp_error(2);
    }
    puVar9[2] = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x80);
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x80);
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != (longlong *)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x80) = 0;
  }
  pvVar5 = *(void **)(param_1 + 0x50);
  if (pvVar5 != (void *)0x0) {
    for (pvVar8 = pvVar5; pvVar8 != *(void **)(param_1 + 0x58);
        pvVar8 = (void *)((longlong)pvVar8 + 0x10)) {
      if (*(int *)((longlong)pvVar8 + 8) != 0) {
                    /* WARNING: Subroutine does not return */
        terminate();
      }
    }
    operator_delete(pvVar5);
    *(undefined8 *)(param_1 + 0x50) = 0;
    *(undefined8 *)(param_1 + 0x58) = 0;
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  if (*(longlong *)(param_1 + 0x30) != 0) {
    FUN_18001c820();
    operator_delete(*(void **)(param_1 + 0x30));
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
    *(undefined8 *)(param_1 + 0x40) = 0;
  }
  _Cnd_destroy(param_1 + 0x10);
  _Cnd_destroy(param_1 + 8);
                    /* WARNING: Could not recover jumptable at 0x0001800185f4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(param_1);
  return;
}

