
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800e07a0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  void *pvVar1;
  ulonglong uVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong *plVar11;
  undefined1 auStack_1d8 [32];
  undefined4 local_1b8;
  undefined4 local_1b0;
  undefined8 local_1a8;
  undefined8 local_1a0;
  undefined8 local_198;
  undefined1 *local_190;
  longlong *local_188;
  undefined8 *local_180;
  undefined8 local_178;
  int local_170;
  undefined8 local_168;
  longlong local_160 [2];
  undefined8 local_150;
  ulonglong local_148;
  void *local_140 [3];
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_168 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1d8;
  param_2 = (longlong *)*param_2;
  plVar10 = (longlong *)*param_2;
  local_178 = param_3;
  if (plVar10 == param_2) {
    iVar5 = 0;
  }
  else {
    do {
      lVar3 = plVar10[2];
      local_148 = 0xf;
      local_150 = 0;
      local_160[0]._0_1_ = 0;
      FUN_180006470(local_160,plVar10 + 3,0,0xffffffffffffffff);
      switch((int)lVar3) {
      case 1:
        iVar5 = FUN_180010450(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_60,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x41c;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_60[0];
          uVar2 = local_48;
joined_r0x0001800e0aa2:
          param_3 = local_178;
          if (0xf < uVar2) {
            operator_delete(pvVar1);
            param_3 = local_178;
          }
        }
        break;
      case 2:
        iVar5 = FUN_180010ab0(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_120,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x420;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_120[0];
          uVar2 = local_108;
          goto joined_r0x0001800e0aa2;
        }
        break;
      case 3:
        iVar5 = FUN_1800117a0(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_c0,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x428;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_c0[0];
          uVar2 = local_a8;
          goto joined_r0x0001800e0aa2;
        }
        break;
      case 4:
        iVar5 = FUN_180011f60(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_100,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x42c;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_100[0];
          uVar2 = local_e8;
          goto joined_r0x0001800e0aa2;
        }
        break;
      case 5:
        iVar5 = FUN_180012600(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_e0,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x430;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_e0[0];
          uVar2 = local_c8;
          goto joined_r0x0001800e0aa2;
        }
        break;
      case 6:
        iVar5 = FUN_180012c70(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_a0,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x434;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_a0[0];
          uVar2 = local_88;
          goto joined_r0x0001800e0aa2;
        }
        break;
      case 7:
        iVar5 = FUN_180011140(param_1,local_160);
        cVar4 = FUN_18001dbc0(0);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_80,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
          }
          uVar6 = FUN_180006450(local_178);
          uVar7 = FUN_18001db50();
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x424;
          local_198 = uVar6;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(uVar7,0);
          pvVar1 = local_80[0];
          uVar2 = local_68;
          goto joined_r0x0001800e0aa2;
        }
        break;
      default:
        local_170 = -0x1fffffff;
        cVar4 = FUN_18001dbc0(4);
        iVar5 = local_170;
        if (cVar4 != '\0') {
          puVar8 = (undefined8 *)FUN_18008f870(local_140,0xe0000001);
          if (0xf < (ulonglong)puVar8[3]) {
            puVar8 = (undefined8 *)*puVar8;
          }
          plVar9 = local_160;
          if (0xf < local_148) {
            plVar9 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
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
          local_198 = FUN_180006450(param_3);
          local_190 = (undefined1 *)CONCAT44(local_190._4_4_,(int)lVar3);
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x438;
          local_188 = plVar9;
          local_180 = puVar8;
          FUN_180015b40(&DAT_1802b2230,4);
          iVar5 = local_170;
          if (0xf < local_128) {
            operator_delete(local_140[0]);
            iVar5 = local_170;
          }
        }
        goto LAB_1800e0f06;
      }
      if (iVar5 != 0) {
LAB_1800e0f06:
        cVar4 = FUN_18001dbc0(1);
        if (cVar4 != '\0') {
          plVar9 = (longlong *)FUN_18008f870(local_140,iVar5);
          if (0xf < (ulonglong)plVar9[3]) {
            plVar9 = (longlong *)*plVar9;
          }
          plVar11 = local_160;
          if (0xf < local_148) {
            plVar11 = (longlong *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]);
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
          local_198 = FUN_180006450(param_3);
          local_1a0 = *(undefined8 *)(param_1 + 0x198);
          local_1a8 = *(undefined8 *)(param_1 + 0x1a0);
          local_1b0 = *(undefined4 *)(param_1 + 0x50);
          local_1b8 = 0x43e;
          local_190 = (undefined1 *)plVar11;
          local_188 = plVar9;
          FUN_180015b40(&DAT_1802b2230,1);
          if (0xf < local_128) {
            operator_delete(local_140[0]);
          }
        }
      }
      if (0xf < local_148) {
        operator_delete((void *)CONCAT71(local_160[0]._1_7_,(undefined1)local_160[0]));
      }
      plVar10 = (longlong *)*plVar10;
    } while (plVar10 != param_2);
  }
  return iVar5;
}

