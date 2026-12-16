// rea decompile_all
// name: FUN_1800032a0
// address: 0x1800032a0
// body: available
// range: 0x1800032a0-0x18000376b inclusive
// range: 0x18000376d-0x180003770 inclusive
// range: 0x180003777-0x18000379e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800033bd to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180003421 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800035d2 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800036d0 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180003767 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800032a0(longlong param_1,undefined8 param_2,char *param_3,longlong *param_4)

{
  undefined8 uVar1;
  __uint64 _Var2;
  basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *pbVar3;
  longlong lVar4;
  char ****ppppcVar5;
  char *pcVar6;
  char *pcVar7;
  bool bVar8;
  undefined1 auStack_838 [32];
  char *local_818;
  char *local_810;
  DWORD local_808;
  uint local_800;
  uint local_7f8;
  uint local_7f0;
  uint local_7e8;
  char local_7d8 [8];
  char local_7d0 [8];
  char *local_7c8;
  _SYSTEMTIME local_7c0;
  undefined8 local_7a8;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_7a0 [40];
  undefined **local_778 [35];
  undefined4 local_660;
  undefined4 local_65c;
  undefined **local_658 [35];
  undefined4 local_540;
  undefined4 local_53c;
  undefined **local_538 [35];
  undefined4 local_420;
  undefined4 local_41c;
  undefined **local_418 [35];
  int local_300;
  undefined4 local_2fc;
  undefined **local_2f8 [35];
  undefined4 local_1e0;
  undefined4 local_1dc;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_1d8 [40];
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_1b0 [8];
  char ***local_1a8 [3];
  ulonglong local_190;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_188 [8];
  char ***local_180 [3];
  ulonglong local_168;
  char local_158;
  undefined1 local_157 [271];
  ulonglong local_48;
  
  local_7a8 = 0xfffffffffffffffe;
  local_48 = DAT_180008048 ^ (ulonglong)auStack_838;
  if ((param_3 == (char *)0x0) || (param_4 == (longlong *)0x0)) {
    uVar1 = 0x80100006;
  }
  else {
    lVar4 = 0xd;
    bVar8 = false;
    pcVar6 = "ImageFixture";
    pcVar7 = "";
    do {
      if (lVar4 == 0) break;
      lVar4 = lVar4 + -1;
      bVar8 = *pcVar6 == *pcVar7;
      pcVar6 = pcVar6 + 1;
      pcVar7 = pcVar7 + 1;
    } while (bVar8);
    if (bVar8) {
      uVar1 = 0x80100006;
    }
    else {
      lVar4 = 1;
      pcVar6 = param_3;
      pcVar7 = "";
      do {
        if (lVar4 == 0) break;
        lVar4 = lVar4 + -1;
        bVar8 = *pcVar6 == *pcVar7;
        pcVar6 = pcVar6 + 1;
        pcVar7 = pcVar7 + 1;
      } while (bVar8);
      if (bVar8) {
        uVar1 = 0x80100006;
      }
      else {
        local_7c8 = param_3;
        if (*(char *)(param_1 + 0x114) == '\x01') {
          FUN_1800029b0(param_1);
          if (*(char *)(param_1 + 8) == '\x01') {
            FUN_180002ad0(param_1);
            uVar1 = FUN_180002bf0(param_1);
            local_300 = (int)uVar1;
            if (local_300 != 0) {
              std::exception::exception((exception *)local_418);
              local_418[0] = VisionDesigner::IMVDException::vftable;
              local_2fc = 4;
              FUN_1800011b0((longlong)local_418);
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(local_418,(ThrowInfo *)&DAT_180006638);
            }
            uVar1 = FUN_180002dd0(param_1,(char *)(param_1 + 9));
            if ((int)uVar1 != 0) {
              std::exception::exception((exception *)local_778);
              local_778[0] = VisionDesigner::IMVDException::vftable;
              local_660 = 0x8010000d;
              local_65c = 4;
              FUN_1800011b0((longlong)local_778);
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(local_778,(ThrowInfo *)&DAT_180006638);
            }
          }
          *(undefined1 *)(param_1 + 0x114) = 0;
        }
        if (*(char *)(param_1 + 8) == '\x01') {
          lVar4 = FUN_180002ec0(param_1);
          if (*(int *)(param_1 + 0x110) < lVar4) {
            FUN_1800030e0(param_1);
          }
          local_158 = '\0';
          memset(local_157,0,0x103);
          GetLocalTime(&local_7c0);
          local_808 = GetCurrentThreadId();
          local_7e8 = (uint)local_7c0.wMilliseconds;
          local_7f0 = (uint)local_7c0.wSecond;
          local_7f8 = (uint)local_7c0.wMinute;
          local_800 = (uint)local_7c0.wHour;
          local_810 = local_7c8;
          local_818 = "ImageFixture";
          sprintf_s(&local_158,0x104,"%s\\%s\\%s_%lu_%02d-%02d-%02d-%04d.bmp",param_1 + 9);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_1d8,&local_158);
          local_7d0[0] = '.';
          _Var2 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::rfind
                            (local_1d8,local_7d0,*(__uint64 *)npos_exref,1);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::substr
                    (local_1d8,(__uint64)local_188,_Var2 + 1);
          bVar8 = local_168 == 0x10;
          ppppcVar5 = local_180;
          if (0xf < local_168) {
            ppppcVar5 = (char ****)local_180[0];
          }
          lVar4 = 4;
          pcVar6 = "bmp";
          do {
            if (lVar4 == 0) break;
            lVar4 = lVar4 + -1;
            bVar8 = *(char *)ppppcVar5 == *pcVar6;
            ppppcVar5 = (char ****)((longlong)ppppcVar5 + 1);
            pcVar6 = pcVar6 + 1;
          } while (bVar8);
          if (!bVar8) {
            std::exception::exception((exception *)local_538);
            local_538[0] = VisionDesigner::IMVDException::vftable;
            local_420 = 0x8010000d;
            local_41c = 4;
            FUN_1800011b0((longlong)local_538);
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_538,(ThrowInfo *)&DAT_180006638);
          }
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_1b0);
          local_7d8[0] = '\\';
          _Var2 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::rfind
                            (local_1d8,local_7d8,*(__uint64 *)npos_exref,1);
          if (*(longlong *)npos_exref == (longlong)(int)_Var2) {
            std::exception::exception((exception *)local_658);
            local_658[0] = VisionDesigner::IMVDException::vftable;
            local_540 = 0x8010000d;
            local_53c = 4;
            FUN_1800011b0((longlong)local_658);
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_658,(ThrowInfo *)&DAT_180006638);
          }
          pbVar3 = (basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_> *)
                   std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::substr
                             (local_1d8,(__uint64)local_7a0,0);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator=
                    (local_1b0,pbVar3);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          ~basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_7a0);
          ppppcVar5 = local_1a8;
          if (0xf < local_190) {
            ppppcVar5 = (char ****)local_1a8[0];
          }
          uVar1 = FUN_180002dd0(param_1,(char *)ppppcVar5);
          if ((int)uVar1 != 0) {
            std::exception::exception((exception *)local_2f8);
            local_2f8[0] = VisionDesigner::IMVDException::vftable;
            local_1e0 = 0x8010000d;
            local_1dc = 4;
            FUN_1800011b0((longlong)local_2f8);
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_2f8,(ThrowInfo *)&DAT_180006638);
          }
          (**(code **)(*param_4 + 0x50))(param_4,&local_158,0);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          ~basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_1b0);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          ~basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_188);
          std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
          ~basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_1d8);
        }
        uVar1 = 0;
      }
    }
  }
  return uVar1;
}

