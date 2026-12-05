// rea decompile_all
// name: CMyAlgorithmManager::GetFileName
// address: 0x180021300
// body: available
// range: 0x180021300-0x1800215e7 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180021552) */
/* WARNING: Type propagation algorithm not settling */
/* public: class std::basic_string<char,struct std::char_traits<char>,class std::allocator<char> >
   __cdecl CMyAlgorithmManager::GetFileName(char const * __ptr64) __ptr64 */

char * __thiscall CMyAlgorithmManager::GetFileName(CMyAlgorithmManager *this,char *param_1)

{
  ulonglong _Size;
  int iVar1;
  void *_Buf1;
  char *pcVar2;
  ulonglong uVar3;
  char *pcVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined1 *_MaxCount;
  char *in_R8;
  ulonglong uVar7;
  undefined1 auStackY_e8 [32];
  ulonglong local_a0 [2];
  ulonglong local_90;
  ulonglong local_88;
  ulonglong local_80 [2];
  ulonglong local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  longlong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x21300  21
                       ?GetFileName@CMyAlgorithmManager@@QEAA?AV?$basic_string@DU?$char_traits@D@std@@V?$allocator@D@2@@std@@PEBD@Z
                        */
  local_40 = DAT_18003c000 ^ (ulonglong)auStackY_e8;
  uVar3 = 0;
  local_88 = 0xf;
  local_90 = 0;
  local_a0[0]._0_1_ = 0;
  uVar7 = uVar3;
  if (*in_R8 != '\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (in_R8[uVar7] != '\0');
  }
  FUN_180001aa0(local_a0,in_R8,uVar7);
  if (local_90 != 0) {
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    FUN_180001aa0((ulonglong *)&local_60,&DAT_180031418,1);
    local_68 = 0xf;
    local_70 = 0;
    local_80[0]._0_1_ = '\0';
    FUN_180001aa0(local_80,&DAT_18003141c,1);
    lVar5 = local_50;
    uVar7 = local_70;
    do {
      _Size = local_70;
      pcVar4 = (char *)local_80;
      if (0xf < local_68) {
        pcVar4 = (char *)CONCAT71(local_80[0]._1_7_,(char)local_80[0]);
      }
      if ((local_70 != 0) || (local_90 < uVar3)) {
        if ((local_90 <= uVar3) || (local_90 - uVar3 < local_70)) goto LAB_1800214ff;
        _MaxCount = (undefined1 *)((local_90 - uVar3) + (1 - local_70));
        puVar6 = (undefined1 *)local_a0;
        if (0xf < local_88) {
          puVar6 = (undefined1 *)CONCAT71(local_a0[0]._1_7_,(undefined1)local_a0[0]);
        }
        puVar6 = puVar6 + uVar3;
        while( true ) {
          if ((_MaxCount == (undefined1 *)0x0) ||
             (_Buf1 = memchr(puVar6,(int)*pcVar4,(size_t)_MaxCount), _Buf1 == (void *)0x0))
          goto LAB_1800214ff;
          if ((_Size == 0) || (iVar1 = memcmp(_Buf1,pcVar4,_Size), iVar1 == 0)) break;
          _MaxCount = puVar6 + (longlong)(_MaxCount + (-1 - (longlong)_Buf1));
          puVar6 = (undefined1 *)((longlong)_Buf1 + 1);
        }
        puVar6 = (undefined1 *)local_a0;
        if (0xf < local_88) {
          puVar6 = (undefined1 *)CONCAT71(local_a0[0]._1_7_,(undefined1)local_a0[0]);
        }
        uVar3 = (longlong)_Buf1 - (longlong)puVar6;
      }
      if (uVar3 == 0xffffffffffffffff) goto LAB_1800214ff;
      FUN_180025180((longlong *)local_a0,uVar3,uVar7,(longlong *)&local_60,0,0xffffffffffffffff);
      uVar3 = uVar3 + lVar5;
    } while( true );
  }
  param_1[0x18] = '\x0f';
  param_1[0x19] = '\0';
  param_1[0x1a] = '\0';
  param_1[0x1b] = '\0';
  param_1[0x1c] = '\0';
  param_1[0x1d] = '\0';
  param_1[0x1e] = '\0';
  param_1[0x1f] = '\0';
  param_1[0x10] = '\0';
  param_1[0x11] = '\0';
  param_1[0x12] = '\0';
  param_1[0x13] = '\0';
  param_1[0x14] = '\0';
  param_1[0x15] = '\0';
  param_1[0x16] = '\0';
  param_1[0x17] = '\0';
  *param_1 = '\0';
  FUN_180001aa0((ulonglong *)param_1,&DAT_18002d7f2,0);
  goto LAB_1800215ad;
LAB_1800214ff:
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(local_80[0]._1_7_,(char)local_80[0]));
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80[0]._0_1_ = '\0';
  if (0xf < local_48) {
    operator_delete((void *)CONCAT71(uStack_5f,local_60));
  }
  uVar7 = local_90;
  if (local_90 == 0) {
LAB_180021592:
    lVar5 = -1;
  }
  else {
    puVar6 = (undefined1 *)local_a0;
    if (0xf < local_88) {
      puVar6 = (undefined1 *)CONCAT71(local_a0[0]._1_7_,(undefined1)local_a0[0]);
    }
    for (pcVar4 = puVar6 + (local_90 - 1); *pcVar4 != '\\'; pcVar4 = pcVar4 + -1) {
      pcVar2 = (char *)FUN_180001bd0(local_a0);
      if (pcVar4 == pcVar2) goto LAB_180021592;
    }
    puVar6 = (undefined1 *)local_a0;
    if (0xf < local_88) {
      puVar6 = (undefined1 *)CONCAT71(local_a0[0]._1_7_,(undefined1)local_a0[0]);
    }
    lVar5 = (longlong)pcVar4 - (longlong)puVar6;
  }
  FUN_180023c50((longlong *)local_a0,(longlong *)param_1,lVar5 + 1U,uVar7 - (lVar5 + 1U));
LAB_1800215ad:
  if (0xf < local_88) {
    operator_delete((void *)CONCAT71(local_a0[0]._1_7_,(undefined1)local_a0[0]));
  }
  return param_1;
}

