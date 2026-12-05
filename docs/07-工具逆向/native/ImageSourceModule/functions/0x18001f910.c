// rea decompile_all
// name: CMyAlgorithmManager::AnalyzeExtraIO
// address: 0x18001f910
// body: available
// range: 0x18001f910-0x180020499 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: int __cdecl CMyAlgorithmManager::AnalyzeExtraIO(void) __ptr64 */

int __thiscall CMyAlgorithmManager::AnalyzeExtraIO(CMyAlgorithmManager *this)

{
  CMyAlgorithmManager *pCVar1;
  ulonglong *puVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  longlong lVar7;
  char *pcVar8;
  char *pcVar9;
  char *pcVar10;
  void *pvVar11;
  undefined1 *puVar12;
  ulonglong *puVar13;
  undefined8 *puVar14;
  undefined1 *puVar15;
  char *pcVar16;
  char *pcVar17;
  undefined1 auStack_3f8 [32];
  char *local_3d8;
  undefined4 local_3d0;
  undefined4 local_3c8;
  undefined8 local_3b8;
  undefined **local_3a8 [2];
  longlong local_398;
  uint local_390;
  void *local_388;
  longlong *local_370;
  longlong *local_368;
  longlong local_360;
  longlong local_358;
  uint local_330;
  void *local_328;
  undefined8 uStack_320;
  undefined1 *local_300;
  undefined1 local_2f8 [88];
  undefined **local_2a0;
  undefined1 *local_298;
  undefined1 local_290 [84];
  int local_23c;
  undefined8 local_238;
  undefined8 local_230;
  undefined8 local_228;
  undefined **local_220;
  undefined1 *local_218;
  undefined1 local_210 [84];
  int local_1bc;
  undefined8 local_1b8;
  undefined8 local_1b0;
  undefined8 local_1a8;
  undefined **local_1a0;
  undefined1 *local_198;
  undefined1 local_190 [84];
  int local_13c;
  undefined8 local_138;
  undefined8 local_130;
  undefined8 local_128;
  undefined **local_120;
  undefined1 *local_118;
  undefined1 local_110 [84];
  int local_bc;
  undefined8 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  ulonglong local_98 [2];
  ulonglong local_88;
  ulonglong local_80;
  ulonglong local_78 [2];
  undefined8 local_68;
  ulonglong local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x1f910  8  ?AnalyzeExtraIO@CMyAlgorithmManager@@QEAAHXZ */
  local_3b8 = 0xfffffffffffffffe;
  local_38 = DAT_18003c000 ^ (ulonglong)auStack_3f8;
  pcVar17 = (char *)0x0;
  pCVar1 = this + 0x25af8;
  puVar6 = *(undefined8 **)(this + 0x25b00);
  puVar14 = *(undefined8 **)pCVar1;
  if (puVar14 != puVar6) {
    puVar13 = puVar14 + 7;
    do {
      if (0xf < *puVar13) {
        operator_delete((void *)puVar13[-3]);
      }
      *puVar13 = 0xf;
      puVar13[-1] = 0;
      *(undefined1 *)(puVar13 + -3) = 0;
      if (0xf < puVar13[-4]) {
        operator_delete((void *)*puVar14);
      }
      puVar13[-4] = 0xf;
      puVar13[-5] = 0;
      *(undefined1 *)puVar14 = 0;
      puVar14 = puVar14 + 8;
      puVar13 = puVar13 + 8;
    } while (puVar14 != puVar6);
  }
  *(ulonglong *)(this + 0x25b00) = *(ulonglong *)pCVar1;
  pcVar16 = pcVar17;
  if ((*(longlong *)(this + 0x25ae8) != 0) && (pcVar16 = (char *)0x0, 0 < *(int *)(this + 0x25af0)))
  {
    FUN_180005070(local_3a8);
    iVar5 = FUN_180005540((longlong *)local_3a8,*(char **)(this + 0x25ae8),
                          (longlong)*(int *)(this + 0x25af0));
    plVar3 = local_370;
    if (iVar5 == 0) {
      for (; plVar3 != (longlong *)0x0; plVar3 = (longlong *)plVar3[10]) {
        lVar7 = (**(code **)*plVar3)(plVar3);
        if (lVar7 != 0) {
          puVar6 = *(undefined8 **)(lVar7 + 0x38);
          if (puVar6 != (undefined8 *)0x0) goto LAB_18001faa0;
          break;
        }
      }
LAB_180020459:
      pcVar16 = (char *)0xe0000207;
    }
    else {
      pcVar16 = (char *)0xe0000204;
      cVar4 = HSlog_ShouldLog(4);
      if (cVar4 != '\0') {
        puVar6 = FUN_180001320();
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        local_3c8 = 0xe0000204;
        local_3d0 = 0x14e0;
        local_3d8 = "CMyAlgorithmManager::AnalyzeExtraIO";
        HSlog_LogPrint(4,&DAT_1800311b8,puVar6,*(undefined4 *)(this + 0x24938));
      }
    }
    FUN_180005220(local_3a8);
  }
LAB_180020468:
  return (int)pcVar16;
LAB_18001faa0:
  lVar7 = (**(code **)*puVar6)(puVar6);
  if (lVar7 == 0) goto code_r0x00018001faad;
  puVar6 = *(undefined8 **)(lVar7 + 0x38);
  while ((pcVar16 = pcVar17, puVar6 != (undefined8 *)0x0 &&
         (pcVar16 = (char *)(**(code **)*puVar6)(puVar6), pcVar16 == (char *)0x0))) {
    puVar6 = (undefined8 *)puVar6[10];
  }
  while (pcVar16 != (char *)0x0) {
    for (lVar7 = *(longlong *)(pcVar16 + 0x70); lVar7 != 0; lVar7 = *(longlong *)(lVar7 + 0x40)) {
      pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 8));
      if ((pcVar8 == "Name") || (iVar5 = strncmp(pcVar8,"Name",0x7fffffff), iVar5 == 0)) {
        if ((lVar7 != 0) && (lVar7 = FUN_180003340((uint *)(lVar7 + 0x20)), lVar7 != 0)) {
          lVar7 = *(longlong *)(pcVar16 + 0x70);
          goto LAB_18001fb4e;
        }
        break;
      }
    }
