
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1800e6040(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  int iVar4;
  wchar_t *_Filename;
  FILE *_File;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong *plVar8;
  char *pcVar9;
  longlong *plVar10;
  longlong *plVar11;
  char *pcVar12;
  char *pcVar13;
  char *pcVar14;
  undefined1 auStack_4d8 [32];
  undefined4 local_4b8;
  undefined8 *local_4b0;
  undefined8 *local_4a8;
  FILE *local_498;
  undefined8 local_490;
  undefined2 local_488 [8];
  undefined8 local_478;
  undefined8 local_470;
  undefined2 local_468 [8];
  undefined8 local_458;
  undefined8 local_450;
  undefined2 local_448 [8];
  undefined8 local_438;
  undefined8 local_430;
  undefined8 local_428;
  undefined **local_418 [2];
  longlong local_408;
  uint local_400;
  void *local_3f8;
  undefined8 uStack_3f0;
  undefined8 *local_3e0;
  longlong local_3d0;
  longlong local_3c8;
  int local_3ac;
  uint local_3a0 [2];
  void *local_398;
  void *pvStack_390;
  undefined1 *local_370;
  undefined1 local_368 [88];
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
  undefined **local_210;
  undefined1 *local_208;
  undefined1 local_200 [84];
  int local_1ac;
  undefined8 local_1a8;
  undefined8 local_1a0;
  undefined8 local_198;
  undefined **local_190;
  undefined1 *local_188;
  undefined1 local_180 [84];
  int local_12c;
  undefined8 local_128;
  undefined8 local_120;
  undefined8 local_118;
  undefined1 local_108;
  undefined7 uStack_107;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined1 local_e8;
  undefined7 uStack_e7;
  undefined8 local_d8;
  ulonglong local_d0;
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_428 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_4d8;
  pcVar14 = (char *)0x0;
  pcVar13 = (char *)0x0;
  local_490 = param_3;
  _Filename = (wchar_t *)FUN_18003ee00(param_2);
  _File = _wfopen(_Filename,L"rb");
  local_498 = _File;
  if (_File == (FILE *)0x0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      local_430 = 7;
      local_438 = 0;
      local_448[0] = 0;
      FUN_18003efa0(local_448,param_2,0,0xffffffffffffffff);
      local_4b0 = (undefined8 *)FUN_1800dabb0(local_a8,local_448,1);
      if (0xf < (ulonglong)local_4b0[3]) {
        local_4b0 = (undefined8 *)*local_4b0;
      }
      uVar5 = FUN_18001db50();
      local_4b8 = 0x62;
      FUN_180015b40(uVar5,4,"[%s@%d] Open file \'%s\' failed",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
      if (0xf < local_90) {
        operator_delete(local_a8[0]);
      }
    }
    return (char *)0xe0000201;
  }
  FUN_1801043c0(local_418);
  FUN_1801047e0(local_418,_File);
  if (local_3ac == 0) {
    for (; local_3e0 != (undefined8 *)0x0; local_3e0 = (undefined8 *)local_3e0[10]) {
      lVar7 = (**(code **)*local_3e0)(local_3e0);
      if (lVar7 != 0) {
        puVar6 = *(undefined8 **)(lVar7 + 0x38);
        goto joined_r0x0001800e627d;
      }
    }
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18001db50();
      local_4b8 = 0x73;
      FUN_180015b40(uVar5,4,"[%s@%d] Root element is null",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
    }
    pcVar14 = (char *)0xe0000207;
  }
  else {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      local_470 = 7;
      local_478 = 0;
      local_488[0] = 0;
      FUN_18003efa0(local_488,param_2,0,0xffffffffffffffff);
      puVar6 = (undefined8 *)FUN_1800dabb0(local_88,local_488,1);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      if (local_398 == pvStack_390) {
        local_4b0 = (undefined8 *)&DAT_18021cf35;
      }
      else {
        local_4b0 = (undefined8 *)FUN_1801022b0(local_3a0);
      }
      uVar5 = FUN_18001db50();
      local_4b8 = 0x6b;
      local_4a8 = puVar6;
      FUN_180015b40(uVar5,4,"[%s@%d] Open xml failed, error=%s, file=%s",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
      _File = local_498;
      if (0xf < local_70) {
        operator_delete(local_88[0]);
        _File = local_498;
      }
    }
    pcVar14 = (char *)0xe0000204;
  }
  FUN_180104570(local_418);
  goto LAB_1800e6d0f;
joined_r0x0001800e627d:
  if (puVar6 == (undefined8 *)0x0) goto LAB_1800e62d5;
  plVar8 = (longlong *)(**(code **)*puVar6)(puVar6);
  if (plVar8 != (longlong *)0x0) {
    lVar7 = (**(code **)(*plVar8 + 0x30))(plVar8);
    pcVar9 = pcVar14;
    if (lVar7 == 0) {
      pcVar9 = (char *)FUN_1801022b0(plVar8 + 3);
    }
    if ((pcVar9 == "ParamItem") || (iVar4 = strncmp(pcVar9,"ParamItem",0x7fffffff), iVar4 == 0))
    goto LAB_1800e62d8;
  }
  puVar6 = (undefined8 *)puVar6[10];
  goto joined_r0x0001800e627d;
LAB_1800e6516:
  if ((plVar10 != (longlong *)0x0) &&
     (((longlong *)plVar10[7] != (longlong *)0x0 &&
      (lVar7 = (**(code **)(*(longlong *)plVar10[7] + 0x10))(), lVar7 != 0)))) {
    plVar11 = (longlong *)plVar10[7];
    lVar7 = (**(code **)(*plVar11 + 0x30))(plVar11);
    if ((lVar7 == 0) && (lVar7 = FUN_1801022b0(plVar11 + 3), lVar7 != 0)) {
      puVar6 = (undefined8 *)plVar8[7];
      if (puVar6 != (undefined8 *)0x0) {
        do {
          plVar11 = (longlong *)(**(code **)*puVar6)(puVar6);
          if (plVar11 != (longlong *)0x0) {
            lVar7 = (**(code **)(*plVar11 + 0x30))(plVar11);
            if (lVar7 == 0) {
              pcVar14 = (char *)FUN_1801022b0(plVar11 + 3);
            }
            else {
              pcVar14 = (char *)0x0;
            }
            if ((pcVar14 == "DefaultValue") ||
               (iVar4 = strncmp(pcVar14,"DefaultValue",0x7fffffff), iVar4 == 0)) goto LAB_1800e65d1;
          }
          puVar6 = (undefined8 *)puVar6[10];
          if (puVar6 == (undefined8 *)0x0) break;
        } while( true );
      }
      goto LAB_1800e6846;
    }
  }
LAB_1800e6887:
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar8 = DAT_1802b2240;
  lVar7 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar7 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plVar8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar7 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plVar8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    if (iVar4 < 5) {
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_4b8 = 0x83;
      FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Get name element failed",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
    }
  }
  pcVar14 = (char *)0xe0000207;
  _File = local_498;
  goto LAB_1800e69eb;
