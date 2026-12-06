// rea decompile_all
// name: FUN_18001c3b0
// address: 0x18001c3b0
// body: available
// range: 0x18001c3b0-0x18001c579 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined4 FUN_18001c3b0(longlong param_1)

{
  bool bVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong local_68;
  undefined4 local_60;
  void *local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 local_40;
  longlong local_38 [2];
  longlong local_28;
  _Container_base0 local_20 [32];
  
  local_40 = 0xfffffffffffffffe;
  FUN_18001b1e0(local_38,(LPCRITICAL_SECTION)(param_1 + 0x558));
  FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                (param_1 + 0x105a8));
  FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)(param_1 + 0xd8))
  ;
  FUN_180035c60((longlong *)(param_1 + 0xf8));
  FUN_1800361d0(&local_68);
  plVar2 = FUN_18000b560((undefined8 *)(param_1 + 0x10620),&local_50);
  local_68 = *plVar2;
  while( true ) {
    plVar2 = FUN_180006d70((undefined8 *)(param_1 + 0x10620),&local_48);
    bVar1 = FUN_180016070(&local_68,plVar2);
    if (!bVar1) break;
    vector<>((undefined8 *)local_20);
    lVar3 = FUN_1800166f0(&local_68);
    FUN_1800353c0((_Container_base0 *)(lVar3 + 0x20),local_20);
    lVar3 = FUN_1800166f0(&local_68);
    FUN_180036810((_Container_base0 *)(lVar3 + 0x20));
    FUN_1800362b0(local_20);
    FUN_1800361f0(&local_68,&local_28);
  }
  FUN_180036150((longlong *)(param_1 + 0x10620));
  if (*(longlong *)(param_1 + 0x548) != 0) {
    local_58 = *(void **)(param_1 + 0x548);
    operator_delete__(local_58);
    *(undefined8 *)(param_1 + 0x548) = 0;
  }
  FUN_180035f50((longlong *)(param_1 + 0x105e8));
  FUN_180025f00();
  local_60 = 0;
  FUN_18001b230(local_38);
  return local_60;
}

