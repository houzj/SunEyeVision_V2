// rea decompile_all
// name: CMyAlgorithmManager::OutputExtra
// address: 0x1800204a0
// body: available
// range: 0x1800204a0-0x180020977 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::OutputExtra(void * __ptr64,void * __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::OutputExtra(CMyAlgorithmManager *this,void *param_1,void *param_2)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  void *_Dst;
  char *pcVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  char *_Str1;
  int local_res8 [2];
  int local_res20 [2];
  undefined8 uVar8;
  float local_48;
  int local_44;
  undefined8 local_40;
  
                    /* 0x204a0  31  ?OutputExtra@CMyAlgorithmManager@@QEAAHPEAX0@Z */
  local_40 = 0xfffffffffffffffe;
  iVar4 = 0;
  local_res20[0] = 0;
  local_48 = 0.0;
  local_res8[0] = 0;
  puVar7 = *(undefined8 **)(this + 0x25af8);
  puVar1 = *(undefined8 **)(this + 0x25b00);
  do {
    if (puVar7 == puVar1) {
      return iVar4;
    }
    _Str1 = (char *)(puVar7 + 4);
    pcVar5 = _Str1;
    if (0xf < (ulonglong)puVar7[7]) {
      pcVar5 = *(char **)_Str1;
    }
    iVar3 = _stricmp(pcVar5,"int");
    if (iVar3 == 0) {
      puVar6 = puVar7;
      if (0xf < (ulonglong)puVar7[3]) {
        puVar6 = (undefined8 *)*puVar7;
      }
      iVar4 = VM_M_GetInt(param_1,puVar6,0,local_res20,local_res8);
      if ((iVar4 == 0) && (0 < local_res8[0])) {
        puVar6 = puVar7;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar6 = (undefined8 *)*puVar7;
        }
        VM_M_SetInt(param_2,puVar6,0,local_res20[0]);
        iVar3 = 1;
        if (1 < local_res8[0]) {
          do {
            puVar6 = puVar7;
            if (0xf < (ulonglong)puVar7[3]) {
              puVar6 = (undefined8 *)*puVar7;
            }
            iVar4 = VM_M_GetInt(param_1,puVar6,iVar3,local_res20,local_res8);
            if (iVar4 == 0) {
              puVar6 = puVar7;
              if (0xf < (ulonglong)puVar7[3]) {
                puVar6 = (undefined8 *)*puVar7;
              }
              VM_M_SetInt(param_2,puVar6,iVar3,local_res20[0]);
            }
            iVar3 = iVar3 + 1;
          } while (iVar3 < local_res8[0]);
        }
      }
    }
    else {
      pcVar5 = _Str1;
      if (0xf < (ulonglong)puVar7[7]) {
        pcVar5 = *(char **)_Str1;
      }
      iVar3 = _stricmp(pcVar5,"float");
      if (iVar3 == 0) {
        puVar6 = puVar7;
        if (0xf < (ulonglong)puVar7[3]) {
          puVar6 = (undefined8 *)*puVar7;
        }
        iVar4 = VM_M_GetFloat(param_1,puVar6,0,&local_48,local_res8);
        if (iVar4 == 0) {
          iVar4 = 0;
        }
        else {
          puVar6 = puVar7;
          if (0xf < (ulonglong)puVar7[3]) {
            puVar6 = (undefined8 *)*puVar7;
          }
          iVar4 = VM_M_GetInt(param_1,puVar6,0,local_res20,local_res8);
          local_48 = (float)local_res20[0];
          if (iVar4 != 0) goto LAB_180020950;
        }
        if (0 < local_res8[0]) {
          puVar6 = puVar7;
          if (0xf < (ulonglong)puVar7[3]) {
            puVar6 = (undefined8 *)*puVar7;
          }
          VM_M_SetFloat(param_2,puVar6);
          iVar3 = 1;
          if (1 < local_res8[0]) {
            do {
              puVar6 = puVar7;
              if (0xf < (ulonglong)puVar7[3]) {
                puVar6 = (undefined8 *)*puVar7;
              }
              iVar4 = VM_M_GetFloat(param_1,puVar6,iVar3,&local_48,local_res8);
              if (iVar4 == 0) {
                iVar4 = 0;
LAB_18002072a:
                puVar6 = puVar7;
                if (0xf < (ulonglong)puVar7[3]) {
                  puVar6 = (undefined8 *)*puVar7;
                }
                VM_M_SetFloat(param_2,puVar6);
              }
              else {
                puVar6 = puVar7;
                if (0xf < (ulonglong)puVar7[3]) {
                  puVar6 = (undefined8 *)*puVar7;
                }
                iVar4 = VM_M_GetInt(param_1,puVar6,iVar3,local_res20,local_res8);
                local_48 = (float)local_res20[0];
                if (iVar4 == 0) goto LAB_18002072a;
              }
              iVar3 = iVar3 + 1;
            } while (iVar3 < local_res8[0]);
          }
        }
      }
      else {
        if (0xf < (ulonglong)puVar7[7]) {
          _Str1 = *(char **)_Str1;
        }
        iVar3 = _stricmp(_Str1,"string");
        if (iVar3 == 0) {
          local_44 = iVar3;
          _Dst = (void *)thunk_FUN_180029140(0x200);
          if (_Dst == (void *)0x0) {
            cVar2 = HSlog_ShouldLog(4);
            if (cVar2 != '\0') {
              if ((DAT_18003cf00 & 1) == 0) {
                DAT_18003cf00 = DAT_18003cf00 | 1;
                FUN_180001360();
                atexit(FUN_18002cbc0);
              }
              uVar8 = 0x1579;
LAB_1800207d1:
              puVar6 = &DAT_18003cee0;
              if (0xf < DAT_18003cef8) {
                puVar6 = DAT_18003cee0;
              }
              HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] Alloc memory fail",puVar6,
                             *(undefined4 *)(this + 0x24938),"CMyAlgorithmManager::OutputExtra",
                             uVar8);
            }
          }
          else {
            memset(_Dst,0,0x200);
            puVar6 = puVar7;
            if (0xf < (ulonglong)puVar7[3]) {
              puVar6 = (undefined8 *)*puVar7;
            }
            iVar4 = VM_M_GetString(param_1,puVar6,0,_Dst,0x1ff,&local_44,local_res8);
            if (iVar4 == -0x1fffffee) {
              operator_delete__(_Dst);
              _Dst = (void *)thunk_FUN_180029140((longlong)(local_44 + 1));
              if (_Dst == (void *)0x0) {
                cVar2 = HSlog_ShouldLog(4);
                if (cVar2 != '\0') {
                  if ((DAT_18003cf00 & 1) == 0) {
                    DAT_18003cf00 = DAT_18003cf00 | 1;
                    FUN_180001360();
                    atexit(FUN_18002cbc0);
                  }
                  uVar8 = 0x1585;
                  goto LAB_1800207d1;
                }
                goto LAB_180020950;
              }
              memset(_Dst,0,(longlong)(local_44 + 1));
              puVar6 = puVar7;
              if (0xf < (ulonglong)puVar7[3]) {
                puVar6 = (undefined8 *)*puVar7;
              }
              iVar4 = VM_M_GetString(param_1,puVar6,0,_Dst,local_44 + 1,local_res20,local_res8);
            }
            if ((iVar4 == 0) && (0 < local_res8[0])) {
              puVar6 = puVar7;
              if (0xf < (ulonglong)puVar7[3]) {
                puVar6 = (undefined8 *)*puVar7;
              }
              VM_M_SetString(param_2,puVar6,0,_Dst);
            }
            operator_delete__(_Dst);
          }
        }
      }
    }
LAB_180020950:
    puVar7 = puVar7 + 8;
  } while( true );
}

