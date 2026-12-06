// rea decompile_all
// name: FUN_180018e30
// address: 0x180018e30
// body: available
// range: 0x180018e30-0x180018fe0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180018ed7) */
/* WARNING: Removing unreachable block (ram,0x000180018edd) */

undefined8 *
FUN_180018e30(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined4 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  undefined8 local_c8;
  undefined8 uStack_c0;
  undefined8 *local_b8;
  undefined8 **ppuStack_b0;
  undefined8 local_a8;
  longlong lStack_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined8 local_88;
  undefined8 *local_80;
  undefined1 local_78 [32];
  undefined8 *local_58;
  ulonglong local_50;
  
  local_88 = 0xfffffffffffffffe;
  local_50 = DAT_18005c000 ^ (ulonglong)auStack_f8;
  local_c8 = 0;
  uStack_c0 = 0;
  if (&local_c8 != param_3) {
    uStack_c0 = param_3[1];
    param_3[1] = 0;
    local_c8 = *param_3;
    *param_3 = 0;
  }
  lStack_a0 = param_4[1];
  local_a8 = *param_4;
  if (lStack_a0 != 0) {
    LOCK();
    *(int *)(lStack_a0 + 0xc) = *(int *)(lStack_a0 + 0xc) + 1;
    UNLOCK();
  }
  local_b8 = &local_c8;
  ppuStack_b0 = &local_b8;
  local_98 = param_4;
  local_90 = param_1;
  local_80 = param_3;
  local_58 = param_2;
  uVar4 = FUN_18001aad0(local_78,param_2);
  local_d8 = param_5;
  FUN_180018cc0(param_1,uVar4,&local_b8,&local_a8);
  _eh_vector_destructor_iterator_(&local_c8,0x10,1,FUN_180005c60);
  *param_1 = spdlog::async_logger::vftable;
  if (0xf < (ulonglong)param_2[3]) {
    operator_delete((void *)*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar3 = (longlong *)param_3[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  plVar3 = (longlong *)param_4[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    piVar2 = (int *)((longlong)plVar3 + 0xc);
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (*piVar2 == 0) {
      (**(code **)(*plVar3 + 8))();
    }
  }
  return param_1;
}

