// rea decompile_all
// name: FUN_180006ef0
// address: 0x180006ef0
// body: available
// range: 0x180006ef0-0x180006fc0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180006ef0(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  char *pcVar1;
  
  if ((*(uint *)(param_1 + 0x70) & 1) != 0) {
    pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
    if (pcVar1 == (char *)0x0) {
      std::basic_streambuf<char,std::char_traits<char>_>::egptr(param_1);
    }
    else {
      std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
    }
    std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
    pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
    FUN_1800063f0(param_1 + 0x74,pcVar1);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            (param_1,(char *)0x0,(char *)0x0,(char *)0x0);
  std::basic_streambuf<char,std::char_traits<char>_>::setp(param_1,(char *)0x0,(char *)0x0);
  *(undefined8 *)(param_1 + 0x68) = 0;
  *(uint *)(param_1 + 0x70) = *(uint *)(param_1 + 0x70) & 0xfffffffe;
  return;
}

