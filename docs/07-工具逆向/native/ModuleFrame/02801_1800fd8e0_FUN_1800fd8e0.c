
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 * FUN_1800fd8e0(undefined4 *param_1,longlong *param_2,longlong *param_3)

{
  undefined4 uVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  char cVar5;
  uint uVar6;
  undefined4 *puVar7;
  longlong lVar8;
  undefined8 *_Dst;
  undefined8 *_Dst_00;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined4 *puVar12;
  undefined8 *puVar13;
  undefined4 *puVar14;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  undefined8 *local_70;
  undefined8 *local_68;
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  puVar7 = operator_new(0x18);
  puVar12 = (undefined4 *)0x0;
  puVar14 = puVar12;
  if (puVar7 != (undefined4 *)0x0) {
    *puVar7 = 0xffffffff;
    *(undefined8 *)(puVar7 + 1) = 0;
    *(undefined8 *)(puVar7 + 4) = 0;
    puVar14 = puVar7;
  }
  *param_2 = (longlong)puVar14;
  *puVar14 = *param_1;
  *(undefined4 *)(*param_2 + 4) = 0;
  *(undefined4 *)(*param_2 + 8) = 2;
  lVar8 = (**(code **)(param_1 + 4))(*param_2);
  *param_3 = lVar8;
  if (lVar8 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18001db50();
      local_88 = 0x6c;
      FUN_180015b40(uVar9,4,"[%s@%d] User implemented create module function return null",
                    "CUserModuleImplData::Clone");
    }
    puVar12 = (undefined4 *)0xe0000318;
    if (*(uint *)(*param_2 + 4) != 0) {
      puVar12 = (undefined4 *)(ulonglong)*(uint *)(*param_2 + 4);
    }
  }
  else {
    local_68 = (undefined8 *)0x0;
    local_70 = (undefined8 *)0x0;
    _Dst = operator_new(0x611a8);
    local_68 = _Dst;
    _Dst_00 = operator_new(0x61198);
    local_70 = _Dst_00;
    memset(_Dst,0,0x611a8);
    memset(_Dst_00,0,0x61198);
    uVar6 = (**(code **)(**(longlong **)(param_1 + 2) + 0x28))(*(longlong **)(param_1 + 2),_Dst);
    if ((uVar6 == 0) || (uVar6 == 0xe0000019)) {
      lVar8 = 0xc22;
      puVar13 = _Dst;
      puVar4 = _Dst_00;
      do {
        puVar11 = puVar4;
        puVar10 = puVar13;
        uVar9 = puVar10[1];
        *puVar11 = *puVar10;
        puVar11[1] = uVar9;
        uVar9 = puVar10[3];
        puVar11[2] = puVar10[2];
        puVar11[3] = uVar9;
        uVar9 = puVar10[5];
        puVar11[4] = puVar10[4];
        puVar11[5] = uVar9;
        uVar9 = puVar10[7];
        puVar11[6] = puVar10[6];
        puVar11[7] = uVar9;
        uVar9 = puVar10[9];
        puVar11[8] = puVar10[8];
        puVar11[9] = uVar9;
        uVar9 = puVar10[0xb];
        puVar11[10] = puVar10[10];
        puVar11[0xb] = uVar9;
        uVar9 = puVar10[0xd];
        puVar11[0xc] = puVar10[0xc];
        puVar11[0xd] = uVar9;
        uVar1 = *(undefined4 *)((longlong)puVar10 + 0x74);
        uVar2 = *(undefined4 *)(puVar10 + 0xf);
        uVar3 = *(undefined4 *)((longlong)puVar10 + 0x7c);
        *(undefined4 *)(puVar11 + 0xe) = *(undefined4 *)(puVar10 + 0xe);
        *(undefined4 *)((longlong)puVar11 + 0x74) = uVar1;
        *(undefined4 *)(puVar11 + 0xf) = uVar2;
        *(undefined4 *)((longlong)puVar11 + 0x7c) = uVar3;
        lVar8 = lVar8 + -1;
        puVar13 = puVar10 + 0x10;
        puVar4 = puVar11 + 0x10;
      } while (lVar8 != 0);
      uVar1 = *(undefined4 *)((longlong)puVar10 + 0x84);
      uVar2 = *(undefined4 *)(puVar10 + 0x11);
      uVar3 = *(undefined4 *)((longlong)puVar10 + 0x8c);
      *(undefined4 *)(puVar11 + 0x10) = *(undefined4 *)(puVar10 + 0x10);
      *(undefined4 *)((longlong)puVar11 + 0x84) = uVar1;
      *(undefined4 *)(puVar11 + 0x11) = uVar2;
      *(undefined4 *)((longlong)puVar11 + 0x8c) = uVar3;
      puVar11[0x12] = puVar10[0x12];
      if ((DAT_1802b4580 & 1) == 0) {
        DAT_1802b4580 = DAT_1802b4580 | 1;
        DAT_1802b45a0 = 0xf;
        _DAT_1802b4598 = 0;
        DAT_1802b4588._0_1_ = 0;
        FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
        atexit(FUN_180203600);
      }
      puVar13 = &DAT_1802b4588;
      if (0xf < DAT_1802b45a0) {
        puVar13 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
      }
      _Dst_00[0xc21b] = puVar13;
      uVar6 = (**(code **)(*(longlong *)*param_3 + 0x30))((longlong *)*param_3,_Dst_00);
      if (((uVar6 != 0) && (uVar6 != 0xe0000019)) && (cVar5 = FUN_18001dbc0(4), cVar5 != '\0')) {
        local_80 = (undefined8 *)FUN_18008f870(local_58,uVar6);
        if (0xf < (ulonglong)local_80[3]) {
          local_80 = (undefined8 *)*local_80;
        }
        uVar9 = FUN_18001db50();
        local_88 = 0x4d;
        FUN_180015b40(uVar9,4,
                      "[%s@%d] Call #LoadModuleData# data interface in user module, but it returns error, code=%s"
                      ,"CUserModuleImplData::Clone");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
      if (_Dst[0xc223] != 0) {
        cVar5 = FUN_18001dbc0(0);
        if (cVar5 != '\0') {
          uVar9 = FUN_18001db50();
          local_88 = 0x52;
          FUN_180015b40(uVar9,0,"[%s@%d] Notify saving module data has finished",
                        "CUserModuleImplData::Clone");
        }
        (*(code *)_Dst[0xc223])(_Dst[0xc224]);
      }
    }
    else {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        local_80 = (undefined8 *)FUN_18008f870(local_58,uVar6);
        if (0xf < (ulonglong)local_80[3]) {
          local_80 = (undefined8 *)*local_80;
        }
        uVar9 = FUN_18001db50();
        local_88 = 0x44;
        FUN_180015b40(uVar9,4,
                      "[%s@%d] Call #SaveModuleData# data interface in user module, but it returns error, code=%s"
                      ,"CUserModuleImplData::Clone");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
    }
    if (_Dst != (undefined8 *)0x0) {
      operator_delete(_Dst);
    }
    if (_Dst_00 != (undefined8 *)0x0) {
      operator_delete(_Dst_00);
    }
    if ((uVar6 != 0) && (uVar6 != 0xe0000019)) {
      puVar12 = (undefined4 *)(ulonglong)uVar6;
    }
  }
  return puVar12;
}

