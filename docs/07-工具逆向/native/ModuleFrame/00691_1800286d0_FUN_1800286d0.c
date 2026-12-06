
void FUN_1800286d0(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  int iVar4;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  iVar4 = (int)param_1[10];
  uVar2 = 0;
  do {
    uVar3 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)iVar4;
    iVar4 = iVar4 >> 8;
    uVar2 = uVar3;
  } while (uVar3 < 4);
  *(undefined1 *)(param_1[2] + 4) = *(undefined1 *)((longlong)param_1 + 0x54);
  *(undefined1 *)(param_1[2] + 5) = *(undefined1 *)((longlong)param_1 + 0x55);
  FUN_180026b00(param_1 + 0xb,param_1[2] + 6);
  FUN_180026200(param_1,param_2);
  return;
}