LAB_18001fbb5:
    puVar6 = *(undefined8 **)(pcVar16 + 0x50);
    while ((pcVar16 = pcVar17, puVar6 != (undefined8 *)0x0 &&
           (pcVar16 = (char *)(**(code **)*puVar6)(puVar6), pcVar16 == (char *)0x0))) {
      puVar6 = (undefined8 *)puVar6[10];
    }
  }
  goto LAB_180020459;
code_r0x00018001faad:
  puVar6 = (undefined8 *)puVar6[10];
  if (puVar6 == (undefined8 *)0x0) goto LAB_180020459;
  goto LAB_18001faa0;
LAB_18001fb4e:
  pcVar8 = pcVar17;
  pcVar10 = pcVar17;
  if (lVar7 == 0) goto LAB_18001fba0;
  pcVar9 = (char *)FUN_180003340((uint *)(lVar7 + 8));
  if ((pcVar9 == "Name") || (iVar5 = strncmp(pcVar9,"Name",0x7fffffff), iVar5 == 0)) {
    if (lVar7 != 0) {
      pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
    }
    goto LAB_18001fba0;
  }
  lVar7 = *(longlong *)(lVar7 + 0x40);
  goto LAB_18001fb4e;
LAB_18001fba0:
  pcVar9 = pcVar8 + 1;
  if (pcVar10[(longlong)pcVar8] != pcVar8[0x1800310d0]) goto LAB_18001fbb5;
  pcVar8 = pcVar9;
  if (pcVar9 == (char *)0x7) {
    puVar6 = *(undefined8 **)(pcVar16 + 0x38);
    goto joined_r0x00018001fbf1;
  }
  goto LAB_18001fba0;
joined_r0x00018001fbf1:
  if (puVar6 == (undefined8 *)0x0) goto LAB_180020459;
  lVar7 = (**(code **)*puVar6)(puVar6);
  if (lVar7 == 0) goto code_r0x00018001fc04;
  puVar6 = *(undefined8 **)(lVar7 + 0x38);
  while ((pcVar16 = pcVar17, puVar6 != (undefined8 *)0x0 &&
         (pcVar16 = (char *)(**(code **)*puVar6)(puVar6), pcVar16 == (char *)0x0))) {
    puVar6 = (undefined8 *)puVar6[10];
  }
  if (pcVar16 == (char *)0x0) goto LAB_180020459;
