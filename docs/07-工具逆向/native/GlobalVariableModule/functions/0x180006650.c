// rea decompile_all
// name: FID_conflict:assign
// address: 0x180006650
// body: available
// range: 0x180006650-0x180006751 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Different Base Names
    public: class std::basic_string<unsigned short,struct std::char_traits<unsigned short>,class
   std::allocator<unsigned short> > & __ptr64 __cdecl std::basic_string<unsigned short,struct
   std::char_traits<unsigned short>,class std::allocator<unsigned short> >::assign(class
   std::basic_string<unsigned short,struct std::char_traits<unsigned short>,class
   std::allocator<unsigned short> > const & __ptr64,unsigned __int64,unsigned __int64) __ptr64
    public: class std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class
   std::allocator<wchar_t> > & __ptr64 __cdecl std::basic_string<wchar_t,struct
   std::char_traits<wchar_t>,class std::allocator<wchar_t> >::assign(class
   std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class std::allocator<wchar_t> > const
   & __ptr64,unsigned __int64,unsigned __int64) __ptr64
   
   Library: Visual Studio 2012 Release */

undefined8 *
FID_conflict_assign(undefined8 *param_1,undefined8 *param_2,ulonglong param_3,ulonglong param_4)

{
  bool bVar1;
  ulonglong uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 local_18;
  
  uVar2 = FUN_180003ee0((longlong)param_2);
  if (uVar2 < param_3) {
    FUN_1800063d0();
  }
  lVar3 = FUN_180003ee0((longlong)param_2);
  local_18 = lVar3 - param_3;
  if (param_4 < local_18) {
    local_18 = param_4;
  }
  if (param_1 == param_2) {
    FID_conflict_erase(param_1,param_3 + local_18);
    FID_conflict_erase(param_1,0,param_3);
  }
  else {
    bVar1 = FID_conflict__Grow(param_1,local_18,'\0');
    if (bVar1) {
      puVar4 = Myptr(param_2);
      puVar5 = Myptr(param_1);
      copy((undefined1 *)puVar5,(undefined1 *)((longlong)puVar4 + param_3 * 2),local_18);
      FID_conflict__Eos(param_1,local_18);
    }
  }
  return param_1;
}

