// rea decompile_all
// name: FUN_180037c70
// address: 0x180037c70
// body: available
// range: 0x180037c70-0x180037d88 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong FUN_180037c70(longlong *param_1,_String_val<std::_Simple_types<char>_> *param_2)

{
  bool bVar1;
  char cVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 local_48;
  undefined1 local_47 [7];
  longlong local_40;
  undefined8 local_38;
  _String_val<std::_Simple_types<char>_> *local_30;
  longlong local_28;
  undefined8 local_20;
  undefined8 local_18;
  undefined8 local_10 [2];
  
  FUN_180039db0(param_1,&local_40,param_2);
  plVar3 = FUN_180006d70(param_1,&local_20);
  bVar1 = FUN_180007050(&local_40,plVar3);
  if (!bVar1) {
    lVar4 = FUN_180007090(&local_40);
    local_30 = (_String_val<std::_Simple_types<char>_> *)FUN_1800166c0(param_1,lVar4);
    uVar5 = FUN_180001580(param_1,local_47);
    cVar2 = FUN_180039f60(uVar5,param_2,local_30);
    if (cVar2 == '\0') goto LAB_180037d76;
  }
  local_28 = local_40;
  local_38 = FUN_180002550(&local_48);
  uVar5 = FUN_180002550(param_2);
  puVar6 = FUN_180040030(&local_18,uVar5);
  plVar3 = FUN_180040550(param_1,local_10,local_28,&DAT_18006819d,puVar6,local_38);
  local_40 = *plVar3;
LAB_180037d76:
  lVar4 = FUN_1800166f0(&local_40);
  return lVar4 + 0x20;
}