LAB_18001fc50:
  for (lVar7 = *(longlong *)(pcVar16 + 0x70); pcVar8 = pcVar17, lVar7 != 0;
      lVar7 = *(longlong *)(lVar7 + 0x40)) {
    pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 8));
    if ((pcVar10 == "Others") || (iVar5 = strncmp(pcVar10,"Others",0x7fffffff), iVar5 == 0)) {
      if (lVar7 != 0) {
        pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
      }
      break;
    }
  }
  if (pcVar8 != (char *)0x0) {
    for (lVar7 = *(longlong *)(pcVar16 + 0x70); pcVar8 = pcVar17, lVar7 != 0;
        lVar7 = *(longlong *)(lVar7 + 0x40)) {
      pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 8));
      if ((pcVar10 == "Others") || (iVar5 = strncmp(pcVar10,"Others",0x7fffffff), iVar5 == 0)) {
        if (lVar7 != 0) {
          pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
        }
        break;
      }
    }
    local_80 = 0xf;
    local_88 = 0;
    local_98[0]._0_1_ = 0;
    pcVar10 = pcVar17;
    if (*pcVar8 != '\0') {
      pcVar10 = (char *)0xffffffffffffffff;
      do {
        pcVar10 = pcVar10 + 1;
      } while (pcVar8[(longlong)pcVar10] != '\0');
    }
    FUN_180001aa0(local_98,pcVar8,(ulonglong)pcVar10);
    if ((local_88 != 0) && (0xd < local_88)) {
      puVar15 = (undefined1 *)(local_88 - 0xd);
      puVar12 = (undefined1 *)local_98;
      if (0xf < local_80) {
        puVar12 = (undefined1 *)CONCAT71(local_98[0]._1_7_,(undefined1)local_98[0]);
      }
      while( true ) {
        if ((puVar15 == (undefined1 *)0x0) ||
           (pvVar11 = memchr(puVar12,0x49,(size_t)puVar15), pvVar11 == (void *)0x0))
        goto LAB_18001fdca;
        iVar5 = memcmp(pvVar11,"IsResultShow=t",0xe);
        if (iVar5 == 0) break;
        puVar15 = puVar12 + (longlong)(puVar15 + (-1 - (longlong)pvVar11));
        puVar12 = (undefined1 *)((longlong)pvVar11 + 1);
      }
      puVar12 = (undefined1 *)local_98;
      if (0xf < local_80) {
        puVar12 = (undefined1 *)CONCAT71(local_98[0]._1_7_,(undefined1)local_98[0]);
      }
      if ((longlong)pvVar11 - (longlong)puVar12 != -1) goto LAB_18001fe68;
LAB_18001fdca:
      if (0xd < local_88) {
        puVar15 = (undefined1 *)(local_88 - 0xd);
        puVar12 = (undefined1 *)local_98;
        if (0xf < local_80) {
          puVar12 = (undefined1 *)CONCAT71(local_98[0]._1_7_,(undefined1)local_98[0]);
        }
        while( true ) {
          if ((puVar15 == (undefined1 *)0x0) ||
             (pvVar11 = memchr(puVar12,0x49,(size_t)puVar15), pvVar11 == (void *)0x0))
          goto LAB_1800200ee;
          iVar5 = memcmp(pvVar11,"IsResultShow=T",0xe);
          if (iVar5 == 0) break;
          puVar15 = puVar12 + (longlong)(puVar15 + (-1 - (longlong)pvVar11));
          puVar12 = (undefined1 *)((longlong)pvVar11 + 1);
        }
        puVar12 = (undefined1 *)local_98;
        if (0xf < local_80) {
          puVar12 = (undefined1 *)CONCAT71(local_98[0]._1_7_,(undefined1)local_98[0]);
        }
        if ((longlong)pvVar11 - (longlong)puVar12 != -1) goto LAB_18001fe68;
      }
    }
    goto LAB_1800200ee;
  }
  goto LAB_18002010c;
code_r0x00018001fc04:
  puVar6 = (undefined8 *)puVar6[10];
  goto joined_r0x00018001fbf1;
LAB_18001fe68:
  for (lVar7 = *(longlong *)(pcVar16 + 0x70); lVar7 != 0; lVar7 = *(longlong *)(lVar7 + 0x40)) {
    pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 8));
    if ((pcVar8 == "Name") || (iVar5 = strncmp(pcVar8,"Name",0x7fffffff), iVar5 == 0)) {
      if ((lVar7 != 0) && (lVar7 = FUN_180003340((uint *)(lVar7 + 0x20)), lVar7 != 0)) {
        lVar7 = *(longlong *)(pcVar16 + 0x70);
        goto LAB_18001fec5;
      }
      break;
    }
  }
  goto LAB_1800200ee;
