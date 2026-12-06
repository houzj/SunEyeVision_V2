// rea decompile_all
// name: CMyAlgorithmManager::DynamicIOInit
// address: 0x18001e4c0
// body: available
// range: 0x18001e4c0-0x18001eec7 inclusive
// range: 0x18001eed0-0x18001f8a4 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001e64a with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18001e6e6 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18001e85b with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18001e8fd with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */
/* public: virtual int __cdecl CMyAlgorithmManager::DynamicIOInit(void) __ptr64 */

int __thiscall CMyAlgorithmManager::DynamicIOInit(CMyAlgorithmManager *this)

{
  ulonglong *puVar1;
  char cVar2;
  undefined8 *puVar3;
  code *pcVar4;
  char cVar5;
  int iVar6;
  ulonglong *puVar7;
  FILE *_File;
  longlong *plVar8;
  char *pcVar9;
  longlong lVar10;
  wchar_t *******pppppppwVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong *puVar14;
  ulonglong *puVar15;
  ulonglong uVar16;
  undefined8 **ppuVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  undefined1 auStack_578 [32];
  char *local_558;
  undefined4 local_550;
  undefined4 local_548;
  wchar_t *******local_540;
  ulonglong *local_538;
  ulonglong *puStack_530;
  ulonglong *local_528;
  CMyAlgorithmManager *local_520;
  undefined **local_518 [2];
  longlong local_508;
  uint local_500;
  void *local_4f8;
  undefined8 uStack_4f0;
  longlong *local_4e0;
  longlong *local_4d8;
  longlong local_4d0;
  longlong local_4c8;
  uint local_4a0;
  void *local_498;
  undefined8 uStack_490;
  undefined1 *local_470;
  undefined1 local_468 [88];
  undefined **local_410;
  undefined1 *local_408;
  undefined1 local_400 [84];
  int local_3ac;
  undefined8 local_3a8;
  undefined8 local_3a0;
  undefined8 local_398;
  undefined **local_390;
  undefined1 *local_388;
  undefined1 local_380 [84];
  int local_32c;
  undefined8 local_328;
  undefined8 local_320;
  undefined8 local_318;
  undefined **local_310;
  undefined1 *local_308;
  undefined1 local_300 [84];
  int local_2ac;
  undefined8 local_2a8;
  undefined8 local_2a0;
  undefined8 local_298;
  undefined **local_290;
  undefined1 *local_288;
  undefined1 local_280 [84];
  int local_22c;
  undefined8 local_228;
  undefined8 local_220;
  undefined8 local_218;
  undefined8 local_208;
  ulonglong local_1f8 [2];
  ulonglong local_1e8;
  ulonglong local_1e0;
  undefined1 local_1d8;
  undefined7 uStack_1d7;
  undefined8 local_1c8;
  ulonglong local_1c0;
  wchar_t *******local_1b8 [3];
  ulonglong local_1a0;
  undefined2 local_198;
  undefined6 uStack_196;
  undefined8 local_188;
  ulonglong local_180;
  undefined **local_178 [2];
  undefined1 *local_168;
  undefined1 local_160 [248];
  char *local_68;
  char local_60 [40];
  ulonglong local_38;
  
                    /* 0x1e4c0  19  ?DynamicIOInit@CMyAlgorithmManager@@UEAAHXZ */
  local_208 = 0xfffffffffffffffe;
  local_38 = DAT_18003c000 ^ (ulonglong)auStack_578;
  uVar19 = 0;
  iVar6 = 0;
  local_520 = this;
  puVar7 = (ulonglong *)FUN_18000a9e0((longlong *)&local_198);
  FUN_180026d20(local_1b8,puVar7);
  if (7 < local_180) {
    operator_delete((void *)CONCAT62(uStack_196,local_198));
  }
  local_180 = 7;
  local_188 = 0;
  local_198 = 0;
  local_538 = (ulonglong *)0x0;
  puStack_530 = (ulonglong *)0x0;
  local_528 = (ulonglong *)0x0;
  local_1e0 = 0xf;
  local_1e8 = 0;
  local_1f8[0]._0_1_ = 0;
  FUN_180001aa0(local_1f8,"Input",5);
  local_1c0 = 0xf;
  local_1c8 = 0;
  local_1d8 = 0;
  FUN_180001aa0((ulonglong *)&local_1d8,"DynamicInData",0xd);
  if ((local_1f8 < puStack_530) && (local_538 <= local_1f8)) {
    uVar18 = (longlong)local_1f8 - (longlong)local_538;
    if ((puStack_530 == local_528) && ((longlong)local_528 - (longlong)puStack_530 >> 6 == 0)) {
      lVar10 = (longlong)puStack_530 - (longlong)local_538 >> 6;
      if (lVar10 == 0x3ffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar4 = (code *)swi(3);
        iVar6 = (*pcVar4)();
        return iVar6;
      }
      uVar13 = lVar10 + 1;
      uVar12 = (longlong)local_528 - (longlong)local_538 >> 6;
      uVar16 = uVar19;
      if (uVar12 <= 0x3ffffffffffffff - (uVar12 >> 1)) {
        uVar16 = uVar12 + (uVar12 >> 1);
      }
      if (uVar16 < uVar13) {
        uVar16 = uVar13;
      }
      FUN_180026110(&local_538,uVar16);
    }
    puVar7 = (ulonglong *)((uVar18 & 0xffffffffffffffc0) + (longlong)local_538);
    if (puStack_530 == (ulonglong *)0x0) goto LAB_18001e737;
  }
  else {
    if ((puStack_530 == local_528) && ((longlong)local_528 - (longlong)puStack_530 >> 6 == 0)) {
      lVar10 = (longlong)puStack_530 - (longlong)local_538 >> 6;
      if (lVar10 == 0x3ffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar4 = (code *)swi(3);
        iVar6 = (*pcVar4)();
        return iVar6;
      }
      uVar18 = lVar10 + 1;
      uVar16 = (longlong)local_528 - (longlong)local_538 >> 6;
      uVar13 = uVar19;
      if (uVar16 <= 0x3ffffffffffffff - (uVar16 >> 1)) {
        uVar13 = uVar16 + (uVar16 >> 1);
      }
      if (uVar13 < uVar18) {
        uVar13 = uVar18;
      }
      FUN_180026110(&local_538,uVar13);
    }
    if (puStack_530 == (ulonglong *)0x0) goto LAB_18001e737;
    puVar7 = local_1f8;
  }
  FUN_180028520(puStack_530,puVar7);
LAB_18001e737:
  puStack_530 = puStack_530 + 8;
  if (0xf < local_1c0) {
    operator_delete((void *)CONCAT71(uStack_1d7,local_1d8));
  }
  local_1c0 = 0xf;
  local_1c8 = 0;
  local_1d8 = 0;
  if (0xf < local_1e0) {
    operator_delete((void *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]));
  }
  local_1e0 = 0xf;
  local_1e8 = 0;
  local_1f8[0]._0_1_ = 0;
  FUN_180001aa0(local_1f8,"Output",6);
  local_1c0 = 0xf;
  local_1c8 = 0;
  local_1d8 = 0;
  FUN_180001aa0((ulonglong *)&local_1d8,"DynamicOutData",0xe);
  if ((local_1f8 < puStack_530) && (local_538 <= local_1f8)) {
    uVar18 = (longlong)local_1f8 - (longlong)local_538;
    if ((puStack_530 == local_528) && ((longlong)local_528 - (longlong)puStack_530 >> 6 == 0)) {
      lVar10 = (longlong)puStack_530 - (longlong)local_538 >> 6;
      if (lVar10 == 0x3ffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar4 = (code *)swi(3);
        iVar6 = (*pcVar4)();
        return iVar6;
      }
      uVar16 = lVar10 + 1;
      uVar13 = (longlong)local_528 - (longlong)local_538 >> 6;
      if (0x3ffffffffffffff - (uVar13 >> 1) < uVar13) {
        uVar13 = 0;
      }
      else {
        uVar13 = uVar13 + (uVar13 >> 1);
      }
      if (uVar13 < uVar16) {
        uVar13 = uVar16;
      }
      FUN_180026110(&local_538,uVar13);
    }
    if (puStack_530 != (ulonglong *)0x0) {
      FUN_180028520(puStack_530,(undefined8 *)((uVar18 & 0xffffffffffffffc0) + (longlong)local_538))
      ;
    }
  }
  else {
    if ((puStack_530 == local_528) && ((longlong)local_528 - (longlong)puStack_530 >> 6 == 0)) {
      lVar10 = (longlong)puStack_530 - (longlong)local_538 >> 6;
      if (lVar10 == 0x3ffffffffffffff) {
        std::_Xlength_error("vector<T> too long");
        pcVar4 = (code *)swi(3);
        iVar6 = (*pcVar4)();
        return iVar6;
      }
      uVar16 = lVar10 + 1;
      uVar13 = (longlong)local_528 - (longlong)local_538 >> 6;
      uVar18 = uVar19;
      if (uVar13 <= 0x3ffffffffffffff - (uVar13 >> 1)) {
        uVar18 = uVar13 + (uVar13 >> 1);
      }
      if (uVar18 < uVar16) {
        uVar18 = uVar16;
      }
      FUN_180026110(&local_538,uVar18);
    }
    if (puStack_530 != (ulonglong *)0x0) {
      FUN_180028520(puStack_530,local_1f8);
    }
  }
  puStack_530 = puStack_530 + 8;
  if (0xf < local_1c0) {
    operator_delete((void *)CONCAT71(uStack_1d7,local_1d8));
  }
  local_1c0 = 0xf;
  local_1c8 = 0;
  local_1d8 = 0;
  puVar7 = local_538;
  puVar15 = puStack_530;
  if (0xf < local_1e0) {
    operator_delete((void *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]));
    puVar7 = local_538;
    puVar15 = puStack_530;
  }
