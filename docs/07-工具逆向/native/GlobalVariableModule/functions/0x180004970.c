// rea decompile_all
// name: FUN_180004970
// address: 0x180004970
// body: available
// range: 0x180004970-0x18000499b inclusive
// range: 0x18000499e-0x180004ac8 inclusive
// range: 0x180004ace-0x180004e5e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


ulonglong FUN_180004970(basic_streambuf<char,std::char_traits<char>_> *param_1,uint param_2)

{
  bool bVar1;
  char cVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined8 uVar5;
  undefined4 extraout_var;
  char *pcVar6;
  char *pcVar7;
  char *pcVar8;
  __uint64 _Var9;
  uint local_res10 [6];
  ulonglong local_70;
  int local_58 [2];
  ulonglong local_50;
  ulonglong local_48;
  char *local_40;
  char *local_38;
  char *local_30;
  char *local_28;
  char *local_20;
  char *local_18;
  
  local_res10[0] = param_2;
  if ((*(uint *)(param_1 + 0x70) & 2) == 0) {
    uVar5 = FUN_180001a20();
    local_58[0] = (int)uVar5;
    bVar1 = eq_int_type(local_58,(int *)local_res10);
    if (bVar1) {
      uVar3 = not_eof(local_res10);
      uVar4 = CONCAT44(extraout_var,uVar3);
    }
    else {
      if ((((*(uint *)(param_1 + 0x70) & 8) != 0) &&
          (pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1),
          pcVar6 != (char *)0x0)) &&
         (pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1),
         pcVar6 < *(char **)(param_1 + 0x68))) {
        local_30 = std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
        pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::pbase(param_1);
        std::basic_streambuf<char,std::char_traits<char>_>::setp
                  (param_1,pcVar6,*(char **)(param_1 + 0x68),local_30);
      }
      pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
      if (pcVar6 != (char *)0x0) {
        local_40 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
        pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
        if (local_40 < pcVar6) {
          cVar2 = FUN_180001980((undefined1 *)local_res10);
          pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
          *pcVar6 = cVar2;
          return (ulonglong)local_res10[0];
        }
      }
      pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
      if (pcVar6 == (char *)0x0) {
        local_50 = 0;
      }
      else {
        local_20 = std::basic_streambuf<char,std::char_traits<char>_>::epptr(param_1);
        pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
        local_50 = (longlong)local_20 - (longlong)pcVar6;
      }
      uVar4 = local_50;
      if (local_50 / 2 < 0x20) {
        local_48 = 0x20;
      }
      else {
        local_48 = local_50 / 2;
      }
      for (local_70 = local_48; (local_70 != 0 && (0x7fffffff - local_70 < local_50));
          local_70 = local_70 / 2) {
      }
      if (local_70 == 0) {
        uVar4 = FUN_180001a20();
      }
      else {
        _Var9 = local_50 + local_70;
        pcVar6 = (char *)FUN_180006420(param_1 + 0x74,_Var9);
        pcVar7 = std::basic_streambuf<char,std::char_traits<char>_>::eback(param_1);
        if (uVar4 == 0) {
          *(char **)(param_1 + 0x68) = pcVar6;
          std::basic_streambuf<char,std::char_traits<char>_>::setp(param_1,pcVar6,pcVar6 + _Var9);
          if ((*(uint *)(param_1 + 0x70) & 4) == 0) {
            std::basic_streambuf<char,std::char_traits<char>_>::setg
                      (param_1,pcVar6,pcVar6,pcVar6 + 1);
          }
          else {
            std::basic_streambuf<char,std::char_traits<char>_>::setg
                      (param_1,pcVar6,(char *)0x0,pcVar6);
          }
        }
        else {
          FUN_180001800(pcVar6,pcVar7,uVar4);
          *(char **)(param_1 + 0x68) = pcVar6 + (*(longlong *)(param_1 + 0x68) - (longlong)pcVar7);
          local_38 = pcVar6 + _Var9;
          pcVar8 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
          local_28 = pcVar6 + ((longlong)pcVar8 - (longlong)pcVar7);
          pcVar8 = std::basic_streambuf<char,std::char_traits<char>_>::pbase(param_1);
          std::basic_streambuf<char,std::char_traits<char>_>::setp
                    (param_1,pcVar6 + ((longlong)pcVar8 - (longlong)pcVar7),local_28,local_38);
          if ((*(uint *)(param_1 + 0x70) & 4) == 0) {
            local_18 = std::basic_streambuf<char,std::char_traits<char>_>::pptr(param_1);
            local_18 = local_18 + 1;
            pcVar8 = std::basic_streambuf<char,std::char_traits<char>_>::gptr(param_1);
            std::basic_streambuf<char,std::char_traits<char>_>::setg
                      (param_1,pcVar6,pcVar6 + ((longlong)pcVar8 - (longlong)pcVar7),local_18);
          }
          else {
            std::basic_streambuf<char,std::char_traits<char>_>::setg
                      (param_1,pcVar6,(char *)0x0,pcVar6);
          }
        }
        if ((*(uint *)(param_1 + 0x70) & 1) != 0) {
          FUN_1800063f0(param_1 + 0x74,pcVar7);
        }
        *(uint *)(param_1 + 0x70) = *(uint *)(param_1 + 0x70) | 1;
        cVar2 = FUN_180001980((undefined1 *)local_res10);
        pcVar6 = std::basic_streambuf<char,std::char_traits<char>_>::_Pninc(param_1);
        *pcVar6 = cVar2;
        uVar4 = (ulonglong)local_res10[0];
      }
    }
  }
  else {
    uVar4 = FUN_180001a20();
  }
  return uVar4;
}