LAB_18001fec5:
  pcVar8 = pcVar17;
  if (lVar7 == 0) goto LAB_18001ff07;
  pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 8));
  if ((pcVar10 == "ValueType") || (iVar5 = strncmp(pcVar10,"ValueType",0x7fffffff), iVar5 == 0)) {
    if (lVar7 != 0) {
      pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
    }
    goto LAB_18001ff07;
  }
  lVar7 = *(longlong *)(lVar7 + 0x40);
  goto LAB_18001fec5;
LAB_18001ff07:
  if (pcVar8 == (char *)0x0) goto LAB_1800200ee;
  for (lVar7 = *(longlong *)(pcVar16 + 0x70); pcVar8 = pcVar17, lVar7 != 0;
      lVar7 = *(longlong *)(lVar7 + 0x40)) {
    pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 8));
    if ((pcVar10 == "ValueType") || (iVar5 = strncmp(pcVar10,"ValueType",0x7fffffff), iVar5 == 0)) {
      if (lVar7 != 0) {
        pcVar8 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
      }
      break;
    }
  }
  for (lVar7 = *(longlong *)(pcVar16 + 0x70); pcVar10 = pcVar17, lVar7 != 0;
      lVar7 = *(longlong *)(lVar7 + 0x40)) {
    pcVar9 = (char *)FUN_180003340((uint *)(lVar7 + 8));
    if ((pcVar9 == "Name") || (iVar5 = strncmp(pcVar9,"Name",0x7fffffff), iVar5 == 0)) {
      if (lVar7 != 0) {
        pcVar10 = (char *)FUN_180003340((uint *)(lVar7 + 0x20));
      }
      break;
    }
  }
  local_60 = 0xf;
  local_68 = 0;
  local_78[0]._0_1_ = 0;
  pcVar9 = pcVar17;
  if (*pcVar10 != '\0') {
    pcVar9 = (char *)0xffffffffffffffff;
    do {
      pcVar9 = pcVar9 + 1;
    } while (pcVar10[(longlong)pcVar9] != '\0');
  }
  FUN_180001aa0(local_78,pcVar10,(ulonglong)pcVar9);
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  pcVar10 = pcVar17;
  if (*pcVar8 != '\0') {
    pcVar10 = (char *)0xffffffffffffffff;
    do {
      pcVar10 = pcVar10 + 1;
    } while (pcVar8[(longlong)pcVar10] != '\0');
  }
  FUN_180001aa0((ulonglong *)&local_58,pcVar8,(ulonglong)pcVar10);
  puVar13 = *(ulonglong **)(this + 0x25b00);
  if ((local_78 < puVar13) && (puVar2 = *(ulonglong **)pCVar1, puVar2 <= local_78)) {
    if (puVar13 == *(ulonglong **)(this + 0x25b08)) {
      FUN_180025a70((longlong *)pCVar1);
    }
    puVar13 = (ulonglong *)
              (((longlong)local_78 - (longlong)puVar2 & 0xffffffffffffffc0U) + *(ulonglong *)pCVar1)
    ;
    puVar6 = *(undefined8 **)(this + 0x25b00);
    if (puVar6 != (undefined8 *)0x0) {
LAB_18002009b:
      FUN_180028520(puVar6,puVar13);
    }
  }
  else {
    if (puVar13 == *(ulonglong **)(this + 0x25b08)) {
      FUN_180025a70((longlong *)pCVar1);
    }
    puVar6 = *(undefined8 **)(this + 0x25b00);
    if (puVar6 != (undefined8 *)0x0) {
      puVar13 = local_78;
      goto LAB_18002009b;
    }
  }
  *(longlong *)(this + 0x25b00) = *(longlong *)(this + 0x25b00) + 0x40;
  if (0xf < local_40) {
    operator_delete((void *)CONCAT71(uStack_57,local_58));
  }
  local_40 = 0xf;
  local_48 = 0;
  local_58 = 0;
  if (0xf < local_60) {
    operator_delete((void *)CONCAT71(local_78[0]._1_7_,(undefined1)local_78[0]));
  }
LAB_1800200ee:
  if (0xf < local_80) {
    operator_delete((void *)CONCAT71(local_98[0]._1_7_,(undefined1)local_98[0]));
  }
