// rea decompile_all
// name: std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
// address: 0x1800059d0
// body: available
// range: 0x1800059d0-0x180005adc inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   & __ptr64 __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::append(class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   const & __ptr64,unsigned __int64,unsigned __int64) __ptr64
   
   Library: Visual Studio 2010 Release */

basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> * __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::append
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,
          basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *param_1,
          __uint64 param_2,__uint64 param_3)

{
  bool bVar1;
  ulonglong uVar2;
  longlong lVar3;
  char *pcVar4;
  char *pcVar5;
  ulonglong local_res20;
  
  uVar2 = FUN_180003ee0((longlong)param_1);
  if (uVar2 < param_2) {
    FUN_1800063d0();
  }
  lVar3 = FUN_180003ee0((longlong)param_1);
  local_res20 = param_3;
  if (lVar3 - param_2 < param_3) {
    local_res20 = lVar3 - param_2;
  }
  if (-*(longlong *)(this + 0x10) - 1U <= local_res20) {
    FUN_1800073a0();
  }
  if (local_res20 != 0) {
    lVar3 = *(longlong *)(this + 0x10);
    bVar1 = _Grow(this,lVar3 + local_res20,false);
    if (bVar1) {
      pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)param_1);
      pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      FUN_180001800(pcVar5 + *(longlong *)(this + 0x10),pcVar4 + param_2,local_res20);
      _Eos(this,lVar3 + local_res20);
    }
  }
  return (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)this;
}