LAB_1800e65d1:
  if (plVar11 == (longlong *)0x0) {
LAB_1800e6846:
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18001db50();
      local_4b8 = 0x8b;
      FUN_180015b40(uVar5,4,"[%s@%d] Get default value element failed",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
    }
    pcVar14 = (char *)0xe0000207;
    _File = local_498;
    goto LAB_1800e69eb;
  }
  local_f0 = 0xf;
  local_f8 = 0;
  local_108 = 0;
  FUN_180006300(&local_108,&DAT_18021cf35,0);
  if (((longlong *)plVar11[7] == (longlong *)0x0) ||
     (lVar7 = (**(code **)(*(longlong *)plVar11[7] + 0x10))(), lVar7 == 0)) goto LAB_1800e66ad;
  plVar2 = (longlong *)plVar11[7];
  lVar7 = (**(code **)(*plVar2 + 0x30))(plVar2);
  if ((lVar7 != 0) || (lVar7 = FUN_1801022b0(plVar2 + 3), lVar7 == 0)) goto LAB_1800e66ad;
  if (((longlong *)plVar11[7] == (longlong *)0x0) ||
     (lVar7 = (**(code **)(*(longlong *)plVar11[7] + 0x10))(), lVar7 == 0)) {
LAB_1800e6679:
    pcVar14 = (char *)0x0;
  }
  else {
    plVar11 = (longlong *)plVar11[7];
    lVar7 = (**(code **)(*plVar11 + 0x30))(plVar11);
    if (lVar7 != 0) goto LAB_1800e6679;
    pcVar14 = (char *)FUN_1801022b0(plVar11 + 3);
  }
  lVar7 = 0;
  if (*pcVar14 != '\0') {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (pcVar14[lVar7] != '\0');
  }
  FUN_180006300(&local_108,pcVar14,lVar7);
