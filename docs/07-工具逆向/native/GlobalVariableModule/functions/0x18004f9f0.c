// rea decompile_all
// name: CreateModule
// address: 0x18004f9f0
// body: available
// range: 0x18004f9f0-0x18004fc6f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x00018004fbbe) */
/* WARNING: Removing unreachable block (ram,0x00018004fbd0) */
/* WARNING: Removing unreachable block (ram,0x00018004fc13) */
/* WARNING: Removing unreachable block (ram,0x00018004fc53) */
/* WARNING: Removing unreachable block (ram,0x00018004fc35) */
/* WARNING: Removing unreachable block (ram,0x00018004fc5f) */

CAbstractUserModule * CreateModule(undefined8 param_1)

{
  char cVar1;
  int iVar2;
  _String_val<std::_Simple_types<char>_> *p_Var3;
  undefined8 uVar4;
  undefined4 local_74;
  CAbstractUserModule *local_70;
  CAbstractUserModule *local_68;
  CAbstractUserModule *local_60;
  CAbstractUserModule *local_50;
  CAbstractUserModule *local_48;
  CAbstractUserModule *local_38;
  CAbstractUserModule *local_28;
  CAbstractUserModule *local_18;
  
                    /* 0x4f9f0  1  CreateModule */
  local_48 = (CAbstractUserModule *)FUN_1800502e4(0x10630);
  if (local_48 == (CAbstractUserModule *)0x0) {
    local_50 = (CAbstractUserModule *)0x0;
  }
  else {
    local_50 = FUN_18004fc70(local_48);
  }
  local_28 = local_50;
  local_70 = local_50;
  if (local_50 == (CAbstractUserModule *)0x0) {
    local_70 = (CAbstractUserModule *)0x0;
  }
  else {
    iVar2 = (**(code **)(*(longlong *)local_50 + 0x50))(local_50);
    if (iVar2 == 0) {
      local_74 = 0xffffffff;
      iVar2 = VM_M_GetModuleId(param_1,&local_74);
      if (iVar2 == 0) {
        *(undefined4 *)(local_70 + 0x48) = local_74;
      }
      else {
        cVar1 = HSlog_ShouldLog(4);
        if (cVar1 != '\0') {
          p_Var3 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
          uVar4 = FUN_180003ec0(p_Var3);
          HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] VM_M_GetModuleId return[%x].",uVar4,local_74,
                         "CreateModule",0x2a,iVar2);
        }
        local_38 = local_70;
        local_68 = local_70;
        if (local_70 != (CAbstractUserModule *)0x0) {
          (*(code *)**(undefined8 **)local_70)(local_70,1);
        }
        local_70 = (CAbstractUserModule *)0x0;
      }
    }
    else {
      local_18 = local_70;
      local_60 = local_70;
      if (local_70 != (CAbstractUserModule *)0x0) {
        (*(code *)**(undefined8 **)local_70)(local_70,1);
      }
      local_70 = (CAbstractUserModule *)0x0;
    }
  }
  return local_70;
}

