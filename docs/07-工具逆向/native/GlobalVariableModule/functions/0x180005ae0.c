// rea decompile_all
// name: std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
// address: 0x180005ae0
// body: available
// range: 0x180005ae0-0x180005bd2 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   & __ptr64 __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::append(char const * __ptr64,unsigned __int64) __ptr64
   
   Library: Visual Studio 2010 Release */

basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> * __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,char *param_1,
          __uint64 param_2)

{
  longlong lVar1;
  bool bVar2;
  char *pcVar3;
  
  bVar2 = _Inside(this,param_1);
  if (bVar2) {
    pcVar3 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)this);
    this = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
           append(this,(basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>
                        *)this,(longlong)param_1 - (longlong)pcVar3,param_2);
  }
  else {
    if (-*(longlong *)(this + 0x10) - 1U <= param_2) {
      FUN_1800073a0();
    }
    if (param_2 != 0) {
      lVar1 = *(longlong *)(this + 0x10);
      bVar2 = _Grow(this,lVar1 + param_2,false);
      if (bVar2) {
        pcVar3 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        FUN_180001800(pcVar3 + *(longlong *)(this + 0x10),param_1,param_2);
        _Eos(this,lVar1 + param_2);
      }
    }
  }
  return (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)this;
}