joined_r0x00018001e9be:
  puVar1 = puStack_530;
  if (puVar7 == puStack_530) {
    puStack_530 = puVar15;
    if (local_538 != (ulonglong *)0x0) {
      std::_Container_base0::_Orphan_all((_Container_base0 *)&local_538);
      puVar7 = puStack_530;
      if (local_538 != puStack_530) {
        puVar15 = local_538 + 7;
        do {
          if (0xf < *puVar15) {
            operator_delete((void *)puVar15[-3]);
          }
          *puVar15 = 0xf;
          puVar15[-1] = 0;
          *(undefined1 *)(puVar15 + -3) = 0;
          if (0xf < puVar15[-4]) {
            operator_delete((void *)puVar15[-7]);
          }
          puVar15[-4] = 0xf;
          puVar15[-5] = 0;
          *(undefined1 *)(puVar15 + -7) = 0;
          puVar1 = puVar15 + 1;
          puVar15 = puVar15 + 8;
        } while (puVar1 != puVar7);
      }
      operator_delete(local_538);
      local_538 = (ulonglong *)0x0;
      puStack_530 = (ulonglong *)0x0;
      local_528 = (ulonglong *)0x0;
    }
    if (7 < local_1a0) {
      operator_delete(local_1b8[0]);
    }
    return iVar6;
  }
  pppppppwVar11 = (wchar_t *******)local_1b8;
  if (7 < local_1a0) {
    pppppppwVar11 = local_1b8[0];
  }
  puStack_530 = puVar15;
  _File = _wfopen((wchar_t *)pppppppwVar11,L"rb");
  if (_File != (FILE *)0x0) {
    local_1e0 = 0xf;
    local_1e8 = 0;
    local_1f8[0]._0_1_ = 0;
    FUN_180001aa0(local_1f8,&DAT_18002d7f2,0);
    FUN_180005070(local_518);
    iVar6 = FUN_1800053e0((longlong *)local_518,_File);
    plVar8 = local_4e0;
    if (iVar6 == 0) {
      for (; plVar8 != (longlong *)0x0; plVar8 = (longlong *)plVar8[10]) {
        lVar10 = (**(code **)*plVar8)(plVar8);
        if (lVar10 != 0) {
          puVar3 = *(undefined8 **)(lVar10 + 0x38);
          goto joined_r0x00018001ee46;
        }
      }
      local_518[0] = tinyxml2::XMLDocument::vftable;
      FUN_1800052d0((longlong)local_518);
      local_290 = tinyxml2::MemPoolT<104>::vftable;
      while (local_22c != 0) {
        local_22c = local_22c + -1;
        operator_delete(*(void **)(local_288 + (longlong)local_22c * 8));
      }
      local_228 = 0;
      local_220 = 0;
      local_218 = 0;
      if (local_288 != local_280) {
        operator_delete__(local_288);
      }
      local_290 = tinyxml2::MemPool::vftable;
      local_310 = tinyxml2::MemPoolT<112>::vftable;
      while (local_2ac != 0) {
        local_2ac = local_2ac + -1;
        operator_delete(*(void **)(local_308 + (longlong)local_2ac * 8));
      }
      local_2a8 = 0;
      local_2a0 = 0;
      local_298 = 0;
      if (local_308 != local_300) {
        operator_delete__(local_308);
      }
      local_310 = tinyxml2::MemPool::vftable;
      local_390 = tinyxml2::MemPoolT<80>::vftable;
      while (local_32c != 0) {
        local_32c = local_32c + -1;
        operator_delete(*(void **)(local_388 + (longlong)local_32c * 8));
      }
      local_328 = 0;
      local_320 = 0;
      local_318 = 0;
      if (local_388 != local_380) {
        operator_delete__(local_388);
      }
      local_390 = tinyxml2::MemPool::vftable;
      local_410 = tinyxml2::MemPoolT<120>::vftable;
      while (local_3ac != 0) {
        local_3ac = local_3ac + -1;
        operator_delete(*(void **)(local_408 + (longlong)local_3ac * 8));
      }
      local_3a8 = 0;
      local_3a0 = 0;
      local_398 = 0;
      if (local_408 != local_400) {
        operator_delete__(local_408);
      }
      local_410 = tinyxml2::MemPool::vftable;
      if (local_470 != local_468) {
        operator_delete__(local_470);
      }
      if ((local_4a0 & 0x200) != 0) {
        operator_delete__(local_498);
      }
      local_4a0 = 0;
      local_498 = (void *)0x0;
      uStack_490 = 0;
      local_518[0] = tinyxml2::XMLNode::vftable;
      plVar8 = local_4e0;
      while (plVar8 != (longlong *)0x0) {
        local_4e0 = (longlong *)plVar8[10];
        if (plVar8 == local_4d8) {
          local_4d8 = (longlong *)local_4d8[9];
        }
        if (plVar8[9] != 0) {
          *(longlong *)(plVar8[9] + 0x50) = plVar8[10];
        }
        if (plVar8[10] != 0) {
          *(longlong *)(plVar8[10] + 0x48) = plVar8[9];
        }
        plVar8[10] = 0;
        plVar8[9] = 0;
        plVar8[2] = 0;
        FUN_180003ef0(plVar8);
        plVar8 = local_4e0;
      }
      if (local_508 != 0) {
        if (local_518 == *(undefined ****)(local_508 + 0x38)) {
          *(undefined ***)(local_508 + 0x38) = (*(undefined ****)(local_508 + 0x38))[10];
        }
        if (local_518 == *(undefined ****)(local_508 + 0x40)) {
          *(undefined ***)(local_508 + 0x40) = (*(undefined ****)(local_508 + 0x40))[9];
        }
        if (local_4d0 != 0) {
          *(longlong *)(local_4d0 + 0x50) = local_4c8;
        }
        if (local_4c8 != 0) {
          *(longlong *)(local_4c8 + 0x48) = local_4d0;
        }
        local_4c8 = 0;
        local_4d0 = 0;
        local_508 = 0;
      }
    }
    else {
      uVar19 = 0xe0000201;
      cVar5 = HSlog_ShouldLog(4);
      if (cVar5 != '\0') {
        pppppppwVar11 = (wchar_t *******)local_1b8;
        if (7 < local_1a0) {
          pppppppwVar11 = local_1b8[0];
        }
        if ((DAT_18003cf00 & 1) == 0) {
          DAT_18003cf00 = DAT_18003cf00 | 1;
          FUN_180001360();
          atexit(FUN_18002cbc0);
        }
        ppuVar17 = &DAT_18003cee0;
        if (0xf < DAT_18003cef8) {
          ppuVar17 = (undefined8 **)DAT_18003cee0;
        }
        local_548 = 0xe0000201;
        local_550 = 0x148c;
        local_558 = "CMyAlgorithmManager::DynamicIOInit";
        local_540 = pppppppwVar11;
        HSlog_LogPrint(4,&DAT_180031100,ppuVar17,*(undefined4 *)(this + 0x24938));
      }
      local_518[0] = tinyxml2::XMLDocument::vftable;
      FUN_1800052d0((longlong)local_518);
      local_290 = tinyxml2::MemPoolT<104>::vftable;
      while (local_22c != 0) {
        local_22c = local_22c + -1;
        operator_delete(*(void **)(local_288 + (longlong)local_22c * 8));
      }
      local_228 = 0;
      local_220 = 0;
      local_218 = 0;
      if (local_288 != local_280) {
        operator_delete__(local_288);
      }
      local_290 = tinyxml2::MemPool::vftable;
      local_310 = tinyxml2::MemPoolT<112>::vftable;
      while (local_2ac != 0) {
        local_2ac = local_2ac + -1;
        operator_delete(*(void **)(local_308 + (longlong)local_2ac * 8));
      }
      local_2a8 = 0;
      local_2a0 = 0;
      local_298 = 0;
      if (local_308 != local_300) {
        operator_delete__(local_308);
      }
      local_310 = tinyxml2::MemPool::vftable;
      local_390 = tinyxml2::MemPoolT<80>::vftable;
      while (local_32c != 0) {
        local_32c = local_32c + -1;
        operator_delete(*(void **)(local_388 + (longlong)local_32c * 8));
      }
      local_328 = 0;
      local_320 = 0;
      local_318 = 0;
      if (local_388 != local_380) {
        operator_delete__(local_388);
      }
      local_390 = tinyxml2::MemPool::vftable;
      local_410 = tinyxml2::MemPoolT<120>::vftable;
      while (local_3ac != 0) {
        local_3ac = local_3ac + -1;
        operator_delete(*(void **)(local_408 + (longlong)local_3ac * 8));
      }
      local_3a8 = 0;
      local_3a0 = 0;
      local_398 = 0;
      if (local_408 != local_400) {
        operator_delete__(local_408);
      }
      local_410 = tinyxml2::MemPool::vftable;
      if (local_470 != local_468) {
        operator_delete__(local_470);
      }
      if ((local_4a0 & 0x200) != 0) {
        operator_delete__(local_498);
      }
      local_4a0 = 0;
      local_498 = (void *)0x0;
      uStack_490 = 0;
      local_518[0] = tinyxml2::XMLNode::vftable;
      plVar8 = local_4e0;
      while (plVar8 != (longlong *)0x0) {
        local_4e0 = (longlong *)plVar8[10];
        if (plVar8 == local_4d8) {
          local_4d8 = (longlong *)local_4d8[9];
        }
        if (plVar8[9] != 0) {
          *(longlong *)(plVar8[9] + 0x50) = plVar8[10];
        }
        if (plVar8[10] != 0) {
          *(longlong *)(plVar8[10] + 0x48) = plVar8[9];
        }
        plVar8[10] = 0;
        plVar8[9] = 0;
        plVar8[2] = 0;
        FUN_180003ef0(plVar8);
        plVar8 = local_4e0;
      }
      if (local_508 != 0) {
        if (local_518 == *(undefined ****)(local_508 + 0x38)) {
          *(undefined ***)(local_508 + 0x38) = (*(undefined ****)(local_508 + 0x38))[10];
        }
        if (local_518 == *(undefined ****)(local_508 + 0x40)) {
          *(undefined ***)(local_508 + 0x40) = (*(undefined ****)(local_508 + 0x40))[9];
        }
        if (local_4d0 != 0) {
          *(longlong *)(local_4d0 + 0x50) = local_4c8;
        }
        if (local_4c8 != 0) {
          *(longlong *)(local_4c8 + 0x48) = local_4d0;
        }
        local_4c8 = 0;
        local_4d0 = 0;
        local_508 = 0;
      }
    }
    goto LAB_18001f762;
  }
  uVar19 = 0xe0000201;
  goto LAB_18001f7bc;
