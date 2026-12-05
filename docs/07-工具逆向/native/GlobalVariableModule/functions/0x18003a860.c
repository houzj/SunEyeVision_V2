// rea decompile_all
// name: FUN_18003a860
// address: 0x18003a860
// body: available
// range: 0x18003a860-0x18003a914 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


basic_streambuf<char,std::char_traits<char>_> *
FUN_18003a860(basic_streambuf<char,std::char_traits<char>_> *param_1,wchar_t *param_2,int param_3,
             int param_4)

{
  _iobuf *p_Var1;
  locale *plVar2;
  facet *pfVar3;
  longlong local_20 [4];
  
  local_20[1] = 0xfffffffffffffffe;
  if ((*(longlong *)(param_1 + 0x90) == 0) &&
     (p_Var1 = std::_Fiopen(param_2,param_3,param_4), p_Var1 != (_iobuf *)0x0)) {
    FUN_18003a9b0(param_1,&p_Var1->_ptr,1);
    plVar2 = (locale *)std::basic_streambuf<char,std::char_traits<char>_>::getloc(param_1);
    pfVar3 = FUN_180040440(plVar2);
    FUN_18003adb0(param_1,(codecvt_base *)pfVar3);
    FUN_18001b2d0(local_20);
    return param_1;
  }
  return (basic_streambuf<char,std::char_traits<char>_> *)0x0;
}

