// rea decompile_all
// name: FID_conflict:erase
// address: 0x180004350
// body: available
// range: 0x180004350-0x180004422 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Different Base Names
    public: class std::basic_string<unsigned short,struct std::char_traits<unsigned short>,class
   std::allocator<unsigned short> > & __ptr64 __cdecl std::basic_string<unsigned short,struct
   std::char_traits<unsigned short>,class std::allocator<unsigned short> >::erase(unsigned
   __int64,unsigned __int64) __ptr64
    public: class std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class
   std::allocator<wchar_t> > & __ptr64 __cdecl std::basic_string<wchar_t,struct
   std::char_traits<wchar_t>,class std::allocator<wchar_t> >::erase(unsigned __int64,unsigned
   __int64) __ptr64
   
   Library: Visual Studio 2012 Release */

undefined8 * FID_conflict_erase(undefined8 *param_1,ulonglong param_2,ulonglong param_3)

{
  void *pvVar1;
  longlong lVar2;
  undefined8 *puVar3;
  
  if ((ulonglong)param_1[2] < param_2) {
    FUN_1800063d0();
  }
  if (param_3 < param_1[2] - param_2) {
    if (param_3 != 0) {
      puVar3 = Myptr(param_1);
      pvVar1 = (void *)((longlong)puVar3 + param_2 * 2);
      lVar2 = param_1[2];
      move(pvVar1,(void *)((longlong)pvVar1 + param_3 * 2),(lVar2 - param_3) - param_2);
      FID_conflict__Eos(param_1,lVar2 - param_3);
    }
  }
  else {
    FID_conflict__Eos(param_1,param_2);
  }
  return param_1;
}

