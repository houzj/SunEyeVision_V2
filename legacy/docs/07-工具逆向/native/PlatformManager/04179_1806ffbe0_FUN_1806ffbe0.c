
void FUN_1806ffbe0(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined4 auStack_28 [2];
  undefined8 uStack_20;
  
  uStack_20 = 0xfffffffffffffffe;
  auStack_28[0] = 0;
  cVar3 = FUN_1807001e0(param_2);
  uVar5 = param_2[2];
  lVar1 = *param_2;
  if (cVar3 == '\0') {
    puVar2 = *(undefined8 **)(param_1[4] + uVar5 * 8);
    FUN_1806ff810(puVar2,auStack_28,param_2[3]);
    if (puVar2[1] == 0) {
      uVar5 = uVar5 & 0xfffffffffffffffe;
      lVar6 = param_1[5];
      FUN_1806ff730(puVar2,auStack_28,*(undefined8 *)*puVar2,(undefined8 *)*puVar2);
      if (puVar2[2] == 0) {
        free(*puVar2);
      }
      if (lVar6 == 0) {
        free(puVar2);
      }
      *(undefined8 *)(param_1[4] + 8 + uVar5 * 8) = 0;
      *(undefined8 *)(param_1[4] + uVar5 * 8) = 0;
    }
  }
  else {
    lVar6 = *(longlong *)(param_1[4] + uVar5 * 8);
    if (lVar6 == lVar1) {
      lVar6 = *(longlong *)(lVar6 + 0x18);
    }
    else {
      uVar4 = FUN_1806faed0(param_1,lVar1,*(undefined8 *)(lVar6 + 0x18));
      *(undefined8 *)(lVar6 + 0x18) = uVar4;
    }
    *(longlong *)(param_1[4] + uVar5 * 8) = lVar6;
  }
  FUN_1806fae10(param_1,lVar1);
  *param_1 = *param_1 + -1;
  if ((uVar5 == param_1[3]) && ((ulonglong)param_1[3] < (ulonglong)param_1[1])) {
    do {
      if (*(longlong *)(param_1[4] + param_1[3] * 8) != 0) {
        return;
      }
      uVar5 = param_1[3] + 1;
      param_1[3] = uVar5;
    } while (uVar5 < (ulonglong)param_1[1]);
  }
  return;
}

