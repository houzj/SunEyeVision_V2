
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

undefined4
FUN_1800e5890(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  FILE *_File;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  char *_Str1;
  undefined8 *puVar8;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined1 auStack_848 [32];
  undefined8 *******local_828;
  undefined8 *local_820;
  undefined8 *local_818;
  undefined1 local_808 [16];
  undefined8 local_7f8;
  undefined8 local_7f0;
  undefined8 local_7e8;
  undefined **local_7d8 [2];
  longlong local_7c8;
  uint local_7c0;
  void *local_7b8;
  undefined8 uStack_7b0;
  undefined8 *local_7a0;
  longlong local_790;
  longlong local_788;
  int local_76c;
  uint local_760 [2];
  void *local_758;
  void *pvStack_750;
  undefined1 *local_730;
  undefined1 local_728 [88];
  undefined **local_6d0;
  undefined1 *local_6c8;
  undefined1 local_6c0 [84];
  int local_66c;
  undefined8 local_668;
  undefined8 local_660;
  undefined8 local_658;
  undefined **local_650;
  undefined1 *local_648;
  undefined1 local_640 [84];
  int local_5ec;
  undefined8 local_5e8;
  undefined8 local_5e0;
  undefined8 local_5d8;
  undefined **local_5d0;
  undefined1 *local_5c8;
  undefined1 local_5c0 [84];
  int local_56c;
  undefined8 local_568;
  undefined8 local_560;
  undefined8 local_558;
  undefined **local_550;
  undefined1 *local_548;
  undefined1 local_540 [84];
  int local_4ec;
  undefined8 local_4e8;
  undefined8 local_4e0;
  undefined8 local_4d8;
  undefined1 local_4c8;
  undefined7 uStack_4c7;
  undefined8 local_4b8;
  ulonglong local_4b0;
  undefined8 local_4a8 [2];
  undefined8 local_498;
  ulonglong local_490;
  undefined8 *******local_488 [2];
  longlong local_478;
  ulonglong local_470;
  undefined2 local_468;
  undefined6 uStack_466;
  undefined8 local_458;
  ulonglong local_450;
  wchar_t local_448;
  undefined1 local_446 [1022];
  ulonglong local_48;
  
  local_7e8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_848;
  local_4b0 = 0xf;
  local_4b8 = 0;
  local_4c8 = 0;
  FUN_180006470(&local_4c8,param_2,0,0xffffffffffffffff);
  uVar4 = FUN_1800daaf0(&local_468,&local_4c8,DAT_1802a66c4 == 1);
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  FUN_1800c4210(&DAT_1802b3fe0,local_488,uVar4);
  if (7 < local_450) {
    operator_delete((void *)CONCAT62(uStack_466,local_468));
  }
  local_450 = 7;
  local_458 = 0;
  local_468 = 0;
  if (local_478 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar4 = FUN_18001db50();
      local_828 = (undefined8 *******)CONCAT44(local_828._4_4_,0x19);
      local_820 = param_2;
      FUN_180015b40(uVar4,4,"[%s@%d] Can not find config path for module %s",
                    "CQueryConfigParam::QueryModuleConfigParam");
    }
    uVar3 = 0xe0000302;
    goto LAB_1800e5ff8;
  }
  local_7f0 = 0xf;
  local_7f8 = 0;
  local_808[0] = 0;
  FUN_180006470(local_808,param_2,0,0xffffffffffffffff);
  FUN_1800daaf0(local_4a8,local_808,DAT_1802a66c4 == 1);
  local_448 = L'\0';
  memset(local_446,0,0x3fe);
  local_820 = local_4a8;
  if (7 < local_490) {
    local_820 = (undefined8 *)CONCAT62(local_4a8[0]._2_6_,(undefined2)local_4a8[0]);
  }
  local_828 = local_488;
  if (7 < local_470) {
    local_828 = local_488[0];
  }
  _snwprintf_s(&local_448,0x200,0xffffffffffffffff,L"%s/%s.xml");
  _File = _wfopen(&local_448,L"rb");
  if (_File != (FILE *)0x0) {
    FUN_1801043c0(local_7d8);
    FUN_1801047e0(local_7d8,_File);
    if (local_76c == 0) {
      for (; local_7a0 != (undefined8 *)0x0; local_7a0 = (undefined8 *)local_7a0[10]) {
        lVar6 = (**(code **)*local_7a0)(local_7a0);
        if (lVar6 != 0) {
          puVar5 = *(undefined8 **)(lVar6 + 0x38);
          uVar3 = extraout_XMM0_Da;
          goto joined_r0x0001800e5c42;
        }
      }
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        local_828 = (undefined8 *******)CONCAT44(local_828._4_4_,0x3c);
        FUN_180015b40(uVar4,4,"[%s@%d] Root element is null",
                      "CQueryConfigParam::QueryModuleConfigParam");
      }
      uVar3 = 0xe0000207;
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        puVar5 = (undefined8 *)FUN_1800dab80(&local_4c8,&local_448);
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        if (local_758 == pvStack_750) {
          puVar8 = (undefined8 *)&DAT_18021cf35;
        }
        else {
          puVar8 = (undefined8 *)FUN_1801022b0(local_760);
        }
        uVar4 = FUN_18001db50();
        local_828 = (undefined8 *******)CONCAT44(local_828._4_4_,0x34);
        local_820 = puVar8;
        local_818 = puVar5;
        FUN_180015b40(uVar4,4,"[%s@%d] Open xml failed, error=%s, file=%s",
                      "CQueryConfigParam::QueryModuleConfigParam");
        if (0xf < local_4b0) {
          operator_delete((void *)CONCAT71(uStack_4c7,local_4c8));
        }
      }
      uVar3 = 0xe0000204;
    }
    FUN_180104570(local_7d8);
    goto LAB_1800e5fbd;
  }
  uVar3 = 0xe0000201;
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    puVar5 = (undefined8 *)FUN_1800dab80(&local_4c8,&local_448);
    if (0xf < (ulonglong)puVar5[3]) {
      puVar5 = (undefined8 *)*puVar5;
    }
    uVar4 = FUN_18001db50();
    local_828 = (undefined8 *******)CONCAT44(local_828._4_4_,0x2b);
    local_820 = puVar5;
    FUN_180015b40(uVar4,4,"[%s@%d] Open file \'%s\' failed",
                  "CQueryConfigParam::QueryModuleConfigParam");
    if (0xf < local_4b0) {
      operator_delete((void *)CONCAT71(uStack_4c7,local_4c8));
    }
  }
  goto LAB_1800e5fc7;
