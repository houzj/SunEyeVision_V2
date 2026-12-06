// rea decompile_all
// name: std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
// address: 0x180009590
// body: available
// range: 0x180009590-0x180009b3f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   & __ptr64 __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::replace(unsigned __int64,unsigned __int64,class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> > const & __ptr64,unsigned __int64,unsigned
   __int64) __ptr64
   
   Library: Visual Studio 2012 Release */

basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> * __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,__uint64 param_1,
          __uint64 param_2,
          basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *param_3,
          __uint64 param_4,__uint64 param_5)

{
  ulonglong uVar1;
  longlong lVar2;
  size_t sVar3;
  char *pcVar4;
  char *pcVar5;
  ulonglong local_res18;
  
  if (param_1 <= *(ulonglong *)(this + 0x10)) {
    uVar1 = FUN_180003ee0((longlong)param_3);
    if (param_4 <= uVar1) goto LAB_1800095e5;
  }
  FUN_1800063d0();
LAB_1800095e5:
  local_res18 = param_2;
  if (*(longlong *)(this + 0x10) - param_1 < param_2) {
    local_res18 = *(longlong *)(this + 0x10) - param_1;
  }
  lVar2 = FUN_180003ee0((longlong)param_3);
  if (lVar2 - param_4 < param_5) {
    param_5 = lVar2 - param_4;
  }
  if (-param_5 - 1 <= *(longlong *)(this + 0x10) - local_res18) {
    FUN_1800073a0();
  }
  sVar3 = (*(longlong *)(this + 0x10) - local_res18) - param_1;
  uVar1 = (*(longlong *)(this + 0x10) + param_5) - local_res18;
  if (*(ulonglong *)(this + 0x10) < uVar1) {
    _Grow(this,uVar1,false);
  }
  if (this == (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)param_3) {
    if (local_res18 < param_5) {
      if (param_1 < param_4) {
        if (param_4 < param_1 + local_res18) {
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar5 + param_1,pcVar4 + param_4,local_res18);
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar5 + param_5 + param_1,pcVar4 + local_res18 + param_1,sVar3);
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar5 + local_res18 + param_1,pcVar4 + param_5 + param_4,
                        param_5 - local_res18);
        }
        else {
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar5 + param_5 + param_1,pcVar4 + local_res18 + param_1,sVar3);
          pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                             ((_String_val<std::_Simple_types<char>_> *)this);
          FUN_1800018a0(pcVar5 + param_1,pcVar4 + ((param_4 + param_5) - local_res18),param_5);
        }
      }
      else {
        pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        FUN_1800018a0(pcVar5 + param_5 + param_1,pcVar4 + local_res18 + param_1,sVar3);
        pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                           ((_String_val<std::_Simple_types<char>_> *)this);
        FUN_1800018a0(pcVar5 + param_1,pcVar4 + param_4,param_5);
      }
    }
    else {
      pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      FUN_1800018a0(pcVar5 + param_1,pcVar4 + param_4,param_5);
      pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                         ((_String_val<std::_Simple_types<char>_> *)this);
      FUN_1800018a0(pcVar5 + param_5 + param_1,pcVar4 + local_res18 + param_1,sVar3);
    }
  }
  else {
    pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)this);
    pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)this);
    FUN_1800018a0(pcVar5 + param_5 + param_1,pcVar4 + local_res18 + param_1,sVar3);
    pcVar4 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)param_3);
    pcVar5 = _String_val<std::_Simple_types<char>_>::_Myptr
                       ((_String_val<std::_Simple_types<char>_> *)this);
    FUN_180001800(pcVar5 + param_1,pcVar4 + param_4,param_5);
  }
  _Eos(this,uVar1);
  return (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)this;
}

