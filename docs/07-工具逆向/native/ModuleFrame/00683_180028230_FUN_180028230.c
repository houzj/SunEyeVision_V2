
void FUN_180028230(longlong param_1,undefined8 param_2)

{
  ulonglong uVar1;
  int iVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  short sVar5;
  
  FUN_180031010(param_1 + 0x10,*(undefined8 *)(param_1 + 0x28));
  sVar5 = *(short *)(param_1 + 0x50);
  uVar3 = 0;
  uVar1 = uVar3;
  do {
    uVar4 = uVar1 + 1;
    *(char *)(uVar1 + *(longlong *)(param_1 + 0x10)) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar1 = uVar4;
  } while (uVar4 < 2);
  sVar5 = *(short *)(param_1 + 0x52);
  uVar1 = uVar3;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 1 + uVar1) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar1 < 2);
  sVar5 = *(short *)(param_1 + 0x54);
  uVar1 = uVar3;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 3 + uVar1) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar1 < 2);
  *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 6) = *(undefined1 *)(param_1 + 0x56);
  *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 7) = *(undefined1 *)(param_1 + 0x57);
  *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 8) = *(undefined1 *)(param_1 + 0x58);
  *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 9) = *(undefined1 *)(param_1 + 0x59);
  iVar2 = *(int *)(param_1 + 0x5c);
  uVar1 = uVar3;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 9 + uVar1) = (char)iVar2;
    iVar2 = iVar2 >> 8;
  } while (uVar1 < 4);
  iVar2 = *(int *)(param_1 + 0x60);
  uVar1 = uVar3;
  do {
    uVar1 = uVar1 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 0xd + uVar1) = (char)iVar2;
    iVar2 = iVar2 >> 8;
  } while (uVar1 < 4);
  sVar5 = *(short *)(param_1 + 100);
  do {
    uVar3 = uVar3 + 1;
    *(char *)(*(longlong *)(param_1 + 0x10) + 0x11 + uVar3) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar3 < 2);
  FUN_180026200(param_1,param_2);
  return;
}