joined_r0x00018001ee46:
  if (puVar3 == (undefined8 *)0x0) goto LAB_18001f127;
  lVar10 = (**(code **)*puVar3)(puVar3);
  if (lVar10 == 0) goto code_r0x00018001ee5d;
  puVar3 = *(undefined8 **)(lVar10 + 0x38);
  while ((plVar8 = (longlong *)0x0, puVar3 != (undefined8 *)0x0 &&
         (plVar8 = (longlong *)(**(code **)*puVar3)(puVar3), plVar8 == (longlong *)0x0))) {
    puVar3 = (undefined8 *)puVar3[10];
  }
joined_r0x00018001ee93:
  if (plVar8 != (longlong *)0x0) {
    for (lVar10 = plVar8[0xe]; lVar10 != 0; lVar10 = *(longlong *)(lVar10 + 0x40)) {
      pcVar9 = (char *)FUN_180003340((uint *)(lVar10 + 8));
      if ((pcVar9 == "Name") || (iVar6 = strncmp(pcVar9,"Name",0x7fffffff), iVar6 == 0)) {
        if ((lVar10 != 0) && (lVar10 = FUN_180003340((uint *)(lVar10 + 0x20)), lVar10 != 0)) {
          puVar15 = puVar7;
          if (0xf < puVar7[3]) {
            puVar15 = (ulonglong *)*puVar7;
          }
          lVar10 = plVar8[0xe];
          goto LAB_18001ef41;
        }
        break;
      }
    }
    goto LAB_18001efab;
  }
  FUN_180005220(local_518);
  this = local_520;
  if (0xf < local_1e0) {
    operator_delete((void *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]));
    this = local_520;
  }
  goto LAB_18001f7a1;
