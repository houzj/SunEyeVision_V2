// rea decompile_all
// name: FUN_180018600
// address: 0x180018600
// body: available
// range: 0x180018600-0x1800187f1 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180018600(longlong param_1,undefined8 *param_2,longlong param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  void *_Src;
  longlong *plVar3;
  int iVar4;
  ulonglong uVar5;
  undefined1 auStack_188 [32];
  undefined8 local_168;
  undefined4 local_158;
  undefined4 local_154;
  undefined8 local_150;
  undefined8 local_148;
  undefined **local_140;
  undefined1 *local_138;
  ulonglong local_130;
  undefined8 local_128;
  undefined1 local_120 [176];
  undefined8 local_70;
  undefined8 uStack_68;
  undefined8 local_60;
  undefined8 local_58;
  longlong *plStack_50;
  ulonglong local_48;
  
  local_168 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_188;
  local_158 = 0;
  local_154 = *(undefined4 *)(param_3 + 0x10);
  local_150 = *(undefined8 *)(param_3 + 0x18);
  local_148 = *(undefined8 *)(param_3 + 0x20);
  local_130 = 0;
  local_140 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  local_138 = local_120;
  local_128 = 0xb0;
  local_70 = *(undefined8 *)(param_3 + 0x38);
  uStack_68 = *(undefined8 *)(param_3 + 0x40);
  local_60 = *(undefined8 *)(param_3 + 0x48);
  local_58 = 0;
  plStack_50 = (longlong *)0x0;
  if (&local_58 != param_2) {
    plStack_50 = (longlong *)param_2[1];
    param_2[1] = 0;
    local_58 = *param_2;
    *param_2 = 0;
  }
  _Src = *(void **)(param_3 + 0x50);
  uVar5 = *(ulonglong *)(param_3 + 0x58);
  if (0xb0 < uVar5) {
    FUN_1800067b0(&local_140,uVar5);
  }
  memmove(local_138 + local_130,_Src,uVar5);
  local_130 = uVar5;
  if (param_4 == 0) {
    FUN_18001b680(param_1,&local_158);
  }
  else {
    iVar4 = _Mtx_lock(param_1);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    FUN_180017fa0(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
    uVar5 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
    *(ulonglong *)(param_1 + 0x28) = uVar5;
    if (uVar5 == *(ulonglong *)(param_1 + 0x20)) {
      *(ulonglong *)(param_1 + 0x20) =
           (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
      *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
    }
    iVar4 = _Mtx_unlock(param_1);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    iVar4 = _Cnd_signal(param_1 + 8);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
  }
  plVar3 = plStack_50;
  if (plStack_50 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_50 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_50)(plStack_50);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  local_140 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  if (local_138 != local_120) {
    operator_delete(local_138);
  }
  return;
}