LAB_18002010c:
  puVar6 = *(undefined8 **)(pcVar16 + 0x50);
  while ((pcVar16 = pcVar17, puVar6 != (undefined8 *)0x0 &&
         (pcVar16 = (char *)(**(code **)*puVar6)(puVar6), pcVar16 == (char *)0x0))) {
    puVar6 = (undefined8 *)puVar6[10];
  }
  if (pcVar16 == (char *)0x0) goto code_r0x00018002013a;
  goto LAB_18001fc50;
code_r0x00018002013a:
  pcVar16 = (char *)0x0;
  local_3a8[0] = tinyxml2::XMLDocument::vftable;
  FUN_1800052d0((longlong)local_3a8);
  local_120 = tinyxml2::MemPoolT<104>::vftable;
  while (local_bc != 0) {
    local_bc = local_bc + -1;
    operator_delete(*(void **)(local_118 + (longlong)local_bc * 8));
  }
  local_b8 = 0;
  local_b0 = 0;
  local_a8 = 0;
  if (local_118 != local_110) {
    operator_delete__(local_118);
  }
  local_120 = tinyxml2::MemPool::vftable;
  local_1a0 = tinyxml2::MemPoolT<112>::vftable;
  while (local_13c != 0) {
    local_13c = local_13c + -1;
    operator_delete(*(void **)(local_198 + (longlong)local_13c * 8));
  }
  local_138 = 0;
  local_130 = 0;
  local_128 = 0;
  if (local_198 != local_190) {
    operator_delete__(local_198);
  }
  local_1a0 = tinyxml2::MemPool::vftable;
  local_220 = tinyxml2::MemPoolT<80>::vftable;
  while (local_1bc != 0) {
    local_1bc = local_1bc + -1;
    operator_delete(*(void **)(local_218 + (longlong)local_1bc * 8));
  }
  local_1b8 = 0;
  local_1b0 = 0;
  local_1a8 = 0;
  if (local_218 != local_210) {
    operator_delete__(local_218);
  }
  local_220 = tinyxml2::MemPool::vftable;
  local_2a0 = tinyxml2::MemPoolT<120>::vftable;
  while (local_23c != 0) {
    local_23c = local_23c + -1;
    operator_delete(*(void **)(local_298 + (longlong)local_23c * 8));
  }
  local_238 = 0;
  local_230 = 0;
  local_228 = 0;
  if (local_298 != local_290) {
    operator_delete__(local_298);
  }
  local_2a0 = tinyxml2::MemPool::vftable;
  if (local_300 != local_2f8) {
    operator_delete__(local_300);
  }
  if ((local_330 & 0x200) != 0) {
    operator_delete__(local_328);
  }
  local_330 = 0;
  local_328 = (void *)0x0;
  uStack_320 = 0;
  local_3a8[0] = tinyxml2::XMLNode::vftable;
  plVar3 = local_370;
  while (plVar3 != (longlong *)0x0) {
    local_370 = (longlong *)plVar3[10];
    if (plVar3 == local_368) {
      local_368 = (longlong *)local_368[9];
    }
    if (plVar3[9] != 0) {
      *(longlong *)(plVar3[9] + 0x50) = plVar3[10];
    }
    if (plVar3[10] != 0) {
      *(longlong *)(plVar3[10] + 0x48) = plVar3[9];
    }
    plVar3[10] = 0;
    plVar3[9] = 0;
    plVar3[2] = 0;
    FUN_180003ef0(plVar3);
    plVar3 = local_370;
  }
  local_368 = (longlong *)0x0;
  local_370 = (longlong *)0x0;
  if (local_398 != 0) {
    if (local_3a8 == *(undefined ****)(local_398 + 0x38)) {
      *(undefined ***)(local_398 + 0x38) = (*(undefined ****)(local_398 + 0x38))[10];
    }
    if (local_3a8 == *(undefined ****)(local_398 + 0x40)) {
      *(undefined ***)(local_398 + 0x40) = (*(undefined ****)(local_398 + 0x40))[9];
    }
    if (local_360 != 0) {
      *(longlong *)(local_360 + 0x50) = local_358;
    }
    if (local_358 != 0) {
      *(longlong *)(local_358 + 0x48) = local_360;
    }
    local_358 = 0;
    local_360 = 0;
    local_398 = 0;
  }
  if ((local_390 & 0x200) != 0) {
    operator_delete__(local_388);
  }
  goto LAB_180020468;
}

