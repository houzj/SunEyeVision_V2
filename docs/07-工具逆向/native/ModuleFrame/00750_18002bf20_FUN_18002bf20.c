
void FUN_18002bf20(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  short sVar5;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar5 = (short)param_1[10];
  uVar3 = 0;
  uVar2 = uVar3;
  do {
    uVar4 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar2 = uVar4;
  } while (uVar4 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x52);
  uVar2 = uVar3;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 1 + uVar2) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar2 < 2);
  *(undefined1 *)(param_1[2] + 4) = *(undefined1 *)((longlong)param_1 + 0x54);
  *(undefined1 *)(param_1[2] + 5) = *(undefined1 *)((longlong)param_1 + 0x55);
  sVar5 = *(short *)((longlong)param_1 + 0x56);
  uVar2 = uVar3;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 5 + uVar2) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar2 < 2);
  sVar5 = (short)param_1[0xb];
  uVar2 = uVar3;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 7 + uVar2) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar2 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x5a);
  uVar2 = uVar3;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 9 + uVar2) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar2 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x5c);
  uVar2 = uVar3;
  do {
    uVar2 = uVar2 + 1;
    *(char *)(param_1[2] + 0xb + uVar2) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar2 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x5e);
  do {
    uVar3 = uVar3 + 1;
    *(char *)(param_1[2] + 0xd + uVar3) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar3 < 2);
  FUN_180026200(param_1,param_2);
  return;
}

