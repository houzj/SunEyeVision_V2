// rea decompile_all
// name: FUN_180036fe0
// address: 0x180036fe0
// body: available
// range: 0x180036fe0-0x180037097 inclusive
// range: 0x18003709d-0x1800370d4 inclusive
// range: 0x1800370da-0x180037116 inclusive
// range: 0x180037119-0x180037159 inclusive
// range: 0x18003715c-0x180037165 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_180036fe0(basic_streambuf<char,std::char_traits<char>_> *param_1,uint param_2)

{
  bool bVar1;
  undefined1 uVar2;
  basic_streambuf<char,std::char_traits<char>_> bVar3;
  uint uVar4;
  char *pcVar5;
  undefined8 uVar6;
  undefined7 extraout_var;
  undefined4 extraout_var_00;
  ulonglong uVar7;
  basic_streambuf<char,std::char_traits<char>_> *pbVar8;
  uint local_res10 [6];
  byte local_28 [4];
  int local_24;
  int local_20;
  int local_1c;
  char *local_18;
  
  local_res10[0] = param_2;
  pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
  if (pcVar5 != (char *)0x0) {
    local_18 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
    pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
    if (local_18 < pcVar5) {
      uVar6 = FUN_180001a20();
      local_24 = (int)uVar6;
      bVar1 = eq_int_type(&local_24,(int *)local_res10);
      if (!bVar1) {
        pcVar5 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
        uVar2 = FUN_180001980(pcVar5 + -1);
        local_20 = (int)CONCAT71(extraout_var,uVar2);
        bVar1 = eq_int_type(&local_20,(int *)local_res10);
        if (!bVar1) goto LAB_18003709d;
      }
      std::basic_streambuf<char,std::char_traits<char>_>::_Gndec(param_1);
      uVar4 = not_eof(local_res10);
      return CONCAT44(extraout_var_00,uVar4);
    }
  }
LAB_18003709d:
  if (*(longlong *)(param_1 + 0x90) != 0) {
    uVar6 = FUN_180001a20();
    local_1c = (int)uVar6;
    bVar1 = eq_int_type(&local_1c,(int *)local_res10);
    if (!bVar1) {
      if (*(longlong *)(param_1 + 0x78) == 0) {
        local_28[0] = FUN_180001980((undefined1 *)local_res10);
        bVar1 = FUN_18001bef0(local_28,*(FILE **)(param_1 + 0x90));
        if (bVar1) {
          return (ulonglong)local_res10[0];
        }
      }
      pbVar8 = (basic_streambuf<char,std::char_traits<char>_> *)
               std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
      if (pbVar8 != param_1 + 0x80) {
        bVar3 = (basic_streambuf<char,std::char_traits<char>_>)
                FUN_180001980((undefined1 *)local_res10);
        param_1[0x80] = bVar3;
        FUN_18003ae50(param_1);
        return (ulonglong)local_res10[0];
      }
      uVar7 = FUN_180001a20();
      return uVar7;
    }
  }
  uVar7 = FUN_180001a20();
  return uVar7;
}

