// rea decompile_all
// name: FUN_18001bf40
// address: 0x18001bf40
// body: available
// range: 0x18001bf40-0x18001c16c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


CAbstractUserModule * FUN_18001bf40(CAbstractUserModule *param_1)

{
  longlong lVar1;
  CAbstractUserModule *pCVar2;
  
  FUN_18004d570(param_1);
  FUN_180014380((undefined8 *)(param_1 + 0x50));
  *(undefined ***)param_1 = CVariableModuBase::vftable;
  *(undefined ***)(param_1 + 0x50) = CVariableModuBase::vftable;
  basic_string<>((_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)
                 (param_1 + 0xd8));
  FUN_180035940((longlong *)(param_1 + 0xf8));
  FUN_18000d160((LPCRITICAL_SECTION)(param_1 + 0x558));
  FUN_180050268((longlong)(param_1 + 0x580),0x20,0x800,basic_string<>);
  FUN_18000d160((LPCRITICAL_SECTION)(param_1 + 0x10580));
  basic_string<>((_String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *)
                 (param_1 + 0x105a8));
  vector<>((undefined8 *)(param_1 + 0x105c8));
  FUN_180035dd0((longlong *)(param_1 + 0x105e8));
  FUN_18000d160((LPCRITICAL_SECTION)(param_1 + 0x105f8));
  FUN_180035fd0((longlong *)(param_1 + 0x10620));
  FUN_180025f00();
  pCVar2 = param_1 + 0x148;
  for (lVar1 = 0x400; lVar1 != 0; lVar1 = lVar1 + -1) {
    *pCVar2 = (CAbstractUserModule)0x0;
    pCVar2 = pCVar2 + 1;
  }
  pCVar2 = param_1 + 0x108;
  for (lVar1 = 0x40; lVar1 != 0; lVar1 = lVar1 + -1) {
    *pCVar2 = (CAbstractUserModule)0x0;
    pCVar2 = pCVar2 + 1;
  }
  FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                (param_1 + 0x105a8),"");
  FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)(param_1 + 0xd8),
                "");
  *(undefined8 *)(param_1 + 0x548) = 0;
  *(undefined8 *)(param_1 + 0xd0) = 0;
  *(undefined4 *)(param_1 + 0x550) = 0;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined4 *)(param_1 + 0x18) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x28) = 0;
  param_1[0x105e0] = (CAbstractUserModule)0x0;
  FUN_180035f50((longlong *)(param_1 + 0x105e8));
  return param_1;
}

