// rea decompile_all
// name: CMyAlgorithmManager::StringReplace
// address: 0x180021260
// body: available
// range: 0x180021260-0x1800212fe inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: void __cdecl CMyAlgorithmManager::StringReplace(class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> > & __ptr64,class std::basic_string<char,struct
   std::char_traits<char>,class std::allocator<char> > const & __ptr64,class
   std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> > const &
   __ptr64) __ptr64 */

void __thiscall
CMyAlgorithmManager::StringReplace
          (CMyAlgorithmManager *this,
          basic_string<char,std::char_traits<char>,std::allocator<char>_> *param_1,
          basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *param_2,
          basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  ulonglong uVar3;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar4;
  
                    /* 0x21260  45
                       ?StringReplace@CMyAlgorithmManager@@QEAAXAEAV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@AEBV23@1@Z
                        */
  uVar1 = *(ulonglong *)(param_2 + 0x10);
  lVar2 = *(longlong *)(param_3 + 0x10);
  uVar3 = 0;
  while( true ) {
    pbVar4 = param_2;
    if (0xf < *(ulonglong *)(param_2 + 0x18)) {
      pbVar4 = *(basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> **)
                param_2;
    }
    uVar3 = FUN_180025730((undefined8 *)param_1,(char *)pbVar4,uVar3,*(ulonglong *)(param_2 + 0x10))
    ;
    if (uVar3 == 0xffffffffffffffff) break;
    FUN_180025180((longlong *)param_1,uVar3,uVar1,(longlong *)param_3,0,0xffffffffffffffff);
    uVar3 = uVar3 + lVar2;
  }
  return;
}