joined_r0x0001800e5c42:
  if (puVar5 == (undefined8 *)0x0) goto LAB_1800e5cb2;
  plVar7 = (longlong *)(**(code **)*puVar5)(puVar5);
  uVar3 = extraout_XMM0_Da_00;
  if (plVar7 != (longlong *)0x0) {
    lVar6 = (**(code **)(*plVar7 + 0x30))(plVar7);
    _Str1 = (char *)0x0;
    uVar3 = extraout_XMM0_Da_01;
    if (lVar6 == 0) {
      _Str1 = (char *)FUN_1801022b0(plVar7 + 3);
      uVar3 = extraout_XMM0_Da_02;
    }
    if ((_Str1 == "Categorys") ||
       (iVar2 = strncmp(_Str1,"Categorys",0x7fffffff), uVar3 = extraout_XMM0_Da_03, iVar2 == 0)) {
      uVar3 = FUN_1800e7b70(uVar3,_File,param_3,param_4);
      goto LAB_1800e5cc0;
    }
  }
  puVar5 = (undefined8 *)puVar5[10];
  goto joined_r0x0001800e5c42;
LAB_1800e5cb2:
  uVar3 = FUN_1800e7130(uVar3,_File,param_3,param_4);
LAB_1800e5cc0:
  local_7d8[0] = tinyxml2::XMLDocument::vftable;
  FUN_180104680(local_7d8);
  local_550 = tinyxml2::MemPoolT<104>::vftable;
  while (local_4ec != 0) {
    local_4ec = local_4ec + -1;
    operator_delete(*(void **)(local_548 + (longlong)local_4ec * 8));
  }
  local_4e8 = 0;
  local_4e0 = 0;
  local_4d8 = 0;
  if (local_548 != local_540) {
    operator_delete__(local_548);
  }
  local_550 = tinyxml2::MemPool::vftable;
  local_5d0 = tinyxml2::MemPoolT<112>::vftable;
  while (local_56c != 0) {
    local_56c = local_56c + -1;
    operator_delete(*(void **)(local_5c8 + (longlong)local_56c * 8));
  }
  local_568 = 0;
  local_560 = 0;
  local_558 = 0;
  if (local_5c8 != local_5c0) {
    operator_delete__(local_5c8);
  }
  local_5d0 = tinyxml2::MemPool::vftable;
  local_650 = tinyxml2::MemPoolT<80>::vftable;
  while (local_5ec != 0) {
    local_5ec = local_5ec + -1;
    operator_delete(*(void **)(local_648 + (longlong)local_5ec * 8));
  }
  local_5e8 = 0;
  local_5e0 = 0;
  local_5d8 = 0;
  if (local_648 != local_640) {
    operator_delete__(local_648);
  }
  local_650 = tinyxml2::MemPool::vftable;
  local_6d0 = tinyxml2::MemPoolT<120>::vftable;
  while (local_66c != 0) {
    local_66c = local_66c + -1;
    operator_delete(*(void **)(local_6c8 + (longlong)local_66c * 8));
  }
  local_668 = 0;
  local_660 = 0;
  local_658 = 0;
  if (local_6c8 != local_6c0) {
    operator_delete__(local_6c8);
  }
  local_6d0 = tinyxml2::MemPool::vftable;
  if (local_730 != local_728) {
    operator_delete__(local_730);
  }
  if ((local_760[0] & 0x200) != 0) {
    operator_delete__(local_758);
  }
  local_760[0] = 0;
  local_758 = (void *)0x0;
  pvStack_750 = (void *)0x0;
  local_7d8[0] = tinyxml2::XMLNode::vftable;
  FUN_180102a40(local_7d8);
  if (local_7c8 != 0) {
    if (local_7d8 == *(undefined ****)(local_7c8 + 0x38)) {
      *(undefined ***)(local_7c8 + 0x38) = (*(undefined ****)(local_7c8 + 0x38))[10];
    }
    if (local_7d8 == *(undefined ****)(local_7c8 + 0x40)) {
      *(undefined ***)(local_7c8 + 0x40) = (*(undefined ****)(local_7c8 + 0x40))[9];
    }
    if (local_790 != 0) {
      *(longlong *)(local_790 + 0x50) = local_788;
    }
    if (local_788 != 0) {
      *(longlong *)(local_788 + 0x48) = local_790;
    }
    local_788 = 0;
    local_790 = 0;
    local_7c8 = 0;
  }
  if ((local_7c0 & 0x200) != 0) {
    operator_delete__(local_7b8);
  }
  local_7c0 = 0;
  local_7b8 = (void *)0x0;
  uStack_7b0 = 0;
LAB_1800e5fbd:
  fclose(_File);
LAB_1800e5fc7:
  if (7 < local_490) {
    operator_delete((void *)CONCAT62(local_4a8[0]._2_6_,(undefined2)local_4a8[0]));
  }
  local_490 = 7;
  local_498 = 0;
  local_4a8[0]._0_2_ = 0;
LAB_1800e5ff8:
  if (7 < local_470) {
    operator_delete(local_488[0]);
  }
  return uVar3;
}

