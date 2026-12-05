
void FUN_18017c230(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined4 local_28 [2];
  undefined8 *puStack_20;
  
  puVar3 = (undefined8 *)FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_3 + 8));
  if (-puVar3[2] - 1 < 2) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = puVar3[2] + 1;
  if (uVar1 == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  if ((ulonglong)puVar3[3] < uVar1) {
    FUN_180006770(puVar3,uVar1);
    if (uVar1 == 0) goto LAB_18017c309;
  }
  else if (uVar1 == 0) {
    puVar3[2] = 0;
    if ((ulonglong)puVar3[3] < 0x10) {
      *(undefined1 *)puVar3 = 0;
    }
    else {
      *(undefined1 *)*puVar3 = 0;
    }
    goto LAB_18017c309;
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
LAB_18017c309:
  FUN_18001f7a0(puVar3,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),puVar3,param_2);
  uVar5 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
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
      lVar6 = *(longlong *)(DAT_1802b1678 + 0x20);
    }
    FUN_18016f940(param_1,puVar3,puVar3,lVar6,param_4);
  }
  local_28[0] = 3;
  puStack_20 = param_4;
  FUN_180177400(param_1,param_4[1],param_3,*param_4,param_2,local_28);
  return;
}