LAB_1800e66ad:
  pcVar9 = (char *)0x0;
  pcVar14 = pcVar9;
  if (((longlong *)plVar10[7] != (longlong *)0x0) &&
     (lVar7 = (**(code **)(*(longlong *)plVar10[7] + 0x10))(), lVar7 != 0)) {
    plVar10 = (longlong *)plVar10[7];
    lVar7 = (**(code **)(*plVar10 + 0x30))(plVar10);
    if (lVar7 == 0) {
      pcVar14 = (char *)FUN_1801022b0(plVar10 + 3);
    }
  }
  local_d0 = 0xf;
  local_d8 = 0;
  local_e8 = 0;
  pcVar12 = pcVar9;
  if (*pcVar14 != '\0') {
    pcVar12 = (char *)0xffffffffffffffff;
    do {
      pcVar12 = pcVar12 + 1;
    } while (pcVar14[(longlong)pcVar12] != '\0');
  }
  FUN_180006300(&local_e8,pcVar14,pcVar12);
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  FUN_180006470(&local_c8,&local_108,0,0xffffffffffffffff);
  FUN_1800e85b0(local_490,&local_e8);
  if (0xf < local_b0) {
    operator_delete((void *)CONCAT71(uStack_c7,local_c8));
  }
  local_b0 = 0xf;
  local_b8 = 0;
  local_c8 = 0;
  if (0xf < local_d0) {
    operator_delete((void *)CONCAT71(uStack_e7,local_e8));
  }
  for (puVar6 = (undefined8 *)plVar8[10]; puVar6 != (undefined8 *)0x0;
      puVar6 = (undefined8 *)puVar6[10]) {
    plVar8 = (longlong *)(**(code **)*puVar6)(puVar6);
    if (plVar8 != (longlong *)0x0) {
      lVar7 = (**(code **)(*plVar8 + 0x30))(plVar8);
      pcVar14 = pcVar9;
      if (lVar7 == 0) {
        pcVar14 = (char *)FUN_1801022b0(plVar8 + 3);
      }
      if ((pcVar14 == "ParamItem") || (iVar4 = strncmp(pcVar14,"ParamItem",0x7fffffff), iVar4 == 0))
      goto LAB_1800e681f;
    }
  }
  plVar8 = (longlong *)0x0;
LAB_1800e681f:
  if (0xf < local_f0) {
    operator_delete((void *)CONCAT71(uStack_107,local_108));
  }
  pcVar14 = pcVar13;
  _File = local_498;
  if (plVar8 == (longlong *)0x0) goto LAB_1800e69eb;
  goto LAB_1800e64b0;
LAB_1800e62d5:
  plVar8 = (longlong *)0x0;
