
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800dfdc0(longlong param_1,longlong *param_2,undefined4 param_3,undefined8 *param_4)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  longlong *plVar7;
  ulonglong uVar8;
  uint uVar9;
  uint uVar10;
  undefined8 uVar11;
  longlong lVar12;
  undefined1 *puVar13;
  undefined8 **ppuVar14;
  undefined8 *_Buf1;
  undefined8 *puVar15;
  ulonglong uVar16;
  undefined1 auStack_108 [32];
  longlong local_e8;
  longlong *local_d8;
  longlong *local_d0;
  undefined4 local_c8;
  undefined8 *local_c0;
  undefined4 local_b8;
  undefined4 local_b0 [2];
  longlong *local_a8;
  longlong local_a0;
  undefined8 *local_98;
  longlong local_90;
  longlong *local_88;
  undefined4 local_80;
  undefined8 *local_78;
  undefined8 local_70;
  longlong *local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  ulonglong local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_70 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_80 = 0;
  *param_4 = 0;
  param_4[1] = 0;
  param_4[2] = 0;
  param_4[3] = 0;
  param_4[4] = 0;
  *(undefined4 *)param_4 = *(undefined4 *)(*param_2 + 0x2c);
  uVar4 = *(undefined4 *)(*param_2 + 0x2c);
  local_b8 = param_3;
  local_a8 = param_2;
  local_68 = param_2;
  uVar11 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  local_e8 = (longlong)param_4 + 0xc;
  FUN_1800ca2f0(uVar11,uVar4,(longlong)param_4 + 0x14,param_4 + 2);
  plVar7 = local_a8;
  switch(*(undefined4 *)(*local_a8 + 0x84)) {
  case 0:
  case 5:
    *(undefined4 *)((longlong)param_4 + 4) = 0;
    break;
  case 1:
  case 2:
    *(undefined4 *)((longlong)param_4 + 4) = 2;
    break;
  case 3:
    *(undefined4 *)((longlong)param_4 + 4) = 1;
    break;
  case 4:
    *(undefined4 *)((longlong)param_4 + 4) = 3;
  }
  local_c8 = 1;
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  FUN_180006300(&local_60,"ModuStatus",10);
  uVar4 = *(undefined4 *)(*plVar7 + 0x2c);
  lVar12 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  local_b0[0] = uVar4;
  FUN_18009ac40(lVar12 + 8,&local_a0,local_b0);
  if (local_a0 == *(longlong *)(lVar12 + 8)) goto LAB_1800e00d8;
  FUN_1800cb190(lVar12,&local_d8,uVar4);
  uVar8 = local_50;
  if (local_d8 != (longlong *)0x0) {
    puVar5 = (undefined8 *)*local_d8;
    puVar15 = (undefined8 *)puVar5[1];
    local_c0 = puVar5;
    uVar10 = 0;
    cVar3 = *(char *)((longlong)puVar15 + 0x19);
    while (cVar3 == '\0') {
      _Buf1 = puVar15 + 4;
      puVar13 = &local_60;
      if (0xf < local_48) {
        puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
      }
      uVar6 = puVar15[6];
      if (0xf < (ulonglong)puVar15[7]) {
        _Buf1 = (undefined8 *)*_Buf1;
      }
      uVar16 = uVar8;
      if (uVar6 < uVar8) {
        uVar16 = uVar6;
      }
      uVar9 = uVar10;
      if (uVar16 != 0) {
        uVar9 = memcmp(_Buf1,puVar13,uVar16);
      }
      if (uVar9 == 0) {
        if (uVar6 < uVar8) {
          uVar9 = 0xffffffff;
        }
        else {
          uVar9 = (uint)(uVar6 != uVar8);
        }
      }
      if ((int)uVar9 < 0) {
        puVar15 = (undefined8 *)puVar15[2];
      }
      else {
        local_c0 = puVar15;
        puVar15 = (undefined8 *)*puVar15;
      }
      cVar3 = *(char *)((longlong)puVar15 + 0x19);
    }
    if (local_c0 == puVar5) {
LAB_1800e0021:
      local_98 = puVar5;
      ppuVar14 = &local_98;
    }
    else {
      puVar15 = local_c0 + 4;
      uVar6 = local_c0[6];
      if (0xf < (ulonglong)local_c0[7]) {
        puVar15 = (undefined8 *)*puVar15;
      }
      puVar13 = &local_60;
      if (0xf < local_48) {
        puVar13 = (undefined1 *)CONCAT71(uStack_5f,local_60);
      }
      uVar16 = uVar6;
      if (uVar8 < uVar6) {
        uVar16 = uVar8;
      }
      if (uVar16 != 0) {
        uVar10 = memcmp(puVar13,puVar15,uVar16);
      }
      if (uVar10 == 0) {
        if (uVar8 < uVar6) {
          uVar10 = 0xffffffff;
        }
        else {
          uVar10 = (uint)(uVar8 != uVar6);
        }
      }
      if ((int)uVar10 < 0) goto LAB_1800e0021;
      ppuVar14 = &local_c0;
    }
    local_78 = *ppuVar14;
    if (local_78 != puVar5) {
      FUN_1800f7840(local_d8,&local_90,&local_60);
      if (((local_90 != 0) && (lVar12 = *(longlong *)(local_90 + 0x10), lVar12 != 0)) &&
         (0 < *(int *)(lVar12 + 0x68))) {
        local_c8 = *(undefined4 *)(*(longlong *)(lVar12 + 0x70) + 8);
      }
      if (local_88 != (longlong *)0x0) {
        LOCK();
        plVar7 = local_88 + 1;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)*plVar7 == 0) {
          (**(code **)*local_88)(local_88);
          LOCK();
          piVar1 = (int *)((longlong)local_88 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_88 + 8))(local_88);
          }
        }
      }
    }
  }
  plVar7 = local_d0;
  if (local_d0 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_d0 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*local_d0)(local_d0);
      LOCK();
      piVar1 = (int *)((longlong)plVar7 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_d0 + 8))();
      }
    }
  }
LAB_1800e00d8:
  if (0xf < local_48) {
    operator_delete((void *)CONCAT71(uStack_5f,local_60));
  }
  *(undefined4 *)(param_4 + 1) = local_c8;
  *(char *)(param_4 + 3) = (char)local_b8;
  plVar7 = (longlong *)local_a8[1];
  if (plVar7 != (longlong *)0x0) {
    LOCK();
    plVar2 = plVar7 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plVar7)(plVar7);
      LOCK();
      piVar1 = (int *)((longlong)plVar7 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar7 + 8))(plVar7);
      }
    }
  }
  return;
}

