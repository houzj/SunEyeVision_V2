
void FUN_180027b80(longlong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  short sVar4;
  
  FUN_180031010(param_1 + 0x10,*(undefined8 *)(param_1 + 0x28));
  sVar4 = *(short *)(param_1 + 0x50);
  uVar2 = 0;
  uVar1 = uVar2;
  do {
    uVar3 = uVar1 + 1;
    *(char *)(uVar1 + *(longlong *)(param_1 + 0x10)) = (char)sVar4;
    sVar4 = sVar4 >> 8;
    uVar1 = uVar3;
  } while (uVar3 < 2);
  sVar4 = *(short *)(param_1 + 0x52);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 1 + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x54);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 3 + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x56);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 5 + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x58);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 7 + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x5a);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 9 + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x5c);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 0xb + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x5e);
  uVar1 = uVar2;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 0xd + uVar1) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar1 < 2);
  sVar4 = *(short *)(param_1 + 0x60);
  do {
    uVar2 = uVar2 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 0xf + uVar2) = (char)sVar4;
    sVar4 = sVar4 >> 8;
  } while (uVar2 < 2);
  FUN_180026200(param_1,param_2);
  return;
}

