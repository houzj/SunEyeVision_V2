
void FUN_1806ce4f0(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined4 auStack_28 [2];
  undefined8 *puStack_20;
  
  puVar3 = (undefined8 *)FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_3 + 8));
  if (-puVar3[2] - 1 < 2) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = puVar3[2] + 1;
  if (uVar1 == 0xffffffffffffffff) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  if ((ulonglong)puVar3[3] < uVar1) {
    FUN_180578230(puVar3,uVar1);
    if (uVar1 == 0) goto code_r0x0001806ce5c9;
  }
  else if (uVar1 == 0) {
    puVar3[2] = 0;
    if ((ulonglong)puVar3[3] < 0x10) {
      *(undefined1 *)puVar3 = 0;
    }
    else {
      *(undefined1 *)*puVar3 = 0;
    }
    goto code_r0x0001806ce5c9;
  }
  puVar4 = puVar3;
  if (0xf < (ulonglong)puVar3[3]) {
    puVar4 = (undefined8 *)*puVar3;
  }
  *(undefined1 *)((longlong)puVar4 + puVar3[2]) = 0x2e;
  puVar3[2] = uVar1;
  puVar4 = puVar3;
  if (0xf < (ulonglong)puVar3[3]) {
    puVar4 = (undefined8 *)*puVar3;
  }
  *(undefined1 *)((longlong)puVar4 + uVar1) = 0;
code_r0x0001806ce5c9:
  FUN_180581d00(puVar3,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_1806de590(param_1,*(undefined8 *)(param_2 + 0x18),puVar3,param_2);
  uVar5 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[1] = puVar3;
  param_4[2] = param_3;
  *param_4 = uVar5;
  *(undefined4 *)((longlong)param_4 + 0x1c) = 0;
  param_4[4] = 0;
  if ((*(uint *)(param_2 + 0x10) >> 1 & 1) == 0) {
    param_4[5] = 0;
  }
  else {
    lVar6 = *(longlong *)(param_2 + 0x20);
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(lRam000000018085cec0 + 0x20);
    }
    FUN_1806c1730(param_1,puVar3,puVar3,lVar6,param_4);
  }
  auStack_28[0] = 3;
  puStack_20 = param_4;
  FUN_1806c96c0(param_1,param_4[1],param_3,*param_4,param_2,auStack_28);
  return;
}

