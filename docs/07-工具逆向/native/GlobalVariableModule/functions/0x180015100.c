// rea decompile_all
// name: FUN_180015100
// address: 0x180015100
// body: available
// range: 0x180015100-0x180015284 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180015100(longlong param_1,char *param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  _String_val<std::_Simple_types<char>_> *p_Var4;
  undefined8 in_stack_ffffffffffffffd8;
  uint uVar5;
  
  uVar5 = (uint)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (param_2 == (char *)0x0) {
    uVar3 = 0xe0000001;
  }
  else {
    iVar2 = sscanf_s(param_2,"%d");
    if (iVar2 == 0) {
      cVar1 = HSlog_ShouldLog(4);
      if (cVar1 != '\0') {
        p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar3 = FUN_180003ec0(p_Var4);
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Parse node num fail ,data[%s]",uVar3,0xffffffff,
                       "CModuleSharedMemoryBase::SetNodeNum",0xe7,param_2);
      }
      uVar3 = 0xe0000001;
    }
    else {
      if (*(int *)(param_1 + 8) < 0) {
        *(undefined4 *)(param_1 + 8) = 0;
        cVar1 = HSlog_ShouldLog(3);
        if (cVar1 != '\0') {
          p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar3 = FUN_180003ec0(p_Var4);
          HSlog_LogPrint(3,"[%s] [ModuId:%d] [%s@%d] Set node num [%d]",uVar3,0xffffffff,
                         "CModuleSharedMemoryBase::SetNodeNum",0xee,(ulonglong)uVar5 << 0x20);
        }
      }
      else {
        cVar1 = HSlog_ShouldLog(3);
        if (cVar1 != '\0') {
          p_Var4 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar3 = FUN_180003ec0(p_Var4);
          HSlog_LogPrint(3,
                         "[%s] [ModuId:%d] [%s@%d] The current num of nodes [%d] exceeds the set num [%d]"
                         ,uVar3,0xffffffff,"CModuleSharedMemoryBase::SetNodeNum",0xf2,
                         CONCAT44(uVar5,*(undefined4 *)(param_1 + 8)),0);
        }
      }
      uVar3 = 0;
    }
  }
  return uVar3;
}

