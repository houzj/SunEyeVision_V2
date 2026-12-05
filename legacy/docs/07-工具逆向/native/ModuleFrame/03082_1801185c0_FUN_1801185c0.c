
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_1801185c0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  uint uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  ulonglong _Size;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  longlong *local_68;
  undefined8 *local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  *param_2 = 0;
  param_2[1] = 0;
  local_78 = 1;
  puVar4 = *(undefined8 **)(param_1 + 0x40);
  puVar5 = (undefined8 *)*puVar4;
  local_60 = param_2;
  while( true ) {
    if (puVar5 == puVar4) {
      return param_2;
    }
    puVar12 = (undefined8 *)FUN_18001ec50(puVar5[5],local_50);
    uVar6 = param_3[2];
    puVar13 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar13 = (undefined8 *)*param_3;
    }
    uVar7 = puVar12[2];
    if (0xf < (ulonglong)puVar12[3]) {
      puVar12 = (undefined8 *)*puVar12;
    }
    _Size = uVar6;
    if (uVar7 < uVar6) {
      _Size = uVar7;
    }
    if (_Size == 0) {
      uVar11 = 0;
    }
    else {
      uVar11 = memcmp(puVar12,puVar13,_Size);
    }
    if (uVar11 == 0) {
      if (uVar7 < uVar6) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar7 != uVar6);
      }
    }
    if (0xf < local_38) {
      operator_delete(local_50[0]);
    }
    if (uVar11 == 0) break;
    if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
      puVar12 = (undefined8 *)puVar5[2];
      if (*(char *)((longlong)puVar12 + 0x19) == '\0') {
        cVar3 = *(char *)((longlong)*puVar12 + 0x19);
        puVar5 = puVar12;
        puVar12 = (undefined8 *)*puVar12;
        while (cVar3 == '\0') {
          cVar3 = *(char *)((longlong)*puVar12 + 0x19);
          puVar5 = puVar12;
          puVar12 = (undefined8 *)*puVar12;
        }
      }
      else {
        cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar13 = (undefined8 *)puVar5[1];
        puVar12 = puVar5;
        while ((puVar5 = puVar13, cVar3 == '\0' && (puVar12 == (undefined8 *)puVar5[2]))) {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar13 = (undefined8 *)puVar5[1];
          puVar12 = puVar5;
        }
      }
    }
  }
  lVar8 = puVar5[6];
  uVar9 = puVar5[5];
  if (lVar8 != 0) {
    LOCK();
    *(int *)(lVar8 + 8) = *(int *)(lVar8 + 8) + 1;
    UNLOCK();
  }
  plVar10 = (longlong *)param_2[1];
  param_2[1] = lVar8;
  *param_2 = uVar9;
  if (plVar10 == (longlong *)0x0) {
    return param_2;
  }
  LOCK();
  plVar1 = plVar10 + 1;
  *(int *)plVar1 = (int)*plVar1 + -1;
  UNLOCK();
  if ((int)*plVar1 != 0) {
    return param_2;
  }
  local_68 = plVar10;
  (**(code **)*plVar10)(plVar10);
  LOCK();
  piVar2 = (int *)((longlong)plVar10 + 0xc);
  *piVar2 = *piVar2 + -1;
  UNLOCK();
  if (*piVar2 != 0) {
    return param_2;
  }
  (**(code **)(*local_68 + 8))();
  return param_2;
}

