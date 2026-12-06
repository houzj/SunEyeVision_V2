// rea decompile_all
// name: FUN_1800145c0
// address: 0x1800145c0
// body: available
// range: 0x1800145c0-0x180014a82 inclusive
// range: 0x180014a8c-0x180014a94 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4
FUN_1800145c0(longlong param_1,undefined4 param_2,longlong param_3,longlong *param_4,
             longlong *param_5,int param_6)

{
  char cVar1;
  longlong lVar2;
  undefined1 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  undefined8 uVar6;
  undefined4 local_res18;
  undefined8 in_stack_ffffffffffffff08;
  undefined4 uVar7;
  undefined8 in_stack_ffffffffffffff18;
  undefined4 uVar8;
  shared_ptr<__ExceptionPtr> local_c8 [16];
  undefined8 *local_b8;
  int local_b0;
  int local_ac;
  longlong *local_a8;
  undefined4 local_a0;
  DWORD local_9c;
  int local_98;
  undefined4 local_90;
  undefined4 local_8c;
  longlong *local_88;
  undefined8 *local_80;
  longlong local_78;
  shared_ptr<class___ExceptionPtr> *local_70;
  ulonglong local_68;
  ulonglong local_60;
  longlong local_58;
  undefined8 *local_50;
  _String_val<std::_Simple_types<char>_> *local_48;
  undefined8 *local_40;
  shared_ptr<class___ExceptionPtr> *local_38;
  undefined8 local_30;
  undefined8 *local_28;
  undefined8 local_20 [3];
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffff08 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffff18 >> 0x20);
  local_30 = 0xfffffffffffffffe;
  if (param_3 == 0) {
    return 0xe0000001;
  }
  local_b8 = (undefined8 *)FUN_180015ee0((longlong *)(param_1 + 0x70),&param_6);
  local_40 = local_b8;
  local_68 = FUN_180001b00((longlong)local_b8);
  local_28 = FUN_180016400((undefined8 *)local_c8);
  local_b0 = 0;
  VM_M_GetBufferNodeNum(&local_b0);
  lVar2 = FUN_180001b00((longlong)local_b8);
  if (lVar2 != 0) {
    local_80 = (undefined8 *)FUN_1800160f0(local_b8);
    lVar2 = FUN_180009510(local_80);
    if (*(int *)(lVar2 + 0x10) == 0) {
      local_38 = (shared_ptr<class___ExceptionPtr> *)FUN_1800160f0(local_b8);
      std::shared_ptr<__ExceptionPtr>::operator=(local_c8,local_38);
      FUN_180016190(local_b8);
      goto LAB_18001489d;
    }
  }
  if (*(int *)(param_1 + 8) < local_b0) {
    local_ac = local_b0;
  }
  else {
    local_ac = *(int *)(param_1 + 8);
  }
  if (local_68 < (ulonglong)(longlong)local_ac) {
    local_50 = FUN_1800185e0(local_20);
    FID_conflict_operator_((undefined8 *)local_c8,local_50);
    FUN_180016480((longlong)local_20);
    puVar3 = (undefined1 *)FUN_180009510((undefined8 *)local_c8);
    for (lVar2 = 0x58; lVar2 != 0; lVar2 = lVar2 + -1) {
      *puVar3 = 0;
      puVar3 = puVar3 + 1;
    }
    local_90 = FUN_180015ca0(param_1,param_6);
    local_58 = param_1 + 0xc;
    local_9c = GetCurrentProcessId();
    lVar2 = FUN_180009510((undefined8 *)local_c8);
    _snprintf_s((char *)(lVar2 + 0x14),0x3f,0xffffffffffffffff,"{%d-%d-%d-%s-%d}",
                CONCAT44(uVar7,param_2),param_6,CONCAT44(uVar8,local_9c),local_58,local_90);
    cVar1 = HSlog_ShouldLog(1);
    if (cVar1 != '\0') {
      local_48 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
      local_78 = FUN_180009510((undefined8 *)local_c8);
      local_78 = local_78 + 0x14;
      uVar6 = FUN_180003ec0(local_48);
      HSlog_LogPrint(1,"[%s] [ModuId:%d] [%s@%d] Map view of file, name=%s",uVar6,param_2,
                     "CModuleSharedMemoryBase::AllocateSharedMemory",0x39,local_78);
    }
  }
  else {
    local_70 = (shared_ptr<class___ExceptionPtr> *)FUN_1800160f0(local_b8);
    std::shared_ptr<__ExceptionPtr>::operator=(local_c8,local_70);
    FUN_180016190(local_b8);
  }
LAB_18001489d:
  local_60 = param_3 + 0x80;
  lVar2 = FUN_180009510((undefined8 *)local_c8);
  if (*(uint *)(lVar2 + 0x10) < local_60) {
    lVar2 = FUN_180009510((undefined8 *)local_c8);
    if (*(int *)(lVar2 + 0x10) != 0) {
      puVar4 = (undefined8 *)FUN_180009510((undefined8 *)local_c8);
      FUN_180015800(param_1,param_2,puVar4);
    }
    lVar2 = FUN_180009510((undefined8 *)local_c8);
    local_res18 = (undefined4)param_3;
    *(undefined4 *)(lVar2 + 0x10) = local_res18;
    plVar5 = (longlong *)FUN_180009510((undefined8 *)local_c8);
    uVar6 = FUN_1800153c0(param_1,param_2,plVar5);
    local_98 = (int)uVar6;
    if (local_98 != 0) {
      puVar4 = (undefined8 *)FUN_180009510((undefined8 *)local_c8);
      FUN_180015800(param_1,param_2,puVar4);
      local_a0 = 0xe0000015;
      FUN_180016480((longlong)local_c8);
      return local_a0;
    }
    local_a8 = (longlong *)FUN_180009510((undefined8 *)local_c8);
    local_a8 = (longlong *)*local_a8;
    *local_a8 = param_3;
    *(undefined2 *)((longlong)local_a8 + 0xe) = 0x80;
    *(undefined1 *)(local_a8 + 1) = 0;
    lVar2 = FUN_180009510((undefined8 *)local_c8);
    memcpy_s(local_a8 + 2,0x40,(void *)(lVar2 + 0x14),0x40);
  }
  local_88 = (longlong *)FUN_180009510((undefined8 *)local_c8);
  local_88 = (longlong *)*local_88;
  *local_88 = param_3;
  *(undefined4 *)(local_88 + 10) = 0;
  plVar5 = (longlong *)FUN_180009510((undefined8 *)local_c8);
  *param_4 = *plVar5 + 0x80;
  lVar2 = FUN_180009510((undefined8 *)local_c8);
  *param_5 = lVar2 + 0x14;
  FUN_1800161d0(local_b8,local_c8);
  local_8c = 0;
  FUN_180016480((longlong)local_c8);
  return local_8c;
}

