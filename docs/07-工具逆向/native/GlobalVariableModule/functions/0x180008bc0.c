// rea decompile_all
// name: std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
// address: 0x180008bc0
// body: available
// range: 0x180008bc0-0x180008cff inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Single Match
    public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   & __ptr64 __cdecl std::basic_string<char,struct std::char_traits<char>,class std::allocator<char>
   >::replace(class std::_String_const_iterator<class std::_String_val<struct
   std::_Simple_types<char> > >,class std::_String_const_iterator<class std::_String_val<struct
   std::_Simple_types<char> > >,class std::_String_iterator<class std::_String_val<struct
   std::_Simple_types<char> > >,class std::_String_iterator<class std::_String_val<struct
   std::_Simple_types<char> > >) __ptr64
   
   Library: Visual Studio 2012 Release */

basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> * __thiscall
std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::replace
          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *this,undefined8 param_2,
          undefined8 param_3,longlong param_4)

{
  undefined8 uVar1;
  bool bVar2;
  undefined8 *puVar3;
  __uint64 _Var4;
  __uint64 _Var5;
  char *pcVar6;
  __uint64 _Var7;
  longlong local_res20;
  undefined8 local_18;
  undefined8 local_10 [2];
  
  local_res20 = param_4;
  bVar2 = FID_conflict_operator__(&local_res20,(longlong *)&stack0x00000028);
  if (bVar2) {
    puVar3 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)this,&local_18);
    uVar1 = *puVar3;
    _Var4 = _Pdif(param_3,param_2);
    _Var5 = _Pdif(param_2,uVar1);
    erase(this,_Var5,_Var4);
  }
  else {
    puVar3 = FID_conflict_begin((_String_val<std::_Simple_types<char>_> *)this,local_10);
    uVar1 = *puVar3;
    _Var4 = _String_iterator<std::_String_val<std::_Simple_types<char>_>_>::operator-
                      ((_String_iterator<std::_String_val<std::_Simple_types<char>_>_> *)
                       &stack0x00000028,
                       (_String_const_iterator<std::_String_val<std::_Simple_types<char>_>_> *)
                       &local_res20);
    pcVar6 = (char *)FUN_180009510(&local_res20);
    _Var5 = _Pdif(param_3,param_2);
    _Var7 = _Pdif(param_2,uVar1);
    replace(this,_Var7,_Var5,pcVar6,_Var4);
  }
  return (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)this;
}