LAB_18001f127:
  local_518[0] = tinyxml2::XMLDocument::vftable;
  FUN_1800052d0((longlong)local_518);
  local_290 = tinyxml2::MemPoolT<104>::vftable;
  while (local_22c != 0) {
    local_22c = local_22c + -1;
    operator_delete(*(void **)(local_288 + (longlong)local_22c * 8));
  }
  local_228 = 0;
  local_220 = 0;
  local_218 = 0;
  if (local_288 != local_280) {
    operator_delete__(local_288);
  }
  local_290 = tinyxml2::MemPool::vftable;
  local_310 = tinyxml2::MemPoolT<112>::vftable;
  while (local_2ac != 0) {
    local_2ac = local_2ac + -1;
    operator_delete(*(void **)(local_308 + (longlong)local_2ac * 8));
  }
  local_2a8 = 0;
  local_2a0 = 0;
  local_298 = 0;
  if (local_308 != local_300) {
    operator_delete__(local_308);
  }
  local_310 = tinyxml2::MemPool::vftable;
  local_390 = tinyxml2::MemPoolT<80>::vftable;
  while (local_32c != 0) {
    local_32c = local_32c + -1;
    operator_delete(*(void **)(local_388 + (longlong)local_32c * 8));
  }
  local_328 = 0;
  local_320 = 0;
  local_318 = 0;
  if (local_388 != local_380) {
    operator_delete__(local_388);
  }
  local_390 = tinyxml2::MemPool::vftable;
  local_410 = tinyxml2::MemPoolT<120>::vftable;
  while (local_3ac != 0) {
    local_3ac = local_3ac + -1;
    operator_delete(*(void **)(local_408 + (longlong)local_3ac * 8));
  }
  local_3a8 = 0;
  local_3a0 = 0;
  local_398 = 0;
  if (local_408 != local_400) {
    operator_delete__(local_408);
  }
  local_410 = tinyxml2::MemPool::vftable;
  if (local_470 != local_468) {
    operator_delete__(local_470);
  }
  if ((local_4a0 & 0x200) != 0) {
    operator_delete__(local_498);
  }
  local_4a0 = 0;
  local_498 = (void *)0x0;
  uStack_490 = 0;
  local_518[0] = tinyxml2::XMLNode::vftable;
  plVar8 = local_4e0;
  while (plVar8 != (longlong *)0x0) {
    local_4e0 = (longlong *)plVar8[10];
    if (plVar8 == local_4d8) {
      local_4d8 = (longlong *)local_4d8[9];
    }
    if (plVar8[9] != 0) {
      *(longlong *)(plVar8[9] + 0x50) = plVar8[10];
    }
    if (plVar8[10] != 0) {
      *(longlong *)(plVar8[10] + 0x48) = plVar8[9];
    }
    plVar8[10] = 0;
    plVar8[9] = 0;
    plVar8[2] = 0;
    FUN_180003ef0(plVar8);
    plVar8 = local_4e0;
  }
  if (local_508 != 0) {
    if (local_518 == *(undefined ****)(local_508 + 0x38)) {
      *(undefined ***)(local_508 + 0x38) = (*(undefined ****)(local_508 + 0x38))[10];
    }
    if (local_518 == *(undefined ****)(local_508 + 0x40)) {
      *(undefined ***)(local_508 + 0x40) = (*(undefined ****)(local_508 + 0x40))[9];
    }
    if (local_4d0 != 0) {
      *(longlong *)(local_4d0 + 0x50) = local_4c8;
    }
    if (local_4c8 != 0) {
      *(longlong *)(local_4c8 + 0x48) = local_4d0;
    }
    local_4c8 = 0;
    local_4d0 = 0;
    local_508 = 0;
  }
