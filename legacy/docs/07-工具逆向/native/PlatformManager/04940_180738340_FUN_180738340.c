
undefined4 FUN_180738340(longlong param_1)

{
  byte *pbVar1;
  byte bVar2;
  uint uVar3;
  undefined4 uVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  
  if ((*(int *)(param_1 + 0x10108) != 0) && (uVar6 = 0, *(int *)(param_1 + 0xd4) != 0)) {
    do {
      uVar7 = *(undefined8 *)(param_1 + 0x10138);
      bVar2 = func_0x000180735a50(param_1 + 0x10128,uVar7);
      FUN_1807376b0(param_1 + 0x10128,uVar7,*(undefined1 *)(uVar6 + 0x100 + param_1));
      pbVar1 = (byte *)(uVar6 + 0x100 + param_1);
      *pbVar1 = *pbVar1 ^ bVar2;
      uVar5 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar5;
    } while (uVar5 < *(uint *)(param_1 + 0xd4));
  }
  uVar5 = *(uint *)(param_1 + 0xd4);
  uVar3 = (**(code **)(param_1 + 0x10))
                    (*(undefined8 *)(param_1 + 0x38),*(undefined8 *)(param_1 + 0x58),param_1 + 0x100
                     ,*(undefined4 *)(param_1 + 0xd4));
  *(undefined4 *)(param_1 + 0xd4) = 0;
  uVar4 = 0;
  if (uVar3 != uVar5) {
    uVar4 = 0xffffffff;
  }
  *(longlong *)(param_1 + 0x10118) = *(longlong *)(param_1 + 0x10118) + (ulonglong)uVar5;
  *(longlong *)(param_1 + 0x10120) =
       *(longlong *)(param_1 + 0x10120) + (ulonglong)*(uint *)(param_1 + 0x84);
  *(undefined4 *)(param_1 + 0x84) = 0;
  return uVar4;
}