LAB_1800e62d8:
  if (plVar8 != (longlong *)0x0) {
LAB_1800e64b0:
    puVar6 = (undefined8 *)plVar8[7];
    do {
      if (puVar6 == (undefined8 *)0x0) goto LAB_1800e6887;
      plVar10 = (longlong *)(**(code **)*puVar6)(puVar6);
      if (plVar10 != (longlong *)0x0) {
        lVar7 = (**(code **)(*plVar10 + 0x30))(plVar10);
        pcVar14 = (char *)0x0;
        if (lVar7 == 0) {
          pcVar14 = (char *)FUN_1801022b0(plVar10 + 3);
        }
        if ((pcVar14 == "Name") || (iVar4 = strncmp(pcVar14,"Name",0x7fffffff), iVar4 == 0))
        goto LAB_1800e6516;
      }
      puVar6 = (undefined8 *)puVar6[10];
    } while( true );
  }
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    _DAT_1802b2230 = 1;
    DAT_1802b2238 = 0;
    DAT_1802b2240 = (longlong *)0x0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    _DAT_1802b2270 = 0;
    atexit(thunk_FUN_18001da80);
  }
  plVar8 = DAT_1802b2240;
  lVar7 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar7 == 0) {
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plVar8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      _File = local_498;
      if ((int)*plVar10 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        pcVar14 = pcVar13;
        _File = local_498;
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
          _File = local_498;
        }
      }
    }
  }
  else {
    iVar4 = *(int *)(lVar7 + 0x40);
    if (plVar8 != (longlong *)0x0) {
      LOCK();
      plVar10 = plVar8 + 1;
      *(int *)plVar10 = (int)*plVar10 + -1;
      UNLOCK();
      if ((int)*plVar10 == 0) {
        (**(code **)*plVar8)(plVar8);
        LOCK();
        piVar1 = (int *)((longlong)plVar8 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar8 + 8))(plVar8);
        }
      }
    }
    pcVar14 = pcVar13;
    _File = local_498;
    if (iVar4 < 3) {
      local_450 = 7;
      local_458 = 0;
      local_468[0] = 0;
      FUN_18003efa0(local_468,param_2,0,0xffffffffffffffff);
      local_4b0 = (undefined8 *)FUN_1800dabb0(local_68,local_468,1);
      if (0xf < (ulonglong)local_4b0[3]) {
        local_4b0 = (undefined8 *)*local_4b0;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = (longlong *)0x0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_4b8 = 0x7b;
      FUN_180015b40(&DAT_1802b2230,2,
                    "[%s@%d] This file does not contain any param item element, file=%s",
                    "CQueryConfigParam::QueryAlgorithmDefaultConfig");
      _File = local_498;
      if (0xf < local_50) {
        operator_delete(local_68[0]);
        _File = local_498;
      }
    }
  }
LAB_1800e69eb:
  local_418[0] = tinyxml2::XMLDocument::vftable;
  FUN_180104680(local_418);
  local_190 = tinyxml2::MemPoolT<104>::vftable;
  while (local_12c != 0) {
    local_12c = local_12c + -1;
    operator_delete(*(void **)(local_188 + (longlong)local_12c * 8));
  }
  local_128 = 0;
  local_120 = 0;
  local_118 = 0;
  if (local_188 != local_180) {
    operator_delete__(local_188);
  }
  local_190 = tinyxml2::MemPool::vftable;
  local_210 = tinyxml2::MemPoolT<112>::vftable;
  while (local_1ac != 0) {
    local_1ac = local_1ac + -1;
    operator_delete(*(void **)(local_208 + (longlong)local_1ac * 8));
  }
  local_1a8 = 0;
  local_1a0 = 0;
  local_198 = 0;
  if (local_208 != local_200) {
    operator_delete__(local_208);
  }
  local_210 = tinyxml2::MemPool::vftable;
  local_290 = tinyxml2::MemPoolT<80>::vftable;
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
  local_310 = tinyxml2::MemPoolT<120>::vftable;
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
  if (local_370 != local_368) {
    operator_delete__(local_370);
  }
  if ((local_3a0[0] & 0x200) != 0) {
    operator_delete__(local_398);
  }
  local_3a0[0] = 0;
  local_398 = (void *)0x0;
  pvStack_390 = (void *)0x0;
  local_418[0] = tinyxml2::XMLNode::vftable;
  FUN_180102a40(local_418);
  if (local_408 != 0) {
    if (local_418 == *(undefined ****)(local_408 + 0x38)) {
      *(undefined ***)(local_408 + 0x38) = (*(undefined ****)(local_408 + 0x38))[10];
    }
    if (local_418 == *(undefined ****)(local_408 + 0x40)) {
      *(undefined ***)(local_408 + 0x40) = (*(undefined ****)(local_408 + 0x40))[9];
    }
    if (local_3d0 != 0) {
      *(longlong *)(local_3d0 + 0x50) = local_3c8;
    }
    if (local_3c8 != 0) {
      *(longlong *)(local_3c8 + 0x48) = local_3d0;
    }
    local_3c8 = 0;
    local_3d0 = 0;
    local_408 = 0;
  }
  if ((local_400 & 0x200) != 0) {
    operator_delete__(local_3f8);
  }
  local_400 = 0;
  local_3f8 = (void *)0x0;
  uStack_3f0 = 0;
LAB_1800e6d0f:
  fclose(_File);
  return pcVar14;
}