LAB_18001f762:
  local_4d8 = (longlong *)0x0;
  local_4e0 = (longlong *)0x0;
  if ((local_500 & 0x200) != 0) {
    operator_delete__(local_4f8);
  }
  local_500 = 0;
  local_4f8 = (void *)0x0;
  uStack_4f0 = 0;
  if (0xf < local_1e0) {
    operator_delete((void *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]));
  }
LAB_18001f7a1:
  local_1f8[0]._0_1_ = 0;
  local_1e8 = 0;
  local_1e0 = 0xf;
  fclose(_File);
LAB_18001f7bc:
  iVar6 = (int)uVar19;
  puVar7 = puVar7 + 8;
  puVar15 = puStack_530;
  puStack_530 = puVar1;
  goto joined_r0x00018001e9be;
code_r0x00018001ee5d:
  puVar3 = *(undefined8 **)((longlong)puVar3 + 0x50);
  goto joined_r0x00018001ee46;
LAB_18001ef41:
  if (lVar10 == 0) goto LAB_18001ef8c;
  pcVar9 = (char *)FUN_180003340((uint *)(lVar10 + 8));
  if ((pcVar9 == "Name") || (iVar6 = strncmp(pcVar9,"Name",0x7fffffff), iVar6 == 0)) {
    if (lVar10 != 0) {
      pcVar9 = (char *)FUN_180003340((uint *)(lVar10 + 0x20));
      goto LAB_18001ef8e;
    }
    goto LAB_18001ef8c;
  }
  lVar10 = *(longlong *)(lVar10 + 0x40);
  goto LAB_18001ef41;
