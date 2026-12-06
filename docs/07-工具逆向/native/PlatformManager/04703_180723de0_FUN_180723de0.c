
void FUN_180723de0(longlong param_1,longlong *param_2,undefined8 param_3)

{
  char *pcVar1;
  longlong lVar2;
  char cVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  uint uVar10;
  ulonglong uVar11;
  undefined1 auStack_40 [16];
  longlong lStack_30;
  longlong lStack_28;
  undefined8 uStack_20;
  
  plVar4 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,auStack_40);
  lVar2 = *plVar4;
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  plVar4 = *(longlong **)(lVar2 + 8);
  uVar9 = 0;
  uVar10 = 0;
  uVar8 = uVar9;
  if (UNK_180772c00 != '\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      pcVar1 = &UNK_180772c01 + uVar7;
      uVar8 = uVar7 + 1;
      uVar7 = uVar7 + 1;
    } while (*pcVar1 != '\0');
  }
  uVar7 = plVar4[2];
  if (0xf < (ulonglong)plVar4[3]) {
    plVar4 = (longlong *)*plVar4;
  }
  uVar11 = uVar8;
  if (uVar7 < uVar8) {
    uVar11 = uVar7;
  }
  if (uVar11 != 0) {
    uVar10 = func_0x00018074660a(plVar4);
  }
  if (uVar10 == 0) {
    if (uVar7 < uVar8) {
      uVar10 = 0xffffffff;
    }
    else {
      uVar10 = (uint)(uVar7 != uVar8);
    }
  }
  if (((uVar10 != 0) || (*(char *)(param_1 + 9) == '\0')) ||
     (cVar3 = FUN_1807240e0(param_1,param_2,param_3), cVar3 == '\0')) {
    lStack_30 = 0;
    lStack_28 = 0;
    uStack_20 = 0;
    (**(code **)(*plVar5 + 0x78))(plVar5,param_2,&lStack_30);
    if (*(char *)(param_1 + 8) != '\0') {
      FUN_18071eb30(lStack_30,lStack_28,lStack_28 - lStack_30 >> 3,0);
    }
    uVar8 = uVar9;
    if (lStack_28 - lStack_30 >> 3 != 0) {
      do {
        FUN_180724610(param_1,param_2,plVar5,*(undefined8 *)(uVar9 + lStack_30),param_3);
        uVar10 = (int)uVar8 + 1;
        uVar9 = uVar9 + 8;
        uVar8 = (ulonglong)uVar10;
      } while ((ulonglong)(longlong)(int)uVar10 < (ulonglong)(lStack_28 - lStack_30 >> 3));
    }
    if (*(char *)(param_1 + 7) == '\0') {
      uVar6 = (**(code **)(*plVar5 + 8))(plVar5,param_2);
      FUN_180725b70(param_1,uVar6,param_3);
    }
    if (lStack_30 != 0) {
      func_0x000180745cac(lStack_30);
    }
  }
  return;
}

