// rea decompile_all
// name: FUN_180037630
// address: 0x180037630
// body: available
// range: 0x180037630-0x180037736 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


fpos<int> *
FUN_180037630(basic_streambuf<char,std::char_traits<char>_> *param_1,fpos<int> *param_2,
             longlong param_3,int param_4)

{
  int iVar1;
  basic_streambuf<char,std::char_traits<char>_> *pbVar2;
  ulonglong uVar3;
  longlong local_res18;
  __int64 local_18 [3];
  
  pbVar2 = (basic_streambuf<char,std::char_traits<char>_> *)
           std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
  local_res18 = param_3;
  if (((pbVar2 == param_1 + 0x80) && (param_4 == 1)) && (*(longlong *)(param_1 + 0x78) == 0)) {
    local_res18 = param_3 + -1;
  }
  if ((((*(longlong *)(param_1 + 0x90) != 0) &&
       (uVar3 = FUN_18003aae0((longlong *)param_1), (uVar3 & 0xff) != 0)) &&
      (((local_res18 == 0 && (param_4 == 1)) ||
       (iVar1 = _fseeki64(*(FILE **)(param_1 + 0x90),local_res18,param_4), iVar1 == 0)))) &&
     (iVar1 = fgetpos(*(FILE **)(param_1 + 0x90),local_18), iVar1 == 0)) {
    FUN_18003ae00(param_1);
    std::fpos<int>::fpos<int>(param_2,*(int *)(param_1 + 0x84),local_18[0]);
    return param_2;
  }
  std::fpos<int>::fpos<int>(param_2,*(__int64 *)_BADOFF_exref);
  return param_2;
}

