// rea decompile_all
// name: FUN_180015290
// address: 0x180015290
// body: available
// range: 0x180015290-0x1800153b8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180015290(longlong param_1,longlong *param_2,undefined4 *param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  _String_val<std::_Simple_types<char>_> *p_Var3;
  uint local_28;
  uint local_24;
  int local_20;
  longlong local_18;
  
  if (param_2 == (longlong *)0x0) {
    uVar2 = 0xe0000001;
  }
  else {
    local_28 = 0;
    local_20 = VM_M_GetBufferNodeNum(&local_28);
    if (local_20 != 0) {
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar2 = FUN_180003ec0(p_Var3);
        param_4 = 0xffffffff;
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Get global node num fail",uVar2,0xffffffff,
                       "CModuleSharedMemoryBase::GetNodeNum",0x102);
      }
    }
    if (*(int *)(param_1 + 8) < (int)local_28) {
      local_24 = local_28;
    }
    else {
      local_24 = *(uint *)(param_1 + 8);
    }
    FUN_180018720((char *)(param_1 + 0x4c),"%d",(ulonglong)local_24,param_4);
    *param_2 = param_1 + 0x4c;
    if (param_3 != (undefined4 *)0x0) {
      local_18 = -1;
      do {
        local_18 = local_18 + 1;
      } while (*(char *)(*param_2 + local_18) != '\0');
      *param_3 = (int)local_18;
    }
    uVar2 = 0;
  }
  return uVar2;
}

