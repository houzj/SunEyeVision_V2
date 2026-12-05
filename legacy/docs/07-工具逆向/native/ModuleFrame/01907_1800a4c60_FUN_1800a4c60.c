
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800a4c60(longlong param_1,longlong *param_2,undefined8 param_3)

{
  undefined4 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  void *pvVar4;
  ulonglong uVar5;
  char cVar6;
  int iVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 uVar10;
  undefined8 uVar11;
  longlong *plVar12;
  undefined1 auStack_1e8 [32];
  undefined4 local_1c8;
  undefined4 local_1c0;
  undefined8 local_1b8;
  undefined8 local_1b0;
  undefined1 *local_1a8;
  longlong *local_1a0;
  undefined8 *local_198;
  undefined8 local_188;
  undefined8 *local_180;
  undefined8 local_178;
  undefined8 local_170;
  longlong local_168 [2];
  undefined8 local_158;
  ulonglong local_150;
  void *local_148 [3];
  ulonglong local_130;
  void *local_128 [3];
  ulonglong local_110;
  void *local_108 [3];
  ulonglong local_f0;
  void *local_e8 [3];
  ulonglong local_d0;
  void *local_c8 [3];
  ulonglong local_b0;
  void *local_a8 [3];
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_170 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1e8;
  iVar7 = 0;
  local_180 = (undefined8 *)0x0;
  local_178 = 0;
  local_188 = param_3;
  local_180 = (undefined8 *)FUN_180070510();
  puVar2 = (undefined8 *)*param_2;
  puVar3 = (undefined8 *)*puVar2;
  do {
    if (puVar3 == puVar2) {
      FUN_180092660(&local_180,&local_188,*local_180,local_180);
      operator_delete(local_180);
      return iVar7;
    }
    uVar1 = *(undefined4 *)(puVar3 + 2);
    local_150 = 0xf;
    local_158 = 0;
    local_168[0]._0_1_ = 0;
    FUN_180006470(local_168,puVar3 + 3,0,0xffffffffffffffff);
    switch(uVar1) {
    case 1:
      iVar7 = FUN_180010450(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_a8,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x376;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_a8[0];
        uVar5 = local_90;
joined_r0x0001800a4f48:
        param_3 = local_188;
        if (0xf < uVar5) {
          operator_delete(pvVar4);
          param_3 = local_188;
        }
      }
      break;
    case 2:
      iVar7 = FUN_180010ab0(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_108,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x37a;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_108[0];
        uVar5 = local_f0;
        goto joined_r0x0001800a4f48;
      }
      break;
    case 3:
      iVar7 = FUN_1800117a0(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_c8,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x382;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_c8[0];
        uVar5 = local_b0;
        goto joined_r0x0001800a4f48;
      }
      break;
    case 4:
      iVar7 = FUN_180011f60(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_88,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x386;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_88[0];
        uVar5 = local_70;
        goto joined_r0x0001800a4f48;
      }
      break;
    case 5:
      iVar7 = FUN_180012600(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_e8,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x38a;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_e8[0];
        uVar5 = local_d0;
        goto joined_r0x0001800a4f48;
      }
      break;
    case 6:
      iVar7 = FUN_180012c70(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_128,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x38e;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_128[0];
        uVar5 = local_110;
        goto joined_r0x0001800a4f48;
      }
      break;
    case 7:
      iVar7 = FUN_180011140(param_1 + 0x128,local_168);
      cVar6 = FUN_18001dbc0(0);
      if (cVar6 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_68,iVar7);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = local_168;
        if (0xf < local_150) {
          plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        uVar10 = FUN_180006450(param_3);
        uVar11 = FUN_18001db50();
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x37e;
        local_1b0 = uVar10;
        local_1a8 = (undefined1 *)plVar12;
        local_1a0 = plVar9;
        FUN_180015b40(uVar11,0);
        pvVar4 = local_68[0];
        uVar5 = local_50;
        goto joined_r0x0001800a4f48;
      }
      break;
    default:
      iVar7 = -0x1fffffff;
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        puVar8 = (undefined8 *)FUN_18008f870(local_148,0xe0000001);
        if (0xf < (ulonglong)puVar8[3]) {
          puVar8 = (undefined8 *)*puVar8;
        }
        plVar9 = local_168;
        if (0xf < local_150) {
          plVar9 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        local_1b0 = FUN_180006450(local_188);
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,uVar1);
        local_1b8 = *(undefined8 *)(param_1 + 0xf8);
        local_1c0 = *(undefined4 *)(param_1 + 0x2c);
        local_1c8 = 0x392;
        local_1a0 = plVar9;
        local_198 = puVar8;
        FUN_180015b40(&DAT_1802b2230,4);
        if (0xf < local_130) {
          operator_delete(local_148[0]);
        }
      }
      goto LAB_1800a5402;
    }
    if (iVar7 != 0) {
      if (iVar7 == -0x1ffffcec) {
        cVar6 = FUN_18001dbc0(1);
        if (cVar6 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_128,0xe0000314);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar12 = local_168;
          if (0xf < local_150) {
            plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
          }
          uVar10 = FUN_180006450(param_3);
          uVar11 = FUN_18001db50();
          local_1b8 = *(undefined8 *)(param_1 + 0xf8);
          local_1c0 = *(undefined4 *)(param_1 + 0x2c);
          local_1c8 = 0x39a;
          local_1b0 = uVar10;
          local_1a8 = (undefined1 *)plVar12;
          local_1a0 = plVar9;
          FUN_180015b40(uVar11,1);
          pvVar4 = local_128[0];
          uVar5 = local_110;
joined_r0x0001800a5499:
          if (0xf < uVar5) {
            operator_delete(pvVar4);
          }
        }
      }
      else {
LAB_1800a5402:
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_148,iVar7);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar12 = local_168;
          if (0xf < local_150) {
            plVar12 = (longlong *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]);
          }
          uVar10 = FUN_180006450(local_188);
          uVar11 = FUN_18001db50();
          local_1b8 = *(undefined8 *)(param_1 + 0xf8);
          local_1c0 = *(undefined4 *)(param_1 + 0x2c);
          local_1c8 = 0x39e;
          local_1b0 = uVar10;
          local_1a8 = (undefined1 *)plVar12;
          local_1a0 = plVar9;
          FUN_180015b40(uVar11,4);
          pvVar4 = local_148[0];
          uVar5 = local_130;
          goto joined_r0x0001800a5499;
        }
      }
    }
    if (0xf < local_150) {
      operator_delete((void *)CONCAT71(local_168[0]._1_7_,(undefined1)local_168[0]));
    }
    puVar3 = (undefined8 *)*puVar3;
    param_3 = local_188;
  } while( true );
}

