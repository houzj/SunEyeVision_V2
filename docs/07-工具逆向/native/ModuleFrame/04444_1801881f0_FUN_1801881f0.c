
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801881f0(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  void *pvVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong lVar11;
  ulonglong uVar12;
  undefined1 auStack_68 [32];
  undefined4 local_48 [2];
  longlong *local_40;
  longlong *local_38;
  ulonglong local_30;
  
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  plVar10 = (longlong *)(param_1 + 0x1e0);
  local_48[0] = 0;
  lVar1 = *(longlong *)(param_1 + 0x1d0);
  uVar8 = (ulonglong)*(int *)(lVar1 + -0xc);
  uVar12 = uVar8;
  if (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x1e8) - *plVar10 >> 3)) {
    do {
      FUN_180190460(param_1 + 0x138,&local_40,*plVar10 + uVar8 * 8);
      for (plVar2 = local_40; plVar2 != local_38; plVar2 = (longlong *)*plVar2) {
      }
      FUN_1801908e0(param_1 + 0x138,local_48);
      uVar7 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar7;
      uVar8 = (ulonglong)(int)uVar7;
    } while (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x1e8) - *plVar10 >> 3));
  }
  uVar8 = (ulonglong)*(int *)(lVar1 + -8);
  plVar2 = (longlong *)(param_1 + 0x1f8);
  uVar12 = uVar8;
  if (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x200) - *plVar2 >> 3)) {
    do {
      FUN_180190460(param_1 + 0x178,&local_40,*plVar2 + uVar8 * 8);
      for (plVar3 = local_40; plVar3 != local_38; plVar3 = (longlong *)*plVar3) {
      }
      FUN_180190740(param_1 + 0x178,local_48);
      uVar7 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar7;
      uVar8 = (ulonglong)(int)uVar7;
    } while (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x200) - *plVar2 >> 3));
  }
  uVar8 = (ulonglong)*(int *)(lVar1 + -4);
  plVar3 = (longlong *)(param_1 + 0x210);
  uVar12 = uVar8;
  if (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x218) - *plVar3 >> 4)) {
    do {
      FUN_180190f70(param_1 + 0x1b8,uVar8 * 0x10 + *plVar3);
      uVar7 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar7;
      uVar8 = (ulonglong)(int)uVar7;
    } while (uVar8 < (ulonglong)(*(longlong *)(param_1 + 0x218) - *plVar3 >> 4));
  }
  FUN_180193520(plVar10,(longlong)*(int *)(lVar1 + -0xc));
  FUN_180193520(plVar2,(longlong)*(int *)(lVar1 + -8));
  FUN_180193620(plVar3,(longlong)*(int *)(lVar1 + -4));
  puVar4 = *(undefined8 **)(param_1 + 0xe0);
  puVar9 = (undefined8 *)(*(longlong *)(param_1 + 0xd8) + (longlong)*(int *)(lVar1 + -0x1c) * 8);
  while (puVar9 != puVar4) {
    puVar5 = (undefined8 *)*puVar9;
    puVar9 = puVar9 + 1;
    if (puVar5 != (undefined8 *)0x0) {
      if (0xf < (ulonglong)puVar5[3]) {
        operator_delete((void *)*puVar5);
      }
      puVar5[3] = 0xf;
      puVar5[2] = 0;
      *(undefined1 *)puVar5 = 0;
      operator_delete(puVar5);
    }
  }
  plVar2 = *(longlong **)(param_1 + 0xf8);
  plVar10 = (longlong *)(*(longlong *)(param_1 + 0xf0) + (longlong)*(int *)(lVar1 + -0x18) * 8);
  while (plVar10 != plVar2) {
    puVar9 = (undefined8 *)*plVar10;
    plVar10 = plVar10 + 1;
    if (puVar9 != (undefined8 *)0x0) {
      (**(code **)*puVar9)(puVar9,1);
    }
  }
  puVar4 = *(undefined8 **)(param_1 + 0x110);
  puVar9 = (undefined8 *)(*(longlong *)(param_1 + 0x108) + (longlong)*(int *)(lVar1 + -0x14) * 8);
  while (puVar9 != puVar4) {
    pvVar6 = (void *)*puVar9;
    puVar9 = puVar9 + 1;
    if (pvVar6 != (void *)0x0) {
      FUN_180175880(pvVar6);
      operator_delete(pvVar6);
    }
  }
  uVar12 = (ulonglong)*(int *)(lVar1 + -0x10);
  plVar10 = (longlong *)(param_1 + 0x120);
  if (uVar12 < (ulonglong)(*(longlong *)(param_1 + 0x128) - *plVar10 >> 3)) {
    lVar11 = uVar12 * 8;
    do {
      operator_delete(*(void **)(lVar11 + *plVar10));
      uVar7 = (int)uVar12 + 1;
      uVar12 = (ulonglong)uVar7;
      lVar11 = lVar11 + 8;
    } while ((ulonglong)(longlong)(int)uVar7 <
             (ulonglong)(*(longlong *)(param_1 + 0x128) - *plVar10 >> 3));
  }
  FUN_180193120(param_1 + 0xd8,(longlong)*(int *)(lVar1 + -0x1c));
  FUN_180193320(param_1 + 0xf0,(longlong)*(int *)(lVar1 + -0x18));
  FUN_180193220(param_1 + 0x108,(longlong)*(int *)(lVar1 + -0x14));
  FUN_180193420(plVar10,(longlong)*(int *)(lVar1 + -0x10));
  *(longlong *)(param_1 + 0x1d0) = *(longlong *)(param_1 + 0x1d0) + -0x1c;
  return;
}

