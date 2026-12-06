// rea decompile_all
// name: CMyAlgorithmManager::UpdateImageCircleList
// address: 0x180023690
// body: available
// range: 0x180023690-0x180023972 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180023863 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* private: int __cdecl CMyAlgorithmManager::UpdateImageCircleList(class std::vector<class
   std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >,class
   std::allocator<class std::basic_string<char,struct std::char_traits<char>,class
   std::allocator<char> > > > & __ptr64,class ImitateCircleList & __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::UpdateImageCircleList
          (CMyAlgorithmManager *this,
          vector<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::allocator<std::basic_string<char,std::char_traits<char>,std::allocator<char>_>_>_>
          *param_1,ImitateCircleList *param_2)

{
  char cVar1;
  char cVar2;
  code *pcVar3;
  int iVar4;
  int iVar5;
  char ****ppppcVar6;
  char *pcVar7;
  LPCSTR pCVar8;
  ulonglong uVar9;
  char *pcVar10;
  uint uVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  longlong lVar14;
  undefined1 auStack_88 [32];
  undefined8 local_68;
  char ***local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x23690  48
                       ?UpdateImageCircleList@CMyAlgorithmManager@@AEAAHAEAV?$vector@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@V?$allocator@V?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@@2@@std@@AEAVImitateCircleList@@@Z
                        */
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_18003c000 ^ (ulonglong)auStack_88;
  uVar13 = 0;
  iVar4 = (int)(*(longlong *)(param_2 + 0x18) - *(longlong *)(param_2 + 0x10) >> 0x3f);
  iVar5 = (int)((*(longlong *)(param_2 + 0x18) - *(longlong *)(param_2 + 0x10)) / 0x310) + iVar4;
  uVar9 = uVar13;
  if (iVar5 != iVar4 && -1 < iVar5 - iVar4) {
    do {
      iVar5 = (int)uVar9;
      if (((*(longlong *)(param_2 + 0x10) != *(longlong *)(param_2 + 0x18)) &&
          (iVar5 < (int)((*(longlong *)(param_2 + 0x18) - *(longlong *)(param_2 + 0x10)) / 0x310)))
         && (-1 < iVar5)) {
        if ((ulonglong)((*(longlong *)(param_2 + 0x18) - *(longlong *)(param_2 + 0x10)) / 0x310) <=
            (ulonglong)(longlong)iVar5) {
          std::_Xout_of_range("invalid vector<T> subscript");
          pcVar3 = (code *)swi(3);
          iVar5 = (*pcVar3)();
          return iVar5;
        }
        pcVar10 = (char *)((longlong)iVar5 * 0x310 + *(longlong *)(param_2 + 0x10));
        if (pcVar10 != (char *)0x0) {
          lVar14 = *(longlong *)param_1;
          uVar9 = uVar13;
          uVar12 = uVar13;
          if (*(longlong *)(param_1 + 8) - lVar14 >> 5 != 0) {
            do {
              pCVar8 = (LPCSTR)(lVar14 + uVar9);
              if (0xf < *(ulonglong *)(pCVar8 + 0x18)) {
                pCVar8 = *(LPCSTR *)pCVar8;
              }
              FUN_18000aba0((ulonglong *)local_60,pCVar8);
              ppppcVar6 = local_60;
              if (0xf < local_48) {
                ppppcVar6 = (char ****)local_60[0];
              }
              lVar14 = (longlong)pcVar10 - (longlong)ppppcVar6;
              do {
                cVar1 = *(char *)ppppcVar6;
                cVar2 = *(char *)((longlong)ppppcVar6 + lVar14);
                if (cVar1 != cVar2) break;
                ppppcVar6 = (char ****)((longlong)ppppcVar6 + 1);
              } while (cVar2 != '\0');
              if (cVar1 == cVar2) {
                if (0xf < local_48) {
                  operator_delete(local_60[0]);
                }
                goto LAB_18002382d;
              }
              if (0xf < local_48) {
                operator_delete(local_60[0]);
              }
              uVar11 = (int)uVar12 + 1;
              lVar14 = *(longlong *)param_1;
              uVar9 = uVar9 + 0x20;
              uVar12 = (ulonglong)uVar11;
            } while ((ulonglong)(longlong)(int)uVar11 <
                     (ulonglong)(*(longlong *)(param_1 + 8) - lVar14 >> 5));
          }
          FUN_18000b680((longlong)param_2,pcVar10);
        }
      }
LAB_18002382d:
      uVar9 = (ulonglong)(iVar5 + 1U);
    } while ((int)(iVar5 + 1U) <
             (int)((*(longlong *)(param_2 + 0x18) - *(longlong *)(param_2 + 0x10)) / 0x310));
  }
  lVar14 = *(longlong *)param_1;
  uVar9 = uVar13;
  if (*(longlong *)(param_1 + 8) - lVar14 >> 5 != 0) {
    do {
      pCVar8 = (LPCSTR)(lVar14 + uVar13);
      if (0xf < *(ulonglong *)(pCVar8 + 0x18)) {
        pCVar8 = *(LPCSTR *)pCVar8;
      }
      FUN_18000aba0((ulonglong *)local_60,pCVar8);
      ppppcVar6 = local_60;
      if (0xf < local_48) {
        ppppcVar6 = (char ****)local_60[0];
      }
      pcVar10 = *(char **)(param_2 + 0x10);
      if (pcVar10 != *(char **)(param_2 + 0x18)) {
        do {
          pcVar7 = pcVar10;
          do {
            cVar1 = *pcVar7;
            cVar2 = pcVar7[(longlong)ppppcVar6 - (longlong)pcVar10];
            if (cVar1 != cVar2) break;
            pcVar7 = pcVar7 + 1;
          } while (cVar2 != '\0');
          if (cVar1 == cVar2) {
            if (pcVar10 != (char *)0x0) goto LAB_18002391c;
            break;
          }
          pcVar10 = pcVar10 + 0x310;
        } while (pcVar10 != *(char **)(param_2 + 0x18));
      }
      ppppcVar6 = local_60;
      if (0xf < local_48) {
        ppppcVar6 = (char ****)local_60[0];
      }
      FUN_18000b820((longlong)param_2,(char *)ppppcVar6);
LAB_18002391c:
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
      uVar11 = (int)uVar9 + 1;
      uVar13 = uVar13 + 0x20;
      lVar14 = *(longlong *)param_1;
      uVar9 = (ulonglong)uVar11;
    } while ((ulonglong)(longlong)(int)uVar11 <
             (ulonglong)(*(longlong *)(param_1 + 8) - lVar14 >> 5));
  }
  return 0;
}