LAB_18001ef8c:
  pcVar9 = (char *)0x0;
LAB_18001ef8e:
  lVar10 = (longlong)puVar15 - (longlong)pcVar9;
  do {
    cVar5 = *pcVar9;
    cVar2 = pcVar9[lVar10];
    if (cVar5 != cVar2) break;
    pcVar9 = pcVar9 + 1;
  } while (cVar2 != '\0');
  if (cVar5 != cVar2) {
LAB_18001efab:
    puVar3 = (undefined8 *)plVar8[10];
    while ((plVar8 = (longlong *)0x0, puVar3 != (undefined8 *)0x0 &&
           (plVar8 = (longlong *)(**(code **)*puVar3)(puVar3), plVar8 == (longlong *)0x0))) {
      puVar3 = (undefined8 *)puVar3[10];
    }
    goto joined_r0x00018001ee93;
  }
  FUN_180005810(local_178);
  cVar5 = (**(code **)(*plVar8 + 0x70))(plVar8,local_178);
  this = local_520;
  if (cVar5 != '\0') {
    FUN_180001aa0(local_1f8,"<ParamRoot>\n<Categorys>\n",0x18);
    if (*local_68 == '\0') {
      uVar18 = 0;
    }
    else {
      uVar18 = 0xffffffffffffffff;
      do {
        uVar18 = uVar18 + 1;
      } while (local_68[uVar18] != '\0');
    }
    FUN_180025030(local_1f8,local_68,uVar18);
    FUN_180025030(local_1f8,"</Categorys>\n</ParamRoot>\n",0x1a);
    this = local_520;
    puVar15 = local_1f8;
    if (0xf < local_1e0) {
      puVar15 = (ulonglong *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]);
    }
    puVar14 = puVar7 + 4;
    if (0xf < puVar7[7]) {
      puVar14 = (ulonglong *)*puVar14;
    }
    (**(code **)(*(longlong *)local_520 + 0x18))(local_520,puVar14,puVar15,local_1e8 & 0xffffffff);
  }
  local_178[0] = tinyxml2::XMLPrinter::vftable;
  if (local_68 != local_60) {
    operator_delete__(local_68);
  }
  if (local_168 != local_160) {
    operator_delete__(local_168);
  }
  local_178[0] = tinyxml2::XMLVisitor::vftable;
  FUN_180005220(local_518);
  if (0xf < local_1e0) {
    operator_delete((void *)CONCAT71(local_1f8[0]._1_7_,(undefined1)local_1f8[0]));
  }
  goto LAB_18001f7a1;
}

