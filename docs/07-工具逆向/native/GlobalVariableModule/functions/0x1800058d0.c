// rea decompile_all
// name: FID_conflict:_Assign_rv
// address: 0x1800058d0
// body: available
// range: 0x1800058d0-0x180005998 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Different Base Names
    public: void __cdecl std::basic_string<unsigned short,struct std::char_traits<unsigned
   short>,class std::allocator<unsigned short> >::_Assign_rv(class std::basic_string<unsigned
   short,struct std::char_traits<unsigned short>,class std::allocator<unsigned short> > && __ptr64)
   __ptr64
    public: void __cdecl std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class
   std::allocator<wchar_t> >::_Assign_rv(class std::basic_string<wchar_t,struct
   std::char_traits<wchar_t>,class std::allocator<wchar_t> > && __ptr64) __ptr64
   
   Library: Visual Studio 2012 Release */

void FID_conflict__Assign_rv
               (void *param_1,
               basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_2)

{
  undefined8 uVar1;
  undefined1 local_28 [8];
  void *local_20;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_18;
  void *local_10;
  
  if (*(ulonglong *)(param_2 + 0x18) < 0x10) {
    local_20 = param_1;
    FUN_1800018a0(param_1,param_2,*(longlong *)(param_2 + 0x10) + 1);
  }
  else {
    local_18 = param_2;
    local_10 = param_1;
    uVar1 = Getal(param_1,local_28);
    construct<>(uVar1,local_10,local_18);
    *(undefined8 *)param_2 = 0;
  }
  *(undefined8 *)((longlong)param_1 + 0x10) = *(undefined8 *)(param_2 + 0x10);
  *(undefined8 *)((longlong)param_1 + 0x18) = *(undefined8 *)(param_2 + 0x18);
  FID_conflict__Tidy(param_2,'\0',0);
  return;
}

