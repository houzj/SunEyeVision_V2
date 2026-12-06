// rea decompile_all
// name: FUN_180003b30
// address: 0x180003b30
// body: available
// range: 0x180003b30-0x180003c13 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x000180003b63) */

basic_string<char,std::char_traits<char>,std::allocator<char>_> *
FUN_180003b30(basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_1,
             basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_2)

{
  bool bVar1;
  undefined8 *puVar2;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *pbVar3;
  undefined1 local_37;
  undefined1 local_36 [6];
  undefined8 local_30;
  undefined8 *local_28;
  undefined8 local_18 [3];
  
  if (param_1 != param_2) {
    FID_conflict__Tidy(param_1,'\x01',0);
    local_30 = Getal(param_2,&local_37);
    Getal(param_1,local_36);
    bVar1 = operator!=<>();
    if (bVar1) {
      local_28 = (undefined8 *)
                 std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::end(param_2);
      puVar2 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)param_2,local_18);
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
      assign<std::_String_iterator<std::_String_val<std::_Simple_types<char>_>_>_>
                (param_1,*puVar2,*local_28);
    }
    else {
      pbVar3 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
               FUN_180002550(param_2);
      FID_conflict__Assign_rv(param_1,pbVar3);
    }
  }
  return param_1;
}

