// rea decompile_all
// name: FUN_18000ba90
// address: 0x18000ba90
// body: available
// range: 0x18000ba90-0x18000bd31 inclusive
// range: 0x18000bd33-0x18000bd6d inclusive
// range: 0x18000bd6f-0x18000bdf7 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000bc9b with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18000bca9 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18000bd2d to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000bd69 to 0x18000d4fe MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018000bb14) */

longlong * FUN_18000ba90(longlong param_1,longlong *param_2,wchar_t *param_3,wchar_t *param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  wchar_t wVar3;
  int iVar4;
  undefined8 ******ppppppuVar5;
  longlong *plVar6;
  char ******ppppppcVar7;
  undefined1 auStackY_128 [32];
  undefined **local_d8 [3];
  undefined **local_c0 [3];
  wchar_t *local_a8;
  char *local_a0;
  char *****local_98;
  undefined8 *****local_90 [2];
  size_t local_80;
  ulonglong local_78;
  char *****local_70;
  undefined1 local_68;
  ulonglong local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_50 = DAT_18001c000 ^ (ulonglong)auStackY_128;
  local_58 = 0xf;
  local_78 = 0xf;
  local_80 = 0;
  local_90[0] = (undefined8 *****)((ulonglong)local_90[0] & 0xffffffffffffff00);
  if (*(char *)(param_1 + 0x5c) == '\0') {
    *(undefined4 *)(param_1 + 0x58) = DAT_18001d90c;
  }
  local_70 = (char *****)0x0;
  local_60 = 8;
  local_68 = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  local_a8 = param_3;
  do {
    if (local_a8 == param_4) {
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      if (local_78 < 0x10) {
        if (local_80 + 1 != 0) {
          memmove(param_2,local_90,local_80 + 1);
        }
      }
      else {
        *param_2 = (longlong)local_90[0];
        local_90[0] = (undefined8 ******)0x0;
      }
      param_2[2] = local_80;
      param_2[3] = local_78;
LAB_18000bdbc:
      local_78 = 0xf;
      local_80 = 0;
      local_90[0] = (undefined8 *****)((ulonglong)local_90[0] & 0xffffffffffffff00);
      if (0xf < local_58) {
        operator_delete(local_70);
      }
      return param_2;
    }
    ppppppcVar7 = &local_70;
    if (0xf < local_58) {
      ppppppcVar7 = (char ******)local_70;
    }
    iVar4 = std::codecvt<wchar_t,char,int>::out
                      (*(codecvt<wchar_t,char,int> **)(param_1 + 8),(int *)(param_1 + 0x58),local_a8
                       ,param_4,&local_a8,(char *)ppppppcVar7,
                       (char *)((longlong)ppppppcVar7 + local_60),(char **)&local_98);
    if (iVar4 < 0) {
LAB_18000bd33:
      if (*(char *)(param_1 + 0x5d) == '\0') {
        local_a0 = "bad conversion";
        std::exception::exception((exception *)local_c0,&local_a0);
        local_c0[0] = std::range_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_c0,(ThrowInfo *)&DAT_180015990);
      }
LAB_18000bcbb:
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      FUN_1800065e0(param_2,(longlong *)(param_1 + 0x18),0,0xffffffffffffffff);
      if (0xf < local_78) {
        operator_delete(local_90[0]);
      }
      goto LAB_18000bdbc;
    }
    if (iVar4 < 2) {
      if (ppppppcVar7 < local_98) {
        FUN_180008390((ulonglong *)local_90,ppppppcVar7,(longlong)local_98 - (longlong)ppppppcVar7);
      }
      else {
        if (0xf < local_60) {
          if (*(char *)(param_1 + 0x5d) == '\0') {
            local_a0 = "bad conversion";
            std::exception::exception((exception *)local_d8,&local_a0);
            local_d8[0] = std::range_error::vftable;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_d8,(ThrowInfo *)&DAT_180015990);
          }
          goto LAB_18000bcbb;
        }
        FUN_18000be80((longlong *)&local_70,8,'\0');
      }
    }
    else {
      if (iVar4 != 3) goto LAB_18000bd33;
      for (; local_a8 != param_4; local_a8 = local_a8 + 1) {
        wVar3 = *local_a8;
        if (-local_80 - 1 < 2) {
          std::_Xlength_error("string too long");
          pcVar2 = (code *)swi(3);
          plVar6 = (longlong *)(*pcVar2)();
          return plVar6;
        }
        uVar1 = local_80 + 1;
        if (uVar1 == 0xffffffffffffffff) {
          std::_Xlength_error("string too long");
          pcVar2 = (code *)swi(3);
          plVar6 = (longlong *)(*pcVar2)();
          return plVar6;
        }
        if (local_78 < uVar1) {
          FUN_1800066c0(local_90,uVar1,local_80);
LAB_18000bbf2:
          if (uVar1 != 0) goto LAB_18000bbff;
        }
        else {
          if (uVar1 == 0) {
            ppppppuVar5 = local_90;
            if (0xf < local_78) {
              ppppppuVar5 = (undefined8 ******)local_90[0];
            }
            local_80 = uVar1;
            *(undefined1 *)ppppppuVar5 = 0;
            goto LAB_18000bbf2;
          }
LAB_18000bbff:
          ppppppuVar5 = local_90;
          if (0xf < local_78) {
            ppppppuVar5 = (undefined8 ******)local_90[0];
          }
          *(char *)(local_80 + (longlong)ppppppuVar5) = (char)wVar3;
          ppppppuVar5 = local_90;
          if (0xf < local_78) {
            ppppppuVar5 = (undefined8 ******)local_90[0];
          }
          local_80 = uVar1;
          *(undefined1 *)(uVar1 + (longlong)ppppppuVar5) = 0;
        }
      }
    }
    *(longlong *)(param_1 + 0x60) = (longlong)local_a8 - (longlong)param_3 >> 1;
  } while( true );
}

