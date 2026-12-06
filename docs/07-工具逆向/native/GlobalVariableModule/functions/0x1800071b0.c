// rea decompile_all
// name: FID_conflict:_Copy
// address: 0x1800071b0
// body: available
// range: 0x1800071b0-0x180007392 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* Library Function - Multiple Matches With Different Base Names
    public: void __cdecl std::basic_string<unsigned short,struct std::char_traits<unsigned
   short>,class std::allocator<unsigned short> >::_Copy(unsigned __int64,unsigned __int64) __ptr64
    public: void __cdecl std::basic_string<wchar_t,struct std::char_traits<wchar_t>,class
   std::allocator<wchar_t> >::_Copy(unsigned __int64,unsigned __int64) __ptr64
   
   Library: Visual Studio 2012 Release */

void FID_conflict__Copy(_String_val<std::_Simple_types<char>_> *param_1,ulonglong param_2,
                       __uint64 param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong lVar3;
  char *pcVar4;
  undefined8 uVar5;
  ulonglong local_68;
  undefined1 local_60 [2];
  undefined1 local_5e [6];
  undefined1 *local_58;
  ulonglong local_50;
  ulonglong local_40;
  undefined1 *local_30;
  _String_val<std::_Simple_types<char>_> *local_28;
  undefined8 local_20;
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  uVar1 = param_2 | 0xf;
  uVar2 = FID_conflict_max_size(param_1);
  local_68 = param_2;
  if ((uVar1 <= uVar2) &&
     (local_40 = uVar1 / 3, local_68 = uVar1, local_40 < *(ulonglong *)(param_1 + 0x18) / 2)) {
    local_50 = *(ulonglong *)(param_1 + 0x18) / 2;
    lVar3 = FID_conflict_max_size(param_1);
    if (lVar3 - local_50 < *(ulonglong *)(param_1 + 0x18)) {
      local_68 = FID_conflict_max_size(param_1);
    }
    else {
      local_68 = *(ulonglong *)(param_1 + 0x18) / 2 + *(longlong *)(param_1 + 0x18);
    }
  }
  local_20 = Getal(param_1,local_5e);
  local_58 = (undefined1 *)FUN_180007cc0(local_20,local_68 + 1);
  local_30 = local_58;
  if (param_3 != 0) {
    pcVar4 = std::_String_val<std::_Simple_types<char>_>::_Myptr(param_1);
    FUN_180001800(local_58,pcVar4,param_3);
  }
  FID_conflict__Tidy((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)param_1,
                     '\x01',0);
  local_28 = param_1;
  uVar5 = Getal(param_1,local_60);
  construct<>(uVar5,local_28,&local_58);
  *(ulonglong *)(param_1 + 0x18) = local_68;
  std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::_Eos
            ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)param_1,param_3);
  return;
}

