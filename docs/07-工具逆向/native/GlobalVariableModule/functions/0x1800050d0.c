// rea decompile_all
// name: FUN_1800050d0
// address: 0x1800050d0
// body: available
// range: 0x1800050d0-0x180005415 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


fpos<int> *
FUN_1800050d0(basic_streambuf<char,std::char_traits<char>_> *param_1,fpos<int> *param_2,
             char *param_3,int param_4,uint param_5)

{
  char *pcVar1;
  char *pcVar2;
  char *pcVar3;
  char *local_res18;
  
  pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
  if ((pcVar1 != (char *)0x0) &&
     (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1),
     *(char **)(param_1 + 0x68) < pcVar1)) {
    pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
    *(char **)(param_1 + 0x68) = pcVar1;
  }
  local_res18 = param_3;
  if (((param_5 & 1) == 0) ||
     (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1),
     pcVar1 == (char *)0x0)) {
    if (((param_5 & 2) == 0) ||
       (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1),
       pcVar1 == (char *)0x0)) {
      if (param_3 != (char *)0x0) {
        local_res18 = *(char **)_BADOFF_exref;
      }
    }
    else {
      if (param_4 == 2) {
        pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
        local_res18 = param_3 + (*(longlong *)(param_1 + 0x68) - (longlong)pcVar1);
      }
      else if (param_4 == 1) {
        pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
        pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
        local_res18 = param_3 + ((longlong)pcVar1 - (longlong)pcVar2);
      }
      else if (param_4 != 0) {
        local_res18 = *(char **)_BADOFF_exref;
      }
      if (((longlong)local_res18 < 0) ||
         (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1),
         *(longlong *)(param_1 + 0x68) - (longlong)pcVar1 < (longlong)local_res18)) {
        local_res18 = *(char **)_BADOFF_exref;
      }
      else {
        pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
        pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
        std::basic_streambuf<char,std::char_traits<char>_>::pbump
                  (param_1,((int)pcVar1 - (int)pcVar2) + (int)local_res18);
      }
    }
  }
  else {
    if (param_4 == 2) {
      pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
      local_res18 = param_3 + (*(longlong *)(param_1 + 0x68) - (longlong)pcVar1);
    }
    else if ((param_4 == 1) && ((param_5 & 2) == 0)) {
      pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
      pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
      local_res18 = param_3 + ((longlong)pcVar1 - (longlong)pcVar2);
    }
    else if (param_4 != 0) {
      local_res18 = *(char **)_BADOFF_exref;
    }
    if (((longlong)local_res18 < 0) ||
       (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1),
       *(longlong *)(param_1 + 0x68) - (longlong)pcVar1 < (longlong)local_res18)) {
      local_res18 = *(char **)_BADOFF_exref;
    }
    else {
      pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
      pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
      std::basic_streambuf<char,std::char_traits<char>_>::gbump
                (param_1,((int)pcVar1 - (int)pcVar2) + (int)local_res18);
      if (((param_5 & 2) != 0) &&
         (pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1),
         pcVar1 != (char *)0x0)) {
        pcVar1 = std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
        pcVar2 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
        pcVar3 = std::basic_streambuf<char,std::char_traits<char>_>::pbase(param_1);
        std::basic_streambuf<char,std::char_traits<char>_>::setp(param_1,pcVar3,pcVar2,pcVar1);
      }
    }
  }
  std::fpos<int>::fpos<int>(param_2,(__int64)local_res18);
  return param_2;
}

