// rea decompile_all
// name: _Move<>
// address: 0x1800416e0
// body: available
// range: 0x1800416e0-0x180041744 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Same Base Name
    class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > * __ptr64 __cdecl
   std::_Move<class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > *
   __ptr64,class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > *
   __ptr64>(class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > *
   __ptr64,class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > *
   __ptr64,class std::shared_ptr<struct Concurrency::details::_Task_impl<unsigned char> > *
   __ptr64,struct std::_Nonscalar_ptr_iterator_tag)
    class std::shared_ptr<struct Concurrency::details::_Task_impl<struct std::pair<unsigned
   char,class Concurrency::details::_CancellationTokenState * __ptr64> > > * __ptr64 __cdecl
   std::_Move<class std::shared_ptr<struct Concurrency::details::_Task_impl<struct
   std::pair<unsigned char,class Concurrency::details::_CancellationTokenState * __ptr64> > > *
   __ptr64,class std::shared_ptr<struct Concurrency::details::_Task_impl<struct std::pair<unsigned
   char,class Concurrency::details::_CancellationTokenState * __ptr64> > > * __ptr64>(class
   std::shared_ptr<struct Concurrency::details::_Task_impl<struct std::pair<unsigned char,class
   Concurrency::details::_CancellationTokenState * __ptr64> > > * __ptr64,class
   std::shared_ptr<struct Concurrency::details::_Task_impl<struct std::pair<unsigned char,class
   Concurrency::details::_CancellationTokenState * __ptr64> > > * __ptr64,class
   std::shared_ptr<struct Concurrency::details::_Task_impl<struct std::pair<unsigned char,class
   Concurrency::details::_CancellationTokenState * __ptr64> > > * __ptr64,struct
   std::_Nonscalar_ptr_iterator_tag)
   
   Libraries: Visual Studio 2012 Debug, Visual Studio 2012 Release */

basic_string<char,std::char_traits<char>,std::allocator<char>_> *
_Move<>(longlong param_1,longlong param_2,
       basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_3)

{
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *pbVar1;
  longlong local_res8;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> *local_res18;
  
  local_res18 = param_3;
  for (local_res8 = param_1; local_res8 != param_2; local_res8 = local_res8 + 0x20) {
    pbVar1 = (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
             FUN_180002550(local_res8);
    FUN_180003b30(local_res18,pbVar1);
    local_res18 = local_res18 + 0x20;
  }
  return local_res18;
}

