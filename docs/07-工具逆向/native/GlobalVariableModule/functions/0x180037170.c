// rea decompile_all
// name: FUN_180037170
// address: 0x180037170
// body: available
// range: 0x180037170-0x1800371c2 inclusive
// range: 0x1800371c5-0x1800371fd inclusive
// range: 0x180037200-0x18003721c inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


uint FUN_180037170(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  undefined1 uVar1;
  bool bVar2;
  char *pcVar3;
  undefined7 extraout_var;
  undefined8 uVar4;
  uint local_18;
  int local_14;
  char *local_10;
  
  pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
  if (pcVar3 != (char *)0x0) {
    local_10 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
    pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::egptr(param_1);
    if (local_10 < pcVar3) {
      pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
      uVar1 = FUN_180001980(pcVar3);
      return (uint)CONCAT71(extraout_var,uVar1);
    }
  }
  local_18 = (**(code **)(*(longlong *)param_1 + 0x38))(param_1);
  uVar4 = FUN_180001a20();
  local_14 = (int)uVar4;
  bVar2 = eq_int_type(&local_14,(int *)&local_18);
  if (!bVar2) {
    (**(code **)(*(longlong *)param_1 + 0x20))(param_1,local_18);
  }
  return local_18;
}

