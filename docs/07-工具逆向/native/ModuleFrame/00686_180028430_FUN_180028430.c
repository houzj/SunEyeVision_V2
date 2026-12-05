
void FUN_180028430(longlong *param_1,undefined8 param_2)

{
  undefined8 uVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  short sVar4;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar1);
  sVar4 = (short)param_1[10];
  uVar2 = 0;
  do {
    uVar3 = uVar2 + 1;
    *(char *)(uVar2 + param_1[2]) = (char)sVar4;
    sVar4 = sVar4 >> 8;
    uVar2 = uVar3;
  } while (uVar3 < 2);
  if ((*(ushort *)(param_1 + 10) & 0x8000) == 0) {
    FUN_180026f80(param_1 + 0xb,param_1[2] + 2);
  }
  else {
    *(undefined1 *)(param_1[2] + 2) = *(undefined1 *)((longlong)param_1 + 0x52);
    *(undefined1 *)(param_1[2] + 3) = *(undefined1 *)((longlong)param_1 + 0x53);
  }
  FUN_180026200(param_1,param_2);
  return;
}

