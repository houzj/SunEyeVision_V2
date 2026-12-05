// rea decompile_all
// name: FUN_180004e60
// address: 0x180004e60
// body: available
// range: 0x180004e60-0x180004f13 inclusive
// range: 0x180004f16-0x180004f73 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180004e60(basic_streambuf<char,std::char_traits<char>_> *param_1,uint param_2)

{
  bool bVar1;
  char *pcVar2;
  undefined8 uVar3;
  uint local_res10 [6];
  char local_28;
  char local_27;
  int local_24;
  int local_20 [2];
  char *local_18;
  
  local_res10[0] = param_2;
  pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
  if (pcVar2 != (char *)0x0) {
    local_18 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
    pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
    if (pcVar2 < local_18) {
      uVar3 = FUN_180001a20();
      local_24 = (int)uVar3;
      bVar1 = eq_int_type(&local_24,(int *)local_res10);
      if (!bVar1) {
        local_28 = FUN_180001980((undefined1 *)local_res10);
        pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
        bVar1 = eq(&local_28,pcVar2 + -1);
        if ((!bVar1) && ((*(uint *)(param_1 + 0x70) & 2) != 0)) goto LAB_180004f0d;
      }
      std::basic_streambuf<char,std::char_traits<char>_>::gbump(param_1,-1);
      uVar3 = FUN_180001a20();
      local_20[0] = (int)uVar3;
      bVar1 = eq_int_type(local_20,(int *)local_res10);
      if (!bVar1) {
        local_27 = FUN_180001980((undefined1 *)local_res10);
        pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
        *pcVar2 = local_27;
      }
      not_eof(local_res10);
      return;
    }
  }
LAB_180004f0d:
  FUN_180001a20();
  return;
}

