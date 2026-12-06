
void FUN_18017c070(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined4 local_28 [2];
  undefined8 *puStack_20;
  
  uVar3 = FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[2] = param_3;
  *param_4 = uVar3;
  puVar4 = (undefined8 *)FUN_180177f80(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_3 + 8));
  if (-puVar4[2] - 1 < 2) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  uVar1 = puVar4[2] + 1;
  if (uVar1 == 0xffffffffffffffff) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  if ((ulonglong)puVar4[3] < uVar1) {
    FUN_180006770(puVar4,uVar1);
    if (uVar1 == 0) goto LAB_18017c15d;
  }
  else if (uVar1 == 0) {
    puVar4[2] = 0;
    if ((ulonglong)puVar4[3] < 0x10) {
      *(undefined1 *)puVar4 = 0;
    }
    else {
      *(undefined1 *)*puVar4 = 0;
    }
    goto LAB_18017c15d;
  }
  puVar5 = puVar4;
  if (0xf < (ulonglong)puVar4[3]) {
    puVar5 = (undefined8 *)*puVar4;
  }
  *(undefined1 *)((longlong)puVar5 + puVar4[2]) = 0x2e;
  puVar4[2] = uVar1;
  puVar5 = puVar4;
  if (0xf < (ulonglong)puVar4[3]) {
    puVar5 = (undefined8 *)*puVar4;
  }
  *(undefined1 *)((longlong)puVar5 + uVar1) = 0;
LAB_18017c15d:
  FUN_18001f7a0(puVar4,*param_4,0,0xffffffffffffffff);
  param_4[1] = puVar4;
  FUN_18018c2d0(param_1,*(undefined8 *)(param_2 + 0x18),puVar4,param_2);
  param_4[3] = 0;
  param_4[4] = 0;
  if ((*(uint *)(param_2 + 0x10) >> 3 & 1) == 0) {
    param_4[5] = 0;
  }
  else {
    lVar6 = *(longlong *)(param_2 + 0x30);
    if (lVar6 == 0) {
      lVar6 = *(longlong *)(DAT_1802b16f8 + 0x30);
    }
    FUN_18016f7e0(param_1,param_4[1],param_4[1],lVar6,param_4);
  }
  *(undefined1 *)(param_4 + 6) = *(undefined1 *)(param_2 + 0x38);
  *(undefined1 *)((longlong)param_4 + 0x31) = *(undefined1 *)(param_2 + 0x39);
  local_28[0] = 7;
  puStack_20 = param_4;
  FUN_180177400(param_1,param_4[1],param_3,*param_4,param_2,local_28);
  return;
}

