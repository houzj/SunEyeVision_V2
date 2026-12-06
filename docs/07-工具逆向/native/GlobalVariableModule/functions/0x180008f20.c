// rea decompile_all
// name: std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
// address: 0x180008f20
// body: available
// range: 0x180008f20-0x180009158 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   & __ptr64 __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::replace(unsigned __int64,unsigned __int64,char const * __ptr64,unsigned __int64) __ptr64
   
   Library: Visual Studio 2012 Release */

basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> * __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,__uint64 param_1,
          __uint64 param_2,char *param_3,__uint64 param_4)

{
  bool bVar1;
  char *pcVar2;
  size_t sVar3;
  char *pcVar4;
  __uint64 _Var5;
  ulonglong local_res18;
  
  bVar1 = _Inside(this,param_3);
  if (bVar1) {
    pcVar2 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)this);
    this = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
           replace(this,param_1,param_2,
                   (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                   this,(longlong)param_3 - (longlong)pcVar2,param_4);
  }
  else {
    if (*(ulonglong *)(this + 0x10) < param_1) {
      FUN_1800063d0();
    }
    local_res18 = param_2;
    if (*(longlong *)(this + 0x10) - param_1 < param_2) {
      local_res18 = *(longlong *)(this + 0x10) - param_1;
    }
    if (-param_4 - 1 <= *(longlong *)(this + 0x10) - local_res18) {
      FUN_1800073a0();
    }
    sVar3 = (*(longlong *)(this + 0x10) - local_res18) - param_1;
    if (param_4 < local_res18) {
      pcVar2 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      FUN_1800018a0(pcVar4 + param_4 + param_1,pcVar2 + local_res18 + param_1,sVar3);
    }
    if ((param_4 != 0) || (local_res18 != 0)) {
      _Var5 = (*(longlong *)(this + 0x10) + param_4) - local_res18;
      bVar1 = _Grow(this,_Var5,false);
      if (bVar1) {
        if (local_res18 < param_4) {
          pcVar2 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar4 + param_4 + param_1,pcVar2 + local_res18 + param_1,sVar3);
        }
        pcVar2 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        FUN_180001800(pcVar2 + param_1,param_3,param_4);
        _Eos(this,_Var5);
      }
    }
  }
  return (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)this;
}

