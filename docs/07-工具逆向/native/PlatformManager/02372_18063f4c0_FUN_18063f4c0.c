
void FUN_18063f4c0(longlong param_1,longlong param_2,undefined8 *param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong lStack_98;
  longlong lStack_90;
  undefined4 uStack_88;
  undefined4 uStack_84;
  undefined4 uStack_80;
  undefined4 uStack_7c;
  undefined4 uStack_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined4 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  
  lVar2 = *(longlong *)(param_2 + 0x18) +
          SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(*(longlong *)(param_2 + 0x18)),8);
  lVar2 = (lVar2 >> 0x17) - (lVar2 >> 0x3f);
  if (lVar2 != *(longlong *)(param_1 + 0x70)) {
    if (*(int *)(param_1 + 0x48) == 0) {
      lStack_90 = lVar2;
      _localtime64_s(&uStack_88,&lStack_90);
    }
    else {
      lStack_98 = lVar2;
      _gmtime64_s(&uStack_60,&lStack_98);
      uStack_88 = uStack_60;
      uStack_84 = uStack_5c;
      uStack_80 = uStack_58;
      uStack_7c = uStack_54;
      uStack_78 = uStack_50;
      uStack_74 = uStack_4c;
      uStack_70 = uStack_48;
      uStack_6c = uStack_44;
      uStack_68 = uStack_40;
    }
    *(undefined4 *)(param_1 + 0x4c) = uStack_88;
    *(undefined4 *)(param_1 + 0x50) = uStack_84;
    *(undefined4 *)(param_1 + 0x54) = uStack_80;
    *(undefined4 *)(param_1 + 0x58) = uStack_7c;
    *(undefined4 *)(param_1 + 0x5c) = uStack_78;
    *(undefined4 *)(param_1 + 0x60) = uStack_74;
    *(undefined4 *)(param_1 + 100) = uStack_70;
    *(undefined4 *)(param_1 + 0x68) = uStack_6c;
    *(undefined4 *)(param_1 + 0x6c) = uStack_68;
    *(longlong *)(param_1 + 0x70) = lVar2;
  }
  puVar3 = *(undefined8 **)(param_1 + 0x78);
  uVar5 = 0;
  uVar4 = (ulonglong)((longlong)*(undefined8 **)(param_1 + 0x80) + (7 - (longlong)puVar3)) >> 3;
  if (*(undefined8 **)(param_1 + 0x80) < puVar3) {
    uVar4 = uVar5;
  }
  if (uVar4 != 0) {
    do {
      (**(code **)(*(longlong *)*puVar3 + 8))((longlong *)*puVar3,param_2,param_1 + 0x4c,param_3);
      uVar5 = uVar5 + 1;
      puVar3 = puVar3 + 1;
    } while (uVar5 != uVar4);
  }
  if (*(ulonglong *)(param_1 + 0x40) < 0x10) {
    lVar2 = param_1 + 0x28;
  }
  else {
    lVar2 = *(longlong *)(param_1 + 0x28);
  }
  if (lVar2 != 0) {
    lVar1 = lVar2 + *(longlong *)(param_1 + 0x38);
    uVar4 = (param_3[2] - lVar2) + lVar1;
    if ((ulonglong)param_3[3] < uVar4) {
      (**(code **)*param_3)(param_3,uVar4);
    }
    memmove(param_3[1] + param_3[2],lVar2,lVar1 - lVar2);
    param_3[2] = uVar4;
  }
  return;
}

