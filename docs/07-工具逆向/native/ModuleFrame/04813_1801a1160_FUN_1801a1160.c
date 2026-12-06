
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801a1160(undefined8 *param_1,longlong *param_2)

{
  byte bVar1;
  byte *pbVar2;
  char cVar3;
  uint uVar4;
  longlong *plVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 *puVar9;
  int iVar10;
  undefined8 uVar11;
  ulonglong uVar12;
  undefined1 auStack_128 [32];
  undefined1 local_108 [8];
  byte *local_100;
  int local_f8;
  undefined8 local_e8;
  undefined8 uStack_e0;
  undefined1 *local_d8;
  undefined8 local_d0;
  undefined4 local_c8;
  undefined2 local_c4;
  undefined8 local_c0;
  undefined4 local_b8;
  undefined4 local_b4;
  undefined4 local_b0;
  undefined4 local_ac;
  undefined8 local_a8;
  undefined8 uStack_a0;
  undefined1 local_98 [16];
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  ulonglong local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  uVar12 = 0;
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  uVar7 = uVar12;
  uVar8 = uVar12;
LAB_1801a11c4:
  do {
    pbVar2 = (byte *)*param_1;
    uVar6 = uVar12;
    if (pbVar2 < (byte *)param_1[1]) {
      bVar1 = *pbVar2;
      uVar6 = (ulonglong)bVar1;
      if (0x7f < bVar1) goto LAB_1801a11e6;
      *(uint *)(param_1 + 4) = (uint)bVar1;
      *param_1 = pbVar2 + 1;
    }
    else {
LAB_1801a11e6:
      uVar4 = FUN_1801a6440(param_1,uVar6);
      uVar6 = (ulonglong)uVar4;
      *(uint *)(param_1 + 4) = uVar4;
    }
    iVar10 = (int)uVar6;
    if (iVar10 == 0) goto LAB_1801a1495;
    if (iVar10 == 0xc) {
      uVar11 = 1;
      goto LAB_1801a1497;
    }
    if (iVar10 == 0x10) {
      pbVar2 = (byte *)*param_1;
      uVar7 = uVar12;
      if ((pbVar2 < (byte *)param_1[1]) && (uVar7 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
        *param_1 = pbVar2 + 1;
      }
      else {
        uVar7 = FUN_1801a6560(param_1,uVar7);
        if ((longlong)uVar7 < 0) goto LAB_1801a1495;
      }
      uVar8 = (**(code **)(*plVar5 + 0x268))(plVar5,uVar7 & 0xffffffff);
      if (local_70 != 0) {
        puVar9 = &local_80;
        if (0xf < local_68) {
          puVar9 = (undefined1 *)CONCAT71(uStack_7f,local_80);
        }
        FUN_1801d8f80(local_108,puVar9,local_70 & 0xffffffff,0xffffffff);
        local_e8 = 0;
        uStack_e0 = 0;
        local_d8 = local_108;
        local_d0 = 0;
        local_c8 = 0;
        local_c4 = 0;
        local_c0 = 0x7fffffff;
        local_b8 = 0x4000000;
        local_b4 = 0x2000000;
        local_b0 = DAT_1802a6068;
        local_ac = DAT_1802a6068;
        local_a8 = 0;
        uStack_a0 = 0;
        FUN_1801a6d00(&local_e8);
        cVar3 = FUN_1801a1070(uVar7 & 0xffffffff,uVar8,param_2);
        if (cVar3 == '\0') {
          FUN_1801a5bd0(&local_e8);
          FUN_1801d9000(local_108);
          goto LAB_1801a1495;
        }
        local_70 = 0;
        puVar9 = &local_80;
        if (0xf < local_68) {
          puVar9 = (undefined1 *)CONCAT71(uStack_7f,local_80);
        }
        *puVar9 = 0;
        FUN_1801a5bd0(&local_e8);
        FUN_1801d9000(local_108);
      }
      goto LAB_1801a11c4;
    }
    if (iVar10 == 0x1a) {
      if ((int)uVar7 == 0) {
        local_48 = 0xf;
        local_50 = 0;
        local_60 = (undefined1)uVar7;
        pbVar2 = (byte *)*param_1;
        uVar6 = uVar12;
        if ((pbVar2 < (byte *)param_1[1]) && (uVar6 = (ulonglong)*pbVar2, *pbVar2 < 0x80)) {
          *param_1 = pbVar2 + 1;
LAB_1801a1274:
          uVar4 = (uint)uVar6;
          cVar3 = FUN_1801a6340(param_1,&local_60,uVar6 & 0xffffffff);
          if (cVar3 != '\0') {
            FUN_1801d8fe0(local_98,&local_80);
            FUN_1801a5b50(local_108,local_98);
            pbVar2 = local_100;
            if (local_f8 < 5) {
              FUN_1801a72e0(local_108,uVar6 & 0xffffffff);
            }
            else {
              while (0x7f < uVar4) {
                *pbVar2 = (byte)uVar6 | 0x80;
                uVar6 = uVar6 >> 7 & 0x1ffffff;
                pbVar2 = pbVar2 + 1;
                uVar4 = (uint)uVar6;
              }
              *pbVar2 = (byte)uVar6;
              iVar10 = ((int)pbVar2 + 1) - (int)local_100;
              local_100 = local_100 + iVar10;
              local_f8 = local_f8 - iVar10;
            }
            puVar9 = &local_60;
            if (0xf < local_48) {
              puVar9 = (undefined1 *)CONCAT71(uStack_5f,local_60);
            }
            FUN_1801a71c0(local_108,puVar9,local_50 & 0xffffffff);
            FUN_1801a5ca0(local_108);
            FUN_1801d9020(local_98);
            if (0xf < local_48) {
              operator_delete((void *)CONCAT71(uStack_5f,local_60));
            }
            goto LAB_1801a11c4;
          }
        }
        else {
          uVar6 = FUN_1801a6560(param_1,uVar6);
          if (-1 < (longlong)uVar6) goto LAB_1801a1274;
        }
        if (0xf < local_48) {
          operator_delete((void *)CONCAT71(uStack_5f,local_60));
        }
        goto LAB_1801a1495;
      }
      cVar3 = FUN_1801a1070(uVar7 & 0xffffffff,uVar8,param_2);
    }
    else {
      cVar3 = FUN_1801a2980(param_1,uVar6,0);
    }
    if (cVar3 == '\0') {
LAB_1801a1495:
      uVar11 = 0;
LAB_1801a1497:
      if (0xf < local_68) {
        operator_delete((void *)CONCAT71(uStack_7f,local_80));
      }
      return uVar11;
    }
  } while( true );
}

